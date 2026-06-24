using RuptureBroken.Character;
using Xunit;

namespace RuptureBroken.Tests.UI;

public class CharacterCreationFlowTests
{
    // ────────── CHAR-01: Selecionar raça ──────────

    [Fact]
    public void SelectRace_Humano_PopulatesRace()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectRace(RaceData.Humano);
        Assert.Equal("Humano", flow.SelectedRace?.Name);
    }

    [Fact]
    public void SelectRace_AllFour_CorrectlyStored()
    {
        var flow = new CharacterCreationFlow();

        flow.SelectRace(RaceData.Humano);
        Assert.Equal("Humano", flow.SelectedRace?.Name);

        flow.SelectRace(RaceData.Elfo);
        Assert.Equal("Elfo", flow.SelectedRace?.Name);

        flow.SelectRace(RaceData.Anao);
        Assert.Equal("Anão", flow.SelectedRace?.Name);

        flow.SelectRace(RaceData.Orc);
        Assert.Equal("Orc", flow.SelectedRace?.Name);
    }

    // ────────── CHAR-02: Selecionar classe ──────────

    [Fact]
    public void SelectClass_Guerreiro_PopulatesClassAndSkills()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro);

        Assert.Equal("Guerreiro", flow.SelectedClass?.Name);
        Assert.Equal(2, flow.PendingSkills.Count);

        var guerreiroSkills = ClassData.Guerreiro.AvailableSkills;
        Assert.Contains(flow.PendingSkills, s => s.Name == guerreiroSkills[0].Name);
        Assert.Contains(flow.PendingSkills, s => s.Name == guerreiroSkills[1].Name);
    }

    [Fact]
    public void SelectClass_AssignsPresetEquipment_Guerreiro()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro);
        var cd = flow.BuildCharacter();

        Assert.NotNull(cd.Weapon);
        Assert.Equal(8, cd.Weapon!.DamageDie);
        Assert.NotNull(cd.Armor);
        Assert.Equal(2, cd.Armor!.DefenseBonus);
    }

    [Fact]
    public void SelectClass_Mago_NoArmor()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Mago);
        var cd = flow.BuildCharacter();

        Assert.NotNull(cd.Weapon);
        Assert.Equal(6, cd.Weapon!.DamageDie);
        Assert.Null(cd.Armor);
    }

    [Fact]
    public void SelectClass_Clerigo_HasShield()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Clerigo);
        var cd = flow.BuildCharacter();

        Assert.NotNull(cd.Weapon);
        Assert.NotNull(cd.Armor);
        Assert.NotNull(cd.Shield);
        Assert.Equal(1, cd.Shield!.DefenseBonus);
    }

    // ────────── CHAR-03: Distribuição de pontos ──────────

    [Fact]
    public void AdjustAttribute_RespectsPointsRemaining()
    {
        var flow = new CharacterCreationFlow();
        Assert.Equal(5, flow.PointsRemaining);

        // Distribuir 5 pontos: 1+1+1+1+1
        flow.TryAdjustAttribute(0, 1); // Forca +1
        flow.TryAdjustAttribute(1, 1); // Agilidade +1
        flow.TryAdjustAttribute(2, 1); // Intelecto +1
        flow.TryAdjustAttribute(3, 1); // Presenca +1
        flow.TryAdjustAttribute(4, 1); // Vigor +1

        Assert.Equal(0, flow.PointsRemaining);
    }

    [Fact]
    public void AdjustAttribute_CannotExceedMax()
    {
        var flow = new CharacterCreationFlow();
        // Tenta ir para +4 (acima de +3)
        flow.TryAdjustAttribute(0, 3); // Forca = 3
        var result = flow.TryAdjustAttribute(0, 1); // tenta +4

        Assert.False(result);
        Assert.Equal(3, flow.Forca);
    }

    [Fact]
    public void AdjustAttribute_CannotGoBelowMin()
    {
        var flow = new CharacterCreationFlow();
        // Tenta ir para -2 (abaixo de -1)
        flow.TryAdjustAttribute(0, -1); // Forca = -1
        var result = flow.TryAdjustAttribute(0, -1); // tenta -2

        Assert.False(result);
        Assert.Equal(-1, flow.Forca);
    }

    [Fact]
    public void CanAdvanceStep_StepOne_RequiresRace()
    {
        var flow = new CharacterCreationFlow();
        Assert.False(flow.IsStepValid(1));

        flow.SelectRace(RaceData.Humano);
        Assert.True(flow.IsStepValid(1));
    }

    [Fact]
    public void CanAdvanceStep_StepThree_RequiresPointsSpent()
    {
        var flow = new CharacterCreationFlow();
        Assert.False(flow.IsStepValid(3));

        // Distribuir todos os 5 pontos
        flow.TryAdjustAttribute(0, 3); // +3
        flow.TryAdjustAttribute(1, 1); // +1
        flow.TryAdjustAttribute(4, 1); // +1
        Assert.True(flow.IsStepValid(3));
    }

    // ────────── Preview HP/Defesa ──────────

    [Fact]
    public void PreviewHp_ReflectsCurrentVigor()
    {
        var flow = new CharacterCreationFlow();
        flow.TryAdjustAttribute(4, 2); // Vigor = 2
        Assert.Equal(12, flow.PreviewHp()); // 10 + 2
    }

    [Fact]
    public void PreviewDefense_ReflectsEquipment()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro); // armadura DefenseBonus=2
        Assert.Equal(12, flow.PreviewDefense()); // 10 + 2
    }

    // ────────── BuildCharacter ──────────

    [Fact]
    public void BuildCharacter_PopulatesSelectedSkills()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro); // dá Atletismo + Combate

        // Escolher 2 perícias de história (não podem ser as de classe)
        flow.TryToggleHistorySkill(SkillCatalog.All[2]); // Percepção
        flow.TryToggleHistorySkill(SkillCatalog.All[4]); // Conhecimento

        var cd = flow.BuildCharacter();

        Assert.Equal(4, cd.SelectedSkills.Count); // 2 classe + 2 história
    }

    [Fact]
    public void BuildCharacter_WithOnlyClassSkills_HasTwoSkills()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro);
        var cd = flow.BuildCharacter();

        // Sem escolhas de história: apenas as 2 da classe
        Assert.Equal(2, cd.SelectedSkills.Count);
    }

    [Fact]
    public void SelectClass_Switching_ClearsOldEquipment()
    {
        var flow = new CharacterCreationFlow();
        flow.SelectClass(ClassData.Guerreiro); // tem armadura
        flow.SelectClass(ClassData.Mago);      // mago não tem armadura

        var cd = flow.BuildCharacter();
        Assert.Null(cd.Armor);
    }
}
