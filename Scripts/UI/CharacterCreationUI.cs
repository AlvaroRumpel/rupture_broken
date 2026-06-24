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

    private Label?    _skillsLabel      = null;
    private Label?    _historyCountLabel = null;
    private VBoxContainer? _historySkillList = null;
    private readonly List<Button> _historySkillBtns = new();

    private LineEdit? _nameEdit     = null;

    private Label?    _resumoLabel  = null;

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

        _skillsLabel       = GetNode<Label>("StepContainer/Step4/SkillsLabel");
        _historyCountLabel = GetNode<Label>("StepContainer/Step4/HistoryCountLabel");
        _historySkillList  = GetNode<VBoxContainer>("StepContainer/Step4/HistorySkillList");
        _nameEdit    = GetNode<LineEdit>("StepContainer/Step5/NameEdit");
        _resumoLabel = GetNode<Label>("StepContainer/Step6/ResumoLabel");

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
        if (step == 6)
            _resumoLabel!.Text = BuildResumoText();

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
    /// D-12: Exibe 2 perícias fixas da classe + permite escolher 2 de história.
    /// Botões de história são recriados a cada chamada (classe pode ter mudado).
    /// </summary>
    private void RefreshSkillsStep()
    {
        // Linha de perícias da classe
        if (_skillsLabel != null)
        {
            if (_flow.PendingSkills.Count == 0)
                _skillsLabel.Text = "(selecione uma classe antes)";
            else
            {
                var names = string.Join(", ", _flow.PendingSkills.Select(s => s.Name));
                _skillsLabel.Text = $"Perícias da classe (fixas): {names}";
            }
        }

        // Contador de escolhas de história
        if (_historyCountLabel != null)
            _historyCountLabel.Text = $"Selecionadas: {_flow.HistorySkills.Count} / 2";

        // Reconstruir botões de história
        if (_historySkillList != null)
        {
            foreach (var btn in _historySkillBtns)
            {
                _historySkillList.RemoveChild(btn);
                btn.QueueFree();
            }
            _historySkillBtns.Clear();

            foreach (var skill in SkillCatalog.All)
            {
                bool isClass    = _flow.IsClassSkill(skill);
                bool isSelected = _flow.IsHistorySkillSelected(skill);
                bool slotsFull  = _flow.HistorySkillsRemaining == 0;

                var btn = new Button();
                btn.Text     = isClass ? $"[Classe] {skill.Name}" : (isSelected ? $"✓ {skill.Name}" : skill.Name);
                btn.Disabled = isClass || (!isSelected && slotsFull);
                btn.TooltipText = skill.Description;

                if (!isClass)
                {
                    var captured = skill;
                    btn.Pressed += () =>
                    {
                        _flow.TryToggleHistorySkill(captured);
                        RefreshSkillsStep();
                    };
                }

                _historySkillList.AddChild(btn);
                _historySkillBtns.Add(btn);
            }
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

        GameState.Instance.SaveCharacter(); // D-20: salvar antes de transicionar

        // D-19: tornar HUD visível ao entrar no WorldScene
        UILayer.Instance.SetHudVisible(true);

        SceneManager.Instance.GoTo("res://Scenes/WorldScene.tscn");
    }

    // ── Texto de resumo (Passo 6) ───────────────────────────────────────────

    /// <summary>
    /// D-08/D-18: Monta texto de resumo completo com raça, classe, atributos, perícias,
    /// HP, Defesa e equipamento para exibição no passo 6.
    /// </summary>
    private string BuildResumoText()
    {
        // Construir CharacterData temporário para leitura de equipamento (D-18)
        var c = _flow.BuildCharacter();

        var sb = new System.Text.StringBuilder();

        sb.AppendLine($"Nome:    {c.Name}");
        sb.AppendLine($"Raça:    {c.Race?.Name ?? "—"}");
        sb.AppendLine($"Classe:  {c.Class?.Name ?? "—"}");
        sb.AppendLine();
        sb.AppendLine("Atributos:");
        sb.AppendLine($"  Força:     {c.Forca:+0;-0;0}");
        sb.AppendLine($"  Agilidade: {c.Agilidade:+0;-0;0}");
        sb.AppendLine($"  Intelecto: {c.Intelecto:+0;-0;0}");
        sb.AppendLine($"  Presença:  {c.Presenca:+0;-0;0}");
        sb.AppendLine($"  Vigor:     {c.Vigor:+0;-0;0}");
        sb.AppendLine();
        sb.AppendLine($"HP:      {_flow.PreviewHp()}");
        sb.AppendLine($"Defesa:  {_flow.PreviewDefense()}");
        sb.AppendLine();

        if (c.SelectedSkills.Count > 0)
        {
            sb.AppendLine("Perícias:");
            foreach (var skill in c.SelectedSkills)
                sb.AppendLine($"  ✓ {skill.Name}  (+{skill.Bonus})");
            sb.AppendLine();
        }

        sb.AppendLine("Equipamento:");
        if (c.Weapon != null)
            sb.AppendLine($"  Arma:     {c.Weapon.Name}  (1d{c.Weapon.DamageDie})");
        if (c.Armor != null)
            sb.AppendLine($"  Armadura: {c.Armor.Name}  (+{c.Armor.DefenseBonus} Def)");
        if (c.Shield != null)
            sb.AppendLine($"  Escudo:   {c.Shield.Name}  (+{c.Shield.DefenseBonus} Def)");
        if (c.Weapon == null && c.Armor == null && c.Shield == null)
            sb.AppendLine("  (sem equipamento)");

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
