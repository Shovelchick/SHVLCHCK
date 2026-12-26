using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Everything in a level must be where it can work. The message says what is wrong with it.</summary>
public sealed class LevelMistakeTests
{
    private static readonly PlatformEntry ToTheRight = new() { TilesRight = 3f, TilesUp = 0f, SecondsOneWay = 1f, SecondsWaiting = 0f };

    [Theory]
    [InlineData("S....^..", "########", null)]
    [InlineData("S....^..", "#####%##", "The mark 'spikes' needs a tile with the shape 'solid' below it that is no loose earth")]
    [InlineData("S....C..", "#####=##", "The mark 'checkpoint' needs a tile with the shape 'solid' below it")]
    [InlineData("S....E..", "#####.##", "The mark 'exit' needs a tile with the shape 'solid' below it")]
    [InlineData("S....B..", "#####%##", null)]
    [InlineData("S....F..", "#####.##", "The frog has no ground.")]
    [InlineData("S..O.O..", "########", "The map can have only one 'golden-egg', and it is already in line 1")]
    [InlineData("S..E.E..", "########", "The map can have only one 'exit', and it is already in line 1")]
    [InlineData("S..O....", "###g####", "The map can have only one 'golden-egg', and it is already in line 1")]
    [InlineData("S..V....", "########", null)]
    [InlineData("S.V.....", "########", "The bee needs air for its whole way. It flies 2 tiles to each side")]
    [InlineData("S..V.#..", "########", "The bee needs air for its whole way.")]
    public void EveryPieceNeedsAPlaceWhereItWorks(string row, string ground, string? expected)
    {
        // The bee flies up and down as well, so the row of the pieces is in the middle of the air.
        string[] rows = row.Contains('V') ? ["........", "........", row, "#.......", ground] : ["........", "........", row, ground];

        AssertMistake(rows, platform: null, expected);
    }

    [Theory]
    [InlineData("S..PP...", null)]
    [InlineData("S...PP..", "The platform 'platform' needs air for its whole way and must stay in the map. It is 2 tiles wide")]
    [InlineData("S..PP.#.", "The platform 'platform' needs air for its whole way")]
    [InlineData("S.......", "The map does not have the platform 'platform'.")]
    public void APlatformNeedsAirForItsWholeWay(string row, string? expected)
    {
        AssertMistake(["........", "........", row, "########"], ToTheRight, expected);
    }

    [Fact]
    public void ThereIsRoomForHerAtACheckpoint()
    {
        AssertMistake(
            [
                "........",
                "...#....",
                "S..C....",
                "########",
            ],
            platform: null,
            "The character has no room at the checkpoint.");
    }

    [Fact]
    public void PlatformsWithTheSameNameAreSeveralOnesWithTheSameWay()
    {
        Games.Spadework.Level level = RoomDrawing.Read(
            [
                "...........",
                "S.PP..P....",
                "...........",
                "#PPP.......",
            ],
            ToTheRight);

        Assert.Equal([2, 1, 3], level.Contents.Platforms.Select(platform => platform.TilesWide));
    }

    private static void AssertMistake(string[] rows, PlatformEntry? platform, string? expected)
    {
        RoomDrawing.TryRead(rows, platform, rules: null, out IReadOnlyList<MapMistake> mistakes);

        if (expected is null)
        {
            Assert.Empty(mistakes);
        }
        else
        {
            Assert.StartsWith(expected, Assert.Single(mistakes).Message);
        }
    }
}
