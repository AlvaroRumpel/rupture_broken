using System.Collections.Generic;
using System.Linq;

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
    /// Chaves de AbilityUsesRemaining cujo poder é ResetOn.LongRest.
    /// Estas NÃO são limpas por combate — só pelo descanso longo (RulesEngine.RestLong).
    /// Atualmente apenas Determinação Humana (RACE-01, HumanDetermination.cs => ResetOn.LongRest).
    /// </summary>
    private static readonly HashSet<string> LongRestAbilityKeys = new()
    {
        "Determinação Humana"
    };

    /// <summary>
    /// Reseta poderes ResetOn.Combat: remove de AbilityUsesRemaining apenas as chaves
    /// que NÃO são ResetOn.LongRest. Preserva Determinação Humana (RACE-01, 1x/descanso longo)
    /// entre combates — chamado por CombatManager.Initialize() a cada combate.
    /// Contadores de magia (SimpleSpellsRemaining, StrongSpellsRemaining) são ResetOn.LongRest
    /// e não vivem neste dicionário — não tocados aqui. (D-15, fix RACE-01)
    /// </summary>
    public void ResetCombatAbilities()
    {
        var combatKeys = AbilityUsesRemaining.Keys
            .Where(k => !LongRestAbilityKeys.Contains(k))
            .ToList();
        foreach (var key in combatKeys)
            AbilityUsesRemaining.Remove(key);
    }
}
