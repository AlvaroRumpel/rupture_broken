namespace RuptureBroken.Abilities;

public class ElvenReflexes : IRacialPower
{
    public string Name => "Reflexo Élfico";
    public string Description => "Força inimigo a rerolar ataque contra o elfo";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 1;
}
