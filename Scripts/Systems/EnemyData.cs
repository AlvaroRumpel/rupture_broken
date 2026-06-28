namespace RuptureBroken.Systems;

/// <summary>
/// Tier de dificuldade do inimigo conforme sistema Guri (D-12 a D-15).
/// Fraco = 1d4 / Médio = 1d6 / Forte = 1d8 / Chefe = 1d8+.
/// </summary>
public enum EnemyTier { Fraco, Medio, Forte, Chefe }

/// <summary>
/// POCO de dados de inimigo — sem dependência da engine Godot. Testável em xUnit puro.
/// Stats conforme sistema Guri: Fraco = Def 10, HP 5, 1d4 dano.
/// </summary>
public class EnemyData
{
    public string Name      { get; init; } = "";
    public int    Def       { get; init; }
    public int    MaxHp     { get; init; }
    public int    DamageDie { get; init; }

    // Fábricas dos tipos de inimigo Guri. Propriedade => nova instância a cada acesso.

    public static EnemyData Fraco => new()
    {
        Name      = "Inimigo Fraco",
        Def       = 10,
        MaxHp     = 5,
        DamageDie = 4
    };

    public static EnemyData Medio => new()
    {
        Name      = "Inimigo Médio",
        Def       = 12,
        MaxHp     = 10,
        DamageDie = 6
    };

    public static EnemyData Forte => new()
    {
        Name      = "Inimigo Forte",
        Def       = 14,
        MaxHp     = 16,
        DamageDie = 8
    };

    public static EnemyData Chefe => new()
    {
        Name      = "Chefe",
        Def       = 16,
        MaxHp     = 22,
        DamageDie = 8
    };

    /// <summary>Despacha a fábrica correta pelo tier (D-12 a D-15).</summary>
    public static EnemyData ForTier(EnemyTier tier) => tier switch
    {
        EnemyTier.Fraco => Fraco,
        EnemyTier.Medio => Medio,
        EnemyTier.Forte => Forte,
        EnemyTier.Chefe => Chefe,
        _               => Fraco
    };
}
