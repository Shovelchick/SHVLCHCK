using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Music.Notes;

/// <summary>One note. Pitches are numbered as in MIDI, where 60 is the C in the middle.</summary>
[method: JsonConstructor]
internal readonly record struct Note(
    [property: DataValue("When it starts, in ticks from the start of the section. A beat has 480 ticks.", Minimum = 0)]
    int Start,
    [property: DataValue("How long it lasts, in ticks.", Minimum = 1)]
    int Length,
    [property: DataValue("Its pitch as in MIDI, where 60 is the C in the middle.", Minimum = 0, Maximum = 127)]
    int Pitch,
    [property: DataValue("How hard it is played.", Minimum = 1, Maximum = 127)]
    int Velocity);

/// <summary>The notes that one part plays in one section.</summary>
internal sealed record Track(
    [property: DataValue("The part.")] SongLayer Role,
    [property: DataValue("What it plays.")] IReadOnlyList<Note> Notes);

/// <summary>A stretch of music, with one chord for each bar.</summary>
internal sealed record Section(
    [property: DataValue("The name that the editor shows.")]
    string Name,
    [property: DataValue("How many bars it has.", Minimum = 1, Maximum = MusicTime.MostBars)]
    int Bars,
    [property: DataValue("The chord of each bar, as the place of its first note in the scale.", Minimum = 0, Maximum = 6)]
    IReadOnlyList<int> Chords,
    [property: DataValue("The parts.")]
    IReadOnlyList<Track> Tracks)
{
    [JsonIgnore]
    public int LengthInTicks => Bars * MusicTime.TicksPerBar;
}

/// <summary>All notes of a song.</summary>
/// <param name="Seed">The number from which the editor composed it.</param>
/// <param name="GeneratorVersion">The version of the editor's composer.</param>
/// <param name="Tonic">The first note of the key, from 0 for C to 11 for B.</param>
/// <param name="Mode">The scale.</param>
/// <param name="BeatsPerMinute">The tempo that it was composed for. The project has the one that is played.</param>
/// <param name="Intro">Played once at the start.</param>
/// <param name="A">The first section of the loop.</param>
/// <param name="B">The second section of the loop.</param>
/// <param name="C">The last section of the loop.</param>
/// <param name="Break">Played only when a game asks for it.</param>
/// <param name="Outro">Played once to end the song.</param>
/// <param name="Genre">The genre that it was composed for.</param>
internal sealed record Score(
    ulong Seed,
    int GeneratorVersion,
    int Tonic,
    Mode Mode,
    int BeatsPerMinute,
    Section Intro,
    Section A,
    Section B,
    Section C,
    Section Break,
    Section Outro,
    string Genre)
{
    /// <summary>What repeats after the intro.</summary>
    public static IReadOnlyList<SongSection> Loop { get; } = [SongSection.A, SongSection.B, SongSection.A, SongSection.C];

    public Section this[SongSection kind] => kind switch
    {
        SongSection.Intro => Intro,
        SongSection.A => A,
        SongSection.B => B,
        SongSection.C => C,
        SongSection.Break => Break,
        SongSection.Outro => Outro,
        _ => throw new ArgumentOutOfRangeException(nameof(kind), kind, "There is no such section."),
    };

    /// <summary>Changes every section in the same way.</summary>
    public Score ChangeSections(Func<Section, Section> change)
    {
        return this with
        {
            Intro = change(Intro),
            A = change(A),
            B = change(B),
            C = change(C),
            Break = change(Break),
            Outro = change(Outro),
        };
    }
}
