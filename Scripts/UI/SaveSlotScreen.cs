using Godot;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Tela compartilhada de seleção de slot (D-13 a D-17).
/// Modo NewGame (PendingSlotMode=0): slot vazio → CharacterCreation; ocupado → confirmar sobrescrita.
/// Modo Continue (PendingSlotMode=1): slot ocupado → LoadSlot + WorldScene; vazio → botão desabilitado.
/// </summary>
public partial class SaveSlotScreen : Control
{
    public enum SlotMode { NewGame = 0, Continue = 1 }

    private Button? _btnSlot1;
    private Button? _btnSlot2;
    private Button? _btnSlot3;
    private Button? _btnVoltar;
    private ConfirmationDialog? _confirmDialog;

    private SlotMode _mode;
    private int _pendingOverwriteSlot;

    public override void _Ready()
    {
        UILayer.Instance.SetHudVisible(false);

        _mode = (SlotMode)GameState.Instance.PendingSlotMode;

        _btnSlot1   = GetNode<Button>("VBoxContainer/BtnSlot1");
        _btnSlot2   = GetNode<Button>("VBoxContainer/BtnSlot2");
        _btnSlot3   = GetNode<Button>("VBoxContainer/BtnSlot3");
        _btnVoltar  = GetNode<Button>("VBoxContainer/BtnVoltar");
        _confirmDialog = GetNode<ConfirmationDialog>("ConfirmDialog");

        // D-14: exibir label de cada slot
        _btnSlot1.Text = GameState.Instance.SlotLabel(1);
        _btnSlot2.Text = GameState.Instance.SlotLabel(2);
        _btnSlot3.Text = GameState.Instance.SlotLabel(3);

        // D-17: no modo Continue, desabilitar slots vazios
        if (_mode == SlotMode.Continue)
        {
            _btnSlot1.Disabled = !SaveManager.SlotExists(1);
            _btnSlot2.Disabled = !SaveManager.SlotExists(2);
            _btnSlot3.Disabled = !SaveManager.SlotExists(3);
        }

        _btnSlot1.Pressed += () => OnSlotPressed(1);
        _btnSlot2.Pressed += () => OnSlotPressed(2);
        _btnSlot3.Pressed += () => OnSlotPressed(3);
        _btnVoltar.Pressed += OnVoltar;

        // Conectar diálogo de confirmação (sobrescrita)
        _confirmDialog.Confirmed += OnOverwriteConfirmed;
    }

    private void OnSlotPressed(int slot)
    {
        if (_mode == SlotMode.NewGame)
        {
            // D-16: slot vazio → direto para CharacterCreation; ocupado → pede confirmação
            if (!SaveManager.SlotExists(slot))
            {
                GameState.Instance.CurrentSlot = slot;
                SceneManager.Instance.GoTo("res://Scenes/CharacterCreation.tscn");
            }
            else
            {
                _pendingOverwriteSlot = slot;
                _confirmDialog!.DialogText = $"Sobrescrever save do Slot {slot}?";
                _confirmDialog.PopupCentered();
            }
        }
        else // Continue
        {
            // D-17: slot ocupado → carrega e vai ao WorldScene
            if (SaveManager.SlotExists(slot))
            {
                GameState.Instance.LoadSlot(slot);
                UILayer.Instance.SetHudVisible(true);
                SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
            }
            // slot vazio não deve ocorrer (botão desabilitado em _Ready)
        }
    }

    private void OnOverwriteConfirmed()
    {
        GameState.Instance.CurrentSlot = _pendingOverwriteSlot;
        SceneManager.Instance.GoTo("res://Scenes/CharacterCreation.tscn");
    }

    private void OnVoltar()
    {
        SceneManager.Instance.GoTo("res://Scenes/MainMenu.tscn");
    }
}
