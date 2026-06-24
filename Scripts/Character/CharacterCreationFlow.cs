using System.Collections.Generic;
using System.Linq;
using RuptureBroken.Systems;

namespace RuptureBroken.Character;

/// <summary>
/// POCO puro (sem dependência Godot) que encapsula todo o estado e regras do wizard de criação de personagem.
/// A UI Godot apenas dirige esta classe — toda a lógica de negócio fica aqui.
/// Cobre CHAR-01 (raça), CHAR-02 (classe + equipamento preset + perícias), CHAR-03 (distribuição de pontos).
/// </summary>
public class CharacterCreationFlow
{
    // ── Estado privado ──────────────────────────────────────────────────────

    private RaceData? _race;
    private ClassData? _class;
    private string _name = "";

    // Índices: 0=Forca, 1=Agilidade, 2=Intelecto, 3=Presenca, 4=Vigor
    private readonly int[] _attrs = new int[5];

    private EquipmentItem? _weapon;
    private EquipmentItem? _armor;
    private EquipmentItem? _shield;

    private readonly List<SkillDefinition> _pendingSkills = new();
    private readonly List<SkillDefinition> _historySkills = new();

    // ── Propriedades públicas de leitura ────────────────────────────────────

    public RaceData? SelectedRace => _race;
    public ClassData? SelectedClass => _class;
    public string PendingName => _name;
    public IReadOnlyList<SkillDefinition> PendingSkills => _pendingSkills;
    public IReadOnlyList<SkillDefinition> HistorySkills => _historySkills;
    public int HistorySkillsRemaining => 2 - _historySkills.Count;

    /// <summary>
    /// Pontos restantes para distribuir (total fixo = 5).
    /// Pode ser negativo se o usuário tirou pontos após distribuir — UI deve tratar.
    /// </summary>
    public int PointsRemaining => 5 - (_attrs[0] + _attrs[1] + _attrs[2] + _attrs[3] + _attrs[4]);

    // Atalhos para cada atributo por nome
    public int Forca     => _attrs[0];
    public int Agilidade => _attrs[1];
    public int Intelecto => _attrs[2];
    public int Presenca  => _attrs[3];
    public int Vigor     => _attrs[4];

    // ── Métodos de seleção ──────────────────────────────────────────────────

    /// <summary>CHAR-01: Armazena a raça escolhida.</summary>
    public void SelectRace(RaceData race)
    {
        _race = race;
    }

    /// <summary>
    /// CHAR-02: Armazena a classe, aplica equipamento preset da classe (D-17)
    /// e popula PendingSkills com as 2 perícias disponíveis da classe.
    /// Trocar de classe limpa equipamento e perícias anteriores.
    /// </summary>
    public void SelectClass(ClassData cls)
    {
        _class = cls;
        ApplyClassEquipment(cls);

        _pendingSkills.Clear();
        // Usar instâncias originais de ClassData.AvailableSkills (Pitfall 5 — não criar com new)
        _pendingSkills.AddRange(cls.AvailableSkills);
        _historySkills.Clear(); // trocar de classe reseta escolhas de história
    }

    // ── Distribuição de pontos ──────────────────────────────────────────────

    /// <summary>
    /// CHAR-03: Ajusta o atributo no índice <paramref name="index"/> pelo delta.
    /// Rejeita (retorna false, sem alterar) se:
    ///   - o resultado ficaria fora de [-1, +3]
    ///   - delta positivo sem pontos restantes
    /// Retorna true quando o ajuste é aplicado.
    /// </summary>
    public bool TryAdjustAttribute(int index, int delta)
    {
        int next = _attrs[index] + delta;
        if (next < -1 || next > 3)
            return false;
        if (delta > 0 && delta > PointsRemaining)
            return false;
        _attrs[index] = next;
        return true;
    }

    // ── Perícias de história ────────────────────────────────────────────────

    /// <summary>
    /// Alterna seleção de perícia de história. Retorna false se for perícia de classe
    /// ou se já tiver 2 selecionadas (e não for deselecionar).
    /// </summary>
    public bool TryToggleHistorySkill(SkillDefinition skill)
    {
        if (IsClassSkill(skill)) return false;

        if (_historySkills.Any(s => s.Name == skill.Name))
        {
            _historySkills.RemoveAll(s => s.Name == skill.Name);
            return true;
        }

        if (_historySkills.Count >= 2) return false;

        _historySkills.Add(skill);
        return true;
    }

