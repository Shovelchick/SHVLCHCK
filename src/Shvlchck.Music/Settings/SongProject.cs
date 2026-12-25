using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Settings;

/// <summary>Everything in a project of the Soundtrack Editor that decides how the song sounds.</summary>
/// <param name="Score">The notes as they were composed.</param>
/// <param name="BeatsPerMinute">The tempo, before the mood and the remix change it.</param>
/// <param name="Octave">How many octaves the pitched parts are moved.</param>
/// <param name="Instruments">The sound of each part.</param>
/// <param name="Mixer">How the parts are put together.</param>
/// <param name="Mood">How the song should feel.</param>
/// <param name="Remix">Which variants of the song are used.</param>
/// <param name="States">How the song sounds in each state of a game.</param>
/// <param name="Layers">The intensity from which each part is heard.</param>
/// <param name="Stingers">The versions of each stinger, which are one or three.</param>
internal sealed record SongProject(
    Score Score,
    int BeatsPerMinute,
    int Octave,
    Instruments Instruments,
    Mixer Mixer,
    Mood Mood,
    Remix Remix,
    IReadOnlyList<StateSettings> States,
    LayerThresholds Layers,
    IReadOnlyDictionary<SongStinger, IReadOnlyList<StingerVersion>> Stingers);
