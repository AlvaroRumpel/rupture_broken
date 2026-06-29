using System.Collections.Generic;
using System.Linq;
using RuptureBroken.Character;
using RuptureBroken.Systems;
using Xunit;

namespace RuptureBroken.Tests.Systems;

/// <summary>
/// Testes do contrato POCO (ToSaveData/FromSaveData round-trip) que GameState usa.
/// GameState.cs depende de Godot.Node e não pode ser instanciado no projeto puro.
/// Estes testes exercitam SaveSerializer — o contrato usado por SaveCurrentSlot/LoadSlot.
/// </summary>
public class GameStateSlotTests
{
    // ── Test 1: Round-trip preserva Race.Name, Class.Name e atributos ─────────

    [Fact]
    public void RoundTrip_PreservesRaceClassAndAttributes()
    {
        var character = new CharacterData { Name = "Valdris" };
        character.Forca = 3;
        character.Agilidade = 0;
        character.Intelecto = 0;
        character.Presenca = 1;
        character.Vigor = 1;
        character.Race = RaceData.Humano;
        character.Class = ClassData.Guerreiro;

        var defeatedIds = new List<string> { "EnemyChefe" };
        var data = SaveSerializer.ToSaveData(character, currentHp: 11, defeatedIds: defeatedIds, playerX: 320f, playerY: 192f);
        var restored = SaveSerializer.FromSaveData(data);

        Assert.NotNull(restored.Race);
        Assert.Equal("Humano", restored.Race!.Name);
        Assert.NotNull(restored.Class);
        Assert.Equal("Guerreiro", restored.Class!.Name);
        Assert.Equal(3, restored.Forca);
        Assert.Equal(0, restored.Agilidade);
        Assert.Equal(0, restored.Intelecto);
        Assert.Equal(1, restored.Presenca);
        Assert.Equal(1, restored.Vigor);
    }

    // ── Test 2: ToSaveData preserva DefeatedEnemyIds e PlayerX/Y como floats ─

    [Fact]
    public void ToSaveData_PreservesDefeatedIdsAndPosition()
    {
        var character = new CharacterData { Name = "Sable" };
        character.Forca = 0;
        character.Agilidade = 3;
        character.Intelecto = 1;
        character.Presenca = 0;
        character.Vigor = 1;
        character.Race = RaceData.Elfo;
        character.Class = ClassData.Ladino;

        var defeatedIds = new List<string> { "EnemyFraco1", "EnemyMedio2", "EnemyForte3" };
        var data = SaveSerializer.ToSaveData(character, currentHp: 11, defeatedIds: defeatedIds, playerX: 128.5f, playerY: 64.25f);

        Assert.Equal(3, data.DefeatedEnemyIds.Length);
        Assert.Contains("EnemyFraco1", data.DefeatedEnemyIds);
        Assert.Contains("EnemyMedio2", data.DefeatedEnemyIds);
        Assert.Contains("EnemyForte3", data.DefeatedEnemyIds);
        Assert.Equal(128.5f, data.PlayerX);
        Assert.Equal(64.25f, data.PlayerY);
    }
}
