namespace RuptureBroken.Systems;

/// <summary>
/// POCO de dados de inimigo — sem dependência da engine Godot. Testável em xUnit puro.
/// Stats conforme sistema Guri: Fraco = Def 10, HP 5, 1d4 dano.
/// </summary>
public class EnemyData
{
    public string Name     { get; init; } = "";
    public int    Def      { get; init; }
    public int    MaxHp    { get; init; }
    public int    DamageDie { get; init; }

    // Fábricas dos tipos de inimigo Guri. Propriedade => nova instância a cada acesso.
    public static EnemyData Fraco => new()
    {
        Name      = "Inimigo Fraco",
        Def       = 10,
        MaxHp     = 5,
        DamageDie = 4
    };
}
