namespace Shvlchck.Games.Breakout.Rules;

/// <summary>What can happen in a step that a player should hear.</summary>
internal enum MatchEventKind
{
    PaddleHit,
    WallHit,

    /// <summary>The brick takes at least one more hit.</summary>
    BrickHit,

    BrickBroken,
    BallLost,
    LevelWon,
    GameWon,
    GameLost,
}

/// <summary>Something that happened in a step.</summary>
/// <param name="Kind">What it was.</param>
/// <param name="X">Where the ball was, with 0 in the middle of the field.</param>
internal readonly record struct MatchEvent(MatchEventKind Kind, float X);
