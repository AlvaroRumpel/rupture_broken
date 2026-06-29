using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Tela "Como Jogar" (D-05/D-06).
/// Exibe controles de exploração/combate e regras básicas Guri via RichTextLabel.
///
/// Quando aberta pela 1ª execução (FromFirstLaunch = true, padrão):
///   - Fechar chama SaveManager.MarkFirstLaunchSeen() antes de ir ao MainMenu (D-06).
/// Quando aberta manualmente pelo MainMenu (GameState.Instance.HowToPlayFromMenu = true):
///   - Fechar apenas volta ao MainMenu sem remarcar flag.
/// </summary>
public partial class HowToPlayScreen : Control
{
    /// <summary>
    /// True quando a tela foi aberta via Bootstrap (1ª execução).
    /// Seta false ao abrir manualmente pelo MainMenu (via HowToPlayFromMenu).
    /// </summary>
    [Export] public bool FromFirstLaunch { get; set; } = true;

    private RichTextLabel? _contentLabel;
    private Button? _btnFechar;

    public override void _Ready()
    {
        UILayer.Instance.SetHudVisible(false);

        // Verificar se aberta manualmente pelo menu
        if (GameState.Instance.HowToPlayFromMenu)
        {
            FromFirstLaunch = false;
            GameState.Instance.HowToPlayFromMenu = false; // resetar flag
        }

        _contentLabel = GetNode<RichTextLabel>("VBoxContainer/ContentLabel");
        _btnFechar    = GetNode<Button>("VBoxContainer/BtnFechar");

        if (_contentLabel != null)
        {
            _contentLabel.BbcodeEnabled = true;
            _contentLabel.Text = BuildContent();
        }

        if (_btnFechar != null)
            _btnFechar.Pressed += OnFechar;
    }

    private void OnFechar()
    {
        if (FromFirstLaunch)
            SaveManager.MarkFirstLaunchSeen();

        SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
    }

    private static string BuildContent()
    {
        return
            "[font_size=28][b]Como Jogar[/b][/font_size]\n\n" +

            "[font_size=20][b]Controles[/b][/font_size]\n" +
            "[b]WASD[/b] — explorar o mapa\n" +
            "[b]Clique[/b] — mover em combate (tile destacado)\n" +
            "[b]E[/b] — interagir (acampamento)\n" +
            "Use os botões da HUD para atacar e usar habilidades\n\n" +

            "[font_size=20][b]Regras Básicas[/b][/font_size]\n" +
            "Rolagem [b]d20[/b] + atributo vs Defesa do alvo\n" +
            "[b]20[/b] natural = [color=#ffdd44]crítico[/color] (dano dobrado)\n" +
            "[b]1[/b] natural = [color=#ff6666]falha crítica[/color]";
    }
}
