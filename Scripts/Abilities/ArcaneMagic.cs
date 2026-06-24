namespace RuptureBroken.Abilities;

public class ArcaneMagic : IClassAbility
{
    public string Name => "Magia Arcana";
    public string Description => "3 magias simples + 1 magia forte por descanso longo";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.LongRest;
    public int MaxUses => 1;
}
