using System.Collections.Generic;
using Godot;
using RuptureBroken.Combat;

namespace RuptureBroken.UI;

/// <summary>
/// HUD de combate instanciado de CombatHUD.tscn.
/// Estende Control — Size é forçado para GetVisibleRect em _Ready porque filhos de CanvasLayer
/// iniciam com Size=(0,0) (viewport não propaga tamanho para Controls filhos).
/// window/size/mode=2 (maximized) garante que GetVisibleRect retorna a área real da janela.
/// </summary>
public partial class CombatHUD : Control
{
    private HBoxContainer _actionButtons = null!;
    private Label _initiativeLabel = null!;

    private Label _playerHpLabel = null!;
    private Label _enemyHpLabel  = null!;
    private Label _turnLabel     = null!;

    private Node?   _combatManager;
    private Node2D? _worldParent;
    private bool    _bindPending;

    private readonly List<string> _initiativeOrder = new List<string>();

    private const float ButtonMinWidth  = 140f;
    private const float ButtonMinHeight = 48f;

    public override void _Ready()
    {
        Size = GetViewport().GetVisibleRect().Size;
        GetViewport().SizeChanged += () => Size = GetViewport().GetVisibleRect().Size;

        // Root e containers não capturam mouse — senão o Control de tela cheia engole
        // os cliques antes de chegarem ao _UnhandledInput do CombatManager (movimento).
        // Apenas os Buttons (filhos do ActionButtons) mantêm captura própria.
        MouseFilter = MouseFilterEnum.Ignore;

        _playerHpLabel   = GetNode<Label>("TopBar/PlayerHpLabel");
        _turnLabel       = GetNode<Label>("TopBar/TurnLabel");
        _enemyHpLabel    = GetNode<Label>("TopBar/EnemyHpLabel");
        _initiativeLabel = GetNode<Label>("InitiativeLabel");
        _actionButtons   = GetNode<HBoxContainer>("ActionButtons");

        GetNode<HBoxContainer>("TopBar").MouseFilter = MouseFilterEnum.Ignore;
        _initiativeLabel.MouseFilter = MouseFilterEnum.Ignore;
        _actionButtons.MouseFilter   = MouseFilterEnum.Ignore;

        AddActionButton("Atacar");
        AddActionButton("Descanso Curto");
        AddActionButton("Fugir");
        AddActionButton("Finalizar Turno");

        if (_bindPending && _combatManager != null)
            ConnectSignals();
    }

    private Button AddActionButton(string label)
    {
        var button = new Button
        {
            Text              = label,
            Name              = label.Replace(" ", ""),
            CustomMinimumSize = new Vector2(ButtonMinWidth, ButtonMinHeight),
        };
        _actionButtons.AddChild(button);
        return button;
    }

    public void Bind(Node combatManager, Node2D worldParent)
    {
        _combatManager = combatManager;
        _worldParent   = worldParent;

        if (_actionButtons == null!)
        {
            _bindPending = true;
            return;
        }

        ConnectSignals();
    }

    private void ConnectSignals()
    {
        var cm = _combatManager!;

        cm.Connect(CombatSignals.PlayerTurnStarted,  Callable.From(OnPlayerTurnStarted));
        cm.Connect(CombatSignals.EnemyTurnStarted,   Callable.From(OnEnemyTurnStarted));
        cm.Connect(CombatSignals.HpChanged,          Callable.From<int, int>(OnHpChanged));
        cm.Connect(CombatSignals.InitiativeRolled,   Callable.From<bool>(OnInitiativeRolled));
        cm.Connect(CombatSignals.CombatEnded,        Callable.From<bool>(OnCombatEnded));
        cm.Connect("AttackResolved",
            Callable.From<Vector2, int, bool, bool, bool, bool>(OnAttackResolved));

        GetActionButton("Atacar").Pressed         += () => _combatManager!.Call("OnAttackPressed");
        GetActionButton("Descanso Curto").Pressed += () => _combatManager!.Call("OnRestShortPressed");
        GetActionButton("Fugir").Pressed          += () => _combatManager!.Call("OnFleePressed");
        GetActionButton("Finalizar Turno").Pressed += () => _combatManager!.Call("OnConfirmActionPressed");

        _bindPending = false;
    }

    private Button GetActionButton(string label)
    {
        foreach (var child in _actionButtons.GetChildren())
        {
            if (child is Button btn && btn.Text == label)
                return btn;
        }
        GD.PushError($"CombatHUD: botão '{label}' não encontrado");
        return new Button();
    }

    private void OnPlayerTurnStarted()
    {
        _actionButtons.Visible = true;
        _turnLabel.Text        = "SEU TURNO";
    }

    private void OnEnemyTurnStarted()
    {
        _actionButtons.Visible = false;
        _turnLabel.Text        = "TURNO DO INIMIGO";
    }

    private void OnHpChanged(int playerHp, int enemyHp)
    {
        _playerHpLabel.Text = $"HP: {playerHp}";
        _enemyHpLabel.Text  = $"Inimigo: {enemyHp}";
    }

    private void OnInitiativeRolled(bool playerFirst)
    {
        _initiativeOrder.Clear();
        _initiativeOrder.Add(playerFirst ? "Você"    : "Inimigo");
        _initiativeOrder.Add(playerFirst ? "Inimigo" : "Você");
        _initiativeLabel.Text = "Iniciativa: " + string.Join(" → ", _initiativeOrder);
    }

    private void OnCombatEnded(bool playerWon)
    {
        _actionButtons.Visible = false;
        _turnLabel.Text        = playerWon ? "VITÓRIA" : "FIM";
    }

    private void OnAttackResolved(Vector2 worldPos, int amount, bool isCrit, bool isMiss,
        bool isSelfDamage, bool targetIsPlayer)
    {
        FloatingLabel.ShowAttack(_worldParent!, worldPos, amount, isCrit, isMiss, isSelfDamage, targetIsPlayer);
    }
}
