using Godot;

namespace RuptureBroken.Systems;

public partial class GameState : Node
{
    public static GameState Instance { get; private set; } = null!;

    // Estado do jogador (expandido na Phase 2).
    public int CurrentHp { get; set; }
    public int MaxHp { get; set; }
    public string CurrentScene { get; set; } = "res://Scenes/WorldScene.tscn";

    public override void _Ready()
    {
        Instance = this;
        GD.Print("GameState initialized");
    }
}
