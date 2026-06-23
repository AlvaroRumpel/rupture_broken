using Godot;

namespace RuptureBroken.Systems;

public static class PlaceholderAssets
{
    /// <summary>Cria uma textura de cor sólida (placeholder procedural, D-12).</summary>
    public static ImageTexture CreateSolidColorTexture(int width, int height, Color color)
    {
        var image = Image.CreateEmpty(width, height, false, Image.Format.Rgba8);
        image.Fill(color);
        return ImageTexture.CreateFromImage(image);
    }

    /// <summary>Tile isométrico placeholder 64x32.</summary>
    public static ImageTexture CreateTileTexture(Color color)
        => CreateSolidColorTexture(64, 32, color);
}
