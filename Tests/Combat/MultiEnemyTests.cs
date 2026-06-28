using RuptureBroken.Combat;
using System.Collections.Generic;
using Xunit;

namespace RuptureBroken.Tests.Combat;

/// <summary>
/// Testes POCO de lógica multi-inimigo: iniciativa, condição de vitória coletiva
/// e remoção de inimigo morto sem desalinhar o cursor de turno (D-06, D-07, D-09).
/// Nenhuma dependência Godot — executa via dotnet test.
/// </summary>
public class MultiEnemyTests
{
    // -----------------------------------------------------------------------
    // Iniciativa com 4 combatentes
    // -----------------------------------------------------------------------

    [Fact]
    public void Initiative_FourCombatants_OrderedByRollDesc()
    {
        // Rolls: player=12, e0=18, e1=5, e2=12
        // e0(18) > player(12) = e2(12) > e1(5)
        // Empate player vs e2 (roll=12): player ganha (D-07)
        // Resultado esperado: e0, player, e2, e1
        var order = new List<CombatantData>
        {
            new(IsPlayer: true,  InitiativeRoll: 12, EnemyIndex: -1),
            new(IsPlayer: false, InitiativeRoll: 18, EnemyIndex: 0),
            new(IsPlayer: false, InitiativeRoll: 5,  EnemyIndex: 1),
            new(IsPlayer: false, InitiativeRoll: 12, EnemyIndex: 2),
        };

        TurnOrdering.Sort(order);

        Assert.False(order[0].IsPlayer);   // e0 (roll 18)
        Assert.Equal(0, order[0].EnemyIndex);
        Assert.True(order[1].IsPlayer);    // player (empate 12, D-07)
        Assert.False(order[2].IsPlayer);   // e2 (empate 12, mas inimigo)
        Assert.Equal(2, order[2].EnemyIndex);
        Assert.False(order[3].IsPlayer);   // e1 (roll 5)
        Assert.Equal(1, order[3].EnemyIndex);
    }

    [Fact]
    public void Initiative_PlayerWinsTie()
    {
        // player=10, e0=10 → player índice 0 (D-07)
        var order = new List<CombatantData>
        {
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 0),
            new(IsPlayer: true,  InitiativeRoll: 10, EnemyIndex: -1),
        };

        TurnOrdering.Sort(order);

        Assert.True(order[0].IsPlayer);
        Assert.False(order[1].IsPlayer);
    }

    // -----------------------------------------------------------------------
    // AllEnemiesDead
    // -----------------------------------------------------------------------

    [Fact]
    public void AllEnemiesDead_AllZero_True()
    {
        Assert.True(MultiEnemyLogic.AllEnemiesDead(new[] { 0, 0, 0 }));
    }

    [Fact]
    public void AllEnemiesDead_OneAlive_False()
    {
        Assert.False(MultiEnemyLogic.AllEnemiesDead(new[] { 0, 3, 0 }));
    }

    [Fact]
    public void AllEnemiesDead_AllPositive_False()
    {
        Assert.False(MultiEnemyLogic.AllEnemiesDead(new[] { 5, 10, 16 }));
    }

    [Fact]
    public void AllEnemiesDead_EmptyList_True()
    {
        // Sem inimigos = todos mortos (degenerate case)
        Assert.True(MultiEnemyLogic.AllEnemiesDead(System.Array.Empty<int>()));
    }

    // -----------------------------------------------------------------------
    // Remoção de inimigo do meio da ordem — cursor estável (Pitfall 2)
    // -----------------------------------------------------------------------

    [Fact]
    public void Removal_MiddleEnemy_CursorStable()
    {
        // Lista de 4: player, e0, e1, e2 — cursor=2 (e1 está agindo), remover e0 (idx=1)
        // Após remoção: [player, e1, e2]; cursor passa de 2 para 1 (e1, item correto)
        var order = new List<CombatantData>
        {
            new(IsPlayer: true,  InitiativeRoll: 15, EnemyIndex: -1),
            new(IsPlayer: false, InitiativeRoll: 12, EnemyIndex: 0),
            new(IsPlayer: false, InitiativeRoll: 10, EnemyIndex: 1),
            new(IsPlayer: false, InitiativeRoll: 8,  EnemyIndex: 2),
        };

        int cursorIdx = 2; // apontava para e1
        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 1, cursorIdx: cursorIdx);

        Assert.Equal(1, newCursor);              // cursor ajustado
        Assert.Equal(3, order.Count);            // lista encolheu
        Assert.Equal(1, order[newCursor].EnemyIndex); // item em novo cursor é e1 (EnemyIndex=1)
    }

    [Fact]
    public void Removal_LastEnemy_CursorWraps()
    {
        // Lista: player, e0, e1 — cursor=2 (e1), remover e1 (idx=2)
        // Após remoção: [player, e0]; cursor = max(0, 2-1) = 1
        var order = new List<CombatantData>
        {
            new(IsPlayer: true,  InitiativeRoll: 15, EnemyIndex: -1),
            new(IsPlayer: false, InitiativeRoll: 12, EnemyIndex: 0),
            new(IsPlayer: false, InitiativeRoll: 8,  EnemyIndex: 1),
        };

        int newCursor = TurnOrdering.RemoveAtAdjustingCursor(order, removeIdx: 2, cursorIdx: 2);

        Assert.Equal(1, newCursor);
        Assert.Equal(2, order.Count);
    }
}
