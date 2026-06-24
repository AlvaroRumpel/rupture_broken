namespace RuptureBroken.Abilities;

public interface IRacialPower
{
    string Name { get; }
    string Description { get; }
    PowerTrigger Trigger { get; }
    ResetOn ResetOn { get; }
    int MaxUses { get; }
}
