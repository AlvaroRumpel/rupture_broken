namespace RuptureBroken.Systems;

public class DiceRoller
{
    private readonly System.Random _rng;

    public DiceRoller(int? seed = null)
    {
        _rng = seed.HasValue ? new System.Random(seed.Value) : new System.Random();
    }

    public int Roll(int sides)
    {
        if (sides < 1)
            throw new System.ArgumentException("sides deve ser >= 1", nameof(sides));
        return _rng.Next(1, sides + 1);
    }

    public int RollD4()  => Roll(4);
    public int RollD6()  => Roll(6);
    public int RollD8()  => Roll(8);
    public int RollD10() => Roll(10);
    public int RollD20() => Roll(20);

    /// <summary>Vantagem: 2d20, usa o maior.</summary>
    public int RollWithAdvantage()
    {
        int a = RollD20(), b = RollD20();
        return System.Math.Max(a, b);
    }

    /// <summary>Desvantagem: 2d20, usa o menor.</summary>
    public int RollWithDisadvantage()
    {
        int a = RollD20(), b = RollD20();
        return System.Math.Min(a, b);
    }
}
