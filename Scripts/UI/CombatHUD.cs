using System.Collections.Generic;
using Godot;
using RuptureBroken.Combat;

namespace RuptureBroken.UI;

/// <summary>
/// HUD de combate: botões de ação, HP do jogador e inimigo, indicador de turno, lista de iniciativa.
/// Consome os signals emitidos pelo CombatManager (Plan 02) via contratos CombatSignals (Plan 01).
/// Instanciado e adicionado à cena pelo Plan 04 — este plano apenas define o comportamento.
/// </summary>
public partial class CombatHUD : Control
{
    // ----- Referências para nós filhos criados em _Ready -----

    private Label _playerHpLabel = null!;
    private Label _enemyHpLabel = null!;
    private Label _turnLabel = null!;
    private Label _initiativeLabel = null!;
    private Container _actionButtons = null!;

    // ----- Referências externas (definidas em Bind) -----

    private Node _combatManager = null!;
    private Node2D _worldParent = null!;

    // ----- Lista de iniciativa (expansível para Phase 7 com múltiplos inimigos) -----

    private readonly List<string> _initiativeOrder = new List<string>();

    // ----- Ciclo de vida Godot -----

    public override void _Ready()
    {
        // Controls filhos de CanvasLayer começam com Size=Zero — o viewport não propaga tamanho
        // automaticamente. Forçar Size = viewport e reconectar SizeChanged para responsividade.
        var vp = GetViewport();
        Size = vp.GetVisibleRect().Size;
        vp.SizeChanged += () => Size = GetViewport().GetVisibleRect().Size;

        BuildUI();
    }

    // ----- Construção programática da UI -----

    /// <summary>
    /// Constrói toda a UI programaticamente (sem .tscn nesta fase).
    /// Regra de layout: NUNCA posição fixa em pixels — sempre SetAnchorsPreset + offsets relativos.
    /// O CombatHUD é filho de UILayer (CanvasLayer), que cobre a tela inteira.
    /// </summary>
    private void BuildUI()
    {
        // HUD raiz cobre a tela toda — ponto de referência para todos os filhos (anchors 0..1 = tela toda)
        SetAnchorsPreset(LayoutPreset.FullRect);
        OffsetLeft   = 0f;
        OffsetTop    = 0f;
        OffsetRight  = 0f;
        OffsetBottom = 0f;

        // ----- Painel superior: HP, turno (barra no topo, largura total) -----
        var topBar = new HBoxContainer { Name = "TopBar" };
        topBar.SetAnchorsPreset(LayoutPreset.TopWide);
        topBar.OffsetLeft   = 0f;
        topBar.OffsetTop    = 0f;
        topBar.OffsetRight  = 0f;
        topBar.OffsetBottom = 50f;       // 50px de altura
        topBar.AddThemeConstantOverride("separation", 20);
        AddChild(topBar);

        _playerHpLabel = new Label { Text = "HP: --", Name = "PlayerHpLabel" };
        topBar.AddChild(_playerHpLabel);

        _turnLabel = new Label { Text = "...", Name = "TurnLabel" };
        topBar.AddChild(_turnLabel);

        _enemyHpLabel = new Label { Text = "Inimigo: --", Name = "EnemyHpLabel" };
        topBar.AddChild(_enemyHpLabel);

        // ----- Label de iniciativa (abaixo do topBar, canto superior esquerdo) -----
        _initiativeLabel = new Label
        {
            Text = "Iniciativa: --",
            Name = "InitiativeLabel",
        };
        _initiativeLabel.SetAnchorsPreset(LayoutPreset.TopLeft);
        _initiativeLabel.OffsetLeft   = 10f;
        _initiativeLabel.OffsetTop    = 55f;
        _initiativeLabel.OffsetRight  = 410f;  // largura máxima do texto
        _initiativeLabel.OffsetBottom = 80f;
        AddChild(_initiativeLabel);

        // ----- Barra de ação: botões na base da tela, largura total -----
        var actionBar = new HBoxContainer { Name = "ActionButtons" };
        actionBar.SetAnchorsPreset(LayoutPreset.BottomWide);
        actionBar.OffsetLeft   = 0f;
        actionBar.OffsetTop    = -64f;  // 64px de altura a partir do rodapé
        actionBar.OffsetRight  = 0f;
        actionBar.OffsetBottom = 0f;
        actionBar.AddThemeConstantOverride("separation", 8);
        AddChild(actionBar);

        _actionButtons = actionBar;

        // Quatro botões conforme D-01 e D-02
        AddActionButton("Atacar");
        AddActionButton("Descanso Curto");
        AddActionButton("Fugir");
        AddActionButton("Confirmar Ação");

        // Botões ocultos por padrão — aparecem apenas no turno do jogador (T-05-09, D-02)
        _actionButtons.Visible = false;
    }

    /// <summary>Cria um botão com tamanho mínimo garantido e o adiciona ao container de ações.</summary>
    private Button AddActionButton(string label)
    {
        var button = new Button
        {
            Text = label,
            Name = label.Replace(" ", ""),
            // CustomMinimumSize garante visibilidade no HBoxContainer com LayoutMode = 1
            CustomMinimumSize = new Vector2(140f, 48f),
        };
        _actionButtons.AddChild(button);
        return button;
    }

