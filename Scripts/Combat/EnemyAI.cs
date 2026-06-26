using System;
using System.Collections.Generic;

namespace RuptureBroken.Combat;

/// <summary>
/// Célula do grid isométrico — struct próprio para manter EnemyAI testável sem Godot.
/// O CombatManager (Plan 02) converte entre GridCell e Godot.Vector2I.
/// </summary>
public readonly record struct GridCell(int X, int Y);

/// <summary>
/// IA simples do inimigo: pathfind greedy (menor distância quadrada ao jogador)
/// e detecção de adjacência em 8 direções incluindo diagonal isométrica (D-09).
/// POCO puro — sem dependência Godot.
/// </summary>
public static class EnemyAI
{
    private static readonly (int dx, int dy)[] Directions = new[]
    {
        (0, -1), (0, 1), (-1, 0), (1, 0),
        (-1, -1), (1, -1), (-1, 1), (1, 1)
    };

    /// <summary>
    /// Retorna o próximo tile rumo ao jogador dentre os 8 vizinhos passáveis.
    /// Se nenhum vizinho é passável, retorna a própria célula do inimigo. (T-05-03)
    /// </summary>
    public static GridCell NextStep(GridCell enemyCell, GridCell playerCell, Func<GridCell, bool> isWalkable)
    {
        GridCell best = enemyCell;
        long bestDist = long.MaxValue;

        foreach (var (dx, dy) in Directions)
        {
            var next = new GridCell(enemyCell.X + dx, enemyCell.Y + dy);
            if (!isWalkable(next)) continue;
            long ddx = next.X - playerCell.X;
            long ddy = next.Y - playerCell.Y;
            long d = ddx * ddx + ddy * ddy;
            if (d < bestDist)
            {
                bestDist = d;
                best = next;
            }
        }

        return best;
    }

    /// <summary>
    /// Verdadeiro se as duas células são adjacentes em 8 direções (inclui diagonal).
    /// Mesma célula retorna falso. (D-09, Pitfall 4)
    /// </summary>
    public static bool IsAdjacentTo(GridCell a, GridCell b)
    {
        int dx = Math.Abs(a.X - b.X);
        int dy = Math.Abs(a.Y - b.Y);
        return dx <= 1 && dy <= 1 && (dx + dy) > 0;
    }

    /// <summary>
    /// BFS 8-direções: retorna todas as células alcançáveis a partir de origin dentro
    /// de budget passos (custo 1 por passo, inclui diagonal), mapeadas para seu custo mínimo.
    /// A própria origin NÃO é incluída. Respeita isWalkable.
    /// </summary>
    public static Dictionary<GridCell, int> ReachableCells(GridCell origin, int budget, Func<GridCell, bool> isWalkable)
    {
        var cost = new Dictionary<GridCell, int>();
        if (budget <= 0) return cost;

        var queue = new Queue<GridCell>();
        cost[origin] = 0;
        queue.Enqueue(origin);

        while (queue.Count > 0)
        {
            GridCell cur = queue.Dequeue();
            int curCost = cost[cur];
            if (curCost >= budget) continue;

            foreach (var (dx, dy) in Directions)
            {
                var next = new GridCell(cur.X + dx, cur.Y + dy);
                if (cost.ContainsKey(next)) continue;
                if (!isWalkable(next)) continue;
                cost[next] = curCost + 1;
                queue.Enqueue(next);
            }
        }

        cost.Remove(origin); // origin não é destino de movimento
        return cost;
    }

    /// <summary>
    /// BFS 8-direções com reconstrução de caminho: retorna a sequência de células de origin
    /// (exclusivo) até target (inclusivo) se target for alcançável dentro de budget passos.
    /// Retorna lista vazia se inalcançável, fora do budget, ou se target == origin.
    /// </summary>
    public static List<GridCell> FindPath(GridCell origin, GridCell target, int budget, Func<GridCell, bool> isWalkable)
    {
        var empty = new List<GridCell>();
        if (target.Equals(origin) || budget <= 0) return empty;

        var parent = new Dictionary<GridCell, GridCell>();
        var cost   = new Dictionary<GridCell, int> { [origin] = 0 };
        var queue  = new Queue<GridCell>();
        queue.Enqueue(origin);

        while (queue.Count > 0)
        {
            GridCell cur = queue.Dequeue();
            int curCost = cost[cur];
            if (curCost >= budget) continue;

            foreach (var (dx, dy) in Directions)
            {
                var next = new GridCell(cur.X + dx, cur.Y + dy);
                if (cost.ContainsKey(next)) continue;
                if (!isWalkable(next)) continue;

                cost[next]   = curCost + 1;
                parent[next] = cur;

                if (next.Equals(target))
                {
                    // Reconstrói do target até origin, depois inverte
                    var path = new List<GridCell>();
                    GridCell step = target;
                    while (!step.Equals(origin))
                    {
                        path.Add(step);
                        step = parent[step];
                    }
                    path.Reverse();
                    return path;
                }

                queue.Enqueue(next);
            }
        }

        return empty;
    }
}
