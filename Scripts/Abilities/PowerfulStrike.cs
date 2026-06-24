namespace RuptureBroken.Abilities;

public class PowerfulStrike : IClassAbility
{
    public string Name => "Golpe Poderoso";
    public string Description => "+3 dano corpo a corpo ao acertar (1x/combate)";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 1;
}
