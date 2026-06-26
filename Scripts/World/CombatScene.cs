using Godot;
using System;
using System.Collections.Generic;
using RuptureBroken.Combat;
using RuptureBroken.Systems;
using RuptureBroken.UI;

namespace RuptureBroken.World;

/// <summary>
/// Cena de combate separada (estilo tático/Dragon Quest — reverte D-20).
/// Disparada pela WorldScene via SceneManager quando o player entra no aggro.
/// Gera arena maior, posiciona player/inimigo em spawns fixos, orquestra CombatManager + CombatHUD,
/// pinta highlights de movimento e, ao fim, retorna à WorldScene.
/// </summary>
public partial class CombatScene : Node2D
{
    private const int ArenaWidth  = 13;
    private const int ArenaHeight = 11;

    private const int FloorSourceId = 0;
    private const int WallSourceId   = 1;
    private static readonly Vector2I FloorAtlas = new(0, 0);
    private static readonly Vector2I WallAtlas  = new(0, 0);

    private static readonly Vector2I PlayerSpawn = new(2, 5);
    private static readonly Vector2I EnemySpawn  = new(10, 5);

    private TileMapLayer    _tileMap = null!;
    private CharacterBody2D _player  = null!;
    private EnemyController _enemy   = null!;
    private Camera2D        _camera  = null!;

    private CombatGridOverlay _grid  = null!;
    private CombatManager     _combat = null!;
    private CombatHUD?        _hud;

    public override void _Ready()
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        _player  = GetNode<CharacterBody2D>("CombatPlayer");
        _enemy   = GetNode<EnemyController>("CombatEnemy");
        _camera  = GetNode<Camera2D>("Camera2D");

        GenerateArena();

        // Grid + highlights (contorno diamante + preenchimento) — acima do piso, abaixo dos personagens
        _grid = new CombatGridOverlay();
        AddChild(_grid);
        MoveChild(_grid, _tileMap.GetIndex() + 1);
        _grid.Setup(_tileMap, ArenaWidth, ArenaHeight);

        // Spawns fixos (player esquerda, inimigo direita)
        _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(PlayerSpawn));
        _enemy.GlobalPosition  = _tileMap.ToGlobal(_tileMap.MapToLocal(EnemySpawn));

        // Câmera estática centrada na arena
        _camera.Position = _tileMap.MapToLocal(new Vector2I(ArenaWidth / 2, ArenaHeight / 2));
        _camera.Zoom     = new Vector2(1.5f, 1.5f);
        _camera.MakeCurrent();

        // CombatManager (filho desta cena — coordenadas de mundo)
        _combat = new CombatManager();
        AddChild(_combat);

        // CombatHUD no UILayer persistente
        var hudScene = GD.Load<PackedScene>("res://Scenes/CombatHUD.tscn");
        _hud = hudScene.Instantiate<CombatHUD>();
        UILayer.Instance.AddChild(_hud);
        UILayer.Instance.SetHudVisible(true);
        _hud.Bind(_combat, this);

        // Repintar highlights conforme estado do turno
        _combat.Connect(CombatSignals.PlayerTurnStarted, Callable.From(RepaintHighlights));
        _combat.Connect("PlayerMoved",                   Callable.From(RepaintHighlights));
        _combat.Connect(CombatSignals.EnemyTurnStarted,  Callable.From(ClearHighlights));
        _combat.Connect("TargetingChanged",              Callable.From<bool>(OnTargetingChanged));
        _combat.Connect("CombatEnded",                   Callable.From<bool>(OnCombatEnded));

        _combat.Initialize(_tileMap, _player, _enemy);
    }

    public override void _ExitTree()
    {
        _hud?.QueueFree();
        _hud = null;
    }

    // -----------------------------------------------------------------------
    // Geração de arena (13×11: borda + obstáculos, lane central livre)
    // -----------------------------------------------------------------------

    private void GenerateArena()
    {
        for (int x = 0; x < ArenaWidth; x++)
            for (int y = 0; y < ArenaHeight; y++)
            {
                bool isBorder = x == 0 || x == ArenaWidth - 1 || y == 0 || y == ArenaHeight - 1;
                _tileMap.SetCell(new Vector2I(x, y),
                    isBorder ? WallSourceId : FloorSourceId,
                    isBorder ? WallAtlas    : FloorAtlas);
            }

        // Obstáculos internos esparsos (seed fixa p/ dev), preservando spawns e a lane central
        var rng = new Random(7);
        for (int x = 2; x <= ArenaWidth - 3; x++)
            for (int y = 2; y <= ArenaHeight - 3; y++)
            {
                if (y == PlayerSpawn.Y) continue;                         // lane central livre
                var cell = new Vector2I(x, y);
                if (cell == PlayerSpawn || cell == EnemySpawn) continue;
                if (rng.NextDouble() < 0.12)
                    _tileMap.SetCell(cell, WallSourceId, WallAtlas);
            }
    }

    // -----------------------------------------------------------------------
    // Highlights de movimento/ataque
    // -----------------------------------------------------------------------

    private void RepaintHighlights()
    {
        var attack = new List<Vector2I>();
        if (_combat.IsEnemyAdjacent())
            attack.Add(_combat.GetEnemyCellPublic());

        _grid.SetHighlights(_combat.GetReachableCells(), attack);
    }

    private void ClearHighlights()
    {
        _grid.SetHighlights(new List<Vector2I>(), new List<Vector2I>());
    }

    /// <summary>
    /// Modo mira: ao clicar "Atacar", destaca só os alvos (vermelho) e oculta o alcance (azul).
    /// Ao cancelar/resolver, volta aos highlights normais.
    /// </summary>
    private void OnTargetingChanged(bool active)
    {
        if (active)
            _grid.SetHighlights(new List<Vector2I>(), _combat.GetAttackableCells());
        else
            RepaintHighlights();
    }

    // -----------------------------------------------------------------------
    // Fim de combate → retorno à WorldScene
    // -----------------------------------------------------------------------

    private void OnCombatEnded(bool playerWon)
    {
        ClearHighlights();

        // Fuga: volta direto, sem popup (anti re-trigger tratado na WorldScene)
        if (_combat.LastCombatWasFlee)
        {
            ReturnToWorld();
            return;
        }

        CombatEndPopup.Show(UILayer.Instance, playerWon, () =>
        {
            if (playerWon)
            {
                GameState.Instance.DefeatedEnemyIds.Add(GameState.Instance.PendingEnemyId);
            }
            else
            {
                // Derrota: reseta HP e volta sem posição de retorno (spawn default)
                GameState.Instance.Combat.CurrentHp =
                    RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
                GameState.Instance.HasReturnPosition = false;
            }
            ReturnToWorld();
        });
    }

    private void ReturnToWorld()
    {
        GameState.Instance.Combat.IsInCombat = false;
        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }
}
