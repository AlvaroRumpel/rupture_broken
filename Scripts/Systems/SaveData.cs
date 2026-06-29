namespace RuptureBroken.Systems;

/// <summary>
/// DTO serializável (record) com todos os campos do save por slot.
/// Não referencia tipos Godot — compila no projeto de testes puro (xUnit).
/// </summary>
public record SaveData(
    string CharacterName,
    string RaceName,
    string ClassName,
    int Forca,
    int Agilidade,
    int Intelecto,
    int Presenca,
    int Vigor,
    string[] Skills,
    int CurrentHp,
    string[] DefeatedEnemyIds,
    float PlayerX,
    float PlayerY);
