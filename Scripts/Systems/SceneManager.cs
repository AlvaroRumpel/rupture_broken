using Godot;

namespace RuptureBroken.Systems;

public partial class SceneManager : Node
{
    public static SceneManager Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
    }

    public void GoTo(string scenePath)
    {
        GetTree().ChangeSceneToFile(scenePath);
    }
}
