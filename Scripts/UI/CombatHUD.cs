using System.Collections.Generic;
using Godot;
using RuptureBroken.Combat;

namespace RuptureBroken.UI;

/// <summary>
/// HUD de combate: botões de ação, HP do jogador e inimigo, indicador de turno, lista de iniciativa.
/// Consome os signals emitidos pelo CombatManager (Plan 02) via contratos CombatSignals (Plan 01).
/// Instanciado e adicionado à cena pelo Plan 04 — este plano apenas define o comportamento.
///
/// Layout: Controls filhos de CanvasLayer não herdam tamanho do viewport automaticamente.
/// Solução: setar Size = viewport.Size no _Ready() e recalcular no SizeChanged.
/// Todos os elementos são posicionados via Position + Size absolutos para máxima previsibilidade.
/// </summary>
public partial class CombatHUD : Control
{
    // ----- Referências para nós filhos criados em _Ready -----

    private Label _playerHpLabel = null!;
    private Label _enemyHpLabel = null!;
    private Label _turnLabel = null!;
    private Label _initiativeLabel = null!;
    private Container _actionButtons = null!;

    // ----- Referências externas (armazenadas em Bind, usadas após _Ready) -----

    private Node? _combatManager;
    private Node2D? _worldParent;
    private bool _bindPending; // Bind() foi chamado antes de _Ready()? (nunca deve ocorrer, mas defensivo)

    // ----- Lista de iniciativa (expansível para Phase 7 com múltiplos inimigos) -----

    private readonly List<string> _initiativeOrder = new List<string>();

    // ----- Alturas fixas dos elementos -----

    private const float TopBarHeight    = 50f;
    private const float InitLabelTop    = 55f;
    private const float InitLabelHeight = 26f;
    private const float ActionBarHeight = 64f;
    private const float ButtonMinWidth  = 140f;
    private const float ButtonMinHeight = 48f;

    // ----- Ciclo de vida Godot -----

    /// <summary>
    /// _Ready é chamado APÓS AddChild — Size já pode ser setado aqui com segurança.
    /// BuildUI roda depois de Size estar correto para que Position+Size absolutos funcionem.
    /// </summary>
    public override void _Ready()
    {
        // Controls filhos de CanvasLayer iniciam com Size=(0,0).
        // Forçar Size = viewport antes de BuildUI para que Position+Size de filhos sejam calculados corretamente.
        UpdateSize();
        GetViewport().SizeChanged += OnViewportSizeChanged;

        BuildUI();

        // Se Bind() foi chamado antes de _Ready() (não deveria acontecer na ordem atual do WorldScene),
        // conectar signals agora que _actionButtons existe.
        if (_bindPending && _combatManager != null)
            ConnectSignals();
    }

    private void UpdateSize()
    {
        // DisplayServer.WindowGetSize() retorna o tamanho REAL da janela do OS,
        // independente da resolução do projeto (viewport_width/height no project.godot).
        // Necessário porque GetVisibleRect().Size retorna a resolução do projeto (1920×1080)
        // mesmo quando a janela física é menor (ex: 1366×768).
        // Com stretch/mode=canvas_items (project.godot), o Godot escala o conteúdo do jogo,
        // mas o CombatHUD (CanvasLayer) opera no espaço da janela real.
        var win = DisplayServer.WindowGetSize();
        Size = new Vector2(win.X, win.Y);
    }

    private void OnViewportSizeChanged()
    {
        UpdateSize();
        // Reposicionar a actionBar para que fique na base da nova resolução
        if (_actionButtons is HBoxContainer actionBar)
        {
            actionBar.Position = new Vector2(0f, Size.Y - ActionBarHeight);
            actionBar.Size     = new Vector2(Size.X, ActionBarHeight);
        }
    }

    // ----- Construção programática da UI -----

