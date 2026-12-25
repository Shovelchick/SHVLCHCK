using System.Text;
using System.Text.Json;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

/// <summary>Reads maps from text, as they are in a level file.</summary>
public sealed class TileMapReaderTests
{
    private static readonly JsonSerializerOptions Options = new() { PropertyNamingPolicy = JsonNamingPolicy.CamelCase };

    [Fact]
    public void TheDrawingBecomesTiles()
    {
        TileMap map = ReadWithoutMistake("""
            { "map": {
                "legend": {
                    ".": { "shape": "empty" }, "#": { "shape": "solid" }, "=": { "shape": "ledge" },
                    "S": { "shape": "empty", "mark": "start" },
                    "d": { "shape": "steepUpRight" }, "b": { "shape": "steepUpLeft" },
                    "r": { "shape": "gentleUpRightLow" }, "R": { "shape": "gentleUpRightHigh" },
                    "L": { "shape": "gentleUpLeftHigh" }, "l": { "shape": "gentleUpLeftLow" }
                },
                "rows": [
                    ".=.S....",
                    "rR#db#Ll"
                ] } }
            """);

        Assert.Equal((8, 2), (map.Columns, map.Rows));
        Assert.Equal(
            [
                TileShape.GentleUpRightLow, TileShape.GentleUpRightHigh, TileShape.Solid, TileShape.SteepUpRight, TileShape.SteepUpLeft,
                TileShape.Solid, TileShape.GentleUpLeftHigh, TileShape.GentleUpLeftLow,
            ],
            Enumerable.Range(0, map.Columns).Select(column => map.GetShape(column, 0)));
        Assert.Equal(TileShape.Ledge, map.GetShape(1, 1));
        Assert.Equal(new TileMark("start", Column: 3, Row: 1, new FilePlace(Line: 10, Column: 13)), Assert.Single(map.Marks));
    }

    [Fact]
    public void BesideTheMapIsAWallAndAboveAndBelowIsNothing()
    {
        TileMap map = MapDrawing.Read(".#", "#.");

        Assert.Equal((TileShape.Solid, TileShape.Solid), (map.GetShape(-1, 0), map.GetShape(2, 5)));
        Assert.Equal((TileShape.Empty, TileShape.Empty), (map.GetShape(0, -1), map.GetShape(1, 2)));
    }

    [Fact]
    public void ACharacterThatTheLegendDoesNotHaveIsFound()
    {
        AssertMistake(
            """
            { "map": {
                "legend": { ".": { "shape": "empty" }, "#": { "shape": "solid" } },
                "rows": [
                    "....",
                    "..x.",
                    "####"
                ] } }
            """,
            line: 5,
            column: 12,
            "The legend does not explain 'x'. Use one of its characters, which are . #, or add this one to it.");
    }

    [Theory]
    [InlineData("###", 13, "This row has 3 tiles, but the first one has 4. Add what is missing.")]
    [InlineData(
        "#####", 14, "This row has 5 tiles, but the first one has 4. Remove what is too much, or make the other rows longer.")]
    [InlineData("", 10, "This row has 0 tiles, but the first one has 4. Add what is missing.")]
    public void ARowOfAnotherLengthIsFound(string row, int column, string expected)
    {
        AssertMistake(
            $$"""
            { "map": {
                "legend": { ".": { "shape": "empty" }, "#": { "shape": "solid" } },
                "rows": [
                    "....",
                    "{{row}}"
                ] } }
            """,
            line: 5,
            column,
            expected);
    }

    [Theory]
    [InlineData("[]")]
    [InlineData("[\"\"]")]
    [InlineData("[\"\", \"..\"]")]
    public void AnEmptyMapIsFound(string rows)
    {
        MapMistake mistake = ReadMistakes($$"""{ "map": { "legend": { ".": { "shape": "empty" } }, "rows": {{rows}} } }""")[0];

        Assert.Equal(new FilePlace(1, 61), mistake.Place);
        Assert.StartsWith("The map has no tiles.", mistake.Message);
    }

    [Fact]
    public void AMapThatIsTooLargeIsFound()
    {
        string row = new('.', TileMapReader.MostTilesInARow + 1);

        MapMistake mistake = Assert.Single(ReadMistakes($$"""{ "map": { "legend": { ".": { "shape": "empty" } }, "rows": ["{{row}}"] } }"""));

        Assert.StartsWith("The map has 1001 columns and 1 rows, but at most 1000 of each are allowed.", mistake.Message);
    }

