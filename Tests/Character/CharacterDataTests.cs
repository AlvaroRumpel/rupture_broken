using RuptureBroken.Character;
using Xunit;

namespace RuptureBroken.Tests.Character;

public class CharacterDataTests
{
    [Fact]
    public void Attributes_SumToFive_IsValid()
    {
        var c = new CharacterData { Name = "Raul" };
        c.Forca = 3;
        c.Agilidade = 1;
        c.Intelecto = -1;
        c.Presenca = 1;
        c.Vigor = 1;
        // soma = 5, nao deve lancar excecao
        c.ValidatePointTotal();
    }

    [Fact]
    public void Attribute_AboveMax_Throws()
    {
        var c = new CharacterData { Name = "Raul" };
        Assert.Throws<ArgumentException>(() => c.Forca = 4);
    }

    [Fact]
    public void Attribute_BelowMin_Throws()
    {
        var c = new CharacterData { Name = "Raul" };
        Assert.Throws<ArgumentException>(() => c.Forca = -2);
    }

    [Fact]
    public void Attributes_SumNotFive_ThrowsOnValidate()
    {
        var c = new CharacterData { Name = "Raul" };
        c.Forca = 0;
        c.Agilidade = 0;
        c.Intelecto = 0;
        c.Presenca = 0;
        c.Vigor = 0;
        // soma = 0, deve lancar excecao
        Assert.Throws<InvalidOperationException>(() => c.ValidatePointTotal());
    }

    [Fact]
    public void Name_Empty_Throws()
    {
        var c = new CharacterData { Name = "Raul" };
        Assert.Throws<ArgumentException>(() => c.Name = "");
    }
}
