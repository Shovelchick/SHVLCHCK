using System.Text;
using System.Text.Json.Serialization;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

/// <summary>Reads files that another program makes, which have a few rules of their own.</summary>
public sealed partial class OtherProgramTests
{
    private const string Good = """
        {
          "edition": 3,
          "seed": 18446744073709551615,
          "title": null,
          "size": 4
        }
        """;

    private static readonly DataFormat<Drawing> Format = new("drawing", version: 3, "A drawing.", DrawingJson.Default.Drawing)
    {
        Origin = new DataFileOrigin("edition", "Save it again.", "Update the engine.") { IsOtherProgram = true },
    };

    [Fact]
    public void NullAndDefaultsStandForWhatIsMissing()
    {
        Assert.Equal(new Drawing(ulong.MaxValue, Title: null, Size: 4, Zoom: 1.5f), Read(Good));
    }

    [Theory]
    [InlineData("\"edition\": 3", "\"edition\": 2", "line 2: 'edition' is 2. It must be 3. Save it again.")]
    [InlineData("\"edition\": 3", "\"edition\": 4", "line 2: 'edition' is 4. It must be 3. Update the engine.")]
    [InlineData("\"edition\": 3", "\"formatVersion\": 3", "'edition' is missing. It must be 3.")]
    [InlineData("\"edition\": 3", "\"edition\": 3, \"$schema\": \"drawing.schema.json\"", "There is no value named \"$schema\".")]
    [InlineData("\"size\": 4", "\"size\": null", "line 5: 'size' is null.")]
    [InlineData("\"size\": 4", "\"zoom\": 2", "'size' is missing.")]
    [InlineData("18446744073709551615", "-1", "line 3: 'seed' is -1.")]
    [InlineData("18446744073709551615", "1.5", "line 3: 'seed' is 1.5.")]
    public void AMistakeIsExplained(string good, string bad, string expected)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read(Good.Replace(good, bad)));

        Assert.Contains(expected, error.Message);
    }

    [Theory]
    [InlineData("name", 4)]
    [InlineData("bricks[1].hits", 13)]
    [InlineData("scores.silver", 15)]
    [InlineData("bricks[0].weight", 12)]
    [InlineData("bricks[7]", 11)]
    [InlineData("weather", 1)]
    public void TheLineOfAValueIsFoundFromItsPath(string path, int expectedLine)
    {
        Assert.Equal(expectedLine, ValueFinder.FindLine(Encoding.UTF8.GetBytes(LevelFile.Good), path));
        Assert.Equal(expectedLine, ValueFinder.FindLine([.. Encoding.UTF8.GetPreamble(), .. Encoding.UTF8.GetBytes(LevelFile.Good)], path));
    }

    private static Drawing Read(string json)
    {
        return Format.Read(Encoding.UTF8.GetBytes(json), "drawing.json", new DataFileIndex([]), "SHV3001");
    }

    internal sealed record Drawing(
        [property: DataValue("What the random numbers follow from.")] ulong Seed,
        [property: DataValue("The title.")] string? Title,
        [property: DataValue("The size.")] int Size,
        [property: DataValue("How much larger it is shown.")] float Zoom = 1.5f);

    [JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
    [JsonSerializable(typeof(Drawing))]
    private sealed partial class DrawingJson : JsonSerializerContext;
}
