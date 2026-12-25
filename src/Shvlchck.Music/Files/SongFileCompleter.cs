using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Files;

/// <summary>Puts in what a file leaves out, with the same values as the editor's loader.</summary>
/// <remarks>The file must have passed <see cref="SongFileChecker"/>.</remarks>
internal static class SongFileCompleter
{
    /// <summary>The longest break that is made from section A.</summary>
    private const int MostBreakBars = 4;

    public static SongProject Complete(SongFileProject project)
    {
        BuiltInStyle? style = BuiltInStyle.Find(project.Style);
        return new SongProject(
            Complete(project.Song),
            project.Tempo,
            project.Octave,
            Complete(project.Instruments, style),
            Complete(project.Mix, style),
            project.Mood ?? default,
            project.Remix is null ? Remix.None : Enum.Parse<Remix>(project.Remix),
            Complete(project.States),
            project.Layers ?? new LayerThresholds(),
            project.StingerDefinitions!.ToDictionary(pair => Enum.Parse<StingerKind>(pair.Key), pair => ListVersions(pair.Value)));
    }

    public static Score Complete(SongFileScore song)
    {
        Score score = new(
            song.Seed,
            song.GeneratorVersion,
            song.Tonic,
            song.Mode,
            song.Bpm,
            song.Intro,
            song.A,
            song.B,
            song.C ?? song.B with { Name = "c" },
            song.Break ?? MakeBreak(song.A),
            song.Outro,
            song.Genre);
        return score.ChangeSections(AddMissingTracks);
    }

    private static Section MakeBreak(Section a)
    {
        int bars = Math.Min(MostBreakBars, a.Bars);
        int end = bars * MusicTime.TicksPerBar;
        return new Section(
            "break", bars, [.. a.Chords.Take(bars)], [.. a.Tracks.Select(track => track with { Notes = ShortenForBreak(track, end) })]);
    }

    private static IReadOnlyList<Note> ShortenForBreak(Track track, int end)
    {
        bool isSilent = track.Role is SongLayer.Drums or SongLayer.Melody;
        return isSilent
            ? []
            : [
                .. track.Notes
                    .Where(note => note.Start < end)
                    .Select(note => note with { Length = Math.Min(note.Length, end - note.Start) }),
            ];
    }

    private static Section AddMissingTracks(Section section)
    {
        IEnumerable<Track> missingTracks = SongFileChecker.RolesThatCanBeMissing
            .Where(role => section.Tracks.All(track => track.Role != role))
            .Select(role => new Track(role, []));
        return section with { Tracks = [.. section.Tracks, .. missingTracks] };
    }

    /// <summary>The checker made sure that there is a style if something is missing.</summary>
    private static Instruments Complete(SongFileInstruments? instruments, BuiltInStyle? style)
    {
        return instruments is null
            ? new Instruments(style!.DrumKit, style.Bass, style.Harmony, style.Melody, style.Pad, style.CounterMelody)
            : new Instruments(
                instruments.DrumKit,
                instruments.Bass,
                instruments.Harmony,
                instruments.Melody,
                instruments.Pad ?? style!.Pad,
                instruments.CounterMelody ?? style!.CounterMelody);
    }

    private static Mixer Complete(SongFileMixer mixer, BuiltInStyle? style)
    {
        return new Mixer(
            mixer.Drums,
            mixer.Bass,
            mixer.Harmony,
            mixer.Melody,
            mixer.Percussion,
            mixer.Pad ?? style!.Mix.Pad!,
            mixer.CounterMelody ?? style!.Mix.CounterMelody!,
            mixer.RoomSize,
            mixer.EchoBeats,
            mixer.EchoFeedback,
            mixer.Master);
    }

    /// <summary>A song that has states keeps them, and gets those that were added to the editor later.</summary>
    private static IReadOnlyList<StateSettings> Complete(IReadOnlyList<StateSettings>? states)
    {
        return states is null
            ? StateSettings.BuiltIn
            : [.. states, .. StateSettings.BuiltIn.Where(builtIn => states.All(state => state.Name != builtIn.Name))];
    }

    private static IReadOnlyList<StingerVersion> ListVersions(SongFileStinger stinger)
    {
        return [new StingerVersion(stinger.Bars, stinger.Notes, stinger.Drums), .. stinger.Alternates];
    }
}
