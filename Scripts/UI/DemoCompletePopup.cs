using Godot;
using System;

namespace RuptureBroken.UI;

/// <summary>
/// Popup de fim de demo — exibido ao derrotar o Chefe (D-09).
/// Menciona o RPG dos Guri e oferece botão "Voltar ao Menu".
/// Construído programaticamente via fábrica estática Show(), igual ao padrão CombatEndPopup.
/// </summary>
public partial class DemoCompletePopup : Control
{
    /// <summary>
    /// Exibe o popup de demo completa como filho de <paramref name="parent"/>.
    /// </summary>
    /// <param name="parent">Node pai (geralmente UILayer.Instance — CanvasLayer persistente).</param>
    /// <param name="onConfirm">Callback executado ao pressionar "Voltar ao Menu".</param>
    /// <returns>Instância do popup adicionada à cena.</returns>
    public static DemoCompletePopup Show(Node parent, Action? onConfirm)
    {
        var popup = new DemoCompletePopup();
        popup.ProcessMode = ProcessModeEnum.Always;

        // Âncoras: cobertura total da tela
        popup.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        // --- Fundo escurecido ---
        var overlay = new ColorRect
        {
            Color = new Color(0f, 0f, 0f, 0.7f),
        };
        overlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        popup.AddChild(overlay);

        // --- Panel central ---
        var panel = new Panel();
        panel.SetAnchorsPreset(LayoutPreset.Center);
        panel.OffsetLeft   = -240f;
        panel.OffsetRight  =  240f;
        panel.OffsetTop    = -140f;
        panel.OffsetBottom =  140f;
        popup.AddChild(panel);

        // --- VBoxContainer ---
        var vbox = new VBoxContainer();
        vbox.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        vbox.AddThemeConstantOverride("separation", 20);
        panel.AddChild(vbox);

        // Spacer superior
        var spacerTop = new Control { CustomMinimumSize = new Vector2(0, 20) };
        vbox.AddChild(spacerTop);

        // --- Título ---
        var title = new Label
        {
            Text = "DEMO COMPLETA",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
        };
        title.AddThemeFontSizeOverride("font_size", 32);
        vbox.AddChild(title);

        // --- Mensagem com menção ao RPG dos Guri (D-09) ---
        var message = new Label
        {
            Text = "Você completou a demo do RPG dos Guri!\nObrigado por jogar.",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
            AutowrapMode        = TextServer.AutowrapMode.WordSmart,
        };
        message.AddThemeFontSizeOverride("font_size", 18);
        vbox.AddChild(message);

        // --- Botão "Voltar ao Menu" ---
        var button = new Button
        {
            Text = "Voltar ao Menu",
            CustomMinimumSize = new Vector2(200f, 44f),
        };

        var hbox = new HBoxContainer();
        hbox.AddThemeConstantOverride("separation", 0);
        var spacerLeft  = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        var spacerRight = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        hbox.AddChild(spacerLeft);
        hbox.AddChild(button);
        hbox.AddChild(spacerRight);
        vbox.AddChild(hbox);

        button.Pressed += () =>
        {
            onConfirm?.Invoke();
            popup.QueueFree();
        };

        parent.AddChild(popup);
        return popup;
    }
}
