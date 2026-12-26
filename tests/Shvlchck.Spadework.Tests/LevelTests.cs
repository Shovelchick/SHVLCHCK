using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>Reads levels with mistakes that only this game can know.</summary>
public sealed class LevelTests : IDisposable
{
    private const string FileName = "levels/test-room.json";
    private const string StartRow = ".S.rR#Ll.d#b..d##...";

    private readonly TemporaryDataFolder files = new();

    public void Dispose()
    {
        files.Dispose();
    }

    [Fact]
    public void TheStartIsInTheMiddleOfItsTile()
    {
        Level level = Level.Read(files.Data, FileName, TestData.ReadRules(files.Data));

        Assert.Equal(("Test room", new Vector2(1.5f, 1f)), (level.Name, level.Start));
        Assert.Equal((20, 11), (level.Map.Columns, level.Map.Rows));
    }

    /// <summary>The room in the tests is a copy. This is the one that players have.</summary>
    [Fact]
    public void TheRealRoomHasEveryKindOfTile()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        TileMap map = Level.Read(data, FileName, TestData.ReadRules(data)).Map;

        IEnumerable<TileShape> shapes = Enumerable.Range(0, map.Columns)
            .SelectMany(column => Enumerable.Range(0, map.Rows).Select(row => map.GetShape(column, row)));

        Assert.Equal(Enum.GetValues<TileShape>(), shapes.Distinct().Order());
    }

    [Theory]
    [InlineData("...rR#Ll.d#b..d##...", 17, 13, "The map has no start.")]
    [InlineData(".S.rR#LlSd#b..d##...", 27, 16, "The map can have only one 'start', and it is already in line 27, column 9.")]
    [InlineData("S..rR#Ll.d#b..d##..q", 27, 27, "The legend does not explain 'q'.", "SHV8001")]
    public void AMistakeInTheMapNamesItsPlace(string row, int line, int column, string expected, string code = "SPADEWORK1")
    {
        files.Change(FileName, StartRow, row);

        AssertMistake($"{code}: {FileName}, line {line}, column {column}: {expected}", code);
    }

    [Fact]
    public void ALevelWithoutAnExitIsAMistake()
    {
        files.Change(FileName, "E...................", "....................");

        AssertMistake($"SPADEWORK1: {FileName}, line 17, column 13: The map has no exit.");
    }

    [Fact]
    public void AStartWithoutRoomNamesItsPlace()
    {
        files.Change(FileName, "...............d#...", ".#.............d#...");

        AssertMistake($"SPADEWORK1: {FileName}, line 27, column 9: The character has no room at the start. It is 0.625 tiles wide");
    }

    [Fact]
    public void AnUnknownMarkNamesItsPlace()
    {
        files.Change(FileName, "{ \"shape\": \"ledge\" }", "{ \"shape\": \"ledge\", \"mark\": \"treasure\" }");

        AssertMistake($"SPADEWORK1: {FileName}, line 22, column 10: The game does not know the mark 'treasure'.");
    }

    [Fact]
    public void TilesWithTheMarkAreLooseEarth()
    {
        files.Change(FileName, "\"#\": { \"shape\": \"solid\" }", "\"#\": { \"shape\": \"solid\", \"mark\": \"loose-earth\" }");

        Level level = Level.Read(files.Data, FileName, TestData.ReadRules(files.Data));

        Assert.True(level.LooseEarth.Contains(0, 0));
        Assert.False(level.LooseEarth.Contains(0, 1));
        Assert.Equal(TileShape.Solid, level.Map.GetShape(0, 0));
    }

    [Fact]
    public void OnlyAWholeTileCanBeLooseEarth()
    {
        files.Change(FileName, "{ \"shape\": \"ledge\" }", "{ \"shape\": \"ledge\", \"mark\": \"loose-earth\" }");

        AssertMistake($"SPADEWORK1: {FileName}, line 22, column 10: The mark 'loose-earth' is only for tiles with the shape 'solid'");
    }

    /// <summary>There is something to dig in every level that players have.</summary>
    [Theory]
    [MemberData(nameof(LevelDesignTests.PlayerLevels), MemberType = typeof(LevelDesignTests))]
    public void TheRealLevelsHaveLooseEarth(string fileName)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);

        Assert.Contains(Level.Read(data, fileName, TestData.ReadRules(data)).Map.Marks, mark => mark.Name == "loose-earth");
    }

    [Fact]
    public void AllMistakesOfAMapAreListed()
    {
        files.Change(FileName, StartRow, ".S.rR#Ll.x#b..d##..");

        string[] lines = Read("SHV8001").Message.Split(Environment.NewLine);

        Assert.Equal(2, lines.Length);
        Assert.Contains("line 27, column 17: The legend", lines[0]);
        Assert.Contains("line 27, column 27: This row has 19 tiles", lines[1]);
    }

    [Fact]
    public void NumbersThatDoNotFitTogetherNameTheirFile()
    {
        files.Change("feel.json", "\"shortestTilesHigh\": 1,", "\"shortestTilesHigh\": 4,");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => FeelFile.Read(files.Data, stepsPerSecond: 60));

        Assert.StartsWith("SPADEWORK1: feel.json: 'shortestTilesHigh' is 4, which is more than 'tilesHigh'", error.Message);
    }

    private void AssertMistake(string expected, string code = DataMistake.ErrorCode)
    {
        Assert.StartsWith(expected, Read(code).Message);
    }

    private ShvlchckException Read(string expectedCode)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Level.Read(files.Data, FileName, TestData.ReadRules(files.Data)));
        Assert.Equal(expectedCode, error.Code);
        return error;
    }
}
