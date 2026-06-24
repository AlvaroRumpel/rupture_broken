using Godot;

namespace RuptureBroken.UI;

/// <summary>
/// Autoload persistente da UI (CanvasLayer) — sobrevive a ChangeSceneToFile (Opção B do Pitfall 1).
/// Registrado em project.godot como autoload, oculto por padrão durante MainMenu e CharacterCreation.
/// </summary>
public partial class UILayer : CanvasLayer
{
    public static UILayer Instance { get; private set; } = null!;

    public override void _Ready()
    {
        Instance = this;
        // D-19: HUD oculto durante MainMenu e CharacterCreation; torna-se visível ao entrar no WorldScene
        Visible = false;
        GD.Print("UILayer initialized");
    }

    /// <summary>
    /// Controla visibilidade do HUD persistente.
    /// Chamado por MainMenuUI e CharacterCreationUI para ocultar, por WorldScene para exibir.
    /// </summary>
    public void SetHudVisible(bool v) => Visible = v;
}
