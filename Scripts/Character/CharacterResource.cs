using System.Linq;
using Godot;

namespace RuptureBroken.Character;

/// <summary>
/// Serialização de CharacterData para o sistema de Resources do Godot (.tres).
/// Expandido em Phase 3 Plan 01 para incluir SelectedSkills e os 3 slots de equipamento (corrige Pitfall 2).
/// Campos individuais por slot (sem Resource aninhado) — conforme Open Question 2.
/// </summary>
[GlobalClass]
public partial class CharacterResource : Resource
{
    // ── Campos básicos (existentes) ─────────────────────────────────────────

    [Export] public string CharacterName { get; set; } = "";
    [Export] public int Forca { get; set; }
    [Export] public int Agilidade { get; set; }
    [Export] public int Intelecto { get; set; }
    [Export] public int Presenca { get; set; }
    [Export] public int Vigor { get; set; }
    [Export] public string RaceName { get; set; } = "";   // serializa por nome (Pitfall 4)
    [Export] public string ClassName { get; set; } = "";

    // ── Perícias (novo — corrige Pitfall 2) ────────────────────────────────

    /// <summary>Nomes das perícias selecionadas. ToData() resolve via SkillCatalog.All.</summary>
    [Export] public string[] SkillNames { get; set; } = System.Array.Empty<string>();

    // ── Equipamento por slot — 3 campos cada (Open Question 2) ─────────────

    // Arma
    [Export] public string WeaponName { get; set; } = "";
    [Export] public int WeaponDie { get; set; }
    [Export] public int WeaponDef { get; set; }

    // Armadura
    [Export] public string ArmorName { get; set; } = "";
    [Export] public int ArmorDef { get; set; }

    // Escudo
    [Export] public string ShieldName { get; set; } = "";
    [Export] public int ShieldDef { get; set; }

    // ── FromData ────────────────────────────────────────────────────────────

    public static CharacterResource FromData(CharacterData data) => new()
    {
        CharacterName = data.Name,
        Forca = data.Forca, Agilidade = data.Agilidade, Intelecto = data.Intelecto,
        Presenca = data.Presenca, Vigor = data.Vigor,
        RaceName  = data.Race?.Name  ?? "",
        ClassName = data.Class?.Name ?? "",

        // Perícias — serializa somente os nomes (resolve pelo catálogo no ToData)
        SkillNames = data.SelectedSkills.Select(s => s.Name).ToArray(),

        // Arma
        WeaponName = data.Weapon?.Name ?? "",
        WeaponDie  = data.Weapon?.DamageDie   ?? 0,
        WeaponDef  = data.Weapon?.DefenseBonus ?? 0,

        // Armadura
        ArmorName = data.Armor?.Name ?? "",
        ArmorDef  = data.Armor?.DefenseBonus ?? 0,

        // Escudo
        ShieldName = data.Shield?.Name ?? "",
        ShieldDef  = data.Shield?.DefenseBonus ?? 0,
    };

    // ── ToData ──────────────────────────────────────────────────────────────

    public CharacterData ToData()
    {
        var c = new CharacterData { Name = CharacterName };
        c.Forca = Forca; c.Agilidade = Agilidade; c.Intelecto = Intelecto;
        c.Presenca = Presenca; c.Vigor = Vigor;

        c.Race = RaceName switch
        {
            "Humano" => RaceData.Humano, "Elfo" => RaceData.Elfo,
            "Anão"   => RaceData.Anao,  "Orc"  => RaceData.Orc, _ => null
        };
        c.Class = ClassName switch
        {
            "Guerreiro" => ClassData.Guerreiro, "Ladino" => ClassData.Ladino,
            "Mago"      => ClassData.Mago,      "Clérigo" => ClassData.Clerigo, _ => null
        };

        // Reconstruir perícias via catálogo — nomes desconhecidos descartados (T-03-02)
        foreach (var name in SkillNames)
        {
            var skill = SkillCatalog.All.FirstOrDefault(s => s.Name == name);
            if (skill is not null)
                c.SelectedSkills.Add(skill);
        }

        // Reconstruir equipamento — slots vazios (nome == "") permanecem null
        if (WeaponName != "")
            c.Weapon = new EquipmentItem { Name = WeaponName, DamageDie = WeaponDie, DefenseBonus = WeaponDef };

        if (ArmorName != "")
            c.Armor = new EquipmentItem { Name = ArmorName, DefenseBonus = ArmorDef };

        if (ShieldName != "")
            c.Shield = new EquipmentItem { Name = ShieldName, DefenseBonus = ShieldDef };

        return c;
    }
}
