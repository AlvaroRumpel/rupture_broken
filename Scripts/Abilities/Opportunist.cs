namespace RuptureBroken.Abilities;

/// <summary>
/// Ataque Oportunista do Ladino. MaxUses = 0 significa ilimitado/condicional.
/// A condicao de ativacao (alvo distraido/surpreso) e avaliada na Phase 5 (CombatManager).
/// </summary>
public class Opportunist : IClassAbility
{
    public string Name => "Ataque Oportunista";
    public string Description => "+4 dano se alvo distraído ou surpreso";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 0;
}
