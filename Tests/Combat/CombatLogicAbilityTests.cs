using RuptureBroken.Combat;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Combat;

/// <summary>
/// Testes para o overload de ResolveAttack com rollBonus e damageBonus.
/// Cobre RACE-01 Determinação Humana (+2 no d20) e CLASS-01/RACE-04 (bônus de dano).
/// seed=42 → Roll(20)=6 (confirmado em CombatLogicTests)
/// seed=10 → Roll(20)=20 (crítico, confirmado em CombatLogicTests)
/// seed=14 → Roll(20)=1  (fumble, confirmado em CombatLogicTests)
/// </summary>
public class CombatLogicAbilityTests
{
    // --- RACE-01: Determinação Humana — rollBonus transforma miss em hit ---

    [Fact]
    public void RollBonus_TransformaMissEmHit()
    {
        // seed=1: Roll(20)=5; attackMod=3, defense=9 → 5+3=8 < 9 → miss sem bônus
        // Com rollBonus=1 (Determinação Humana +2 no d20 seria +2, mas +1 já é suficiente aqui):
        //   5+3+1=9 >= 9 → hit
        var logicSemBonus = new CombatLogic(new DiceRoller(seed: 1));
        var semBonus = logicSemBonus.ResolveAttack(
            attackMod: 3, defense: 9, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 0, damageBonus: 0);
        Assert.False(semBonus.IsHit);
        Assert.False(semBonus.IsCrit);
        Assert.False(semBonus.IsFumble);

        var logicComBonus = new CombatLogic(new DiceRoller(seed: 1));
        var comBonus = logicComBonus.ResolveAttack(
            attackMod: 3, defense: 9, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 1, damageBonus: 0);
        Assert.True(comBonus.IsHit);
        Assert.False(comBonus.IsCrit);
        Assert.False(comBonus.IsFumble);
    }

    // --- rollBonus NÃO afeta detecção de crítico (nat20 permanece crítico independente) ---

    [Fact]
    public void RollBonus_NaoAfetaCritico()
    {
        // seed=10: Roll(20)=20 → sempre crítico, independente de rollBonus
        var logic = new CombatLogic(new DiceRoller(seed: 10));
        var result = logic.ResolveAttack(
            attackMod: 0, defense: 25, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 5, damageBonus: 0);
        Assert.True(result.IsCrit);
        Assert.True(result.IsHit);
        Assert.False(result.IsFumble);
        Assert.Equal(20, result.Roll);
    }

    [Fact]
    public void RollBonus_NaoAtivaFumble_RollNatural1PermaneceFumble()
    {
        // seed=14: Roll(20)=1 → sempre fumble, rollBonus não muda isso
        var logic = new CombatLogic(new DiceRoller(seed: 14));
        var result = logic.ResolveAttack(
            attackMod: 99, defense: 1, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 99, damageBonus: 0);
        Assert.True(result.IsFumble);
        Assert.False(result.IsHit);
    }

    // --- damageBonus soma ao dano base em hit normal ---

    [Fact]
    public void DamageBonus_SomaAoDanoBase()
    {
        // seed=42: Roll(20)=6; com attackMod=10, defense=10 → hit (6+10=16>=10)
        // Versão sem bônus: damage = Roll(6) após Roll(20)
        // Versão com damageBonus=3: damage = Roll(6) + 3
        var logicSem = new CombatLogic(new DiceRoller(seed: 42));
        var semBonus = logicSem.ResolveAttack(
            attackMod: 10, defense: 10, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 0, damageBonus: 0);
        Assert.True(semBonus.IsHit);

        var logicCom = new CombatLogic(new DiceRoller(seed: 42));
        var comBonus = logicCom.ResolveAttack(
            attackMod: 10, defense: 10, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 0, damageBonus: 3);
        Assert.True(comBonus.IsHit);
        Assert.Equal(semBonus.Damage + 3, comBonus.Damage);
    }

    // --- damageBonus é dobrado em crítico: (dieRoll + damageBonus) * 2 ---

    [Fact]
    public void DamageBonus_DobraEmCritico()
    {
        // seed=10: Roll(20)=20 → crítico
        // damage = (Roll(damageDie) + damageBonus) * 2
        var logicSem = new CombatLogic(new DiceRoller(seed: 10));
        var semBonus = logicSem.ResolveAttack(
            attackMod: 0, defense: 1, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 0, damageBonus: 0);
        Assert.True(semBonus.IsCrit);

        var logicCom = new CombatLogic(new DiceRoller(seed: 10));
        var comBonus = logicCom.ResolveAttack(
            attackMod: 0, defense: 1, damageDie: 6,
            CombatantAdvantage.None, rollBonus: 0, damageBonus: 3);
        Assert.True(comBonus.IsCrit);

        // semBonus.Damage = dieRoll * 2; comBonus.Damage = (dieRoll + 3) * 2
        // Portanto: comBonus.Damage = semBonus.Damage + 6
        Assert.Equal(semBonus.Damage + 6, comBonus.Damage);
    }

    // --- Overloads antigos continuam funcionando ---

    [Fact]
    public void OverloadAntigo_TresParams_ContinuaFuncionando()
    {
        var logic = new CombatLogic(new DiceRoller(seed: 42));
        var result = logic.ResolveAttack(attackMod: 10, defense: 10, damageDie: 6);
        Assert.True(result.IsHit);
        Assert.True(result.Damage > 0);
    }

    [Fact]
    public void OverloadAntigo_QuatroParams_ContinuaFuncionando()
    {
        var logic = new CombatLogic(new DiceRoller(seed: 42));
        var result = logic.ResolveAttack(
            attackMod: 10, defense: 10, damageDie: 6,
            CombatantAdvantage.None);
        Assert.True(result.IsHit);
    }
}
