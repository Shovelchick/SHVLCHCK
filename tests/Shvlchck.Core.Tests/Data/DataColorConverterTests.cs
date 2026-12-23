using System.Text.Json;

namespace Shvlchck.Core.Tests.Data;

public sealed class DataColorConverterTests
{
    [Theory]
    [InlineData("#000000", 0, 0, 0, 255)]
    [InlineData("#ff8001", 255, 128, 1, 255)]
    [InlineData("#FF800100", 255, 128, 1, 0)]
    public void TextBecomesAColor(string text, int red, int green, int blue, int alpha)
    {
        Color expected = new(red / 255f, green / 255f, blue / 255f, alpha / 255f);

        Assert.Equal(expected, JsonSerializer.Deserialize<Color>($"\"{text}\""));
    }

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"#fff\"")]
    [InlineData("\"ff8001\"")]
    [InlineData("\"#ff80 1\"")]
    [InlineData("\"#+f8001\"")]
    [InlineData("7")]
    public void OtherValuesAreRefused(string json)
    {
        Assert.Throws<JsonException>(() => JsonSerializer.Deserialize<Color>(json));
    }

    [Fact]
    public void EveryStepOfAColorSurvivesWriting()
    {
        for (int part = 0; part <= 255; part++)
        {
            Color color = new(part / 255f, 1f, 0f, part / 255f);

            Assert.Equal(color, JsonSerializer.Deserialize<Color>(JsonSerializer.Serialize(color)));
        }
    }

    [Fact]
    public void SolidColorsAreWrittenWithoutAlphaAndTooBrightOnesAreLimited()
    {
        Assert.Equal("\"#ff0000\"", JsonSerializer.Serialize(new Color(7f, -1f, 0f)));
    }
}
