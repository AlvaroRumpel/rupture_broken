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

    // D-03: posições fixas de spawn dos 3 inimigos no lado oposto ao jogador
    // (10,5) = lane central sempre livre (GenerateArena preserva y==PlayerSpawn.Y)
    // (10,4) e (10,6) forçados para piso antes do posicionamento (Pitfall 7)
    private static readonly Vector2I[] EnemySpawns =
    {
        new(10, 5),  // lane central garantida livre
        new(10, 4),
        new(10, 6)
    };

    private TileMapLayer    _tileMap = null!;
    private CharacterBody2D _player  = null!;
    private System.Collections.Generic.List<EnemyController> _enemies = new();
    private Camera2D        _camera  = null!;

    private CombatGridOverlay _grid  = null!;
    private CombatManager     _combat = null!;
    private CombatHUD?        _hud;

    public override void _Ready()
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        _player  = GetNode<CharacterBody2D>("CombatPlayer");
        _camera  = GetNode<Camera2D>("Camera2D");

        GenerateArena();

        // Grid + highlights (contorno diamante + preenchimento) — acima do piso, abaixo dos personagens
        _grid = new CombatGridOverlay();
        AddChild(_grid);
        MoveChild(_grid, _tileMap.GetIndex() + 1);
        _grid.Setup(_tileMap, ArenaWidth, ArenaHeight);

        // Spawn do player (lado esquerdo)
        _player.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(PlayerSpawn));

        // Garantir piso nos 3 tiles de spawn dos inimigos (Pitfall 7 — GenerateArena pode ter colocado parede em y=4/6)
        foreach (var s in EnemySpawns)
            _tileMap.SetCell(s, FloorSourceId, FloorAtlas);

        // Spawn dinâmico de 3 inimigos: 1 do tier + 2 Fracos (D-01, D-02, D-03)
        // O nó "CombatEnemy" da .tscn serve de template; os demais são duplicados por código (evita Pitfall 6)
        var template = GetNode<EnemyController>("CombatEnemy");
        var tier = GameState.Instance.PendingEncounterTier;  // D-02: tier lido do GameState

        for (int i = 0; i < 3; i++)
        {
            EnemyController ec = (i == 0)
                ? template
                : (EnemyController)template.Duplicate();

            // Setar tier ANTES de AddChild para que _Ready leia o valor correto
            ec.Tier = (i == 0) ? tier : EnemyTier.Fraco;  // D-01: 1 do tier + 2 Fracos

            if (i != 0) AddChild(ec);

            ec.GlobalPosition = _tileMap.ToGlobal(_tileMap.MapToLocal(EnemySpawns[i]));
            _enemies.Add(ec);
        }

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

        // SFX: wire signals do CombatManager para AudioManager (D-20, D-21, Plan 05)
        _combat.Connect("AttackResolved",
            Callable.From<Vector2, int, bool, bool, bool, bool>(OnAttackResolved));
        _combat.Connect(CombatSignals.EnemyHpChanged,
            Callable.From<int, int, int>(OnEnemyHpChanged));
        _combat.Connect(CombatSignals.AbilityUsed,
            Callable.From<string>(OnAbilityUsed));

        // Stub: Initialize com lista — body completo implementado na Plan 03
        _combat.Initialize(_tileMap, _player, _enemies);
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
                if (cell == PlayerSpawn || System.Array.IndexOf(EnemySpawns, cell) >= 0) continue;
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

        if (playerWon)
        {
            // Vitória: registra inimigo derrotado e salva slot ativo
            GameState.Instance.DefeatedEnemyIds.Add(GameState.Instance.PendingEnemyId);
            GameState.Instance.SaveCurrentSlot();

            // Chefe derrotado → tela DEMO COMPLETA (D-09, Pitfall 6: comparar node name exato)
            if (GameState.Instance.PendingEnemyId == "EnemyChefe")
            {
                DemoCompletePopup.Show(UILayer.Instance, () =>
                {
                    SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
                });
            }
            else
            {
                // Vitória normal: popup padrão e retorna ao mundo
                CombatEndPopup.Show(UILayer.Instance, true, () => ReturnToWorld());
            }
        }
        else
        {
            // Derrota: reseta HP em memória para a sessão atual (não salva no disco — T-08-08/D-10)
            GameState.Instance.Combat.CurrentHp =
                RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
            GameState.Instance.HasReturnPosition = false;

            // Mostra GAME OVER → Menu Principal (NÃO chama SaveCurrentSlot — save preservado)
            GameOverPopup.Show(UILayer.Instance, () =>
            {
                GameState.Instance.Combat.IsInCombat = false;
                SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
            });
        }
    }

    private void ReturnToWorld()
    {
        GameState.Instance.Combat.IsInCombat = false;
        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }

    // -----------------------------------------------------------------------
    // SFX handlers — wired aos signals do CombatManager (Plan 05, D-20)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Toca SFX de ataque (swing) + resultado (hit ou miss) em AttackResolved.
    /// attack.wav sempre toca (representa o swing); hit.wav ou miss.wav em seguida.
    /// Como AttackResolved é o único ponto disponível sem novo signal, os dois sons
    /// são enfileirados juntos — pool de 8 garante reprodução simultânea sem corte.
    /// </summary>
    private void OnAttackResolved(Vector2 pos, int amount, bool isCrit, bool isMiss, bool isSelfDamage, bool targetIsPlayer)
    {
        AudioManager.Play("res://Assets/Audio/attack.wav");
        AudioManager.Play(isMiss
            ? "res://Assets/Audio/miss.wav"
            : "res://Assets/Audio/hit.wav");
    }

    /// <summary>
    /// Toca SFX de morte quando o HP de um inimigo chega a 0.
    /// </summary>
    private void OnEnemyHpChanged(int index, int hp, int maxHp)
    {
        if (hp <= 0)
            AudioManager.Play("res://Assets/Audio/enemy_death.wav");
    }

    /// <summary>
    /// Toca SFX de cura quando a habilidade "Cura Sagrada" (Clérigo) é usada.
    /// </summary>
    private void OnAbilityUsed(string abilityName)
    {
        if (abilityName == "Cura Sagrada")
            AudioManager.Play("res://Assets/Audio/heal.wav");
    }
}
