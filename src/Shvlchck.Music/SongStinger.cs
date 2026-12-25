using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Music;

/// <summary>The short tunes of a song, for things that happen in a game. Every song has all of them.</summary>
/// <remarks>Song files use the names. In the data files of a game they start with a small letter, such as "levelUp".</remarks>
[JsonConverter(typeof(DataEnumConverter<SongStinger>))]
public enum SongStinger
{
    /// <summary>The player has won.</summary>
    Victory,

    /// <summary>The player has reached the next level.</summary>
    LevelUp,

    /// <summary>The game is lost.</summary>
    GameOver,

    /// <summary>The player has picked up something valuable.</summary>
    ItemGet,

    /// <summary>The player has finished a larger task.</summary>
    QuestComplete,

    /// <summary>An enemy has seen the player.</summary>
    Danger,

    /// <summary>A strong enemy arrives.</summary>
    BossAppears,

    /// <summary>The player has found a secret.</summary>
    Discovery,

    /// <summary>The game was saved, or the player can go on from here.</summary>
    Checkpoint,

    /// <summary>The player has lost a life, and the game goes on.</summary>
    PlayerDeath,

    /// <summary>There is only a little time left.</summary>
    LowTime,

    /// <summary>The player has solved a puzzle.</summary>
    PuzzleSolved,

    /// <summary>The player comes to a new place.</summary>
    AreaEntered,

    /// <summary>Something did not work, such as a locked door.</summary>
    Failure,

    /// <summary>Help arrives in the middle of a fight.</summary>
    Reinforcements,
}
