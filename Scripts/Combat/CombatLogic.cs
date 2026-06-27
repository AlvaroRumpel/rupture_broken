using RuptureBroken.Systems;

namespace RuptureBroken.Combat;

/// <summary>
/// Estado de vantagem/desvantagem de um combatente (DICE-02).
/// None = 1d20; Advantage = 2d20 usa melhor; Disadvantage = 2d20 usa pior.
/// Vantagem + Desvantagem simultâneos = cancela (ResolveAdvantage).
/// </summary>
public enum CombatantAdvantage { None, Advantage, Disadvantage }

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
    /// Overload sem vantagem/desvantagem — mantido por compatibilidade com testes existentes.
    /// </summary>
    public AttackResult ResolveAttack(int attackMod, int defense, int damageDie)
        => ResolveAttack(attackMod, defense, damageDie, CombatantAdvantage.None);

    /// <summary>
    /// Resolve um ataque aplicando vantagem ou desvantagem (DICE-02).
    /// None = 1d20; Advantage = 2d20 melhor; Disadvantage = 2d20 pior.
    /// </summary>
    public AttackResult ResolveAttack(int attackMod, int defense, int damageDie, CombatantAdvantage advantage)
        => ResolveAttack(attackMod, defense, damageDie, advantage, rollBonus: 0, damageBonus: 0);

    /// <summary>
    /// Resolve um ataque com bônus adicionais no roll d20 e no dano (RACE-01, CLASS-01, RACE-04).
    /// rollBonus soma ao d20 antes de comparar com Defesa (ex: Determinação Humana +2).
    /// damageBonus soma ao dano base, incluído no multiplicador de crítico (ex: Golpe Poderoso +3).
    /// rollBonus NÃO afeta detecção de crítico (nat20) nem fumble (nat1).
    /// </summary>
    public AttackResult ResolveAttack(int attackMod, int defense, int damageDie,
        CombatantAdvantage advantage, int rollBonus, int damageBonus)
    {
        int roll = advantage switch
        {
            CombatantAdvantage.Advantage    => _dice.RollWithAdvantage(),
            CombatantAdvantage.Disadvantage => _dice.RollWithDisadvantage(),
            _                               => _dice.Roll(20),
        };
        bool isCrit   = roll == 20;
        bool isFumble = roll == 1;
        bool isHit    = isCrit || (!isFumble && (roll + attackMod + rollBonus) >= defense);
        int damage = 0;
        if (isFumble)
            damage = _dice.Roll(4);                                          // auto-dano 1d4 (D-15)
        else if (isHit)
            damage = (_dice.Roll(damageDie) + damageBonus) * (isCrit ? 2 : 1); // bônus incluído no dobro em crítico
        return new AttackResult(roll, isHit, isCrit, isFumble, damage);
    }

    /// <summary>
    /// Resolve o estado final de vantagem/desvantagem: se ambos ativos, cancela (DICE-02).
    /// </summary>
    public static CombatantAdvantage ResolveAdvantage(bool hasAdvantage, bool hasDisadvantage)
    {
        if (hasAdvantage == hasDisadvantage) return CombatantAdvantage.None;
        return hasAdvantage ? CombatantAdvantage.Advantage : CombatantAdvantage.Disadvantage;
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
