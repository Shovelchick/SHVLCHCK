using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Every version of every stinger, written for each chord of the song's key, so that none has to be written while it plays.</summary>
internal sealed class StingerTunes
{
    private const int ChordCount = 7;

    /// <summary>In ticks. A little less than the steps say, so that a note ends before the next one starts.</summary>
    private const int GapAfterNote = MusicTime.TicksPerStep / 4;

    /// <summary>In ticks. Drums ring on by themselves, so it changes little.</summary>
    private const int DrumLength = MusicTime.TicksPerStep / 2;

    private const int DrumVelocity = 110;

    /// <summary>The song's octave does not move the stingers.</summary>
    private const int Octave = 0;

    private static readonly IReadOnlyList<SongLayer> PitchedLayers = [SongLayer.Bass, SongLayer.Harmony, SongLayer.Melody];

    /// <summary>First the stinger, then its version, then the chord.</summary>
    private readonly SectionEvents[][][] tunes;

    /// <param name="stingers">The versions of each stinger.</param>
    /// <param name="score">The song as it is played, for its key.</param>
    public StingerTunes(IReadOnlyDictionary<SongStinger, IReadOnlyList<StingerVersion>> stingers, Score score)
    {
        tunes = [.. Enum.GetValues<SongStinger>().Select(stinger => WriteForAllChords(stingers[stinger], score))];
    }

    public int CountVersions(SongStinger stinger)
    {
        return tunes[(int)stinger].Length;
    }

    /// <param name="stinger">The stinger.</param>
    /// <param name="version">The version, from 0.</param>
    /// <param name="chord">The place of the chord's first note in the scale, from 0 to 6.</param>
    public SectionEvents Get(SongStinger stinger, int version, int chord)
    {
        return tunes[(int)stinger][version][chord];
    }

    private static SectionEvents[][] WriteForAllChords(IReadOnlyList<StingerVersion> versions, Score score)
    {
        return
        [
            .. versions.Select(version => Enumerable.Range(0, ChordCount)
                .Select(chord => new SectionEvents(Write(version, score, chord), Octave))
                .ToArray()),
        ];
    }

    private static Section Write(StingerVersion version, Score score, int chord)
    {
        Track drums = new(
            SongLayer.Drums,
            [.. version.Drums.Select(drum => new Note(drum.Step * MusicTime.TicksPerStep, DrumLength, drum.Pitch, DrumVelocity))]);
        IEnumerable<Track> pitchedTracks = PitchedLayers.Select(layer => new Track(
            layer,
            [.. version.Notes.Where(note => note.Role == layer).Select(note => Write(note, score, chord))]));
        return new Section("", version.Bars, [.. Enumerable.Repeat(chord, version.Bars)], [drums, .. pitchedTracks]);
    }

    private static Note Write(StingerNote note, Score score, int chord)
    {
        int degree = note.Degree + (note.FollowsChord ? chord : 0);
        return new Note(
            note.Step * MusicTime.TicksPerStep,
            (note.Length * MusicTime.TicksPerStep) - GapAfterNote,
            Scales.GetPitch(note.Root + score.Tonic, score.Mode, degree),
            note.Velocity);
    }
}
