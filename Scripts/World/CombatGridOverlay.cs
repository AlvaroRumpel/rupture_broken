using Godot;
using System.Collections.Generic;

namespace RuptureBroken.World;

/// <summary>
/// Desenha o contorno isométrico (diamante) de cada tile passável da arena — grid visível
/// estilo Heroes of Might & Magic — e preenche diamantes de highlight (alcance / alvo de ataque).
/// Node2D irmão do TileMapLayer (mesma origem de coordenadas).
/// </summary>
public partial class CombatGridOverlay : Node2D
{
    private TileMapLayer _tiles = null!;
    private int _width;
    private int _height;

    private readonly List<Vector2I> _reachable = new();
    private readonly List<Vector2I> _attack    = new();

    // Meio-tile isométrico 64x32 → cantos do diamante relativos ao centro
    private static readonly Vector2 Top    = new(0, -16);
    private static readonly Vector2 Right  = new(32, 0);
    private static readonly Vector2 Bottom = new(0, 16);
    private static readonly Vector2 Left   = new(-32, 0);

    private static readonly Color LineColor   = new(1f, 1f, 1f, 0.18f);
    private static readonly Color ReachColor  = new(0.3f, 0.6f, 1f, 0.35f);  // azul = alcançável
    private static readonly Color AttackColor = new(1f, 0.3f, 0.3f, 0.45f);  // vermelho = alvo

    public void Setup(TileMapLayer tiles, int width, int height)
    {
        _tiles  = tiles;
        _width  = width;
        _height = height;
        QueueRedraw();
    }

    /// <summary>Define as células destacadas (preenchidas) e redesenha.</summary>
    public void SetHighlights(IEnumerable<Vector2I> reach, IEnumerable<Vector2I> attack)
    {
        _reachable.Clear();
        _reachable.AddRange(reach);
        _attack.Clear();
        _attack.AddRange(attack);
        QueueRedraw();
    }

    public override void _Draw()
    {
        if (_tiles is null) return;

        // 1) Preenchimento dos diamantes de highlight (abaixo das linhas da grid)
        foreach (Vector2I cell in _reachable)
            DrawColoredPolygon(DiamondCorners(cell), ReachColor);
        foreach (Vector2I cell in _attack)
            DrawColoredPolygon(DiamondCorners(cell), AttackColor);

        // 2) Contornos da grid por cima (linhas sempre visíveis)
        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
            {
                var cell = new Vector2I(x, y);
                if (_tiles.GetCellSourceId(cell) == -1) continue; // sem tile

                Vector2 c = _tiles.MapToLocal(cell);
                var outline = new[] { c + Top, c + Right, c + Bottom, c + Left, c + Top };
                DrawPolyline(outline, LineColor, 1f);
            }
    }

    private Vector2[] DiamondCorners(Vector2I cell)
    {
        Vector2 c = _tiles.MapToLocal(cell);
        return new[] { c + Top, c + Right, c + Bottom, c + Left };
    }
}
