using System;
using System.Collections.Generic;

namespace RuptureBroken.Character;

public class CharacterData
{
    private string _name = "";
    public string Name
    {
        get => _name;
        set => _name = string.IsNullOrWhiteSpace(value)
            ? throw new ArgumentException("Name não pode ser vazio", nameof(Name))
            : value;
    }

    private int _forca, _agilidade, _intelecto, _presenca, _vigor;
    public int Forca     { get => _forca;     set => _forca     = Validate(value, nameof(Forca)); }
    public int Agilidade { get => _agilidade; set => _agilidade = Validate(value, nameof(Agilidade)); }
    public int Intelecto { get => _intelecto; set => _intelecto = Validate(value, nameof(Intelecto)); }
    public int Presenca  { get => _presenca;  set => _presenca  = Validate(value, nameof(Presenca)); }
    public int Vigor     { get => _vigor;     set => _vigor     = Validate(value, nameof(Vigor)); }

    public RaceData? Race { get; set; }
    public ClassData? Class { get; set; }

    // Slots de equipamento — começam null (D-08); Phase 3 equipa.
    public EquipmentItem? Armor  { get; set; }
    public EquipmentItem? Shield { get; set; }
    public EquipmentItem? Weapon { get; set; }

    // 2 de classe + 2 livres = até 4 (Phase 3 seleciona). Inicia vazio não-nulo (D-23).
    public List<SkillDefinition> SelectedSkills { get; set; } = new();

    private static int Validate(int v, string name)
    {
        if (v < -1 || v > 3)
            throw new ArgumentException($"{name} deve estar entre -1 e +3. Recebido: {v}", name);
        return v;
    }

    // Soma dos 5 atributos == 5 (negativos contam -1). VERIFICADO RESEARCH NOTA CRÍTICA.
    public void ValidatePointTotal()
    {
        int total = Forca + Agilidade + Intelecto + Presenca + Vigor;
        if (total != 5)
            throw new InvalidOperationException($"Soma de atributos deve ser 5. Atual: {total}");
    }
}
