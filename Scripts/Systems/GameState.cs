using Godot;
using RuptureBroken.Character;

namespace RuptureBroken.Systems;

public partial class GameState : Node
{
    public static GameState Instance { get; private set; } = null!;

    // Source-of-truth do personagem (POCO) — D-01
    public CharacterData? Character { get; set; }

    // Estado dinâmico de combate (HP atual, usos de habilidade) — D-06/D-24
    public CombatState Combat { get; set; } = new();

    // Cena atual para transições — mantido do Phase 1
    public string CurrentScene { get; set; } = "res://Scenes/WorldScene.tscn";

    public override void _Ready()
    {
        Instance = this;
        GD.Print("GameState initialized");
    }

    // Serializa CharacterData → CharacterResource → disco (user://character.tres) — D-02
    public void SaveCharacter()
    {
        if (Character is null) return;
        var res = CharacterResource.FromData(Character);
        ResourceSaver.Save(res, "user://character.tres");
    }

    // Carrega CharacterResource do disco → reconverte para CharacterData — D-02
    // Guard contra arquivo ausente (T-02-13)
    public void LoadCharacter()
    {
        if (!ResourceLoader.Exists("user://character.tres")) return;
        var res = ResourceLoader.Load<CharacterResource>("user://character.tres");
        Character = res?.ToData();
    }
}
