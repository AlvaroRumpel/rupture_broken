using RuptureBroken.Character;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class RulesEngineTests
{
    private static CharacterData MakeChar(int vigor = 0, int armor = 0, int shield = 0)
    {
        var c = new CharacterData { Name = "Test", Vigor = vigor };
        if (armor > 0)
            c.Armor = new EquipmentItem { Name = "x", DefenseBonus = armor, DamageDie = 0 };
        if (shield > 0)
            c.Shield = new EquipmentItem { Name = "x", DefenseBonus = shield, DamageDie = 0 };
        return c;
    }

    [Theory]
    [InlineData(0, 10)]
    [InlineData(2, 12)]
    [InlineData(-1, 9)]
    [InlineData(3, 13)]
    public void CalculateMaxHp_ReturnsCorrectValue(int vigor, int expected)
    {
        Assert.Equal(expected, RulesEngine.CalculateMaxHp(MakeChar(vigor: vigor)));
    }

    [Theory]
    [InlineData(0, 0, 10)]
    [InlineData(2, 0, 12)]
    [InlineData(2, 1, 13)]
    [InlineData(3, 1, 14)]
    public void CalculateDefense_ReturnsCorrectValue(int armor, int shield, int expected)
    {
        Assert.Equal(expected, RulesEngine.CalculateDefense(MakeChar(armor: armor, shield: shield)));
    }

    [Fact]
    public void GetAttributeModifier_ReturnsAttributeValue()
    {
        var c = new CharacterData { Name = "Test", Forca = 3 };
        Assert.Equal(3, RulesEngine.GetAttributeModifier(c, AttributeType.Forca));
    }

    [Fact]
    public void SkillBonus_ZeroWhenNotSelected()
    {
        var c = new CharacterData { Name = "Test" };
        var someSkill = new SkillDefinition("Atletismo", 0, "Atividades fisicas");
        Assert.Equal(0, RulesEngine.SkillBonus(c, someSkill));
    }

    [Fact]
    public void HasSkill_FalseWhenNotSelected()
    {
        var c = new CharacterData { Name = "Test" };
        var someSkill = new SkillDefinition("Atletismo", 0, "Atividades fisicas");
        Assert.False(RulesEngine.HasSkill(c, someSkill));
    }

    [Fact]
    public void HasSkill_TrueWhenSelected()
    {
        var c = new CharacterData { Name = "Test" };
        var someSkill = new SkillDefinition("Atletismo", 2, "Atividades fisicas");
        c.SelectedSkills.Add(someSkill);
        Assert.True(RulesEngine.HasSkill(c, someSkill));
    }
}
