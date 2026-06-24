namespace RuptureBroken.Character;

/// <summary>
/// Mapeamento raça → RGB normalizado (0..1). Sem dependência da engine Godot.
/// Testável em xUnit puro. Plan 02 (PlayerController) converte a tupla em Godot.Color.
/// </summary>
public static class PlayerColorMapper
{
    /// <summary>
    /// Retorna RGB normalizado (0..1). Fallback azul para raça nula/desconhecida (D-11).
    /// Nomes de raça devem bater exatamente com RaceData.Name (incluindo acento em "Anão").
    /// </summary>
    public static (float R, float G, float B) ColorFor(string? raceName) => raceName switch
    {
        "Humano" => (0.9f, 0.85f, 0.7f),  // bege
        "Elfo"   => (0.4f, 0.9f,  0.4f),  // verde
        "Anão"   => (0.6f, 0.4f,  0.2f),  // marrom
        "Orc"    => (0.3f, 0.7f,  0.3f),  // verde escuro
        _        => (0.2f, 0.6f,  1.0f)   // azul (fallback)
    };
}
