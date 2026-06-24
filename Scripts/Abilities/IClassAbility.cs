namespace RuptureBroken.Abilities;

public interface IClassAbility
{
    string Name { get; }
    string Description { get; }
    PowerTrigger Trigger { get; }
    ResetOn ResetOn { get; }
    int MaxUses { get; }
}
