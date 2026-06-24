using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class EnemyDataTests
{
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
}
