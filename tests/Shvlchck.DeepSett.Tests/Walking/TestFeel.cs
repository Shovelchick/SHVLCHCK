using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.TileMaps;
using Shvlchck.Tests.Shared;

namespace Shvlchck.DeepSett.Tests.Walking;

/// <summary>Round numbers for the tests of walking, so that tuning the game does not break them.</summary>
internal static class TestFeel
{
    public const int StepsPerSecond = 60;

    public static WalkFeel Usual { get; } = new()
    {
        Box = new BoxSize { TilesWide = 0.625f, TilesHigh = 0.375f },
        TilesPerSecond = 6f,
        SlowShare = 0.5f,
        SecondsToFullSpeed = 0.1f,
        SecondsToStop = 0.1f,
        SecondsToTurn = 0.05f,
        CornerHelp = new CornerHelp { TilesAside = 0.25f, MostLean = 0.25f },
        LeanToTurn = 1.25f,
    };

    /// <summary>Gets the same without any time to speed up or stop, for tests that calculate a place.</summary>
    public static WalkFeel AtOnce { get; } = Usual with { SecondsToFullSpeed = 0f, SecondsToStop = 0f, SecondsToTurn = 0f };

    /// <summary>Makes a map that is closed on all sides, from the top row to the bottom row.</summary>
    public static TileMap ReadMap(params string[] rows)
    {
        TileMap map = MapDrawing.Read(rows);
        map.IsSolidAboveAndBelow = true;
        return map;
    }

    /// <summary>Makes an empty map that is closed on all sides.</summary>
    public static TileMap CreateField(int columns, int rows)
    {
        return ReadMap([.. Enumerable.Repeat(new string('.', columns), rows)]);
    }
}
