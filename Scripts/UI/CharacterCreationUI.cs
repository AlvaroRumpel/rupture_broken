using System.Collections.Generic;
using System.Linq;
using Godot;
using RuptureBroken.Character;
using RuptureBroken.Systems;

namespace RuptureBroken.UI;

/// <summary>
/// Script mestre do wizard CharacterCreation.tscn (6 passos lineares).
/// Dirige a lógica POCO CharacterCreationFlow — toda a lógica de regras fica no Flow;
/// este script é exclusivamente apresentação e coleta de input.
///
/// Passos:  1=Raça, 2=Classe, 3=Atributos, 4=Perícias, 5=Nome, 6=Resumo+Confirmar
/// D-05, D-07, D-08, D-09, D-10, D-11, D-12, D-13, D-14, D-15, D-19, D-20, D-23
/// </summary>
public partial class CharacterCreationUI : Control
{
    // ── Estado do wizard ────────────────────────────────────────────────────
    private readonly CharacterCreationFlow _flow = new();
    private int _currentStep = 1;
    private const int TotalSteps = 6;

    // ── Referências a nós (resolvidas em _Ready via GetNode — compatível com .tscn hand-crafted) ──
    [Export] private Label? _header;
    [Export] private Button? _btnProximo;
    [Export] private Button? _btnVoltar;

    // Nós de passo — resolvidos em _Ready
    private Label?    _raceDesc     = null;
    private TextureRect? _racePreview = null;

    private Label?    _classDesc    = null;

    private VBoxContainer? _attrRows = null;
    private Label?    _pointsLabel  = null;
    private Label?    _previewHP    = null;
    private Label?    _previewDef   = null;

    // Referências internas às labels de valor de cada atributo (5 labels, populadas ao criar linhas)
    private readonly Label[] _attrValueLabels = new Label[5];
    // Referências internas aos botões de cada atributo para habilitar/desabilitar nos limites
    private readonly Button[] _attrMinusBtns = new Button[5];
    private readonly Button[] _attrPlusBtns  = new Button[5];

    private Label?         _skillHeader       = null;
    private Label?         _historyCountLabel = null;
    private VBoxContainer? _skillRows         = null;
    private readonly List<HBoxContainer> _skillRowNodes = new();

    private LineEdit? _nameEdit = null;

    private RichTextLabel? _resumoText = null;

    // ── _Ready ──────────────────────────────────────────────────────────────

    public override void _Ready()
    {
        // D-19: HUD oculto durante a criação de personagem
        UILayer.Instance.SetHudVisible(false);

        // Resolver referências via [Export] ou GetNode (Pitfall do .tscn hand-crafted)
        _header      ??= GetNode<Label>("Header");
        _btnProximo  ??= GetNode<Button>("Footer/BtnProximo");
        _btnVoltar   ??= GetNode<Button>("Footer/BtnVoltar");

        _raceDesc    = GetNode<Label>("StepContainer/Step1/RaceDesc");
        _racePreview = GetNode<TextureRect>("StepContainer/Step1/RacePreview");
        _classDesc   = GetNode<Label>("StepContainer/Step2/ClassDesc");

        _attrRows    = GetNode<VBoxContainer>("StepContainer/Step3/AttrRows");
        _pointsLabel = GetNode<Label>("StepContainer/Step3/PointsLabel");
        _previewHP   = GetNode<Label>("StepContainer/Step3/PreviewHP");
        _previewDef  = GetNode<Label>("StepContainer/Step3/PreviewDef");

        _skillHeader       = GetNode<Label>("StepContainer/Step4/SkillHeader");
        _historyCountLabel = GetNode<Label>("StepContainer/Step4/HistoryCountLabel");
        _skillRows         = GetNode<VBoxContainer>("StepContainer/Step4/SkillRows");
        _nameEdit    = GetNode<LineEdit>("StepContainer/Step5/NameEdit");
        _resumoText  = GetNode<RichTextLabel>("StepContainer/Step6/ResumoScroll/ResumoText");

        // Popular Step1: botões de raça criados em código (evita hardcoding na cena — anti-padrão)
        PopulateRaceList();

        // Popular Step2: botões de classe criados em código
        PopulateClassList();

        // Popular Step3: 5 linhas de atributo criadas em código
        PopulateAttrRows();

        // Conectar sinais dos botões de navegação
        _btnProximo.Pressed += OnProximo;
        _btnVoltar.Pressed  += OnVoltar;

        // Conectar sinal do campo de nome
        _nameEdit.TextChanged += OnNameChanged;

        // Mostrar passo inicial
        ShowStep(1);
    }

