using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

public class DiceRollerTests
{
    [Theory]
    [InlineData(4)]
    [InlineData(6)]
    [InlineData(8)]
    [InlineData(10)]
    [InlineData(20)]
    public void Roll_ReturnsValueInRange(int sides)
    {
        var roller = new DiceRoller(seed: 42);
        for (int i = 0; i < 100; i++)
        {
            int result = roller.Roll(sides);
            Assert.InRange(result, 1, sides);
        }
    }

    [Fact]
    public void RollWithAdvantage_StaysInD20Range()
    {
        var roller = new DiceRoller(seed: 123);
        for (int i = 0; i < 50; i++)
            Assert.InRange(roller.RollWithAdvantage(), 1, 20);
    }

    [Fact]
    public void RollWithDisadvantage_StaysInD20Range()
    {
        var roller = new DiceRoller(seed: 123);
        for (int i = 0; i < 50; i++)
            Assert.InRange(roller.RollWithDisadvantage(), 1, 20);
    }

    [Fact]
    public void SameSeed_ProducesSameSequence()
    {
        var a = new DiceRoller(seed: 7);
        var b = new DiceRoller(seed: 7);
        for (int i = 0; i < 20; i++)
            Assert.Equal(a.RollD20(), b.RollD20());
    }

    [Fact]
    public void Roll_ThrowsForZeroSides()
    {
        var roller = new DiceRoller();
        Assert.Throws<System.ArgumentException>(() => roller.Roll(0));
    }

    [Fact]
    public void Roll_ThrowsForNegativeSides()
    {
        var roller = new DiceRoller();
        Assert.Throws<System.ArgumentException>(() => roller.Roll(-1));
    }
}
