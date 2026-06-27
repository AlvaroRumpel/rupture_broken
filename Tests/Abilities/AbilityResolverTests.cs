using RuptureBroken.Abilities;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Abilities;

public class AbilityResolverTests
{
    // --- CLASS-01: Golpe Poderoso ---

    [Fact]
    public void GolpePoderoso_RetornaTresFixo()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveMeleeDamageBonus(dice, flatBonus: 3, bonusDie: 0);
        Assert.Equal(3, result);
    }

    // --- RACE-04: Fúria Orc ---

    [Fact]
    public void FuriaOrc_RetornaEntreUmEQuatro()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveMeleeDamageBonus(dice, flatBonus: 0, bonusDie: 4);
        Assert.InRange(result, 1, 4);
    }

    [Fact]
    public void FuriaOrc_ComSeedFixo_RetornaValorReproduzivel()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveMeleeDamageBonus(dice, flatBonus: 0, bonusDie: 4);
        int expected = new DiceRoller(seed: 42).Roll(4);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void FuriaOrc_ComBonusFixo_SomaFlatEDie()
    {
        // Se ambos fornecidos: soma flatBonus + roll(bonusDie)
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveMeleeDamageBonus(dice, flatBonus: 2, bonusDie: 4);
        int expectedDie = new DiceRoller(seed: 42).Roll(4);
        Assert.Equal(2 + expectedDie, result);
    }

    // --- RACE-03: Corpo de Pedra ---

    [Fact]
    public void CorpoDePedra_RetornaEntreDoisECinco()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var dice = new DiceRoller(seed: seed);
            int result = AbilityResolver.ResolveStoneBodyReduction(dice);
            Assert.InRange(result, 2, 5);
        }
    }

    [Fact]
    public void CorpoDePedra_ComSeedFixo_RetornaValorReproduzivel()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveStoneBodyReduction(dice);
        int expected = new DiceRoller(seed: 42).Roll(4) + 1;
        Assert.Equal(expected, result);
    }

    // --- CLASS-04: Cura Sagrada ---

    [Fact]
    public void CuraSagrada_SomaPresencaAoD6()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveHolyHeal(dice, presencaMod: 2);
        Assert.InRange(result, 3, 8);
    }

    [Fact]
    public void CuraSagrada_ComSeedFixo_RetornaValorReproduzivel()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveHolyHeal(dice, presencaMod: 2);
        int expected = new DiceRoller(seed: 42).Roll(6) + 2;
        Assert.Equal(expected, result);
    }

    [Fact]
    public void CuraSagrada_ModNegativo_ReducCura()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveHolyHeal(dice, presencaMod: -1);
        // 1d6 - 1: pode chegar a 0 (roll 1 - 1 = 0)
        Assert.InRange(result, 0, 5);
    }

    // --- CLASS-03: Magia Simples ---

    [Fact]
    public void MagiaSimples_RetornaEntreUmESeis()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var dice = new DiceRoller(seed: seed);
            int result = AbilityResolver.ResolveSimpleSpell(dice);
            Assert.InRange(result, 1, 6);
        }
    }

    [Fact]
    public void MagiaSimples_ComSeedFixo_RetornaValorReproduzivel()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveSimpleSpell(dice);
        int expected = new DiceRoller(seed: 42).Roll(6);
        Assert.Equal(expected, result);
    }

    // --- CLASS-03: Magia Forte ---

    [Fact]
    public void MagiaForte_RetornaEntreDoisEDezesseis()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var dice = new DiceRoller(seed: seed);
            int result = AbilityResolver.ResolveStrongSpell(dice);
            Assert.InRange(result, 2, 16);
        }
    }

    [Fact]
    public void MagiaForte_ComSeedFixo_RetornaValorReproduzivel()
    {
        var dice = new DiceRoller(seed: 42);
        int result = AbilityResolver.ResolveStrongSpell(dice);
        var diceExpected = new DiceRoller(seed: 42);
        int expected = diceExpected.Roll(8) + diceExpected.Roll(8);
        Assert.Equal(expected, result);
    }

    // --- CLASS-02: Oportunista ---

    [Fact]
    public void Oportunista_RetornaQuatroFixo()
    {
        int result = AbilityResolver.ResolveOpportunist();
        Assert.Equal(4, result);
    }
}
