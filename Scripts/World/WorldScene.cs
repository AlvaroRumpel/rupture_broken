using Godot;
using System;
using RuptureBroken.Combat;
using RuptureBroken.Systems;
using RuptureBroken.UI;

namespace RuptureBroken.World;

/// <summary>
/// Script da WorldScene: gera arena 10×10 procedural, assina o signal CombatTriggered
/// do EnemyController e orquestra o wiring de combate (Plan 04).
///
/// Source IDs do TileSet (configurados manualmente no editor Godot, Plan 03 checkpoint):
///   FloorSourceId = 0 — piso passável (sem physics layer)
///   WallSourceId  = 1 — parede com CollisionPolygon2D diamante isométrico
/// </summary>
public partial class WorldScene : Node2D
{
    private TileMapLayer _tileMap = null!;
    private EnemyController _enemy = null!;

    // Referências de combate (criadas em OnCombatTriggered, destruídas em ReturnToExploration)
    private CombatManager? _combat;
    private CombatHUD? _hud;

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

        // Assinar signal de combate (sem payload — Pitfall 1)
        _enemy.CombatTriggered += OnCombatTriggered;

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
    // Wiring de combate (D-20, D-21)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Handler do signal CombatTriggered. Instancia CombatManager e CombatHUD,
    /// faz o wiring e inicia o combate (Plan 04).
    /// </summary>
    private void OnCombatTriggered()
    {
        var player = GetNode<CharacterBody2D>("Player");

        // CombatManager como filho da WorldScene (coordenadas de mundo)
        _combat = new CombatManager();
        AddChild(_combat);

        // CombatHUD no CanvasLayer persistente (D-21)
        _hud = new CombatHUD();
        UILayer.Instance.AddChild(_hud);
        _hud.Bind(_combat, this); // worldParent = WorldScene para FloatingLabels

        // Ocultar botão de descanso longo durante o combate (D-19, T-05-12)
        if (_restLongButton != null)
            _restLongButton.Visible = false;

        // Conectar signal de fim de combate
        _combat.Connect("CombatEnded", Callable.From<bool>(OnCombatEnded));

        // Disparar iniciativa + primeiro turno (Initialize desabilita WASD internamente)
        _combat.Initialize(_tileMap, player, _enemy);
    }

    /// <summary>
    /// Handler do signal CombatEnded emitido pelo CombatManager.
    /// Fuga: ReturnToExploration direto (sem popup).
    /// Vitória: popup "Vitória!" → QueueFree do inimigo após confirmar (Pitfall 7 / T-05-13).
    /// Derrota: popup "Derrota!" → ReloadCurrentScene com HP resetado (D-17 / T-05-14).
    /// </summary>
    private void OnCombatEnded(bool playerWon)
    {
        // Fuga: encerra sem popup de derrota — volta direto à exploração
        if (_combat != null && _combat.LastCombatWasFlee)
        {
            ReturnToExploration();
            return;
        }

        CombatEndPopup.Show(UILayer.Instance, playerWon, () =>
        {
            if (playerWon)
            {
                _enemy.QueueFree();       // Pitfall 7 / T-05-13 — só após fechar popup
                ReturnToExploration();
            }
            else
            {
                // D-17 / T-05-14: resetar HP ANTES de recarregar a cena
                GameState.Instance.Combat.CurrentHp =
                    RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
                GetTree().ReloadCurrentScene();
            }
        });
    }

    /// <summary>
    /// Limpa CombatManager e CombatHUD, reabilita WASD e exibe botão de descanso longo.
    /// </summary>
    private void ReturnToExploration()
    {
        _hud?.QueueFree();
        _hud = null;

        _combat?.QueueFree();
        _combat = null;

        GameState.Instance.Combat.IsInCombat = false;
        GetNode<CharacterBody2D>("Player").SetPhysicsProcess(true); // reabilita WASD

        // Reexibir botão de descanso longo (D-19)
        if (_restLongButton != null)
            _restLongButton.Visible = true;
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
        RulesEngine.RestLong(GameState.Instance.Combat, GameState.Instance.Character!);
    }
}
