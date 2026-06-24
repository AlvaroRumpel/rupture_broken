namespace RuptureBroken.Abilities;

public class HumanDetermination : IRacialPower
{
    public string Name => "Determinação Humana";
    public string Description => "+2 em qualquer teste (1x/descanso longo)";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.LongRest;
    public int MaxUses => 1;
}