    // ── População de listas ─────────────────────────────────────────────────

    /// <summary>
    /// Cria um Button por raça no RaceList (Step1), em código.
    /// Usa variável local para captura correta da variável de loop (Pitfall 5 evitado).
    /// </summary>
    private void PopulateRaceList()
    {
        var raceList = GetNode<VBoxContainer>("StepContainer/Step1/RaceList");
        var races = new[] { RaceData.Humano, RaceData.Elfo, RaceData.Anao, RaceData.Orc };

        foreach (var race in races)
        {
            var captured = race; // captura local para o delegate
            var btn = new Button { Text = race.Name };
            btn.Pressed += () => OnRaceSelected(captured);
            raceList.AddChild(btn);
        }
    }

    /// <summary>
    /// Cria um Button por classe no ClassList (Step2), em código.
    /// </summary>
    private void PopulateClassList()
    {
        var classList = GetNode<VBoxContainer>("StepContainer/Step2/ClassList");
        var classes = new[] { ClassData.Guerreiro, ClassData.Ladino, ClassData.Mago, ClassData.Clerigo };

        foreach (var cls in classes)
        {
            var captured = cls;
            var btn = new Button { Text = cls.Name };
            btn.Pressed += () => OnClassSelected(captured);
            classList.AddChild(btn);
        }
    }