    public bool IsHistorySkillSelected(SkillDefinition skill) =>
        _historySkills.Any(s => s.Name == skill.Name);

    public bool IsClassSkill(SkillDefinition skill) =>
        _pendingSkills.Any(s => s.Name == skill.Name);

    // ── Nome do personagem ──────────────────────────────────────────────────

    public void SetName(string name)
    {
        _name = name ?? "";
    }

    // ── Validação de passo do wizard ────────────────────────────────────────

    /// <summary>
    /// Retorna true quando o passo informado tem os dados mínimos para prosseguir.
    /// Passos do wizard: 1=Raça, 2=Classe, 3=Atributos, 4=Perícias, 5=Nome, 6=Confirmação.
    /// </summary>
    public bool IsStepValid(int step) => step switch
    {
        1 => _race != null,
        2 => _class != null,
        3 => PointsRemaining == 0,
        4 => _historySkills.Count == 2,
        5 => !string.IsNullOrWhiteSpace(_name),
        6 => true,
        _ => false
    };

    // ── Preview em tempo real ───────────────────────────────────────────────

    /// <summary>HP preview: 10 + Vigor atual.</summary>
    public int PreviewHp()
    {
        var temp = new CharacterData { Name = "temp" };
        temp.Vigor = _attrs[4];
        return RulesEngine.CalculateMaxHp(temp);
    }

    /// <summary>Defesa preview: 10 + bônus de armadura + bônus de escudo.</summary>
    public int PreviewDefense()
    {
        var temp = new CharacterData { Name = "temp" };
        temp.Armor  = _armor;
        temp.Shield = _shield;
        return RulesEngine.CalculateDefense(temp);
    }

    // ── Build final ─────────────────────────────────────────────────────────

    /// <summary>
    /// Constrói e retorna o CharacterData com todas as escolhas do wizard.
    /// NÃO chama ValidatePointTotal — a UI garante via IsStepValid(3) antes de confirmar.
    /// </summary>
    public CharacterData BuildCharacter()
    {
        var cd = new CharacterData { Name = string.IsNullOrWhiteSpace(_name) ? "Personagem" : _name };
        cd.Forca     = _attrs[0];
        cd.Agilidade = _attrs[1];
        cd.Intelecto = _attrs[2];
        cd.Presenca  = _attrs[3];
        cd.Vigor     = _attrs[4];
        cd.Race   = _race;
        cd.Class  = _class;
        cd.Weapon = _weapon;
        cd.Armor  = _armor;
        cd.Shield = _shield;
        cd.SelectedSkills.AddRange(_pendingSkills);
        cd.SelectedSkills.AddRange(_historySkills);
        return cd;
    }

    // ── Equipamento preset por classe (D-17) ────────────────────────────────

    /// <summary>
    /// Aplica o equipamento de início padrão conforme a classe (D-17).
    /// Guerreiro:  Espada (d8) + Couro (Def+2)
    /// Ladino:     Adaga (d4) + Couro (Def+2)
    /// Mago:       Cajado (d6), sem armadura/escudo
    /// Clérigo:    Maça (d6) + Couro (Def+2) + Escudo (Def+1)
    /// Reseta slots antes do switch para limpar equipamento de classe anterior.
    /// </summary>
    private void ApplyClassEquipment(ClassData cls)
    {
        _weapon = null;
        _armor  = null;
        _shield = null;

        switch (cls.Name)
        {
            case "Guerreiro":
                _weapon = new EquipmentItem { Name = "Espada",  DamageDie = 8 };
                _armor  = new EquipmentItem { Name = "Couro",   DefenseBonus = 2 };
                break;

            case "Ladino":
                _weapon = new EquipmentItem { Name = "Adaga",   DamageDie = 4 };
                _armor  = new EquipmentItem { Name = "Couro",   DefenseBonus = 2 };
                break;

            case "Mago":
                _weapon = new EquipmentItem { Name = "Cajado",  DamageDie = 6 };
                // sem armadura nem escudo
                break;

            case "Clérigo":
                _weapon = new EquipmentItem { Name = "Maça",    DamageDie = 6 };
                _armor  = new EquipmentItem { Name = "Couro",   DefenseBonus = 2 };
                _shield = new EquipmentItem { Name = "Escudo",  DefenseBonus = 1 };
                break;
        }
    }
}
