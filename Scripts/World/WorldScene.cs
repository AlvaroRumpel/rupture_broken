using Godot;
using System;
using RuptureBroken.Combat;
using RuptureBroken.Systems;
using RuptureBroken.UI;

namespace RuptureBroken.World;

/// <summary>
/// Script da WorldScene: gera arena 10×10 procedural, assina o signal CombatTriggered
/// do EnemyController e transiciona para a CombatScene separada quando o player entra no aggro.
///
/// Combate é cena separada (CombatScene.tscn — reverte D-20). Ao disparar, salva estado de
/// retorno em GameState e troca de cena via SceneManager. Ao voltar, restaura posição do player
/// e remove inimigos derrotados.
///
/// Source IDs do TileSet (configurados manualmente no editor Godot, Plan 03 checkpoint):
///   FloorSourceId = 0 — piso passável (sem physics layer)
///   WallSourceId  = 1 — parede com CollisionPolygon2D diamante isométrico
/// </summary>
public partial class WorldScene : Node2D
{
    private TileMapLayer _tileMap = null!;
    private EnemyController _enemy = null!;

    // Botão de Descanso Longo (exploração) — REST-01, D-19
    private Button? _restLongButton;

    // IDs dos tile sources no IsoTileSet.tres (definidos no editor Godot)
    private const int FloorSourceId = 0;
    private const int WallSourceId  = 1;
    private static readonly Vector2I FloorAtlas = new(0, 0);
    private static readonly Vector2I WallAtlas  = new(0, 0);

    // Tamanho da arena (D-01: 10×10 tiles)
    private const int GridSize = 10;
    // Posição do inimigo no centro da grid (tile 5,5)
    private const int Center = 5;

    public override void _Ready()
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");
        _enemy   = GetNode<EnemyController>("EnemyController");

        GenerateArena();

        // Inimigo derrotado não respawna ao voltar do combate
        if (GameState.Instance.DefeatedEnemyIds.Contains(_enemy.Name))
        {
            _enemy.QueueFree();
        }
        else
        {
            // Assinar signal de combate (sem payload — Pitfall 1)
            _enemy.CombatTriggered += OnCombatTriggered;
        }

        RestorePlayerOnReturn();

        // Botão de Descanso Longo na exploração (REST-01, D-19)
        _restLongButton = new Button
        {
            Text = "Descanso Longo",
            CustomMinimumSize = new Vector2(160f, 40f),
        };

        // Âncora no canto superior direito com margem
        _restLongButton.SetAnchorsPreset(Control.LayoutPreset.TopRight);
        _restLongButton.OffsetLeft   = -170f;
        _restLongButton.OffsetRight  =  -10f;
        _restLongButton.OffsetTop    =   10f;
        _restLongButton.OffsetBottom =   50f;

        _restLongButton.Pressed += OnRestLong;
        UILayer.Instance.AddChild(_restLongButton);
        UILayer.Instance.SetHudVisible(true);
    }

    public override void _ExitTree()
    {
        // Botão vive no UILayer persistente — limpar ao trocar de cena (evita vazar p/ CombatScene)
        _restLongButton?.QueueFree();
        _restLongButton = null;
    }

    /// <summary>
    /// Ao voltar do combate: restaura a posição do player. Se o inimigo continua vivo
    /// (caso de fuga), empurra o player para fora do raio de aggro p/ evitar re-trigger imediato.
    /// </summary>
    private void RestorePlayerOnReturn()
    {
        if (!GameState.Instance.HasReturnPosition) return;
        GameState.Instance.HasReturnPosition = false;

        var player = GetNode<CharacterBody2D>("Player");
        player.GlobalPosition = GameState.Instance.ReturnPlayerPosition;

        // Inimigo ainda vivo = foi fuga → reposicionar player fora do aggro
        bool enemyAlive = IsInstanceValid(_enemy) && !_enemy.IsQueuedForDeletion();
        if (enemyAlive)
        {
            Vector2 away = player.GlobalPosition - _enemy.GlobalPosition;
            if (away.Length() < 1f) away = Vector2.Right;
            player.GlobalPosition = _enemy.GlobalPosition + away.Normalized() * (_enemy.AggroRadius + 48f);
        }
    }

    // -----------------------------------------------------------------------
    // Geração de arena
    // -----------------------------------------------------------------------

    /// <summary>
    /// Gera a arena 10×10: borda perimetral de paredes + ~20% de obstáculos internos.
    /// Centro 3×3 ao redor do inimigo sempre livre (T-04-07 / Pitfall 4).
    /// </summary>
    private void GenerateArena()
    {
        for (int x = 0; x < GridSize; x++)
            for (int y = 0; y < GridSize; y++)
            {
                bool isBorder = x == 0 || x == GridSize - 1 || y == 0 || y == GridSize - 1;
                _tileMap.SetCell(new Vector2I(x, y),
                    isBorder ? WallSourceId  : FloorSourceId,
                    isBorder ? WallAtlas     : FloorAtlas);
            }

        PlaceRandomObstacles();
    }

    /// <summary>
    /// Coloca obstáculos aleatórios nos tiles internos (~20% de densidade).
    /// Seed fixa 42 garante reproducibilidade durante dev (Pitfall 4 / T-04-07).
    /// Centro 3×3 (tiles com |x-Center|≤1 e |y-Center|≤1) sempre fica livre.
    /// </summary>
    private void PlaceRandomObstacles()
    {
        var rng = new Random(42);

        for (int x = 1; x <= GridSize - 2; x++)
            for (int y = 1; y <= GridSize - 2; y++)
            {
                // Garantia: área 3×3 ao redor do centro sempre livre (T-04-07)
                if (Math.Abs(x - Center) <= 1 && Math.Abs(y - Center) <= 1) continue;

                if (rng.NextDouble() < 0.20)
                    _tileMap.SetCell(new Vector2I(x, y), WallSourceId, WallAtlas);
            }
    }

    // -----------------------------------------------------------------------
    // Transição para combate (cena separada — reverte D-20)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Handler do signal CombatTriggered. Salva estado de retorno em GameState e
    /// transiciona para a CombatScene separada via SceneManager.
    /// </summary>
    private void OnCombatTriggered()
    {
        var player = GetNode<CharacterBody2D>("Player");

        GameState.Instance.ReturnPlayerPosition = player.GlobalPosition;
        GameState.Instance.HasReturnPosition    = true;
        GameState.Instance.PendingEnemyId       = _enemy.Name;
        GameState.Instance.PendingEncounterTier = _enemy.Tier; // D-02: transporta tier para CombatScene

        // CallDeferred: signal vem de body_entered (physics callback) — trocar de cena ali
        // remove CollisionObjects durante a callback (erro). Deferir até o fim do frame.
        SceneManager.Instance.CallDeferred(nameof(SceneManager.GoTo), "res://Scenes/CombatScene.tscn");
    }

    // -----------------------------------------------------------------------
    // Descanso Longo — exploração (REST-01, D-19)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Recupera HP total e reseta usos de habilidades.
    /// Guard: nunca executa durante combate (T-05-12).
    /// </summary>
    private void OnRestLong()
    {
        if (GameState.Instance.Combat.IsInCombat) return; // guard T-05-12
        // D-18: magias resetadas por RulesEngine.RestLong (verificado) —
        // SimpleSpellsRemaining = 3, StrongSpellsRemaining = 1, AbilityUsesRemaining.Clear()
        RulesEngine.RestLong(GameState.Instance.Combat, GameState.Instance.Character!);
    }
}
