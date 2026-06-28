using System.Collections.Generic;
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

    // ----- Transição de combate (cena separada — reverte D-20) -----

    /// <summary>Posição do player na WorldScene a restaurar ao voltar do combate.</summary>
    public Vector2 ReturnPlayerPosition { get; set; }

    /// <summary>True quando há uma posição de retorno válida (setada ao entrar em combate).</summary>
    public bool HasReturnPosition { get; set; }

    /// <summary>Node name do inimigo que disparou o combate atual (p/ remover na vitória).</summary>
    public string PendingEnemyId { get; set; } = "";

    /// <summary>Tier do inimigo que disparou o combate atual (WorldScene → CombatScene). D-02.</summary>
    public EnemyTier PendingEncounterTier { get; set; } = EnemyTier.Fraco;

    /// <summary>Inimigos já derrotados — não respawnam ao voltar à WorldScene.</summary>
    public HashSet<string> DefeatedEnemyIds { get; } = new();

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
