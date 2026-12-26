using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.DeepSett.Tests;

public sealed class AreaTests
{
    [Fact]
    public void AnAreaKnowsItsWallsAndMarks()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea(
            "#~.T",
            "#S,.");

        Area area = Load(folder);

        Assert.Equal(new Vector2(1.5f, 0f), area.Start);
        Assert.Equal((true, false, false), (area.IsWall(0, 0), area.IsWall(1, 1), area.IsWall(3, 1)));
        Assert.Equal(
            (null, "water", null, "tree", "soft-ground"),
            (area.GetMark(0, 1), area.GetMark(1, 1), area.GetMark(2, 1), area.GetMark(3, 1), area.GetMark(2, 0)));
        Assert.Equal((null, false), (area.GetMark(-1, 0), area.IsWall(-1, 0)));

        // She cannot walk through a tree or water, nor out of the area.
        Assert.Equal((TileShape.Solid, TileShape.Solid), (area.Map.GetShape(3, 1), area.Map.GetShape(1, 1)));
        Assert.Equal((TileShape.Solid, TileShape.Solid), (area.Map.GetShape(1, 2), area.Map.GetShape(1, -1)));
    }

    [Theory]
    [InlineData("...", "has 0 tiles with the mark 'start'")]
    [InlineData("S.S", "has 2 tiles with the mark 'start'")]
    public void AnAreaNeedsExactlyOneStart(string row, string expected)
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea(row);

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains(expected, mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AMarkWithoutAPictureIsAMistakeWithItsPlace()
    {
        using TemporaryDataFolder folder = new();
        folder.Change("areas/test-area.json", "\"mark\": \"tree\"", "\"mark\": \"trea\"");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains("line ", mistake.Message, StringComparison.Ordinal);
        Assert.Contains("'trea'", mistake.Message, StringComparison.Ordinal);
        Assert.Contains("world/things.json", mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void SlopesAreOnlyForTheViewFromTheSide()
    {
        using TemporaryDataFolder folder = new();
        folder.Change("areas/test-area.json", "\"#\": { \"shape\": \"solid\" }", "\"#\": { \"shape\": \"steepUpRight\" }");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains("'#'", mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnAreaKnowsWhereItsEnemiesLive()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea("r..b", "S~#t");

        Area area = Load(folder);

        Assert.Equal(
            [new EnemyHome(EnemyKind.Boar, (3, 1)), new EnemyHome(EnemyKind.Rat, (0, 1)), new EnemyHome(EnemyKind.Toad, (3, 0))],
            area.Enemies.OrderBy(enemy => enemy.Kind.ToString()));
        Assert.True(area.IsHigh(2, 0));
        Assert.False(area.IsHigh(1, 0));
        Assert.True(area.IsHigh(-1, 0));
        Assert.True(area.IsHighAnywhere(GroundBox.Around(new Vector2(1.9f, 0.5f), 0.4f)));
        Assert.False(area.IsHighAnywhere(GroundBox.Around(new Vector2(1.7f, 0.5f), 0.4f)));
    }

    [Fact]
    public void AnEnemyInAWallIsAMistake()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea("S.r");
        folder.Change("areas/test-area.json", "{ \"shape\": \"empty\", \"mark\": \"rat\" }", "{ \"shape\": \"solid\", \"mark\": \"rat\" }");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains("'rat' is where an enemy lives", mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void AnUnknownPlaceIsAMistakeThatListsAllPlaces()
    {
        using TemporaryDataFolder folder = new();
        folder.Change("areas/test-area.json", "\"place\": \"forest\"", "\"place\": \"desert\"");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains("'desert'", mistake.Message, StringComparison.Ordinal);
        Assert.Contains("burrow, forest, village", mistake.Message, StringComparison.Ordinal);
    }

    /// <summary>Whoever looks at the picture must be able to say where she can walk.</summary>
    [Theory]
    [InlineData("tree", "empty", "a thing that stands there")]
    [InlineData("water", "empty", "water")]
    [InlineData("flowers", "solid", "a thing that lies flat")]
    [InlineData("soft-ground", "solid", "ground to walk on")]
    [InlineData("baker", "empty", "a villager")]
    [InlineData("honeyguide", "solid", "where a bird sits")]
    public void ATileMustBeAsItLooks(string mark, string shape, string meaning)
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea("S.T");
        folder.Change("areas/test-area.json", "{ \"shape\": \"solid\", \"mark\": \"tree\" }", $"{{ \"shape\": \"{shape}\", \"mark\": \"{mark}\" }}");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));

        Assert.Contains($"The mark '{mark}' is {meaning}", mistake.Message, StringComparison.Ordinal);
    }

    /// <summary>The house is 5 tiles wide and 3 deep, and its mark is on the lower left one.</summary>
    [Theory]
    [InlineData(null, "ooooo", "ooooo", "Toooo", "S....")]
    [InlineData("Put its mark on the lower left one", "ooooo", "oo.oo", "Toooo", "S....")]
    [InlineData("Put its mark on the lower left one", "ooooo", "ooooo", "ooooT", "S....")]
    [InlineData("no thing covers it", "oooooo", "ooooo.", "Toooo.", "S.....")]
    public void AHouseCoversAllItsTiles(string? expected, params string[] rows)
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea(rows);
        folder.Change("areas/test-area.json", "\"mark\": \"tree\"", "\"mark\": \"house\"");
        folder.Change("areas/test-area.json", "\"mark\": \"stone\"", "\"mark\": \"covered\"");

        if (expected is null)
        {
            Assert.False(Load(folder).IsWall(1, 2));
            return;
        }

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => Load(folder));
        Assert.Contains(expected, mistake.Message, StringComparison.Ordinal);
    }

    /// <summary>The game reads only the area that she is in, so a mistake in another one would show up late.</summary>
    [Fact]
    public void EveryAreaOfTheGameCanBeUsed()
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        IReadOnlyList<string> names = AreasFile.Read(data).Areas;
        IEnumerable<string> files = data.FileNames.Where(name => name.StartsWith("areas/", StringComparison.Ordinal));
        Assert.Equal(files.Order(StringComparer.Ordinal), names.Order(StringComparer.Ordinal));

        Area[] areas = [.. names.Select(name => GameFiles.Read(data, stepsPerSecond: 60, name).Area)];

        Assert.Superset(new HashSet<string> { "village", "forest", "burrow" }, areas.Select(area => area.Place).ToHashSet());
    }

    [Fact]
    public void AListWithoutAreasIsAMistake()
    {
        using TemporaryDataFolder folder = new();
        folder.Change("areas.json", "\"areas/test-area.json\"", "");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => GameFiles.Read(folder.Data, stepsPerSecond: 60));

        Assert.Contains("areas.json: 'areas' is empty", mistake.Message, StringComparison.Ordinal);
    }

    [Fact]
    public void ABoxThatHasNoRoomAtTheStartIsAMistake()
    {
        using TemporaryDataFolder folder = new();
        folder.DrawArea("#.#", "#S#");
        folder.Change("walk.json", "\"tilesWide\": 0.625", "\"tilesWide\": 1.5");

        ShvlchckException mistake = Assert.Throws<ShvlchckException>(() => GameFiles.Read(folder.Data, stepsPerSecond: 60));

        Assert.Contains("too large", mistake.Message, StringComparison.Ordinal);
    }

    private static Area Load(TemporaryDataFolder folder)
    {
        LookFile look = folder.Data.Read(LookFile.FileName, LookFile.Format);
        return Area.Load(folder.Data, "areas/test-area.json", AreaPictures.Read(folder.Data, look));
    }
}
