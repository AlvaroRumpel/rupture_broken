using System;
using System.Collections.Generic;
using System.Linq;
using RuptureBroken.Character;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

/// <summary>
/// Cobertura round-trip, slot inválido e JSON corrompido para SaveSerializer.
/// Todos os testes executam sem dependência do Godot (projeto xUnit puro).
/// </summary>
public class SaveSerializerTests
{
    // ── Test 1: Round-trip completo ───────────────────────────────────────────

    [Fact]
    public void RoundTrip_ReproduceAllFields()
    {
        var original = new SaveData(
            CharacterName: "Aldric",
            RaceName: "Humano",
            ClassName: "Guerreiro",
            Forca: 3, Agilidade: 1, Intelecto: 0, Presenca: 0, Vigor: 1,
            Skills: new[] { "Atletismo", "Combate" },
            CurrentHp: 11,
            DefeatedEnemyIds: new[] { "EnemyFraco1", "EnemyMedio2" },
            PlayerX: 128.5f,
            PlayerY: 64.25f);

        var json = SaveSerializer.Serialize(original);
        var loaded = SaveSerializer.Deserialize(json);

        Assert.NotNull(loaded);
        Assert.Equal(original.CharacterName, loaded!.CharacterName);
        Assert.Equal(original.RaceName, loaded.RaceName);
        Assert.Equal(original.ClassName, loaded.ClassName);
        Assert.Equal(original.Forca, loaded.Forca);
        Assert.Equal(original.Agilidade, loaded.Agilidade);
        Assert.Equal(original.Intelecto, loaded.Intelecto);
        Assert.Equal(original.Presenca, loaded.Presenca);
        Assert.Equal(original.Vigor, loaded.Vigor);
        Assert.Equal(original.Skills, loaded.Skills);
        Assert.Equal(original.CurrentHp, loaded.CurrentHp);
        Assert.Equal(original.DefeatedEnemyIds, loaded.DefeatedEnemyIds);
        Assert.Equal(original.PlayerX, loaded.PlayerX);
        Assert.Equal(original.PlayerY, loaded.PlayerY);
    }

    // ── Test 2: JSON corrompido retorna null (não lança) ─────────────────────

    [Fact]
    public void Deserialize_CorruptJson_ReturnsNull()
    {
        var result = SaveSerializer.Deserialize("{lixo não-json}");
        Assert.Null(result);
    }

    // ── Test 3: String vazia retorna null ─────────────────────────────────────

    [Fact]
    public void Deserialize_EmptyString_ReturnsNull()
    {
        var result = SaveSerializer.Deserialize("");
        Assert.Null(result);
    }

    // ── Test 4: ValidateSlot rejeta slots inválidos ───────────────────────────

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(-1)]
    [InlineData(100)]
    public void ValidateSlot_OutOfRange_Throws(int slot)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => SaveSerializer.ValidateSlot(slot));
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ValidateSlot_ValidSlots_DoNotThrow(int slot)
    {
        var ex = Record.Exception(() => SaveSerializer.ValidateSlot(slot));
        Assert.Null(ex);
    }

    // ── Test 5: ToSaveData produz campos corretos ─────────────────────────────

    [Fact]
    public void ToSaveData_ProducesCorrectFields()
    {
        var character = new CharacterData { Name = "Kira" };
        character.Forca = 1;
        character.Agilidade = 2;
        character.Intelecto = 0;
        character.Presenca = 1;
        character.Vigor = 1;
        character.Race = RaceData.Elfo;
        character.Class = ClassData.Ladino;

        var defeated = new List<string> { "EnemyChefe" };
        var data = SaveSerializer.ToSaveData(character, currentHp: 12, defeatedIds: defeated, playerX: 320f, playerY: 192f);

        Assert.Equal("Kira", data.CharacterName);
        Assert.Equal("Elfo", data.RaceName);
        Assert.Equal("Ladino", data.ClassName);
        Assert.Equal(1, data.Forca);
        Assert.Equal(2, data.Agilidade);
        Assert.Equal(12, data.CurrentHp);
        Assert.Single(data.DefeatedEnemyIds);
        Assert.Equal("EnemyChefe", data.DefeatedEnemyIds[0]);
        Assert.Equal(320f, data.PlayerX);
        Assert.Equal(192f, data.PlayerY);
    }

    // ── Test 6: FromSaveData reconstrói CharacterData com Race/Class por nome ─

    [Fact]
    public void FromSaveData_ReconstructsRaceClassAndSkills()
    {
        var data = new SaveData(
            CharacterName: "Brom",
            RaceName: "Anão",
            ClassName: "Clérigo",
            Forca: 1, Agilidade: 0, Intelecto: 1, Presenca: 2, Vigor: 1,
            Skills: new[] { "Misticismo", "Influência" },
            CurrentHp: 11,
            DefeatedEnemyIds: Array.Empty<string>(),
            PlayerX: 0f, PlayerY: 0f);

        var character = SaveSerializer.FromSaveData(data);

        Assert.Equal("Brom", character.Name);
        Assert.NotNull(character.Race);
        Assert.Equal("Anão", character.Race!.Name);
        Assert.NotNull(character.Class);
        Assert.Equal("Clérigo", character.Class!.Name);
        Assert.Equal(2, character.SelectedSkills.Count);
        Assert.Contains(character.SelectedSkills, s => s.Name == "Misticismo");
        Assert.Contains(character.SelectedSkills, s => s.Name == "Influência");
    }
}
