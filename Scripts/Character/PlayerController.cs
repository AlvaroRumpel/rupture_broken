using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.Character;

public partial class PlayerController : CharacterBody2D
{
    [Export] public float Speed { get; set; } = 200.0f;
    [Export] public Camera2D Camera { get; set; } = null!;

    public override void _Ready()
    {
        var sprite = GetNode<Sprite2D>("Sprite2D");

        // Sprite real CC0 (D-02); diferenciação por raça via Modulate (D-03)
        sprite.Texture = GD.Load<Texture2D>("res://Assets/Sprites/player.png");
        var raceName = GameState.Instance?.Character?.Race?.Name;
        var (r, g, b) = PlayerColorMapper.ColorFor(raceName);
        sprite.Modulate = new Color(r, g, b);

        // Pivot nos "pés" para y-sort correto (Pitfall 3, D-13) — sprite 32x48, pivot a -24
        sprite.Position = new Vector2(0, -24);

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

        // Flip horizontal somente quando há movimento (evita flicker ao parar — Pitfall Pattern 5)
        if (isoDirection.Length() > 0.0f)
            GetNode<Sprite2D>("Sprite2D").FlipH = isoDirection.X < 0;
    }

    // Zoom por scroll em _UnhandledInput (NÃO _Input) para não consumir eventos de UI (Pitfall 5)
    public override void _UnhandledInput(InputEvent @event)
    {
        if (Camera == null) return;
        if (@event is InputEventMouseButton mb && mb.Pressed)
        {
            const float step = 0.1f;
            var min = Vector2.One * 0.5f;
            var max = Vector2.One * 3.0f;
            if (mb.ButtonIndex == MouseButton.WheelUp)
                Camera.Zoom = (Camera.Zoom + Vector2.One * step).Clamp(min, max);
            else if (mb.ButtonIndex == MouseButton.WheelDown)
                Camera.Zoom = (Camera.Zoom - Vector2.One * step).Clamp(min, max);
        }
    }
}
