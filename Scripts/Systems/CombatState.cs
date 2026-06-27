using System.Collections.Generic;

namespace RuptureBroken.Systems;

public class CombatState
{
    public int CurrentHp { get; set; }
    public int SimpleSpellsRemaining { get; set; } = 3;   // Magia Arcana (D-14)
    public int StrongSpellsRemaining { get; set; } = 1;   // Magia Arcana (D-14)
    public Dictionary<string, int> AbilityUsesRemaining { get; set; } = new();  // nome-do-poder -> usos (D-13)

    // --- Expandido em Phase 05 Plan 01 ---
    /// <summary>HP atual do inimigo em combate. Clampado pelo consumidor em [0, maxHp]. (T-05-01)</summary>
    public int EnemyCurrentHp { get; set; }

    /// <summary>Verdadeiro enquanto o combate está ativo (iniciado pelo CombatManager). (D-01)</summary>
    public bool IsInCombat { get; set; }

    /// <summary>
    /// Reseta poderes ResetOn.Combat: limpa AbilityUsesRemaining.
    /// Contadores de magia (SimpleSpellsRemaining, StrongSpellsRemaining) são ResetOn.LongRest — não tocados aqui. (D-15)
    /// </summary>
    public void ResetCombatAbilities() => AbilityUsesRemaining.Clear();
}
