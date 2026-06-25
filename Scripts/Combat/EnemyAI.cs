using System;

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
}
