using RuptureBroken.Character;
using Xunit;

namespace RuptureBroken.Tests.Character;

public class PlayerColorMapperTests
{
    [Fact]
    public void ColorFor_Humano_ReturnsBege()
    {
        Assert.Equal((0.9f, 0.85f, 0.7f), PlayerColorMapper.ColorFor("Humano"));
    }

    [Fact]
    public void ColorFor_Elfo_ReturnsVerde()
    {
        Assert.Equal((0.4f, 0.9f, 0.4f), PlayerColorMapper.ColorFor("Elfo"));
    }

    [Fact]
    public void ColorFor_Anao_ReturnsMarrom()
    {
        Assert.Equal((0.6f, 0.4f, 0.2f), PlayerColorMapper.ColorFor("Anão"));
    }

    [Fact]
    public void ColorFor_Orc_ReturnsVerdeEscuro()
    {
        Assert.Equal((0.3f, 0.7f, 0.3f), PlayerColorMapper.ColorFor("Orc"));
    }

    [Fact]
    public void ColorFor_Null_ReturnsFallbackAzul()
    {
        Assert.Equal((0.2f, 0.6f, 1.0f), PlayerColorMapper.ColorFor(null));
    }

    [Fact]
    public void ColorFor_Desconhecido_ReturnsFallbackAzul()
    {
        Assert.Equal((0.2f, 0.6f, 1.0f), PlayerColorMapper.ColorFor("Desconhecido"));
    }
}
