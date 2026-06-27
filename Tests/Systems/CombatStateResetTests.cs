using RuptureBroken.Character;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

/// <summary>
/// Testes para CombatState.ResetCombatAbilities().
/// Cobre D-15: reset por combate limpa AbilityUsesRemaining, preserva contadores de magia.
/// </summary>
public class CombatStateResetTests
{
    [Fact]
    public void ResetCombatAbilities_LimpaAbilityUsesRemaining()
    {
        var state = new CombatState();
        state.AbilityUsesRemaining["Golpe Poderoso"] = 1;
        state.AbilityUsesRemaining["Fúria Orc"] = 1;
        state.AbilityUsesRemaining["Cura Sagrada"] = 1;

        state.ResetCombatAbilities();

        Assert.Empty(state.AbilityUsesRemaining);
    }

    [Fact]
    public void ResetCombatAbilities_PreservaContadoresDeMagia()
    {
        var state = new CombatState
        {
            SimpleSpellsRemaining = 2,
            StrongSpellsRemaining = 0
        };
        state.AbilityUsesRemaining["Golpe Poderoso"] = 1;

        state.ResetCombatAbilities();

        Assert.Equal(2, state.SimpleSpellsRemaining);
        Assert.Equal(0, state.StrongSpellsRemaining);
    }

    [Fact]
    public void ResetCombatAbilities_DictVazio_NaoLancaExcecao()
    {
        var state = new CombatState();
        // Deve funcionar mesmo com dicionário vazio
        var ex = Record.Exception(() => state.ResetCombatAbilities());
        Assert.Null(ex);
        Assert.Empty(state.AbilityUsesRemaining);
    }

    [Fact]
    public void ResetCombatAbilities_NaoAlteraHpOuCombatStatus()
    {
        var state = new CombatState
        {
            CurrentHp = 15,
            EnemyCurrentHp = 10,
            IsInCombat = true
        };
        state.AbilityUsesRemaining["Corpo de Pedra"] = 1;

        state.ResetCombatAbilities();

        Assert.Equal(15, state.CurrentHp);
        Assert.Equal(10, state.EnemyCurrentHp);
        Assert.True(state.IsInCombat);
    }

    [Fact]
    public void ResetCombatAbilities_PreservaDeterminacaoHumana_RemoveCombatKeys()
    {
        // RACE-01: Determinação Humana é ResetOn.LongRest — não pode resetar por combate
        var state = new CombatState();
        state.AbilityUsesRemaining["Golpe Poderoso"] = 1;     // ResetOn.Combat
        state.AbilityUsesRemaining["Corpo de Pedra"] = 1;     // ResetOn.Combat
        state.AbilityUsesRemaining["Determinação Humana"] = 1; // ResetOn.LongRest

        state.ResetCombatAbilities();

        Assert.False(state.AbilityUsesRemaining.ContainsKey("Golpe Poderoso"));
        Assert.False(state.AbilityUsesRemaining.ContainsKey("Corpo de Pedra"));
        Assert.True(state.AbilityUsesRemaining.ContainsKey("Determinação Humana"));
        Assert.Equal(1, state.AbilityUsesRemaining["Determinação Humana"]);
    }

    [Fact]
    public void ResetCombatAbilities_MultiplosCombates_DeterminacaoHumanaPermaneceConsumida()
    {
        // Simula vencer um combate e iniciar outros: Determinação Humana usada NÃO volta
        var state = new CombatState();
        state.AbilityUsesRemaining["Determinação Humana"] = 1; // consumida no combate 1

        state.ResetCombatAbilities(); // início combate 2
        state.ResetCombatAbilities(); // início combate 3

        Assert.True(state.AbilityUsesRemaining.ContainsKey("Determinação Humana"));
        Assert.Equal(1, state.AbilityUsesRemaining["Determinação Humana"]);
    }

    [Fact]
    public void RestLong_RemoveDeterminacaoHumana()
    {
        // Descanso longo reseta TUDO, incluindo Determinação Humana (ResetOn.LongRest)
        var state = new CombatState();
        state.AbilityUsesRemaining["Determinação Humana"] = 1;
        state.AbilityUsesRemaining["Golpe Poderoso"] = 1;
        var character = new CharacterData { Vigor = 2 };

        RulesEngine.RestLong(state, character);

        Assert.Empty(state.AbilityUsesRemaining);
        Assert.Equal(3, state.SimpleSpellsRemaining);
        Assert.Equal(1, state.StrongSpellsRemaining);
    }
}
