using System.Collections.Generic;
using System.Linq;
using RuptureBroken.Abilities;

namespace RuptureBroken.Character;

public class ClassData
{
    public string Name { get; init; } = "";
    public IClassAbility Ability { get; init; } = null!;
    public List<SkillDefinition> AvailableSkills { get; init; } = new();

    private static SkillDefinition Skill(string name)
        => SkillCatalog.All.First(s => s.Name == name);

    public static ClassData Guerreiro => new()
    {
        Name = "Guerreiro", Ability = new PowerfulStrike(),
        AvailableSkills = new() { Skill("Atletismo"), Skill("Combate") }
    };
    public static ClassData Ladino => new()
    {
        Name = "Ladino", Ability = new Opportunist(),
        AvailableSkills = new() { Skill("Furtividade"), Skill("Percepção") }
    };
    public static ClassData Mago => new()
    {
        Name = "Mago", Ability = new ArcaneMagic(),
        AvailableSkills = new() { Skill("Conhecimento"), Skill("Misticismo") }
    };
    public static ClassData Clerigo => new()
    {
        Name = "Clérigo", Ability = new HolyHeal(),
        AvailableSkills = new() { Skill("Ofício"), Skill("Misticismo") }
    };
}
