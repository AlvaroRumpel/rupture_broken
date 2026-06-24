using RuptureBroken.Abilities;
using Xunit;

namespace RuptureBroken.Tests.Abilities;

public class AbilityMetadataTests
{
    [Fact]
    public void HumanDetermination_HasCorrectMetadata()
    {
        var p = new HumanDetermination();
        Assert.Equal("Determinação Humana", p.Name);
        Assert.Equal(ResetOn.LongRest, p.ResetOn);
        Assert.Equal(1, p.MaxUses);
    }

    [Fact]
    public void ElvenReflexes_ResetsOnCombat()
    {
        var p = new ElvenReflexes();
        Assert.Equal(ResetOn.Combat, p.ResetOn);
        Assert.Equal(1, p.MaxUses);
    }

    [Fact]
    public void DwarvenStoneBody_ResetsOnCombat()
    {
        var p = new DwarvenStoneBody();
        Assert.Equal(ResetOn.Combat, p.ResetOn);
        Assert.Equal(1, p.MaxUses);
    }

    [Fact]
    public void OrcFury_ResetsOnCombat()
    {
        var p = new OrcFury();
        Assert.Equal(ResetOn.Combat, p.ResetOn);
        Assert.Equal(1, p.MaxUses);
    }

    [Fact]
    public void PowerfulStrike_HasCorrectMetadata()
    {
        var a = new PowerfulStrike();
        Assert.Equal("Golpe Poderoso", a.Name);
        Assert.Equal(ResetOn.Combat, a.ResetOn);
        Assert.Equal(1, a.MaxUses);
    }

    [Fact]
    public void Opportunist_IsUnlimited()
    {
        var a = new Opportunist();
        Assert.Equal(0, a.MaxUses);
    }

    [Fact]
    public void ArcaneMagic_ResetsOnLongRest()
    {
        var a = new ArcaneMagic();
        Assert.Equal(ResetOn.LongRest, a.ResetOn);
    }

    [Fact]
    public void HolyHeal_HasCorrectMetadata()
    {
        var a = new HolyHeal();
        Assert.Equal("Cura Sagrada", a.Name);
        Assert.Equal(ResetOn.Combat, a.ResetOn);
        Assert.Equal(1, a.MaxUses);
    }

    [Fact]
    public void AllRacialPowers_AreIRacialPower()
    {
        Assert.IsAssignableFrom<IRacialPower>(new HumanDetermination());
        Assert.IsAssignableFrom<IRacialPower>(new ElvenReflexes());
        Assert.IsAssignableFrom<IRacialPower>(new DwarvenStoneBody());
        Assert.IsAssignableFrom<IRacialPower>(new OrcFury());
    }

    [Fact]
    public void AllClassAbilities_AreIClassAbility()
    {
        Assert.IsAssignableFrom<IClassAbility>(new PowerfulStrike());
        Assert.IsAssignableFrom<IClassAbility>(new Opportunist());
        Assert.IsAssignableFrom<IClassAbility>(new ArcaneMagic());
        Assert.IsAssignableFrom<IClassAbility>(new HolyHeal());
    }
}
