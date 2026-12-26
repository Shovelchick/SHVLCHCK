namespace Shvlchck.Games.Spadework.Playback;

/// <summary>What the music fits to. When several fit, the last one counts.</summary>
internal enum MusicMood
{
    /// <summary>Nothing special happens.</summary>
    Calm,

    /// <summary>A creature is near.</summary>
    EnemyNear,

    /// <summary>The hero can take only a few more hits.</summary>
    NearlyBeaten,

    /// <summary>The hero is at the exit.</summary>
    LevelFinished,
}
