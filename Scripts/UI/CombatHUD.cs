using System.Collections.Generic;
using System.Linq;
using Godot;
using RuptureBroken.Combat;
using RuptureBroken.Systems;
using RuptureBroken.Character;

namespace RuptureBroken.UI;

/// <summary>
/// HUD de combate instanciado de CombatHUD.tscn.
/// Estende Control — Size é forçado para GetVisibleRect em _Ready porque filhos de CanvasLayer
/// iniciam com Size=(0,0) (viewport não propaga tamanho para Controls filhos).
/// window/size/mode=2 (maximized) garante que GetVisibleRect retorna a área real da janela.
///
/// Phase 6: adiciona seção "Habilidades" com botões por raça/classe, estados de disponibilidade
/// (Usado / contador de magia / buff ✓), e janela reativa (Reflexo Élfico / Corpo de Pedra).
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

    // Phase 7 — Lista de iniciativa multi-enemy com HP por combatente (D-10)
    /// <summary>Rastreia nome/hp/maxHp de cada inimigo vivo por índice.</summary>
    private readonly Dictionary<int, (string name, int hp, int maxHp)> _enemyLines = new();
    private int _playerHp;
    private int _playerMaxHp;

    private const float ButtonMinWidth  = 140f;
    private const float ButtonMinHeight = 48f;

    // -----------------------------------------------------------------------
    // Phase 6 — Seção Habilidades (D-01, D-02, D-03, D-13, D-14)
    // -----------------------------------------------------------------------

    private VBoxContainer _abilitySection = null!;
    private HBoxContainer _abilityRow     = null!;

    /// <summary>Mapa de label → Button para os botões de habilidade ativos.</summary>
    private readonly Dictionary<string, Button> _abilityButtons = new();

    /// <summary>Rótulos originais dos botões, para restaurar após OnAbilityReset.</summary>
    private readonly Dictionary<string, string> _abilityButtonLabels = new();

    /// <summary>
    /// Rastreia habilidades consumidas neste combate para que SetAbilityRowEnabled
    /// não reative botões já usados ao iniciar cada turno.
    /// </summary>
    private readonly HashSet<string> _usedThisCombat = new();

    // -----------------------------------------------------------------------
    // Phase 6 — Janela reativa (D-06)
    // -----------------------------------------------------------------------

    private Control   _reactionPanel         = null!;
    private Label     _reactionLabel          = null!;
    private Button    _reactionAbilityButton  = null!;
    private Button    _reactionContinueButton = null!;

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

        // --- Seção Habilidades (Phase 6, D-01) ---
        // Posicionada acima da ActionButtons (que fica em anchor_bottom=1, offset_top=-64).
        // A seção Habilidades usa offset_top=-136 para caber label(~26px) + botões(48px) + gap.
        _abilitySection = new VBoxContainer { Name = "AbilitySection" };
        _abilitySection.MouseFilter = MouseFilterEnum.Ignore;
        _abilitySection.SetAnchorsAndOffsetsPreset(LayoutPreset.BottomWide);
        _abilitySection.AnchorTop   = 1.0f;
        _abilitySection.OffsetTop   = -136f;
        _abilitySection.OffsetBottom = -68f; // acima da ActionButtons (-64 + 4px gap)
        AddChild(_abilitySection);

        var abilityTitle = new Label { Text = "Habilidades", MouseFilter = MouseFilterEnum.Ignore };
        _abilitySection.AddChild(abilityTitle);

        _abilityRow = new HBoxContainer { Name = "AbilityRow", MouseFilter = MouseFilterEnum.Ignore };
        _abilityRow.AddThemeConstantOverride("separation", 8);
        _abilitySection.AddChild(_abilityRow);

        // Janela reativa (D-06) — criada oculta, exibida apenas no turno do inimigo
        BuildReactionPanel();

        // Botões de habilidade por raça/classe do personagem
        BuildAbilityButtons();

        if (_bindPending && _combatManager != null)
            ConnectSignals();
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Construção da seção Habilidades
    // -----------------------------------------------------------------------

    /// <summary>
    /// Cria os botões de habilidade conforme raça e classe do personagem atual (D-03).
    /// Chamado em _Ready; botões são recriados apenas no início de cada sessão de jogo
    /// (o personagem não muda durante o combate).
    /// Ladino: sem botão (D-08). Elfo/Anão: só na janela reativa (D-06).
    /// </summary>
    private void BuildAbilityButtons()
    {
        var c = GameState.Instance.Character;
        if (c == null) return;

        // Habilidades de classe
        switch (c.Class?.Name)
        {
            case "Guerreiro":
                AddAbilityButton("Golpe Poderoso", "OnPowerfulStrikePressed");
                break;
            case "Clérigo":
                AddAbilityButton("Cura Sagrada", "OnHolyHealPressed");
                break;
            case "Mago":
                AddAbilityButton("Magia Simples", "OnSimpleSpellPressed");
                AddAbilityButton("Magia Forte",   "OnStrongSpellPressed");
                break;
            // Ladino: sem botão — Oportunista é automático (D-08)
        }

        // Poderes raciais ativáveis no turno do jogador
        // Elfo (Reflexo Élfico) e Anão (Corpo de Pedra) só aparecem na janela reativa (D-06)
        switch (c.Race?.Name)
        {
            case "Orc":
                AddAbilityButton("Fúria Orc", "OnOrcFuryPressed");
                break;
            case "Humano":
                AddAbilityButton("Determinação Humana", "OnHumanDeterminationPressed");
                break;
        }

        // Inicializa labels de contador de magia para o Mago (D-14)
        UpdateSpellLabels();
    }

    private void AddAbilityButton(string label, string managerMethod)
    {
        var btn = new Button
        {
            Text              = label,
            Name              = label.Replace(" ", ""),
            CustomMinimumSize = new Vector2(ButtonMinWidth, ButtonMinHeight),
        };
        _abilityRow.AddChild(btn);
        _abilityButtons[label]      = btn;
        _abilityButtonLabels[label] = label; // rótulo original para restaurar no reset
        btn.Pressed += () => _combatManager!.Call(managerMethod);
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Janela reativa (D-06)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Cria o painel da janela reativa (VBoxContainer com label + botão reativo + Continuar).
    /// Começa oculto; exibido apenas ao receber ReactionWindowOpened.
    /// O painel cobre o centro da tela para chamar atenção do jogador.
    /// Botão "Continuar" é sempre visível (T-06-06 — sem ele o jogo trava).
    /// </summary>
    private void BuildReactionPanel()
    {
        // PanelContainer para fundo visual; posicionado no centro-baixo da tela
        var panel = new PanelContainer { Name = "ReactionPanel" };
        panel.SetAnchorsAndOffsetsPreset(LayoutPreset.CenterBottom);
        panel.AnchorTop  = 0.5f;
        panel.AnchorLeft = 0.3f;
        panel.AnchorRight = 0.7f;
        panel.OffsetTop   = -80f;
        panel.OffsetBottom = 0f;
        panel.Visible = false;
        AddChild(panel);
        _reactionPanel = panel;

        var vbox = new VBoxContainer();
        vbox.AddThemeConstantOverride("separation", 6);
        panel.AddChild(vbox);

        _reactionLabel = new Label
        {
            Text               = "Inimigo ataca! Reagir?",
            HorizontalAlignment = HorizontalAlignment.Center,
        };
        vbox.AddChild(_reactionLabel);

        var buttonRow = new HBoxContainer();
        buttonRow.AddThemeConstantOverride("separation", 8);
        vbox.AddChild(buttonRow);

        _reactionAbilityButton = new Button
        {
            Text              = "Reagir",
            CustomMinimumSize = new Vector2(140f, 40f),
            Visible           = false, // oculto para raças sem reação
        };
        buttonRow.AddChild(_reactionAbilityButton);

        _reactionContinueButton = new Button
        {
            Text              = "Continuar",
            CustomMinimumSize = new Vector2(100f, 40f),
        };
        buttonRow.AddChild(_reactionContinueButton);

        // Wiring dos botões
        _reactionAbilityButton.Pressed += OnReactionAbilityPressed;
        _reactionContinueButton.Pressed += () => _combatManager!.Call("OnReactionContinuePressed");
    }

    private void OnReactionAbilityPressed()
    {
        // Detecta método conforme raça (Elfo → ElvenReflexes, Anão → StoneBody)
        var race = GameState.Instance.Character?.Race?.Name;
        string method = race == "Elfo" ? "OnReactionElvenReflexesPressed" : "OnReactionStoneBodyPressed";
        _combatManager!.Call(method);
    }

    // -----------------------------------------------------------------------
    // Bind / ConnectSignals
    // -----------------------------------------------------------------------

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

        // Phase 6 — signals de habilidade (D-13, D-14, D-15)
        cm.Connect(CombatSignals.AbilityUsed,
            Callable.From<string>(OnAbilityUsed));
        cm.Connect(CombatSignals.AbilityActivated,
            Callable.From<string, bool>(OnAbilityActivated));
        cm.Connect(CombatSignals.AbilityReset,
            Callable.From(OnAbilityReset));

        // Phase 6 — janela reativa (D-06)
        cm.Connect(CombatSignals.ReactionWindowOpened,
            Callable.From<int, bool>(OnReactionWindowOpened));
        cm.Connect(CombatSignals.ReactionWindowClosed,
            Callable.From(OnReactionWindowClosed));

        // Phase 7 — lista de iniciativa multi-enemy (D-10)
        cm.Connect(CombatSignals.EnemyHpChanged,
            Callable.From<int, int, int>(OnEnemyHpChanged));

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

    // -----------------------------------------------------------------------
    // Handlers de turno (D-02)
    // -----------------------------------------------------------------------

    private void OnPlayerTurnStarted()
    {
        _actionButtons.Visible = true;
        _turnLabel.Text        = "SEU TURNO";
        SetAbilityRowEnabled(true);
    }

    private void OnEnemyTurnStarted()
    {
        _actionButtons.Visible = false;
        _turnLabel.Text        = "TURNO DO INIMIGO";
        SetAbilityRowEnabled(false);
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Handlers de estado de habilidade (D-13, D-14)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Habilidade consumida: desabilita botão e atualiza label (D-13).
    /// Magias usam UpdateSpellLabels para atualizar o contador (D-14).
    /// </summary>
    private void OnAbilityUsed(string name)
    {
        _usedThisCombat.Add(name);

        if (name == "Magia Simples" || name == "Magia Forte")
        {
            // Magias: atualiza contador via GameState (D-14)
            UpdateSpellLabels();
            return;
        }

        if (_abilityButtons.TryGetValue(name, out var btn))
        {
            btn.Disabled = true;
            btn.Text     = $"{name} (Usado)";
        }
    }

    /// <summary>
    /// Habilidade de buff ativada (Fúria Orc / Determinação Humana): destaca visualmente (D-05).
    /// </summary>
    private void OnAbilityActivated(string name, bool buffPending)
    {
        _usedThisCombat.Add(name);

        if (_abilityButtons.TryGetValue(name, out var btn))
        {
            btn.Disabled  = true;
            btn.Modulate  = new Color(1f, 0.9f, 0.3f); // amarelo-dourado = buff pendente
            btn.Text      = $"{name} ✓";           // ✓
        }
    }

    /// <summary>
    /// Reset por combate: restaura todos os botões ao estado inicial (D-15).
    /// Atualiza contadores de magia e limpa _usedThisCombat.
    /// </summary>
    private void OnAbilityReset()
    {
        _usedThisCombat.Clear();

        foreach (var kv in _abilityButtons)
        {
            kv.Value.Disabled = false;
            kv.Value.Modulate = Colors.White;
            kv.Value.Text     = _abilityButtonLabels.TryGetValue(kv.Key, out var original)
                ? original
                : kv.Key;
        }

        UpdateSpellLabels();
    }

    /// <summary>
    /// Atualiza labels de contador das magias do Mago (D-14).
    /// "Magia Simples (3/3)" → "Magia Simples (2/3)" → "Magia Simples (Esgotada)".
    /// </summary>
    private void UpdateSpellLabels()
    {
        var combat = GameState.Instance.Combat;

        if (_abilityButtons.TryGetValue("Magia Simples", out var simple))
        {
            int n = combat.SimpleSpellsRemaining;
            simple.Text    = n > 0 ? $"Magia Simples ({n}/3)" : "Magia Simples (Esgotada)";
            simple.Disabled = n <= 0;
            if (n <= 0) _usedThisCombat.Add("Magia Simples");
        }

        if (_abilityButtons.TryGetValue("Magia Forte", out var forte))
        {
            int n = combat.StrongSpellsRemaining;
            forte.Text    = n > 0 ? $"Magia Forte ({n}/1)" : "Magia Forte (Esgotada)";
            forte.Disabled = n <= 0;
            if (n <= 0) _usedThisCombat.Add("Magia Forte");
        }
    }

    /// <summary>
    /// Habilita ou desabilita todos os botões da _abilityRow no início/fim do turno (D-02).
    /// Botões já usados neste combate permanecem desabilitados mesmo quando enable=true.
    /// </summary>
    private void SetAbilityRowEnabled(bool enable)
    {
        foreach (var kv in _abilityButtons)
        {
            if (!enable)
            {
                kv.Value.Disabled = true;
            }
            else
            {
                // Reativa apenas se não foi usado neste combate
                kv.Value.Disabled = _usedThisCombat.Contains(kv.Key);
            }
        }
    }

    // -----------------------------------------------------------------------
    // Phase 6 — Handlers da janela reativa (D-06)
    // -----------------------------------------------------------------------

    /// <summary>
    /// Exibe a janela reativa ao receber ReactionWindowOpened (D-06).
    /// Configura botão reativo conforme raça (Elfo → Reflexo Élfico; Anão → Corpo de Pedra).
    /// Outras raças: botão reativo oculto; apenas "Continuar" disponível.
    /// </summary>
    private void OnReactionWindowOpened(int enemyRoll, bool isHit)
    {
        var race = GameState.Instance.Character?.Race?.Name;

        if (race == "Elfo")
        {
            _reactionAbilityButton.Text    = "Reflexo Élfico";
            _reactionAbilityButton.Visible = true;
        }
        else if (race == "Anão")
        {
            _reactionAbilityButton.Text    = "Corpo de Pedra";
            _reactionAbilityButton.Visible = true;
        }
        else
        {
            _reactionAbilityButton.Visible = false;
        }

        _reactionLabel.Text    = $"Inimigo ataca (rolou {enemyRoll})! Reagir?";
        _reactionPanel.Visible = true;
    }

    /// <summary>
    /// Oculta a janela reativa ao receber ReactionWindowClosed.
    /// Chamado automaticamente após o jogador decidir (ou se o combate terminar).
    /// </summary>
    private void OnReactionWindowClosed()
    {
        _reactionPanel.Visible = false;
    }

    // -----------------------------------------------------------------------
    // Handlers de HP, iniciativa e fim de combate
    // -----------------------------------------------------------------------

    private void OnHpChanged(int playerHp, int enemyHp)
    {
        _playerHpLabel.Text = $"HP: {playerHp}";
        _playerHp    = playerHp;
        _playerMaxHp = RulesEngine.CalculateMaxHp(GameState.Instance.Character!);
        RebuildInitiativeText();
    }

    /// <summary>
    /// Handler do signal EnemyHpChanged (Plan 07-04, D-10).
    /// Atualiza a linha do inimigo na lista de iniciativa; remove a linha se HP &lt;= 0.
    /// </summary>
    private void OnEnemyHpChanged(int index, int hp, int maxHp)
    {
        string name = (string)_combatManager!.Call("GetEnemyName", index);

        if (hp <= 0)
            _enemyLines.Remove(index);
        else
            _enemyLines[index] = (name, hp, maxHp);

        RebuildInitiativeText();
    }

    /// <summary>
    /// Reconstrói o texto do _initiativeLabel com uma linha por combatente (D-10):
    ///   "Você HP {_playerHp}/{_playerMaxHp}"
    ///   "{nome} HP {hp}/{maxHp}" para cada inimigo vivo (ordenado por índice)
    /// Atualiza _enemyHpLabel com a contagem de inimigos vivos.
    /// </summary>
    private void RebuildInitiativeText()
    {
        var lines = new List<string>();
        lines.Add($"Você HP {_playerHp}/{_playerMaxHp}");

        foreach (var kv in _enemyLines.OrderBy(kv => kv.Key))
            lines.Add($"{kv.Value.name} HP {kv.Value.hp}/{kv.Value.maxHp}");

        _initiativeLabel.Text = string.Join("\n", lines);
        _enemyHpLabel.Text    = $"Inimigos: {_enemyLines.Count}";
    }

    private void OnInitiativeRolled(bool playerFirst)
    {
        _initiativeOrder.Clear();
        _initiativeOrder.Add(playerFirst ? "Você"    : "Inimigo");
        _initiativeOrder.Add(playerFirst ? "Inimigo" : "Você");
        // A lista de iniciativa com HP será populada pelos EnemyHpChanged iniciais emitidos no Initialize.
        // Apenas registramos a ordem textual legada aqui.
    }

    private void OnCombatEnded(bool playerWon)
    {
        _actionButtons.Visible = false;
        _turnLabel.Text        = playerWon ? "VITÓRIA" : "FIM";
        SetAbilityRowEnabled(false);
        _reactionPanel.Visible = false;
    }

    private void OnAttackResolved(Vector2 worldPos, int amount, bool isCrit, bool isMiss,
        bool isSelfDamage, bool targetIsPlayer)
    {
        FloatingLabel.ShowAttack(_worldParent!, worldPos, amount, isCrit, isMiss, isSelfDamage, targetIsPlayer);
    }
}
