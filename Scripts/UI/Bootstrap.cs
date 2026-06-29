using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Cena de entrada do jogo — roteador de 1ª execução (D-04).
/// Na 1ª execução (first_launch.json ausente) → navega para HowToPlay.tscn.
/// Nas demais → navega diretamente para MainMenu.tscn.
/// </summary>
public partial class Bootstrap : Node
{
    public override void _Ready()
    {
        if (!SaveManager.FirstLaunchSeen())
            SceneManager.Instance.GoTo("res://Scenes/HowToPlay.tscn");
        else
            SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
    }
}
