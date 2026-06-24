using RuptureBroken.Abilities;

namespace RuptureBroken.Character;

public class RaceData
{
    public string Name { get; init; } = "";
    public IRacialPower Power { get; init; } = null!;

    // Fábricas das 4 raças oficiais Guri (D-04). Poderes vêm do namespace Abilities.
    public static RaceData Humano => new() { Name = "Humano", Power = new HumanDetermination() };
    public static RaceData Elfo   => new() { Name = "Elfo",   Power = new ElvenReflexes() };
    public static RaceData Anao   => new() { Name = "Anão",   Power = new DwarvenStoneBody() };
    public static RaceData Orc    => new() { Name = "Orc",    Power = new OrcFury() };
}
