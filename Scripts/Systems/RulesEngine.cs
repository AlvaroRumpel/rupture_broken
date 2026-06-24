using System;
using RuptureBroken.Character;

namespace RuptureBroken.Systems;

public static class RulesEngine
{
    public static int CalculateMaxHp(CharacterData c) => 10 + c.Vigor;

    public static int CalculateDefense(CharacterData c)
        => 10 + (c.Armor?.DefenseBonus ?? 0) + (c.Shield?.DefenseBonus ?? 0);

    public static int GetAttributeModifier(CharacterData c, AttributeType attr) => attr switch
    {
        AttributeType.Forca     => c.Forca,
        AttributeType.Agilidade => c.Agilidade,
        AttributeType.Intelecto => c.Intelecto,
        AttributeType.Presenca  => c.Presenca,
        AttributeType.Vigor     => c.Vigor,
        _ => throw new ArgumentOutOfRangeException(nameof(attr))
    };

    public static bool HasSkill(CharacterData c, SkillDefinition skill)
        => c.SelectedSkills.Contains(skill);

    public static int SkillBonus(CharacterData c, SkillDefinition skill)
        => HasSkill(c, skill) ? skill.Bonus : 0;
}
