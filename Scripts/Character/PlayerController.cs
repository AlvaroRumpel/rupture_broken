using Godot;

namespace RuptureBroken.Character;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 200.0f;
    [Export] public Camera2D Camera { get; set; } = null!;

    public override void _Ready()
    {
        var sprite = GetNode<Sprite2D>("Sprite2D");
        sprite.Texture = RuptureBroken.Systems.PlaceholderAssets.CreateSolidColorTexture(32, 32, new Color(0.2f, 0.6f, 1.0f));

        if (Camera != null)
        {
            Camera.PositionSmoothingEnabled = true;
            Camera.PositionSmoothingSpeed = 8.0f;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector2 input = Input.GetVector("move_left", "move_right", "move_up", "move_down");

        // Converte input cartesiano para direção isométrica 2:1 (Padrão 4).
        Vector2 isoDirection = new Vector2(
            input.X - input.Y,
            (input.X + input.Y) * 0.5f
        );

        Velocity = isoDirection.Length() > 0.0f
            ? isoDirection.Normalized() * Speed
            : Vector2.Zero;

        MoveAndSlide();
    }
}
