using RuptureBroken.Systems;

namespace RuptureBroken.Abilities;

/// <summary>
/// Cálculos POCO puros das 8 habilidades do sistema Guri (CLASS-01..04, RACE-01..04).
/// Recebe DiceRoller como parâmetro — sem estado interno, totalmente testável.
/// </summary>
public static class AbilityResolver
{
    /// <summary>
    /// CLASS-01 Golpe Poderoso (+3 fixo) e RACE-04 Fúria Orc (+1d4):
    /// bônus de dano corpo a corpo. flatBonus e bonusDie são aditivos.
    /// Para Golpe Poderoso: flatBonus=3, bonusDie=0.
    /// Para Fúria Orc: flatBonus=0, bonusDie=4.
    /// </summary>
    public static int ResolveMeleeDamageBonus(DiceRoller dice, int flatBonus, int bonusDie)
        => flatBonus + (bonusDie > 0 ? dice.Roll(bonusDie) : 0);

    /// <summary>
    /// RACE-03 Corpo de Pedra: reduz dano recebido em 1d4+1.
    /// Consumidor aplica Math.Max(0, dano - reducao) para evitar cura acidental.
    /// </summary>
    public static int ResolveStoneBodyReduction(DiceRoller dice) => dice.Roll(4) + 1;

    /// <summary>
    /// CLASS-04 Cura Sagrada: cura 1d6 + modificador de Presença (1x/combate).
    /// presencaMod vem de RulesEngine.GetAttributeModifier(c, AttributeType.Presenca).
    /// </summary>
    public static int ResolveHolyHeal(DiceRoller dice, int presencaMod) => dice.Roll(6) + presencaMod;

    /// <summary>
    /// CLASS-03 Magia Simples: 1d6 de dano mágico (sem verificação de adjacência).
    /// </summary>
    public static int ResolveSimpleSpell(DiceRoller dice) => dice.Roll(6);

    /// <summary>
    /// CLASS-03 Magia Forte: 2d8 de dano mágico (sem verificação de adjacência).
    /// </summary>
    public static int ResolveStrongSpell(DiceRoller dice) => dice.Roll(8) + dice.Roll(8);

    /// <summary>
    /// CLASS-02 Ataque Oportunista: +4 dano fixo no primeiro ataque do combate,
    /// quando o ladino age primeiro (D-08). Sem rolagem.
    /// </summary>
    public static int ResolveOpportunist() => 4;
}