    /// <summary>
    /// Cria 5 linhas HBoxContainer em AttrRows — uma por atributo.
    /// Cada linha: Label nome + Label descrição curta + Button "-" + Label valor + Button "+".
    /// Guarda referências internas para atualização em RefreshAttributeStep.
    /// </summary>
    private void PopulateAttrRows()
    {
        if (_attrRows == null) return;

        string[] attrNames = { "Força", "Agilidade", "Intelecto", "Presença", "Vigor" };
        string[] attrDescs = {
            "afeta ataques corpo a corpo",
            "afeta iniciativa e esquiva",
            "afeta magias e conhecimento",
            "afeta influência e habilidades sociais",
            "define HP máximo (D-11)"
        };

        for (int i = 0; i < 5; i++)
        {
            int idx = i; // captura local para delegates

            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 8);

            // Label: nome do atributo
            var nameLabel = new Label { Text = attrNames[i] };
            nameLabel.CustomMinimumSize = new Vector2(80, 0);
            row.AddChild(nameLabel);

            // Label: descrição curta (sempre visível — D-11)
            var descLabel = new Label { Text = $"({attrDescs[i]})" };
            descLabel.CustomMinimumSize = new Vector2(220, 0);
            descLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            row.AddChild(descLabel);

            // Botão "-"
            var btnMinus = new Button { Text = "-" };
            btnMinus.CustomMinimumSize = new Vector2(32, 0);
            btnMinus.Pressed += () => OnAttrAdjust(idx, -1);
            row.AddChild(btnMinus);

            // Label: valor atual do atributo
            var valueLabel = new Label { Text = "0" };
            valueLabel.CustomMinimumSize = new Vector2(30, 0);
            valueLabel.HorizontalAlignment = HorizontalAlignment.Center;
            row.AddChild(valueLabel);

            // Botão "+"
            var btnPlus = new Button { Text = "+" };
            btnPlus.CustomMinimumSize = new Vector2(32, 0);
            btnPlus.Pressed += () => OnAttrAdjust(idx, +1);
            row.AddChild(btnPlus);

            _attrRows.AddChild(row);

            // Guardar referências para atualização posterior
            _attrValueLabels[i] = valueLabel;
            _attrMinusBtns[i]   = btnMinus;
            _attrPlusBtns[i]    = btnPlus;
        }
    }

    // ── Navegação entre passos ──────────────────────────────────────────────

    /// <summary>
    /// Exibe apenas o container do passo solicitado, oculta os demais.
    /// Atualiza o header, adapta texto do BtnProximo no passo 6 (D-08),
    /// e chama refresh específico para os passos que precisam (3 e 4).
    /// </summary>
    private void ShowStep(int step)
    {
        for (int i = 1; i <= TotalSteps; i++)
        {
            GetNode<Control>($"StepContainer/Step{i}").Visible = (i == step);
        }

        if (_header != null)
        {
            string[] stepNames = { "Raça", "Classe", "Atributos", "Perícias", "Nome", "Resumo" };
            _header.Text = $"Passo {step} de {TotalSteps}: {stepNames[step - 1]}";
        }

        // Passo 1: BtnVoltar desabilitado (não há passo anterior)
        if (_btnVoltar != null)
            _btnVoltar.Disabled = (step == 1);

        // Passo 6: texto do botão muda para "Entrar no Mundo" (D-08)
        if (_btnProximo != null)
            _btnProximo.Text = (step == TotalSteps) ? "Entrar no Mundo" : "Próximo";

        // Refresh específico por passo
        if (step == 3)
            RefreshAttributeStep();
        if (step == 4)
            RefreshSkillsStep();
        if (step == 6 && _resumoText != null)
            _resumoText.Text = BuildResumoText();

        UpdateNextButton();
    }

    /// <summary>Avança ao passo seguinte, ou confirma no passo 6.</summary>
    private void OnProximo()
    {
        if (_currentStep < TotalSteps)
        {
            _currentStep++;
            ShowStep(_currentStep);
        }
        else
        {
            OnConfirmar();
        }
    }

    /// <summary>Recua ao passo anterior.</summary>
    private void OnVoltar()
    {
        if (_currentStep > 1)
        {
            _currentStep--;
            ShowStep(_currentStep);
        }
    }

    // ── Handlers de seleção ─────────────────────────────────────────────────

    /// <summary>
    /// D-09: Seleção de raça — armazena no flow, exibe descrição do poder racial
    /// e atualiza o placeholder visual com a cor da raça (D-23).
    /// </summary>
    private void OnRaceSelected(RaceData race)
    {
        _flow.SelectRace(race);

        if (_raceDesc != null)
            _raceDesc.Text = race.Power.Description;

        if (_racePreview != null)
            _racePreview.Texture = PlaceholderAssets.CreateSolidColorTexture(64, 64, ColorForRace(race.Name));

        UpdateNextButton();
    }

    /// <summary>
    /// D-10: Seleção de classe — armazena no flow (que aplica equipamento preset e popula perícias),
    /// e exibe a descrição da habilidade de classe.
    /// </summary>
    private void OnClassSelected(ClassData cls)
    {
        _flow.SelectClass(cls);

        if (_classDesc != null)
            _classDesc.Text = cls.Ability.Description;

        UpdateNextButton();
    }

    /// <summary>
    /// D-11: Ajuste de atributo via botões +/-.
    /// Flow rejeita automaticamente se violar [-1,+3] ou sem pontos restantes (CHAR-03).
    /// </summary>
    private void OnAttrAdjust(int index, int delta)
    {
        _flow.TryAdjustAttribute(index, delta);
        RefreshAttributeStep();
    }

    /// <summary>D-13: Atualiza o nome no flow a cada mudança do campo de texto.</summary>
    private void OnNameChanged(string text)
    {
        _flow.SetName(text);
        UpdateNextButton();
    }

    // ── Refresh de passos ───────────────────────────────────────────────────

    /// <summary>
    /// Atualiza labels de valor por atributo, contador de pontos, preview HP/Defesa,
    /// e habilita/desabilita botões +/- nos limites (Pitfall 4 — D-11).
    /// </summary>
    private void RefreshAttributeStep()
    {
        int[] values = { _flow.Forca, _flow.Agilidade, _flow.Intelecto, _flow.Presenca, _flow.Vigor };

        for (int i = 0; i < 5; i++)
        {
            if (_attrValueLabels[i] != null)
                _attrValueLabels[i].Text = values[i].ToString("+0;-0;0");

            // Botão "-": desabilitar se atributo já está no mínimo (-1)
            if (_attrMinusBtns[i] != null)
                _attrMinusBtns[i].Disabled = (values[i] <= -1);

            // Botão "+": desabilitar se atributo está no máximo (+3) ou pontos esgotados
            if (_attrPlusBtns[i] != null)
                _attrPlusBtns[i].Disabled = (values[i] >= 3 || _flow.PointsRemaining <= 0);
        }

        if (_pointsLabel != null)
            _pointsLabel.Text = $"Pontos restantes: {_flow.PointsRemaining}";

        if (_previewHP != null)
            _previewHP.Text = $"HP: {_flow.PreviewHp()}";

        if (_previewDef != null)
            _previewDef.Text = $"Defesa: {_flow.PreviewDefense()}";

        UpdateNextButton();
    }

    /// <summary>
    /// D-12: Exibe todas as 9 perícias com nível atual (+0 ou +1), estilo atributo.
    /// Perícias de classe ficam travadas em +1 (azul). Histórico toggleável com +/−.
    /// </summary>
    private void RefreshSkillsStep()
    {
        if (_skillHeader != null)
        {
            if (_flow.PendingSkills.Count == 0)
                _skillHeader.Text = "Selecione uma classe antes de escolher perícias de história.";
            else
            {
                var classNames = string.Join(" e ", _flow.PendingSkills.Select(s => s.Name));
                _skillHeader.Text = $"Perícias da classe (azul, fixas): {classNames}\nEscolha mais 2 da história do personagem com +:";
            }
        }

        if (_historyCountLabel != null)
            _historyCountLabel.Text = $"História: {_flow.HistorySkills.Count} / 2 escolhidas";

        if (_skillRows == null) return;

        // Limpar linhas anteriores
        foreach (var row in _skillRowNodes)
        {
            _skillRows.RemoveChild(row);
            row.QueueFree();
        }
        _skillRowNodes.Clear();

        foreach (var skill in SkillCatalog.All)
        {
            bool isClass    = _flow.IsClassSkill(skill);
            bool isSelected = _flow.IsHistorySkillSelected(skill);
            int  level      = (isClass || isSelected) ? 1 : 0;

            var row = new HBoxContainer();
            row.AddThemeConstantOverride("separation", 8);

            var nameLabel = new Label { Text = skill.Name };
            nameLabel.CustomMinimumSize = new Vector2(110, 0);
            if (isClass) nameLabel.Modulate = new Color(0.4f, 0.8f, 1f);
            row.AddChild(nameLabel);

            var descLabel = new Label { Text = skill.Description };
            descLabel.CustomMinimumSize = new Vector2(200, 0);
            descLabel.AutowrapMode = TextServer.AutowrapMode.WordSmart;
            row.AddChild(descLabel);

            var btnMinus = new Button { Text = "−" };
            btnMinus.CustomMinimumSize = new Vector2(32, 0);
            btnMinus.Disabled = isClass || !isSelected;
            if (!isClass)
            {
                var captured = skill;
                btnMinus.Pressed += () => { _flow.TryToggleHistorySkill(captured); RefreshSkillsStep(); };
            }
            row.AddChild(btnMinus);

            var levelLabel = new Label { Text = $"+{level}" };
            levelLabel.CustomMinimumSize = new Vector2(28, 0);
            levelLabel.HorizontalAlignment = HorizontalAlignment.Center;
            row.AddChild(levelLabel);

            var btnPlus = new Button { Text = "+" };
            btnPlus.CustomMinimumSize = new Vector2(32, 0);
            btnPlus.Disabled = isClass || isSelected || _flow.HistorySkillsRemaining == 0;
            if (!isClass)
            {
                var captured = skill;
                btnPlus.Pressed += () => { _flow.TryToggleHistorySkill(captured); RefreshSkillsStep(); };
            }
            row.AddChild(btnPlus);

            _skillRows.AddChild(row);
            _skillRowNodes.Add(row);
        }

        UpdateNextButton();
    }

    // ── Validação do botão Próximo ──────────────────────────────────────────

    /// <summary>
    /// D-14/D-15: Habilita/desabilita BtnProximo com base em IsStepValid.
    /// Usa o POCO flow.IsStepValid — NÃO usa ValidatePointTotal que lança exceção (Pitfall 3).
    /// </summary>
    private void UpdateNextButton()
    {
        if (_btnProximo != null)
            _btnProximo.Disabled = !_flow.IsStepValid(_currentStep);
    }

    // ── Confirmação final ───────────────────────────────────────────────────

    /// <summary>
    /// D-08/D-20: Constrói CharacterData, inicializa CombatState, salva e transiciona
    /// para WorldScene. Torna HUD visível antes da transição (D-19 fallback).
    /// T-03-07: Só alcançável após IsStepValid(3)==true e IsStepValid(5)==true.
    /// </summary>
    private void OnConfirmar()
    {
        var c = _flow.BuildCharacter();

        GameState.Instance.Character = c;
        GameState.Instance.Combat = new CombatState
        {
            CurrentHp = RulesEngine.CalculateMaxHp(c)
        };

        GameState.Instance.SaveCurrentSlot(); // D-15/D-20: salvar no slot ativo antes de transicionar

        // D-19: tornar HUD visível ao entrar no WorldScene
        UILayer.Instance.SetHudVisible(true);

        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }

    // ── Texto de resumo (Passo 6) ───────────────────────────────────────────

    /// <summary>
    /// D-08/D-18: Resumo com BBCode para RichTextLabel — seções separadas, valores em negrito.
    /// </summary>
    private string BuildResumoText()
    {
        var c = _flow.BuildCharacter();
        var sb = new System.Text.StringBuilder();

        // Nome e identidade
        sb.AppendLine($"[font_size=22][b]{c.Name}[/b][/font_size]");
        sb.AppendLine($"[color=#aaaaaa]{c.Race?.Name ?? "—"}  ·  {c.Class?.Name ?? "—"}[/color]");
        sb.AppendLine();

        // Atributos em linha + HP/Def
        sb.AppendLine("[b]Atributos[/b]");
        sb.AppendLine($"  Força [b]{c.Forca:+0;-0;0}[/b]  ·  Agilidade [b]{c.Agilidade:+0;-0;0}[/b]  ·  Intelecto [b]{c.Intelecto:+0;-0;0}[/b]");
        sb.AppendLine($"  Presença [b]{c.Presenca:+0;-0;0}[/b]  ·  Vigor [b]{c.Vigor:+0;-0;0}[/b]");
        sb.AppendLine($"  [color=#88ccff]HP [b]{_flow.PreviewHp()}[/b][/color]   [color=#ffcc88]Defesa [b]{_flow.PreviewDefense()}[/b][/color]");
        sb.AppendLine();

        // Perícias (2 de classe + 2 de história)
        if (c.SelectedSkills.Count > 0)
        {
            sb.AppendLine("[b]Perícias[/b]");
            foreach (var skill in c.SelectedSkills)
                sb.AppendLine($"  [color=#88ff88]✓[/color] {skill.Name}  [color=#aaaaaa](+{skill.Bonus})[/color]");
            sb.AppendLine();
        }

        // Equipamento
        sb.AppendLine("[b]Equipamento[/b]");
        if (c.Weapon != null)
            sb.AppendLine($"  Arma:     {c.Weapon.Name}  [color=#aaaaaa](1d{c.Weapon.DamageDie})[/color]");
        if (c.Armor != null)
            sb.AppendLine($"  Armadura: {c.Armor.Name}  [color=#aaaaaa](+{c.Armor.DefenseBonus} Def)[/color]");
        if (c.Shield != null)
            sb.AppendLine($"  Escudo:   {c.Shield.Name}  [color=#aaaaaa](+{c.Shield.DefenseBonus} Def)[/color]");
        if (c.Weapon == null && c.Armor == null && c.Shield == null)
            sb.AppendLine("  [color=#aaaaaa](sem equipamento)[/color]");

        return sb.ToString().TrimEnd();
    }

    // ── Utilitários ─────────────────────────────────────────────────────────

    /// <summary>
    /// D-23: Cor sólida por raça para o placeholder visual.
    /// Cores medievais distintas — à discrição do Claude.
    /// </summary>
    private static Color ColorForRace(string name) => name switch
    {
        "Humano" => new Color(0.3f, 0.5f, 0.9f),  // azul (realeza)
        "Elfo"   => new Color(0.2f, 0.7f, 0.3f),  // verde (natureza)
        "Anão"   => new Color(0.5f, 0.35f, 0.2f), // marrom (pedra/terra)
        "Orc"    => new Color(0.7f, 0.2f, 0.2f),  // vermelho (fúria)
        _        => new Color(0.5f, 0.5f, 0.5f)   // cinza (fallback)
    };
}
