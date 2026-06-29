using System;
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

    // ----- Sistema multi-slot (Phase 8, D-13/D-14/D-15/D-18/D-19) -----

    /// <summary>Slot ativo da sessão (1–3). D-19.</summary>
    public int CurrentSlot { get; set; } = 1;

    /// <summary>Modo de slot pendente: 0 = NewGame, 1 = Continue. D-16/D-17.</summary>
    public int PendingSlotMode { get; set; } = 0;

    /// <summary>True quando HowToPlay foi aberta manualmente pelo MainMenu (não 1ª execução). D-06.</summary>
    public bool HowToPlayFromMenu { get; set; } = false;

    public override void _Ready()
    {
        Instance = this;
        GD.Print("GameState initialized");
    }

    // ----- Métodos multi-slot -----

    /// <summary>
    /// Salva o estado completo do personagem no slot ativo via SaveManager. D-15.
    /// No-op se Character for null.
    /// </summary>
    public void SaveCurrentSlot()
    {
        if (Character is null) return;
        var data = SaveSerializer.ToSaveData(
            Character,
            Combat.CurrentHp,
            DefeatedEnemyIds,
            ReturnPlayerPosition.X,
            ReturnPlayerPosition.Y);
        SaveManager.Save(CurrentSlot, data);
    }

    /// <summary>
    /// Carrega o slot indicado, restaurando Character, HP, DefeatedEnemyIds e posição.
    /// Retorna false se o slot não existir ou estiver corrompido. D-15.
    /// </summary>
    public bool LoadSlot(int slot)
    {
        var data = SaveManager.Load(slot);
        if (data is null) return false;
        Character = SaveSerializer.FromSaveData(data);
        Combat.CurrentHp = data.CurrentHp;
        DefeatedEnemyIds.Clear();
        foreach (var id in data.DefeatedEnemyIds)
            DefeatedEnemyIds.Add(id);
        ReturnPlayerPosition = new Vector2(data.PlayerX, data.PlayerY);
        HasReturnPosition = true;
        CurrentSlot = slot;
        return true;
    }

    /// <summary>Retorna true se qualquer um dos 3 slots tiver um save. D-18: habilita "Continuar".</summary>
    public bool AnySaveExists()
        => SaveManager.SlotExists(1) || SaveManager.SlotExists(2) || SaveManager.SlotExists(3);

    /// <summary>
    /// Texto de exibição do slot para a UI de seleção. D-14.
    /// Retorna "--- Vazio ---" se o slot não existir.
    /// </summary>
    public string SlotLabel(int slot)
    {
        var d = SaveManager.Load(slot);
        return d is null ? "--- Vazio ---" : $"{d.CharacterName} — {d.RaceName} {d.ClassName}";
    }

    // ----- Métodos legados (single-file, Phase 3) — mantidos para não quebrar código existente -----

    /// <summary>Serializa CharacterData → CharacterResource → disco (user://character.tres) — D-02.</summary>
    [Obsolete("Usar SaveCurrentSlot/LoadSlot — sistema multi-slot D-13")]
    public void SaveCharacter()
    {
        if (Character is null) return;
        var res = CharacterResource.FromData(Character);
        ResourceSaver.Save(res, "user://character.tres");
    }

    /// <summary>Carrega CharacterResource do disco → reconverte para CharacterData — D-02. Guard contra arquivo ausente (T-02-13).</summary>
    [Obsolete("Usar SaveCurrentSlot/LoadSlot — sistema multi-slot D-13")]
    public void LoadCharacter()
    {
        if (!ResourceLoader.Exists("user://character.tres")) return;
        var res = ResourceLoader.Load<CharacterResource>("user://character.tres");
        Character = res?.ToData();
    }
}
