using Shvlchck.Games.Spadework.Platforming;

namespace Shvlchck.Spadework.Tests.Platforming;

/// <summary>Numbers for tests, so that tuning the real ones does not break them.</summary>
internal static class TestFeel
{
    public const int StepsPerSecond = 60;

    /// <summary>Speeds change at once, so a test knows where the character is after each step.</summary>
    public static SpeedChange AtOnce { get; } = new() { SecondsToFullSpeed = 0f, SecondsToStop = 0f, SecondsToTurn = 0f };

    public static CharacterFeel Normal { get; } = new()
    {
        Size = new CharacterSize { TilesWide = 0.625f, TilesHigh = 1.875f },
        Run = new RunFeel
        {
            TilesPerSecond = 6f,
            OnGround = new SpeedChange { SecondsToFullSpeed = 0.2f, SecondsToStop = 0.1f, SecondsToTurn = 0.05f },
            InAir = new SpeedChange { SecondsToFullSpeed = 0.4f, SecondsToStop = 0.3f, SecondsToTurn = 0.15f },
        },
        Jump = new JumpFeel
        {
            TilesHigh = 3.25f,
            ShortestTilesHigh = 1f,
            SecondsToTop = 0.4f,
            SecondsToFall = 0.3f,
            FastestFallTilesPerSecond = 25f,
            DownToDrop = 0.6f,
        },
        Helps = new JumpHelps { SecondsToJumpAfterEdge = 0.1f, SecondsToJumpBeforeLanding = 0.15f, CornerNudgeTiles = 0.2f },
    };

    public static CharacterFeel WithSpeed(float tilesPerSecond)
    {
        return Normal with { Run = new RunFeel { TilesPerSecond = tilesPerSecond, OnGround = AtOnce, InAir = AtOnce } };
    }
}
