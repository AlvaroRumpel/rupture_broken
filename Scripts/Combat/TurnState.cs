namespace RuptureBroken.Combat;

/// <summary>
/// Fases possíveis do turno de combate (D-05, D-02).
/// </summary>
public enum TurnPhase { Moving, Acting, EnemyTurn, Victory, Defeat }

/// <summary>
/// Estado mutável de um turno: fase atual, budget de movimento, HP do inimigo.
/// POCO puro — sem dependência Godot. O CombatManager (Plan 02) detém esta instância.
/// </summary>
public class TurnState
{
    public TurnPhase Phase { get; set; } = TurnPhase.Moving;

    /// <summary>Verdadeiro quando o jogador tem iniciativa maior que o inimigo.</summary>
    public bool PlayerGoesFirst { get; set; }

    /// <summary>
    /// Tiles disponíveis por turno = Agilidade + 2 (D-05).
    /// Setado pelo CombatManager ao iniciar o combate com o agiMod do personagem.
    /// </summary>
    public int MovementBudget { get; set; }

    /// <summary>Tiles já percorridos neste turno do jogador.</summary>
    public int MovementUsed { get; set; }

    /// <summary>HP atual do inimigo — espelho de CombatState.EnemyCurrentHp para conveniência do TurnSystem.</summary>
    public int EnemyCurrentHp { get; set; }

    /// <summary>Estado de vantagem/desvantagem do jogador neste turno (DICE-02). None em Phase 5.</summary>
    public CombatantAdvantage PlayerAdvantage { get; set; } = CombatantAdvantage.None;

    /// <summary>Estado de vantagem/desvantagem do inimigo neste turno (DICE-02). None em Phase 5.</summary>
    public CombatantAdvantage EnemyAdvantage { get; set; } = CombatantAdvantage.None;

    /// <summary>O jogador pode mover se ainda está na fase Moving e não esgotou o budget.</summary>
    public bool CanMove => Phase == TurnPhase.Moving && MovementUsed < MovementBudget;

    /// <summary>O jogador pode agir (atacar/usar habilidade) em Moving ou Acting. (D-02)</summary>
    public bool CanAct => Phase is TurnPhase.Moving or TurnPhase.Acting;

    /// <summary>Verdadeiro após o jogador usar sua ação (ataque ou descanso curto) neste turno.</summary>
    public bool HasActed { get; set; }

    /// <summary>
    /// Inicia o turno do jogador: zera MovementUsed e retorna à fase Moving. (Pitfall 2)
    /// </summary>
    public void BeginPlayerTurn()
    {
        MovementUsed = 0;
        HasActed     = false;
        Phase        = TurnPhase.Moving;
    }
}
