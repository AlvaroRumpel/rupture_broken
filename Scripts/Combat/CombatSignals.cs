namespace RuptureBroken.Combat;

/// <summary>
/// Nomes canônicos dos eventos de combate emitidos pelo CombatManager (Plan 02)
/// e consumidos pelo CombatHUD (Plan 03).
/// Mantém Plans 02 e 03 desacoplados — ambos referenciam estas constantes em vez de strings literais.
/// </summary>
public static class CombatSignals
{
    /// <summary>Emitido ao iniciar turno do jogador — HUD exibe botões de ação. (D-02)</summary>
    public const string PlayerTurnStarted = "PlayerTurnStarted";

    /// <summary>Emitido ao iniciar turno do inimigo — HUD oculta botões de ação. (D-02)</summary>
    public const string EnemyTurnStarted = "EnemyTurnStarted";

    /// <summary>Emitido ao alterar HP do jogador ou inimigo — HUD atualiza barras. (D-03)</summary>
    public const string HpChanged = "HpChanged";

    /// <summary>Emitido após rolar iniciativa — HUD popula lista de ordem de turno. (D-03)</summary>
    public const string InitiativeRolled = "InitiativeRolled";

    /// <summary>Emitido ao encerrar o combate; payload bool playerWon — HUD exibe popup de vitória/derrota. (D-16, D-17)</summary>
    public const string CombatEnded = "CombatEnded";
}
