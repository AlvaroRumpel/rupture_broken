using Godot;
using System;

namespace RuptureBroken.UI;

/// <summary>
/// Popup de derrota em combate (D-10).
/// Exibe "GAME OVER" com botão "Menu Principal".
/// NÃO apaga o save — o jogador pode Continuar no mesmo slot a partir do MainMenu (T-08-08).
/// Construído programaticamente via fábrica estática Show(), igual ao padrão CombatEndPopup.
/// </summary>
public partial class GameOverPopup : Control
{
    /// <summary>
    /// Exibe o popup de Game Over como filho de <paramref name="parent"/>.
    /// </summary>
    /// <param name="parent">Node pai (geralmente UILayer.Instance — CanvasLayer persistente).</param>
    /// <param name="onConfirm">Callback executado ao pressionar "Menu Principal".</param>
    /// <returns>Instância do popup adicionada à cena.</returns>
    public static GameOverPopup Show(Node parent, Action? onConfirm)
    {
        var popup = new GameOverPopup();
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
        panel.OffsetLeft   = -200f;
        panel.OffsetRight  =  200f;
        panel.OffsetTop    = -110f;
        panel.OffsetBottom =  110f;
        popup.AddChild(panel);

        // --- VBoxContainer ---
        var vbox = new VBoxContainer();
        vbox.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        vbox.AddThemeConstantOverride("separation", 24);
        panel.AddChild(vbox);

        // Spacer superior
        var spacerTop = new Control { CustomMinimumSize = new Vector2(0, 20) };
        vbox.AddChild(spacerTop);

        // --- Título ---
        var title = new Label
        {
            Text = "GAME OVER",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
        };
        title.AddThemeFontSizeOverride("font_size", 32);
        vbox.AddChild(title);

        // --- Botão "Menu Principal" ---
        var button = new Button
        {
            Text = "Menu Principal",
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
