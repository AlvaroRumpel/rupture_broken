using System.Linq;
using RuptureBroken.Character;
using Xunit;

namespace RuptureBroken.Tests.Character;

/// <summary>
/// Round-trip tests para CHAR-04.
/// CharacterResource herda de Godot.Resource e não pode ser instanciado no projeto de testes sem a engine.
/// Estes testes validam a LÓGICA de mapeamento testando o CharacterData que seria passado para FromData:
///   CharacterCreationFlow.BuildCharacter() → CharacterData (que FromData consome) → assertar campos
/// A serialização Godot real (.tres) é verificada manualmente.
/// </summary>
public class CharacterResourceRoundTripTests
{
    // ────────── CHAR-04: Skills preservados ──────────

    [Fact]
    public void RoundTrip_PreservesSkills()
    {
        // Simula o que a UI faria antes de chamar GameState.SaveCharacter() → FromData()
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro);
        var cd = flow.BuildCharacter();

        // CharacterData que vai para FromData deve ter 2 perícias
        Assert.Equal(2, cd.SelectedSkills.Count);

        // Preserva os nomes corretos (que SkillNames serializa)
        var skillNames = cd.SelectedSkills.Select(s => s.Name).ToList();
        var guerreiroSkills = ClassData.Guerreiro.AvailableSkills.Select(s => s.Name).ToList();
        Assert.Equal(guerreiroSkills.Count, skillNames.Count);
        foreach (var name in guerreiroSkills)
            Assert.Contains(name, skillNames);
    }

    [Fact]
    public void RoundTrip_SkillNames_CanBeReconstructedFromCatalog()
    {
        // Valida que os nomes de perícias gerados pelo flow existem no SkillCatalog
        // (garantindo que ToData poderá reconstruir via SkillCatalog.All.FirstOrDefault)
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Ladino);
        var cd = flow.BuildCharacter();

        foreach (var skill in cd.SelectedSkills)
        {
            var found = SkillCatalog.All.FirstOrDefault(s => s.Name == skill.Name);
            Assert.NotNull(found);
        }
    }

    // ────────── CHAR-04: Equipamento preservado ──────────

    [Fact]
    public void RoundTrip_PreservesEquipment()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro);
        var cd = flow.BuildCharacter();

        // Guerreiro: Espada d8 + Couro Def+2, sem escudo
        Assert.NotNull(cd.Weapon);
        Assert.Equal(8, cd.Weapon!.DamageDie);

        Assert.NotNull(cd.Armor);
        Assert.Equal(2, cd.Armor!.DefenseBonus);

        Assert.Null(cd.Shield); // Guerreiro sem escudo
    }

    [Fact]
    public void RoundTrip_NullEquipment_Mago()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Mago);
        var cd = flow.BuildCharacter();

        // Mago: só cajado, sem armadura/escudo
        Assert.NotNull(cd.Weapon);
        Assert.Equal(6, cd.Weapon!.DamageDie);
        Assert.Null(cd.Armor);
        Assert.Null(cd.Shield);
    }

    [Fact]
    public void RoundTrip_Clerigo_HasAllSlots()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Clerigo);
        var cd = flow.BuildCharacter();

        // Clérigo: Maça d6 + Couro Def+2 + Escudo Def+1
        Assert.NotNull(cd.Weapon);
        Assert.Equal(6, cd.Weapon!.DamageDie);
        Assert.NotNull(cd.Armor);
        Assert.Equal(2, cd.Armor!.DefenseBonus);
        Assert.NotNull(cd.Shield);
        Assert.Equal(1, cd.Shield!.DefenseBonus);
    }

    // ────────── Regressão: atributos e raça/classe ──────────

    [Fact]
    public void RoundTrip_PreservesAttributesAndRaceClass()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectRace(RaceData.Humano);
        flow.SelectClass(ClassData.Guerreiro);
        flow.TryAdjustAttribute(4, 2); // Vigor = 2
        flow.TryAdjustAttribute(0, 3); // Forca = 3 (total = 5, PointsRemaining = 0)

        var cd = flow.BuildCharacter();

        Assert.Equal(2, cd.Vigor);
        Assert.Equal(3, cd.Forca);
        Assert.Equal("Humano", cd.Race?.Name);
        Assert.Equal("Guerreiro", cd.Class?.Name);
    }
}
