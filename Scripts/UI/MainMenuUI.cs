using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Script do MainMenu.tscn — 4 botões: Nova Partida, Continuar, Como Jogar, Sair (D-18).
/// Continuar ativo apenas se houver ao menos 1 save (AnySaveExists).
/// Nova Partida e Continuar navegam para SaveSlotScreen.tscn (D-13 a D-17).
/// </summary>
public partial class MainMenuUI : Control
{
    [Export] private Button? _btnNovaPartida;
    [Export] private Button? _btnContinuar;
    [Export] private Button? _btnComoJogar;
    [Export] private Button? _btnSair;

    public override void _Ready()
    {
        // Resolver nós via GetNode se não atribuídos pelo editor
        _btnNovaPartida ??= GetNode<Button>("VBoxContainer/BtnNovaPartida");
        _btnContinuar   ??= GetNode<Button>("VBoxContainer/BtnContinuar");
        _btnComoJogar   ??= GetNode<Button>("VBoxContainer/BtnComoJogar");
        _btnSair        ??= GetNode<Button>("VBoxContainer/BtnSair");

        // D-19: HUD oculto durante o MainMenu
        UILayer.Instance.SetHudVisible(false);

        // D-18: Continuar ativo apenas se houver ao menos 1 save
        _btnContinuar.Disabled = !GameState.Instance.AnySaveExists();

        // Conectar sinais
        _btnNovaPartida.Pressed += OnNovaPartida;
        _btnContinuar.Pressed   += OnContinuar;
        _btnComoJogar.Pressed   += OnComoJogar;
        _btnSair.Pressed        += OnSair;
    }

    /// <summary>D-16: Nova Partida → SaveSlotScreen em modo NewGame (0).</summary>
    private void OnNovaPartida()
    {
        GameState.Instance.PendingSlotMode = 0; // SlotMode.NewGame
        SceneManager.Instance.GoTo("res://Scenes/SaveSlotScreen.tscn");
    }

    /// <summary>D-17: Continuar → SaveSlotScreen em modo Continue (1).</summary>
    private void OnContinuar()
    {
        GameState.Instance.PendingSlotMode = 1; // SlotMode.Continue
        SceneManager.Instance.GoTo("res://Scenes/SaveSlotScreen.tscn");
    }

    /// <summary>D-06: Como Jogar relança HowToPlay manualmente; Fechar volta ao MainMenu sem remarcar flag.</summary>
    private void OnComoJogar()
    {
        GameState.Instance.HowToPlayFromMenu = true;
        SceneManager.Instance.GoTo("res://Scenes/HowToPlay.tscn");
    }

    /// <summary>Sair do jogo.</summary>
    private void OnSair()
    {
        GetTree().Quit();
    }
}