    /// <summary>
    /// Constrói a UI usando Position + Size absolutos — evita dependência de anchors
    /// em relação a um Control pai que pode ter tamanho zero dentro de CanvasLayer.
    /// Chamado apenas de _Ready(), após Size ter sido corrigido.
    /// </summary>
    private void BuildUI()
    {
        // ----- Barra superior: HP + turno -----
        var topBar = new HBoxContainer
        {
            Name     = "TopBar",
            Position = new Vector2(0f, 0f),
            Size     = new Vector2(Size.X, TopBarHeight),
        };
        topBar.AddThemeConstantOverride("separation", 20);
        AddChild(topBar);

        _playerHpLabel = new Label { Text = "HP: --",      Name = "PlayerHpLabel" };
        topBar.AddChild(_playerHpLabel);

        _turnLabel = new Label { Text = "...",             Name = "TurnLabel" };
        topBar.AddChild(_turnLabel);

        _enemyHpLabel = new Label { Text = "Inimigo: --", Name = "EnemyHpLabel" };
        topBar.AddChild(_enemyHpLabel);

        // ----- Label de iniciativa -----
        _initiativeLabel = new Label
        {
            Text     = "Iniciativa: --",
            Name     = "InitiativeLabel",
            Position = new Vector2(10f, InitLabelTop),
            Size     = new Vector2(400f, InitLabelHeight),
        };
        AddChild(_initiativeLabel);

        // ----- Barra de ação: base da tela, largura total -----
        var actionBar = new HBoxContainer
        {
            Name     = "ActionButtons",
            Position = new Vector2(0f, Size.Y - ActionBarHeight),
            Size     = new Vector2(Size.X, ActionBarHeight),
        };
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
            Text              = label,
            Name              = label.Replace(" ", ""),
            CustomMinimumSize = new Vector2(ButtonMinWidth, ButtonMinHeight),
        };
        _actionButtons.AddChild(button);
        return button;
    }

    // ----- Wiring público (chamado pelo Plan 04 após AddChild) -----

    /// <summary>
    /// Liga o CombatHUD ao CombatManager e ao mundo.
    /// Chamado pelo WorldScene após UILayer.Instance.AddChild(_hud) — portanto _Ready() já rodou
    /// e _actionButtons já existe. Se por alguma razão for chamado antes de _Ready(),
    /// a flag _bindPending garante que ConnectSignals() rode no _Ready().
    /// </summary>
    public void Bind(Node combatManager, Node2D worldParent)
    {
        _combatManager = combatManager;
        _worldParent   = worldParent;

        if (_actionButtons == null!)
        {
            // _Ready() ainda não rodou — adiar ConnectSignals (caso defensivo)
            _bindPending = true;
            return;
        }

        ConnectSignals();
    }

    /// <summary>Conecta os signals do CombatManager e os botões. Requer que _actionButtons exista.</summary>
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
        GetActionButton("Confirmar Ação").Pressed += () => _combatManager!.Call("OnConfirmActionPressed");

        _bindPending = false;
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
        return new Button(); // fallback seguro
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
        _enemyHpLabel.Text  = $"Inimigo: {enemyHp}";
    }

    /// <summary>
    /// Iniciativa rolada — exibir ordem dos combatentes (D-03, D-10).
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

    /// <summary>Combate encerrado — ocultar botões (D-16, D-17). Popups reais são do Plan 04.</summary>
    private void OnCombatEnded(bool playerWon)
    {
        _actionButtons.Visible = false;
        _turnLabel.Text = playerWon ? "VITÓRIA" : "FIM";
    }

    /// <summary>
    /// Ataque resolvido — disparar FloatingLabel (D-12, D-13, D-15).
    /// Nunca exibe o valor do d20 — apenas o outcome (T-05-10, rolagem oculta D-20/D-23).
    /// </summary>
    private void OnAttackResolved(Vector2 worldPos, int amount, bool isCrit, bool isMiss,
        bool isSelfDamage, bool targetIsPlayer)
    {
        FloatingLabel.ShowAttack(_worldParent!, worldPos, amount, isCrit, isMiss, isSelfDamage, targetIsPlayer);
    }
}
