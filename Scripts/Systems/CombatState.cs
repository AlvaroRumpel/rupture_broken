using System.Collections.Generic;

namespace RuptureBroken.Systems;

public class CombatState
{
    public int CurrentHp { get; set; }
    public int SimpleSpellsRemaining { get; set; } = 3;   // Magia Arcana (D-14)
    public int StrongSpellsRemaining { get; set; } = 1;   // Magia Arcana (D-14)
    public Dictionary<string, int> AbilityUsesRemaining { get; set; } = new();  // nome-do-poder -> usos (D-13)
}
