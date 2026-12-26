using Shvlchck.Core;
using Shvlchck.Music;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>music.json</c>: the song, and how it follows what happens. It never changes the game.</summary>
internal sealed record MusicFile
{
    public const string FileName = "music.json";

    public static DataFormat<MusicFile> Format { get; } = new(
        "music", version: 1, "The music of Spadework, and how it follows the game.", SpadeworkJson.Default.MusicFile);

    [DataValue("The song, a project file of the Soundtrack Editor.", FileExtension = ".song")]
    public required string Song { get; init; }

    [DataValue(
        "How loud the music is in a level, from 0 for silent to 1 for as loud as in the song. The player's setting comes on top.",
        Minimum = 0,
        Maximum = 1)]
    public required float Volume { get; init; }

    [DataValue("How loud the music is behind the title, the pause and the other menus where the level stands still.", Minimum = 0, Maximum = 1)]
    public required float MenuVolume { get; init; }

    [DataValue("Which state of the song belongs to what. The names are those in the Soundtrack Editor.")]
    public required MusicStates States { get; init; }

    [DataValue("The short tunes that play over the song.")]
    public required MusicStingers Stingers { get; init; }

    [DataValue("How near a creature has to be.")]
    public required NearDistance EnemyNear { get; init; }

    [DataValue("How long no creature must be near before the music gets calm again, in seconds.", Minimum = 0, Maximum = 60)]
    public required float SecondsBeforeCalm { get; init; }

    [DataValue("She is nearly beaten when she can take only this many hits, or fewer. 0 is never.", Minimum = 0, Maximum = 100)]
    public required int NearlyBeatenHitsLeft { get; init; }
}

/// <summary>Which state of the song belongs to what. When several fit, the last one of these counts.</summary>
internal sealed record MusicStates
{
    [DataValue("Nothing special happens. Also for the title and the choice of a level.")]
    public required string Calm { get; init; }

    [DataValue("A creature is near.")]
    public required string EnemyNear { get; init; }

    [DataValue("She can take only a few more hits.")]
    public required string NearlyBeaten { get; init; }

    [DataValue("She is at the exit. The song plays its outro in this state and ends.")]
    public required string LevelFinished { get; init; }
}

/// <summary>Which short tune plays for what. Each one can be left out.</summary>
internal sealed record MusicStingers
{
    [DataValue("She finds the golden egg. Leave it out for no tune.")]
    public SongStinger? GoldenEgg { get; init; }

    [DataValue("She reaches a checkpoint. Leave it out for no tune.")]
    public SongStinger? Checkpoint { get; init; }

    [DataValue("Something hurts her. Leave it out for no tune.")]
    public SongStinger? Hurt { get; init; }

    [DataValue("That was her last hit, and she goes back to the checkpoint. Leave it out for no tune.")]
    public SongStinger? Beaten { get; init; }

    [DataValue("She reaches the exit. Leave it out for no tune.")]
    public SongStinger? LevelFinished { get; init; }
}

/// <summary>How far from the hero something can be and still counts as near.</summary>
internal sealed record NearDistance
{
    [DataValue("To the left and to the right, in tiles.", Minimum = 0, Maximum = 1000)]
    public required float TilesToEachSide { get; init; }

    [DataValue("Above and below, in tiles.", Minimum = 0, Maximum = 1000)]
    public required float TilesUpAndDown { get; init; }
}
