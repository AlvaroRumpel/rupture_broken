namespace RuptureBroken.Abilities;

public class HolyHeal : IClassAbility
{
    public string Name => "Cura Sagrada";
    public string Description => "1d6+Presença de cura para aliado (1x/combate)";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 1;
}
