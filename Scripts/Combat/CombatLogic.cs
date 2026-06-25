using RuptureBroken.Systems;

namespace RuptureBroken.Combat;

/// <summary>
/// Lógica pura de combate Guri (POCO — sem dependência Godot).
/// Recebe DiceRoller via construtor para resultados determinísticos em testes.
/// </summary>
public class CombatLogic
{
    private readonly DiceRoller _dice;

    public CombatLogic(DiceRoller dice) => _dice = dice;

    /// <summary>
    /// Resolve um ataque conforme regras Guri: 1d20 + attackMod vs defense.
    /// Natural 20 = crítico (dano dobrado). Natural 1 = fumble (auto-dano 1d4). (D-10, D-15, COMBAT-01)
    /// </summary>
    public AttackResult ResolveAttack(int attackMod, int defense, int damageDie)
    {
        int roll = _dice.Roll(20);
        bool isCrit = roll == 20;
        bool isFumble = roll == 1;
        bool isHit = isCrit || (!isFumble && (roll + attackMod) >= defense);
        int damage = 0;
        if (isFumble)
            damage = _dice.Roll(4);                              // auto-dano 1d4 (D-15)
        else if (isHit)
            damage = _dice.Roll(damageDie) * (isCrit ? 2 : 1); // dobrado em crítico (COMBAT-02)
        return new AttackResult(roll, isHit, isCrit, isFumble, damage);
    }

    /// <summary>
    /// Rola iniciativa: 1d20 + agilityMod (COMBAT-01, D-10).
    /// Empate favorece o jogador — resolvido pelo consumidor comparando valores.
    /// </summary>
    public int RollInitiative(int agilityMod) => _dice.Roll(20) + agilityMod;

    /// <summary>
    /// Descanso curto: recupera 1d6 HP (REST-01, D-18).
    /// </summary>
    public int RestShort() => _dice.Roll(6);
}

/// <summary>
/// Resultado imutável de uma resolução de ataque.
/// </summary>
public record AttackResult(int Roll, bool IsHit, bool IsCrit, bool IsFumble, int Damage);
