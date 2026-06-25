using RuptureBroken.Combat;
using Xunit;

namespace RuptureBroken.Tests.Combat;

public class TurnStateTests
{
    [Fact]
    public void MovementBudget_IgualAgilidadeMais2()
    {
        // MovementBudget é setado pelo consumidor (CombatManager) com agiMod + 2
        var state = new TurnState { MovementBudget = 3 + 2 };  // agiMod=3
        Assert.Equal(5, state.MovementBudget);
    }

    [Fact]
    public void BeginPlayerTurn_ReseteaMovementUsedParaZero_EFaseMoving()
    {
        var state = new TurnState
        {
            Phase = TurnPhase.EnemyTurn,
            MovementBudget = 4,
            MovementUsed = 3
        };
        state.BeginPlayerTurn();
        Assert.Equal(0, state.MovementUsed);
        Assert.Equal(TurnPhase.Moving, state.Phase);
    }

    [Fact]
    public void CanMove_FalsoQuandoBudgetEsgotado()
    {
        var state = new TurnState
        {
            Phase = TurnPhase.Moving,
            MovementBudget = 3,
            MovementUsed = 3
        };
        Assert.False(state.CanMove);
    }

    [Fact]
    public void CanAct_VerdadeiroEmMovingOuActing()
    {
        var stateMoving = new TurnState { Phase = TurnPhase.Moving };
        var stateActing = new TurnState { Phase = TurnPhase.Acting };
        var stateEnemy = new TurnState { Phase = TurnPhase.EnemyTurn };

        Assert.True(stateMoving.CanAct);
        Assert.True(stateActing.CanAct);
        Assert.False(stateEnemy.CanAct);
    }
}
