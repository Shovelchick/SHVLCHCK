using Shvlchck.Core;
using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Settings;

/// <summary>The short tunes that every song has, for things that happen in a game.</summary>
internal enum StingerKind
{
    Victory,
    LevelUp,
    GameOver,
    ItemGet,
    QuestComplete,
    Danger,
    BossAppears,
    Discovery,
    Checkpoint,
    PlayerDeath,
    LowTime,
    PuzzleSolved,
    AreaEntered,
    Failure,
    Reinforcements,
}

/// <summary>A note of a stinger, which follows the key of the song.</summary>
internal sealed record StingerNote(
    [property: DataValue("The part that plays it.")]
    SongLayer Role,
    [property: DataValue("When it starts, in steps. A bar has 16 steps.", Minimum = 0)]
    int Step,
    [property: DataValue("How long it lasts, in steps.", Minimum = 1)]
    int Length,
    [property: DataValue("The pitch of the first note of the scale when the key is C.", Minimum = 0, Maximum = 127)]
    int Root,
    [property: DataValue("The place in the scale, where 0 is the first note.", Minimum = -127, Maximum = 127)]
    int Degree,
    [property: DataValue("How hard it is played.", Minimum = 1, Maximum = 127)]
    int Velocity,
    [property: DataValue("Whether it moves with the chord that the song plays at the time.")]
    bool FollowsChord);

/// <summary>A drum hit of a stinger.</summary>
internal sealed record StingerDrum(
    [property: DataValue("When it is played, in steps. A bar has 16 steps.", Minimum = 0)] int Step,
    [property: DataValue("Which drum, as in MIDI.", Minimum = 0, Maximum = 127)] int Pitch);

/// <summary>One version of a stinger.</summary>
internal sealed record StingerVersion(
    [property: DataValue("How many bars it has.", Minimum = 1, Maximum = MusicTime.MostBars)] int Bars,
    [property: DataValue("Its notes.")] IReadOnlyList<StingerNote> Notes,
    [property: DataValue("Its drums.")] IReadOnlyList<StingerDrum> Drums);
