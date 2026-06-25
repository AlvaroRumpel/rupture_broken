using Godot;
using System;

namespace RuptureBroken.UI;

/// <summary>
/// Popup modal de fim de combate — vitória ("Vitória!") ou derrota ("Derrota!").
/// Construído programaticamente e adicionado via fábrica estática Show().
/// Destruído automaticamente (QueueFree) ao confirmar — Pitfall 7: QueueFree do inimigo
/// só ocorre DENTRO do callback onConfirm, nunca antes.
///
/// D-16: vitória exibe "Vitória!" com botão "Continuar"
/// D-17: derrota exibe "Derrota!" com botão "Reiniciar"
/// </summary>
public partial class CombatEndPopup : Control
{
    // Executar mesmo durante pausa de cena (ex: GetTree().Paused — não usado em Phase 5,
    // mas garantia defensiva para Phase 6/7).
    // ProcessModeEnum.Always — definido em Show() para robustez.

    /// <summary>
    /// Exibe o popup de fim de combate como filho de <paramref name="parent"/>.
    /// </summary>
    /// <param name="parent">Node pai (geralmente UILayer.Instance — CanvasLayer persistente).</param>
    /// <param name="playerWon">true → Vitória; false → Derrota.</param>
    /// <param name="onConfirm">Callback executado ao pressionar o botão; popup é destruído logo após.</param>
    /// <returns>Instância do popup adicionada à cena.</returns>
    public static CombatEndPopup Show(Node parent, bool playerWon, Action? onConfirm)
    {
        var popup = new CombatEndPopup();
        popup.ProcessMode = ProcessModeEnum.Always;

        // Âncoras: cobertura total da tela para o fundo semi-transparente
        popup.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);

        // --- Fundo escurecido ---
        var overlay = new ColorRect
        {
            Color = new Color(0f, 0f, 0f, 0.55f),
        };
        overlay.SetAnchorsAndOffsetsPreset(LayoutPreset.FullRect);
        popup.AddChild(overlay);

        // --- Panel central ---
        var panel = new Panel();
        panel.SetAnchorsPreset(LayoutPreset.Center);
        panel.OffsetLeft   = -180f;
        panel.OffsetRight  =  180f;
        panel.OffsetTop    = -100f;
        panel.OffsetBottom =  100f;
        popup.AddChild(panel);

        // --- VBoxContainer para alinhar título + botão ---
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
            Text = playerWon ? "Vitória!" : "Derrota!",
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment   = VerticalAlignment.Center,
        };
        // Aumentar tamanho da fonte via theme override
        title.AddThemeFontSizeOverride("font_size", 28);
        vbox.AddChild(title);

        // --- Botão de confirmação ---
        var button = new Button
        {
            Text = playerWon ? "Continuar" : "Reiniciar",
            CustomMinimumSize = new Vector2(160f, 44f),
        };

        // HBoxContainer para centralizar o botão horizontalmente
        var hbox = new HBoxContainer();
        hbox.AddThemeConstantOverride("separation", 0);

        var spacerLeft  = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        var spacerRight = new Control { SizeFlagsHorizontal = SizeFlags.ExpandFill };
        hbox.AddChild(spacerLeft);
        hbox.AddChild(button);
        hbox.AddChild(spacerRight);
        vbox.AddChild(hbox);

        // Ao confirmar: executar callback e destruir popup (Pitfall 7)
        button.Pressed += () =>
        {
            onConfirm?.Invoke();
            popup.QueueFree();
        };

        parent.AddChild(popup);
        return popup;
    }
}
