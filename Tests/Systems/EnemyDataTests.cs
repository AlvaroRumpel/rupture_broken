using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class EnemyDataTests
{
    // --- Fraco (existente) ---

    [Fact]
    public void Fraco_Name_IsInimigFraco()
    {
        Assert.Equal("Inimigo Fraco", EnemyData.Fraco.Name);
    }

    [Fact]
    public void Fraco_Def_Is10()
    {
        Assert.Equal(10, EnemyData.Fraco.Def);
    }

    [Fact]
    public void Fraco_MaxHp_Is5()
    {
        Assert.Equal(5, EnemyData.Fraco.MaxHp);
    }

    [Fact]
    public void Fraco_DamageDie_Is4()
    {
        Assert.Equal(4, EnemyData.Fraco.DamageDie);
    }

    [Fact]
    public void Fraco_RetornsNewInstanceEachAccess()
    {
        Assert.NotSame(EnemyData.Fraco, EnemyData.Fraco);
    }

    // --- Medio ---

    [Fact]
    public void Medio_Stats_AreDef12Hp10Die6()
    {
        var e = EnemyData.Medio;
        Assert.Equal("Inimigo Médio", e.Name);
        Assert.Equal(12, e.Def);
        Assert.Equal(10, e.MaxHp);
        Assert.Equal(6, e.DamageDie);
    }

    [Fact]
    public void Medio_ReturnsNewInstanceEachAccess()
    {
        Assert.NotSame(EnemyData.Medio, EnemyData.Medio);
    }

    // --- Forte ---

    [Fact]
    public void Forte_Stats_AreDef14Hp16Die8()
    {
        var e = EnemyData.Forte;
        Assert.Equal("Inimigo Forte", e.Name);
        Assert.Equal(14, e.Def);
        Assert.Equal(16, e.MaxHp);
        Assert.Equal(8, e.DamageDie);
    }

    // --- Chefe ---

    [Fact]
    public void Chefe_Stats_AreDef16Hp22Die8()
    {
        var e = EnemyData.Chefe;
        Assert.Equal("Chefe", e.Name);
        Assert.Equal(16, e.Def);
        Assert.Equal(22, e.MaxHp);
        Assert.Equal(8, e.DamageDie);
    }

    // --- ForTier ---

    [Fact]
    public void ForTier_Fraco_ReturnsDef10()
    {
        Assert.Equal(10, EnemyData.ForTier(EnemyTier.Fraco).Def);
    }

    [Fact]
    public void ForTier_Medio_ReturnsDef12()
    {
        Assert.Equal(12, EnemyData.ForTier(EnemyTier.Medio).Def);
    }

    [Fact]
    public void ForTier_Forte_ReturnsDef14()
    {
        Assert.Equal(14, EnemyData.ForTier(EnemyTier.Forte).Def);
    }

    [Fact]
    public void ForTier_Chefe_ReturnsHp22()
    {
        Assert.Equal(22, EnemyData.ForTier(EnemyTier.Chefe).MaxHp);
    }

    // --- EnemyTier enum ---

    [Fact]
    public void EnemyTier_HasExactlyFourValues()
    {
        var values = Enum.GetValues<EnemyTier>();
        Assert.Equal(4, values.Length);
    }
}
