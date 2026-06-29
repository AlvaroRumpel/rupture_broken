using Godot;
using System;
using System.Collections.Generic;
using RuptureBroken.Combat;
using RuptureBroken.Systems;
using RuptureBroken.UI;

namespace RuptureBroken.World;

/// <summary>
/// Script da WorldScene: gera arena 10×10 procedural, gerencia lista de 7 EnemyControllers
/// com progressão de tier (3 Fracos → 2 Médios → 1 Forte → 1 Chefe — D-07), assina
/// CombatTriggered de cada um e transiciona para a CombatScene separada.
///
/// Inimigos derrotados não respawnam (DefeatedEnemyIds — D-08).
/// Progresso persistido via SaveCurrentSlot após restaurar/limpar inimigos (D-15).
///
/// Source IDs do TileSet (configurados manualmente no editor Godot, Plan 03 checkpoint):
///   FloorSourceId = 0 — piso passável (sem physics layer)
///   WallSourceId  = 1 — parede com CollisionPolygon2D diamante isométrico
/// </summary>
public partial class WorldScene : Node2D
{
    private TileMapLayer _tileMap = null!;
    private List<EnemyController> _enemies = new();

    // IDs dos tile sources no IsoTileSet.tres (definidos no editor Godot)
    private const int FloorSourceId = 0;
    private const int WallSourceId  = 1;
    private static readonly Vector2I FloorAtlas = new(0, 0);
    private static readonly Vector2I WallAtlas  = new(0, 0);

    // Tamanho da arena (D-01: 10×10 tiles)
    private const int GridSize = 10;
    // Posição do inimigo no centro da grid (tile 5,5)
    private const int Center = 5;

    // Nomes fixos dos 7 EnemyControllers na cena (D-07)
    private static readonly string[] EnemyNodeNames =
    {
        "EnemyFraco1", "EnemyFraco2", "EnemyFraco3",
        "EnemyMedio1", "EnemyMedio2",
        "EnemyForte1",
        "EnemyChefe"
    };

    public override void _Ready()
    {
        _tileMap = GetNode<TileMapLayer>("TileMapLayer");

        GenerateArena();

        // Carregar e registrar os 7 EnemyControllers por nome fixo
        foreach (var nodeName in EnemyNodeNames)
        {
            var ec = GetNodeOrNull<EnemyController>(nodeName);
            if (ec is null)
            {
                GD.PrintErr($"WorldScene: EnemyController '{nodeName}' não encontrado na cena.");
                continue;
            }

            // Inimigos derrotados não respawnam (D-08)
            if (GameState.Instance.DefeatedEnemyIds.Contains(ec.Name))
            {
                ec.QueueFree();
            }
            else
            {
                var captured = ec; // captura para o lambda
                ec.CombatTriggered += () => OnCombatTriggered(captured);
                _enemies.Add(ec);
            }
        }

        RestorePlayerOnReturn();

        // Persiste estado após restaurar/limpar inimigos (D-08/D-15)
        GameState.Instance.SaveCurrentSlot();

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
    // Transição para combate (cena separada — reverte D-20)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Handler do signal CombatTriggered. Recebe o EnemyController que disparou,
    /// salva estado de retorno em GameState e transiciona para a CombatScene separada.
    /// </summary>
    private void OnCombatTriggered(EnemyController triggerer)
    {
        var player = GetNode<CharacterBody2D>("Player");

        GameState.Instance.ReturnPlayerPosition = player.GlobalPosition;
        GameState.Instance.HasReturnPosition    = true;
        GameState.Instance.PendingEnemyId       = triggerer.Name;
        GameState.Instance.PendingEncounterTier = triggerer.Tier; // D-02: transporta tier para CombatScene

        // CallDeferred: signal vem de body_entered (physics callback) — trocar de cena ali
        // remove CollisionObjects durante a callback (erro). Deferir até o fim do frame.
        SceneManager.Instance.CallDeferred(nameof(SceneManager.GoTo), "res://Scenes/CombatScene.tscn");
    }

    // -----------------------------------------------------------------------
    // Restauração ao voltar do combate
    // -----------------------------------------------------------------------

    /// <summary>
    /// Ao voltar do combate: restaura a posição do player. Se algum inimigo vivo
    /// causou fuga, empurra o player fora do raio de aggro para evitar re-trigger imediato.
    /// </summary>
    private void RestorePlayerOnReturn()
    {
        if (!GameState.Instance.HasReturnPosition) return;
        GameState.Instance.HasReturnPosition = false;

        var player = GetNode<CharacterBody2D>("Player");
        player.GlobalPosition = GameState.Instance.ReturnPlayerPosition;

        // Verificar se algum inimigo vivo ainda tem aggro (caso de fuga)
        foreach (var ec in _enemies)
        {
            bool stillAlive = IsInstanceValid(ec) && !ec.IsQueuedForDeletion();
            if (stillAlive)
            {
                Vector2 away = player.GlobalPosition - ec.GlobalPosition;
                if (away.Length() < 1f) away = Vector2.Right;
                player.GlobalPosition = ec.GlobalPosition + away.Normalized() * (ec.AggroRadius + 48f);
                break; // reposicionar apenas uma vez (o inimigo mais próximo)
            }
        }
    }
}
