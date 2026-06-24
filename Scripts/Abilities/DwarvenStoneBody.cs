namespace RuptureBroken.Abilities;

public class DwarvenStoneBody : IRacialPower
{
    public string Name => "Corpo de Pedra";
    public string Description => "Reduz dano recebido em 1d4+1";
    public PowerTrigger Trigger => PowerTrigger.OnActivation;
    public ResetOn ResetOn => ResetOn.Combat;
    public int MaxUses => 1;
}
