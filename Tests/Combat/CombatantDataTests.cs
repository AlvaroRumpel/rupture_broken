using RuptureBroken.Combat;
using System.Collections.Generic;
using Xunit;

namespace RuptureBroken.Tests.Combat;

public class CombatantDataTests
{
    // --- Sort: ordenação descendente por roll ---

    [Fact]
    public void Sort_DescendingByRoll()
    {
        // player roll 5, e0 roll 20 → e0 primeiro, player depois
        var order = new List<CombatantData>
        {
            new(IsPlayer: true,  InitiativeRoll: 5,  EnemyIndex: -1),
            new(IsPlayer: false, InitiativeRoll: 20, EnemyIndex: 0),
        };

        TurnOrdering.Sort(order);

        Assert.False(order[0].IsPlayer);  // e0 (roll 20) fica primeiro
        Assert.True(order[1].IsPlayer);   // player (roll 5) fica depois
    }

    [Fact]
    public void Sort_PlayerWinsTieWithEnemy()
    {
        // player=10, e0=10 → player primeiro (D-07)
        var order = new List<CombatantData>
        {
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 0),
            new(IsPlayer: true,  InitiativeRoll: 10, EnemyIndex: -1),
        };

        TurnOrdering.Sort(order);

        Assert.True(order[0].IsPlayer);   // player sobe em empate
        Assert.False(order[1].IsPlayer);
    }

    [Fact]
    public void Sort_EnemiesTiedSortedByIndex()
    {
        // e0=10, e1=10, e2=10 (sem player) → ordem EnemyIndex 0,1,2 (D-07)
        var order = new List<CombatantData>
        {
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 2),
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 0),
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 1),
        };

        TurnOrdering.Sort(order);

        Assert.Equal(0, order[0].EnemyIndex);
        Assert.Equal(1, order[1].EnemyIndex);
        Assert.Equal(2, order[2].EnemyIndex);
    }

    [Fact]
    public void Sort_MixedExample()
    {
        // player=10, e0=10, e1=15, e2=10
        // Esperado: e1(15), player(10), e0(10), e2(10)
        var order = new List<CombatantData>
        {
            new(IsPlayer: true,  InitiativeRoll: 10, EnemyIndex: -1),
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 0),
            new(IsPlayer: false, InitiativeRoll: 15, EnemyIndex: 1),
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 2),
        };

        TurnOrdering.Sort(order);

        Assert.Equal(1,    order[0].EnemyIndex);  // e1 com roll 15
        Assert.True(order[1].IsPlayer);            // player em segundo (empate 10, D-07)
        Assert.Equal(0,    order[2].EnemyIndex);  // e0
        Assert.Equal(2,    order[3].EnemyIndex);  // e2
    }

    // --- RemoveAtAdjustingCursor ---

    [Fact]
    public void RemoveBeforeCursor_DecrementsCursor()
    {
        // cursor=2, remove idx 1 → retorna 1
        var order = BuildFiveEntryList();
        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 1, cursorIdx: 2);
        Assert.Equal(1, newCursor);
        Assert.Equal(4, order.Count);
    }

    [Fact]
    public void RemoveAtCursor_DecrementsCursor()
    {
        // cursor=2, remove idx 2 → retorna 1
        var order = BuildFiveEntryList();
        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 2, cursorIdx: 2);
        Assert.Equal(1, newCursor);
        Assert.Equal(4, order.Count);
    }

    [Fact]
    public void RemoveAfterCursor_KeepsCursor()
    {
        // cursor=1, remove idx 3 → retorna 1 inalterado
        var order = BuildFiveEntryList();
        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 3, cursorIdx: 1);
        Assert.Equal(1, newCursor);
        Assert.Equal(4, order.Count);
    }

    [Fact]
    public void RemoveAtZeroCursorZero_ClampsToZero()
    {
        // cursor=0, remove idx 0 → retorna 0 (não fica negativo)
        var order = BuildFiveEntryList();
        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 0, cursorIdx: 0);
        Assert.Equal(0, newCursor);
        Assert.Equal(4, order.Count);
    }

    // --- Helpers ---

    private static List<CombatantData> BuildFiveEntryList() => new()
    {
        new(IsPlayer: true,  InitiativeRoll: 15, EnemyIndex: -1),
        new(IsPlayer: false, InitiativeRoll: 12, EnemyIndex: 0),
        new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 1),
        new(IsPlayer: false, InitiativeRoll: 8,  EnemyIndex: 2),
        new(IsPlayer: false, InitiativeRoll: 5,  EnemyIndex: 3),
    };
}
