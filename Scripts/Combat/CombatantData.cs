namespace RuptureBroken.Combat;

/// <summary>
/// POCO de um combatente na ordem de iniciativa. EnemyIndex referencia a posição
/// na lista de inimigos do CombatManager; -1 = jogador. Mantém-se livre de Godot
/// para testabilidade (Pitfall 2: índice de turno desalinhado após remoção).
/// </summary>
public record CombatantData(bool IsPlayer, int InitiativeRoll, int EnemyIndex);

/// <summary>
/// Lógica auxiliar para combate multi-inimigo (Plan 03).
/// Métodos estáticos puros sem dependência Godot — testáveis via xUnit.
/// </summary>
public static class MultiEnemyLogic
{
    /// <summary>
    /// Retorna true somente quando TODOS os inimigos têm HP &lt;= 0 (D-09).
    /// Usado pelo CombatManager para verificar vitória coletiva.
    /// </summary>
    public static bool AllEnemiesDead(System.Collections.Generic.IEnumerable<int> enemyHps)
    {
        foreach (var hp in enemyHps)
            if (hp > 0) return false;
        return true;
    }
}

public static class TurnOrdering
{
    /// <summary>Ordena DESC por roll; empate: jogador antes de inimigo (D-07); inimigos por EnemyIndex ASC.</summary>
    public static void Sort(System.Collections.Generic.List<CombatantData> order)
    {
        order.Sort((a, b) =>
        {
            if (b.InitiativeRoll != a.InitiativeRoll) return b.InitiativeRoll - a.InitiativeRoll;
            if (a.IsPlayer) return -1;          // jogador sobe (D-07)
            if (b.IsPlayer) return 1;
            return a.EnemyIndex - b.EnemyIndex;  // inimigos por index ASC (D-07)
        });
    }

    /// <summary>Remove o item em removeIdx e retorna o novo cursor ajustado (Pitfall 2).</summary>
    public static int RemoveAtAdjustingCursor(
        System.Collections.Generic.List<CombatantData> order, int removeIdx, int cursorIdx)
    {
        order.RemoveAt(removeIdx);
        if (removeIdx <= cursorIdx) return System.Math.Max(0, cursorIdx - 1);
        return cursorIdx;
    }
}
