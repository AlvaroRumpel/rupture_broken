using Godot;

namespace RuptureBroken.Character;

[GlobalClass]
public partial class CharacterResource : Resource
{
    [Export] public string CharacterName { get; set; } = "";
    [Export] public int Forca { get; set; }
    [Export] public int Agilidade { get; set; }
    [Export] public int Intelecto { get; set; }
    [Export] public int Presenca { get; set; }
    [Export] public int Vigor { get; set; }
    [Export] public string RaceName { get; set; } = "";   // serializa por nome (Pitfall 4)
    [Export] public string ClassName { get; set; } = "";

    public static CharacterResource FromData(CharacterData data) => new()
    {
        CharacterName = data.Name,
        Forca = data.Forca, Agilidade = data.Agilidade, Intelecto = data.Intelecto,
        Presenca = data.Presenca, Vigor = data.Vigor,
        RaceName = data.Race?.Name ?? "",
        ClassName = data.Class?.Name ?? "",
    };

    public CharacterData ToData()
    {
        var c = new CharacterData { Name = CharacterName };
        c.Forca = Forca; c.Agilidade = Agilidade; c.Intelecto = Intelecto;
        c.Presenca = Presenca; c.Vigor = Vigor;
        c.Race = RaceName switch
        {
            "Humano" => RaceData.Humano, "Elfo" => RaceData.Elfo,
            "Anão" => RaceData.Anao, "Orc" => RaceData.Orc, _ => null
        };
        c.Class = ClassName switch
        {
            "Guerreiro" => ClassData.Guerreiro, "Ladino" => ClassData.Ladino,
            "Mago" => ClassData.Mago, "Clérigo" => ClassData.Clerigo, _ => null
        };
        return c;
    }
}
