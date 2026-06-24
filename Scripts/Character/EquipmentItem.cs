namespace RuptureBroken.Character;

public class EquipmentItem
{
    public string Name { get; set; } = "";
    public int DefenseBonus { get; set; }
    public int DamageDie { get; set; }   // 4=d4, 6=d6, 8=d8; 0 quando não-aplicável
}
