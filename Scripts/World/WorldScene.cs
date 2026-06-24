using Godot;
using System;
using RuptureBroken.Combat;

namespace RuptureBroken.World;

/// <summary>
/// Script da WorldScene: gera arena 10×10 procedural e assina o signal CombatTriggered
/// do EnemyController. Phase 5 substitui o handler OnCombatTriggered.
///
/// Source IDs do TileSet (configurados manualmente no editor Godot, Plan 03 checkpoint):
///   FloorSourceId = 0 — piso passável (sem physics layer)
///   WallSourceId  = 1 — parede com CollisionPolygon2D diamante isométrico
/// </summary>
public partial class WorldScene : Node2D
{
    private TileMapLayer _tileMap = null!;
    private EnemyController _enemy = null!;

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

        // Assinar signal de combate (sem payload — Pitfall 1; Phase 5 substitui o handler)
        _enemy.CombatTriggered += OnCombatTriggered;
    }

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

    /// <summary>
    /// Handler do signal CombatTriggered (sem payload — Pitfall 1).
    /// Imprime mensagem de combate e congela input do player (D-09).
    /// Phase 5 substitui este handler para iniciar CombatManager.
    /// </summary>
    private void OnCombatTriggered()
    {
        GD.Print($"Combate iniciado com {_enemy.Data.Name}!");

        // Freeze de input do player via SetPhysicsProcess — D-09, Pitfall 6
        var player = GetNode<CharacterBody2D>("Player");
        player.SetPhysicsProcess(false);
    }
}
