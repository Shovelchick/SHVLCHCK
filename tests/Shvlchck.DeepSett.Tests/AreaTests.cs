using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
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
        Assert.Contains("look.json", mistake.Message, StringComparison.Ordinal);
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
        return Area.Load(folder.Data, GameFiles.AreaFileName, ["water", "soft-ground", "tree", "stone", "post"]);
    }
}
