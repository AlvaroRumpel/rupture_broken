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

    /// <summary>Emitido quando uma habilidade é usada (contador decrementado). payload: nome da habilidade.</summary>
    public const string AbilityUsed = "AbilityUsed";

    /// <summary>Emitido quando uma habilidade é ativada (buff marcado ou modo mira iniciado). payload: nome + buffPending.</summary>
    public const string AbilityActivated = "AbilityActivated";

    /// <summary>Emitido no Initialize após ResetCombatAbilities — HUD atualiza todos os botões de habilidade.</summary>
    public const string AbilityReset = "AbilityReset";

    /// <summary>Emitido quando a janela reativa abre (Reflexo Élfico / Corpo de Pedra). payload: roll d20 do inimigo + isHit.</summary>
    public const string ReactionWindowOpened = "ReactionWindowOpened";

    /// <summary>Emitido pelos botões de reação do HUD para destravar o await em StartEnemyTurn.</summary>
    public const string ReactionWindowClosed = "ReactionWindowClosed";

    /// <summary>Emitido quando o HP de um inimigo individual muda (multi-inimigo). payload: índice, hp atual, hp máximo.</summary>
    public const string EnemyHpChanged = "EnemyHpChanged";
}
