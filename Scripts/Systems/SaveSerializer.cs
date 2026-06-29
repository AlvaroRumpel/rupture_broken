using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using RuptureBroken.Character;

namespace RuptureBroken.Systems;

/// <summary>
/// Serialização/desserialização JSON pura (POCO testável) + validação de slot.
/// Não referencia tipos Godot — compila no projeto de testes puro (xUnit).
/// Cobre T-08-01 (ValidateSlot) e T-08-02 (catch JsonException).
/// </summary>
public static class SaveSerializer
{
    /// <summary>Serializa SaveData para string JSON.</summary>
    public static string Serialize(SaveData data) => JsonSerializer.Serialize(data);

    /// <summary>
    /// Desserializa string JSON para SaveData.
    /// Retorna null em caso de falha, string vazia ou whitespace (ASVS V5 — T-08-02).
    /// </summary>
    public static SaveData? Deserialize(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<SaveData>(json);
        }
        catch (JsonException)
        {
            return null;
        }
        catch (ArgumentNullException)
        {
            return null;
        }
    }

    /// <summary>
    /// Valida que slot está em [1,3]. Lança ArgumentOutOfRangeException caso contrário.
    /// Bloqueia path traversal por índice antes de string.Format (T-08-01, ASVS V5).
    /// </summary>
    public static void ValidateSlot(int slot)
    {
        if (slot < 1 || slot > 3)
            throw new ArgumentOutOfRangeException(nameof(slot), "Slot deve ser 1, 2 ou 3");
    }

    /// <summary>
    /// Mapeia CharacterData + estado de combate/posição para SaveData DTO.
    /// Replica o padrão de CharacterResource.FromData() — serializa por nome.
    /// </summary>
    public static SaveData ToSaveData(
        CharacterData c,
        int currentHp,
        IEnumerable<string> defeatedIds,
        float playerX,
        float playerY)
    {
        return new SaveData(
            CharacterName: c.Name,
            RaceName: c.Race?.Name ?? "",
            ClassName: c.Class?.Name ?? "",
            Forca: c.Forca,
            Agilidade: c.Agilidade,
            Intelecto: c.Intelecto,
            Presenca: c.Presenca,
            Vigor: c.Vigor,
            Skills: c.SelectedSkills.Select(s => s.Name).ToArray(),
            CurrentHp: currentHp,
            DefeatedEnemyIds: defeatedIds.ToArray(),
            PlayerX: playerX,
            PlayerY: playerY);
    }

    /// <summary>
    /// Reconstrói CharacterData a partir de SaveData.
    /// Replica exatamente o switch de CharacterResource.ToData() — resolve Race/Class por nome.
    /// Perícias resolvidas via SkillCatalog.All (nomes desconhecidos descartados).
    /// </summary>
    public static CharacterData FromSaveData(SaveData d)
    {
        var c = new CharacterData { Name = d.CharacterName };
        c.Forca = d.Forca;
        c.Agilidade = d.Agilidade;
        c.Intelecto = d.Intelecto;
        c.Presenca = d.Presenca;
        c.Vigor = d.Vigor;

        c.Race = d.RaceName switch
        {
            "Humano" => RaceData.Humano,
            "Elfo"   => RaceData.Elfo,
            "Anão"   => RaceData.Anao,
            "Orc"    => RaceData.Orc,
            _        => null
        };

        c.Class = d.ClassName switch
        {
            "Guerreiro" => ClassData.Guerreiro,
            "Ladino"    => ClassData.Ladino,
            "Mago"      => ClassData.Mago,
            "Clérigo"   => ClassData.Clerigo,
            _           => null
        };

        foreach (var name in d.Skills)
        {
            var skill = SkillCatalog.All.FirstOrDefault(s => s.Name == name);
            if (skill is not null)
                c.SelectedSkills.Add(skill);
        }

        return c;
    }
}
