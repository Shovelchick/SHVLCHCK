using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Rendering;

/// <summary>A note that starts or ends.</summary>
/// <param name="Tick">When it happens, from the start of the section.</param>
/// <param name="Role">The part that plays it.</param>
/// <param name="IsStart">Whether the note starts. Otherwise it ends.</param>
/// <param name="Pitch">The pitch that is heard, after the octave of the song moved it.</param>
/// <param name="Velocity">How hard it is played.</param>
internal readonly record struct NoteEvent(int Tick, SongLayer Role, bool IsStart, int Pitch, int Velocity);

/// <summary>What happens in one section, in the order of time.</summary>
internal sealed class SectionEvents
{
    private const int SemitonesPerOctave = 12;
    private const int HighestPitch = 127;

    /// <summary>Nothing at all, for the time before the first section.</summary>
    public static readonly SectionEvents Empty = new(new Section("", Bars: 0, Chords: [], Tracks: []), octave: 0);

    /// <param name="section">The section.</param>
    /// <param name="octave">How many octaves the pitched parts are moved.</param>
    public SectionEvents(Section section, int octave)
    {
        LengthInTicks = section.LengthInTicks;
        Chords = section.Chords;
        IEnumerable<NoteEvent> events =
            from track in section.Tracks
            from note in track.Notes
            from noteEvent in ListEvents(note, track.Role, octave, section.LengthInTicks)
            select noteEvent;

        // When a pitch is played twice in a row, the first note must end before the second one starts.
        Events = [.. events.OrderBy(noteEvent => noteEvent.Tick).ThenBy(noteEvent => noteEvent.IsStart)];
    }

    public int LengthInTicks { get; }

    /// <summary>The chord of each bar, as the place of its first note in the scale.</summary>
    public IReadOnlyList<int> Chords { get; }

    public NoteEvent[] Events { get; }

    private static NoteEvent[] ListEvents(Note note, SongLayer role, int octave, int sectionLength)
    {
        int pitch = role.IsDrums() ? note.Pitch : Math.Clamp(note.Pitch + (SemitonesPerOctave * octave), 0, HighestPitch);
        int end = Math.Min(note.Start + note.Length, sectionLength);
        return
        [
            new NoteEvent(note.Start, role, IsStart: true, pitch, note.Velocity),
            new NoteEvent(end, role, IsStart: false, pitch, Velocity: 0),
        ];
    }
}
