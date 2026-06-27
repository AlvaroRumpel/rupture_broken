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
}
