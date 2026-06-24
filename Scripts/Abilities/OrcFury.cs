namespace RuptureBroken.Abilities;

public class OrcFury : IRacialPower
{
    public string Name => "Fúria Orc";
    public string Description => "+1d4 dano em ataque corpo a corpo";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 1;
}
