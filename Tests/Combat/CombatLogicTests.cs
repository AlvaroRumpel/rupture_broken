using RuptureBroken.Combat;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Combat;

public class CombatLogicTests
{
    // seed=10 => primeiro Roll(20) retorna 20 (natural 20)
    // seed=14 => primeiro Roll(20) retorna 1  (natural 1)

    [Fact]
    public void RollInitiative_ComModPositivo_RetornaRollMaisMod()
    {
        // Usando seed=42 para determinismo; resultado deve ser roll + agiMod
        var dice = new DiceRoller(seed: 42);
        var logic = new CombatLogic(new DiceRoller(seed: 42));
        int agiMod = 2;
        int expected = new DiceRoller(seed: 42).Roll(20) + agiMod;
        int result = logic.RollInitiative(agiMod);
        Assert.Equal(expected, result);
    }

    [Fact]
    public void ResolveAttack_RollMaisModMaiorOuIgualDefesa_RetornaHit()
    {
        // Seed 42: primeiro Roll(20) = 6; attackMod=10 => 6+10=16 >= 10 => hit
        var logic = new CombatLogic(new DiceRoller(seed: 42));
        var result = logic.ResolveAttack(attackMod: 10, defense: 10, damageDie: 6);
        Assert.True(result.IsHit);
        Assert.False(result.IsFumble);
        Assert.True(result.Damage > 0);
    }

    [Fact]
    public void ResolveAttack_RollMaisModMenorDefesa_RetornaMiss()
    {
        // Seed 42: Roll(20)=6; attackMod=-5 => 6-5=1 < 20 => miss
        var logic = new CombatLogic(new DiceRoller(seed: 42));
        var result = logic.ResolveAttack(attackMod: -5, defense: 20, damageDie: 6);
        Assert.False(result.IsHit);
        Assert.Equal(0, result.Damage);
    }

    [Fact]
    public void ResolveAttack_RollNatural20_RetornaCriticoEDanoDobrado()
    {
        // Seed 10: primeiro Roll(20) retorna 20 (natural 20)
        var logic = new CombatLogic(new DiceRoller(seed: 10));
        var result = logic.ResolveAttack(attackMod: 0, defense: 25, damageDie: 6);
        Assert.True(result.IsCrit);
        Assert.True(result.IsHit);
        Assert.False(result.IsFumble);
        // Dano deve ser par (dieRoll * 2) e positivo
        Assert.True(result.Damage > 0);
        Assert.Equal(0, result.Damage % 2);  // dano dobrado = dieRoll * 2, sempre par para d6
    }

    [Fact]
    public void ResolveAttack_RollNatural1_RetornaFumbleEAutoDano()
    {
        // Seed 14: primeiro Roll(20) retorna 1 (natural 1)
        var logic = new CombatLogic(new DiceRoller(seed: 14));
        var result = logic.ResolveAttack(attackMod: 99, defense: 1, damageDie: 6);
        Assert.True(result.IsFumble);
        Assert.False(result.IsHit);
        Assert.InRange(result.Damage, 1, 4);  // auto-dano 1d4
    }

    [Fact]
    public void RestShort_RetornaEntre1e6()
    {
        for (int seed = 0; seed < 50; seed++)
        {
            var logic = new CombatLogic(new DiceRoller(seed: seed));
            int result = logic.RestShort();
            Assert.InRange(result, 1, 6);
        }
    }
}