    // ----- Wiring público (chamado pelo Plan 04) -----

    /// <summary>
    /// Liga o CombatHUD ao CombatManager e ao mundo.
    /// Deve ser chamado pelo Plan 04 após adicionar o CombatHUD à cena.
    /// </summary>
    /// <param name="combatManager">O Node CombatManager que emite os signals.</param>
    /// <param name="worldParent">Node2D pai no mundo — usado para posicionar FloatingLabels.</param>
    public void Bind(Node combatManager, Node2D worldParent)
    {
        _combatManager = combatManager;
        _worldParent = worldParent;

        // ----- Conectar signals do CombatManager (Plan 01 contratos) -----
        combatManager.Connect(CombatSignals.PlayerTurnStarted,
            Callable.From(OnPlayerTurnStarted));

        combatManager.Connect(CombatSignals.EnemyTurnStarted,
            Callable.From(OnEnemyTurnStarted));

        combatManager.Connect(CombatSignals.HpChanged,
            Callable.From<int, int>(OnHpChanged));

        combatManager.Connect(CombatSignals.InitiativeRolled,
            Callable.From<bool>(OnInitiativeRolled));

        combatManager.Connect(CombatSignals.CombatEnded,
            Callable.From<bool>(OnCombatEnded));

        // Signal extra de feedback de ataque declarado no CombatManager (Plan 02)
        combatManager.Connect("AttackResolved",
            Callable.From<Vector2, int, bool, bool, bool, bool>(OnAttackResolved));

        // ----- Conectar botões ao CombatManager via Call por string (D-02) -----
        // Botões só ficam visíveis no turno do jogador — defesa T-05-09
        GetActionButton("Atacar").Pressed += () => _combatManager.Call("OnAttackPressed");
        GetActionButton("Descanso Curto").Pressed += () => _combatManager.Call("OnRestShortPressed");
        GetActionButton("Fugir").Pressed += () => _combatManager.Call("OnFleePressed");
        GetActionButton("Confirmar Ação").Pressed += () => _combatManager.Call("OnConfirmActionPressed");
    }

    /// <summary>Recupera um botão do container de ações pelo texto do label.</summary>
    private Button GetActionButton(string label)
    {
        foreach (var child in _actionButtons.GetChildren())
        {
            if (child is Button btn && btn.Text == label)
                return btn;
        }
        GD.PushError($"CombatHUD: botão '{label}' não encontrado em _actionButtons");
        return new Button(); // fallback seguro — nunca deve ocorrer
    }

    // ----- Handlers de signals -----

    /// <summary>Turno do jogador iniciado — exibir botões e indicador (D-02, D-03).</summary>
    private void OnPlayerTurnStarted()
    {
        _actionButtons.Visible = true;
        _turnLabel.Text = "SEU TURNO";
    }

    /// <summary>Turno do inimigo iniciado — ocultar botões (D-02, T-05-09).</summary>
    private void OnEnemyTurnStarted()
    {
        _actionButtons.Visible = false;
        _turnLabel.Text = "TURNO DO INIMIGO";
    }

    /// <summary>HP alterado — atualizar labels (D-03).</summary>
    private void OnHpChanged(int playerHp, int enemyHp)
    {
        _playerHpLabel.Text = $"HP: {playerHp}";
        _enemyHpLabel.Text = $"Inimigo: {enemyHp}";
    }

    /// <summary>
    /// Iniciativa rolada — exibir ordem dos combatentes (D-03, D-10).
    /// Estruturado como lista para expansão com múltiplos inimigos em Phase 7.
    /// </summary>
    private void OnInitiativeRolled(bool playerFirst)
    {
        _initiativeOrder.Clear();
        if (playerFirst)
        {
            _initiativeOrder.Add("Você");
            _initiativeOrder.Add("Inimigo");
        }
        else
        {
            _initiativeOrder.Add("Inimigo");
            _initiativeOrder.Add("Você");
        }

        _initiativeLabel.Text = "Iniciativa: " + string.Join(" → ", _initiativeOrder);
    }

    /// <summary>Combate encerrado — ocultar botões e exibir resultado (D-16, D-17). Popups reais são do Plan 04.</summary>
    private void OnCombatEnded(bool playerWon)
    {
        _actionButtons.Visible = false;
        _turnLabel.Text = playerWon ? "VITÓRIA" : "FIM";
    }

    /// <summary>
    /// Ataque resolvido — disparar FloatingLabel com cor e texto corretos (D-12, D-13, D-15).
    /// Nunca exibe o valor do d20 — apenas o outcome (T-05-10, rolagem oculta D-20/D-23).
    /// </summary>
    private void OnAttackResolved(Vector2 worldPos, int amount, bool isCrit, bool isMiss,
        bool isSelfDamage, bool targetIsPlayer)
    {
        FloatingLabel.ShowAttack(_worldParent, worldPos, amount, isCrit, isMiss, isSelfDamage, targetIsPlayer);
    }
}