    [Theory]
    [InlineData("ab")]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData("é")]
    [InlineData("\\\\")]
    [InlineData("\\\"")]
    public void ANameInTheLegendThatNobodyCanDrawIsFound(string name)
    {
        MapMistake mistake = ReadMistakes(
            $$"""
            { "map": {
                "legend": {
                    ".": { "shape": "empty" },
                    "{{name}}": { "shape": "solid" }
                },
                "rows": ["."] } }
            """)[0];

        Assert.Equal(new FilePlace(4, 10), mistake.Place);
        Assert.Contains("cannot be in the legend", mistake.Message);
    }

    [Theory]
    [InlineData("r..", 1, "'r', needs another half to the right")]
    [InlineData(".R.", 2, "'R', needs another half to the left")]
    [InlineData("L..", 1, "'L', needs another half to the right")]
    [InlineData("..l", 3, "'l', needs another half to the left")]
    [InlineData("rL.", 0, "")]
    [InlineData("lR.", 1, "'l', needs another half to the left")]
    public void HalfOfAGentleSlopeIsFound(string row, int character, string expected)
    {
        IReadOnlyList<MapMistake> mistakes = ReadMistakes(
            $$"""
            { "map": {
                "legend": {
                    ".": { "shape": "empty" },
                    "r": { "shape": "gentleUpRightLow" }, "R": { "shape": "gentleUpRightHigh" },
                    "L": { "shape": "gentleUpLeftHigh" }, "l": { "shape": "gentleUpLeftLow" }
                },
                "rows": [
                    "{{row}}"
                ] } }
            """);

        if (expected.Length == 0)
        {
            Assert.All(mistakes, mistake => Assert.Contains("gentle slope", mistake.Message));
            return;
        }

        Assert.Equal(new FilePlace(8, 9 + character), mistakes[0].Place);
        Assert.Contains(expected, mistakes[0].Message);
    }

    /// <summary>The row begins with characters that are written as escapes, which take more room in the file.</summary>
    [Fact]
    public void ThePlaceIsRightAfterEscapes()
    {
        AssertMistake(
            """
            { "map": { "legend": { ".": { "shape": "empty" }, "/": { "shape": "solid" } },
              "rows": ["\u002e\/x"] } }
            """,
            line: 2,
            column: 21,
            "The legend does not explain 'x'. Use one of its characters, which are . /, or add this one to it.");
    }

    [Fact]
    public void InvisibleBytesAtTheBeginningOfTheFileDoNotMoveThePlace()
    {
        const string Json = """{ "map": { "legend": { ".": { "shape": "empty" } }, "rows": [".x"] } }""";
        byte[] file = [.. Encoding.UTF8.Preamble, .. Encoding.UTF8.GetBytes(Json)];

        TileMapReader.Read(ReadEntry(Json), file, "map", out IReadOnlyList<MapMistake> mistakes);

        Assert.Equal(new FilePlace(1, 64), Assert.Single(mistakes).Place);
    }

    [Fact]
    public void AllMistakesAreListedInReadingOrderButNotHundreds()
    {
        IReadOnlyList<MapMistake> few = ReadMistakes("""
            { "map": { "legend": { ".": { "shape": "empty" } }, "rows": [
                "..x.",
                "..",
                "y..."
            ] } }
            """);
        Assert.Equal([new FilePlace(2, 8), new FilePlace(3, 8), new FilePlace(4, 6)], few.Select(mistake => mistake.Place));

        string manyWrongTiles = new('x', 500);
        Assert.Equal(
            TileMapReader.MostListedMistakes,
            ReadMistakes($$"""{ "map": { "legend": { ".": { "shape": "empty" } }, "rows": ["{{manyWrongTiles}}"] } }""").Count);
    }

    private static void AssertMistake(string json, int line, int column, string expected)
    {
        Assert.Equal(new MapMistake(new FilePlace(line, column), expected), Assert.Single(ReadMistakes(json)));
    }

    private static TileMap ReadWithoutMistake(string json)
    {
        TileMap? map = TileMapReader.Read(ReadEntry(json), Encoding.UTF8.GetBytes(json), "map", out IReadOnlyList<MapMistake> mistakes);
        Assert.Empty(mistakes);
        return map!;
    }

    private static IReadOnlyList<MapMistake> ReadMistakes(string json)
    {
        Assert.Null(TileMapReader.Read(ReadEntry(json), Encoding.UTF8.GetBytes(json), "map", out IReadOnlyList<MapMistake> mistakes));
        return mistakes;
    }

    private static TileMapEntry ReadEntry(string json)
    {
        return JsonDocument.Parse(json).RootElement.GetProperty("map").Deserialize<TileMapEntry>(Options)!;
    }
}
