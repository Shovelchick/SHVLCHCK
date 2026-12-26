using System.Text.Json.Nodes;
using SHVLCHCK.Soundtrack.Core;

namespace Shvlchck.SongReferences;

/// <summary>A small song for each style. Together they use every setting that changes the sound.</summary>
internal static class ReferenceSongs
{
    /// <summary>A song that leaves out everything that the editor can put in by itself.</summary>
    public const string SparseFileName = "sparse.json";

    private static readonly Tone Smile = new(Low: 6, LowMid: -2, Mid: -5, HighMid: 1.5f, High: 7);
    private static readonly Tone Extreme = new(Low: 12, LowMid: -12, Mid: 12, HighMid: -12, High: 12);

    /// <summary>The names of the files with their songs.</summary>
    public static IReadOnlyDictionary<string, Project> All { get; } = new Dictionary<string, Project>
    {
        // Nothing is changed, and the stingers have three versions.
        ["chiptune.json"] = Create(7, "Adventure", "Chiptune", tempo: 150, stingerVersions: 3),

        // The editor saves the arrangement, with other notes.
        ["electronic.json"] = Create(66, "Rock", "Electronic", tempo: 160) with
        {
            Mood = new Mood(Energy: 0.6f, Tension: 0.8f),
        },

        // Sampled in the editor. The engine plays it with its synths, as the editor does without a SoundFont.
        ["realistic.json"] = ChangeMixer(Create(5, "Classical", "Realistic", tempo: 120), mix => mix with
        {
            Bass = mix.Bass with { Eq = Smile },
            Melody = mix.Melody with { Eq = Extreme, Mute = true },
            Master = new Tone(High: -9),
        }) with { Octave = 1, Mood = new Mood(Energy: -0.7f, Tension: -0.5f) },

        // Dark, with the longest reverb and the shortest echo.
        ["softpads.json"] = ChangeMixer(Create(9, "Horror", "Soft pads", tempo: 100), mix => mix with
        {
            Pad = mix.Pad with { Echo = 0.7f },
            RoomSize = 1,
            EchoBeats = 0.1f,
            EchoFeedback = 1,
        }) with { Mood = new Mood(Brightness: -0.6f), Octave = -1 },

        // So loud that peaks are rounded off, with an equalizer on everything.
        ["retrosynth.json"] = ChangeMixer(Create(27, "Synthwave", "Retro synth", tempo: 118), mix => mix with
        {
            Drums = mix.Drums with { Volume = 2, Eq = Extreme, Pan = -1 },
            Harmony = mix.Harmony with { Volume = 1.7f, Pan = 1, Eq = Smile },
            Percussion = mix.Percussion with { Echo = 0.5f, Eq = Smile },
            Master = Smile,
        }) with { Remix = Remix.Muffled | Remix.Faster },

        // Only three parts are heard.
        ["handheld.json"] = ChangeMixer(Create(34, "Pop", "Handheld", tempo: 132), mix => mix with
        {
            Drums = mix.Drums with { Solo = true },
            Melody = mix.Melody with { Solo = true, Reverb = 1, Echo = 1 },
            CounterMelody = mix.CounterMelody with { Solo = true },
            EchoBeats = 1.5f,
        }) with { Remix = Remix.Happier | Remix.Swing | Remix.HalfTime | Remix.Complex, Octave = -2 },
    };

    /// <summary>Makes a fast song with the editor's own stingers, and with a state that is just below what the drums need.</summary>
    public static Project CreateWithStingers()
    {
        const float DrumsThreshold = 0.6f;
        Project project = Create(12, "Adventure", "Chiptune", tempo: 240);
        return project with
        {
            StingerDefinitions = Stingers.Defaults,
            States = [.. StateSettings.Defaults, new StateSettings("quieter", DrumsThreshold - 0.08f, 5000, [Role.Melody])],
            Layers = new LayerThresholds(Drums: DrumsThreshold, Hysteresis: 0.1f),
        };
    }

    /// <summary>Saves a song with the editor's code, and then takes out the spaces to keep the file small.</summary>
    public static void Save(Project song, string path)
    {
        ProjectFile.Save(path, song);
        WriteWithoutSpaces(path, JsonNode.Parse(File.ReadAllText(path))!);
    }

    public static void WriteWithoutSpaces(string path, JsonNode file)
    {
        File.WriteAllText(path, file.ToJsonString() + "\n");
    }

    /// <summary>Makes the file of a song that could have been saved before the editor had some of its features.</summary>
    public static JsonNode MakeSparse(string pathToCompleteSong, string style)
    {
        JsonNode file = JsonNode.Parse(File.ReadAllText(pathToCompleteSong))!;
        JsonObject project = file["project"]!.AsObject();
        project["style"] = style;
        Remove(
            project,
            "soundFont", "remix", "mood", "locks", "name", "description", "author", "version", "notes", "notices", "website",
            "instruments", "snapshot", "states", "layers");
        JsonObject song = project["song"]!.AsObject();
        Remove(song, "c", "break", "genre");
        RemoveParts(song);
        JsonObject mixer = project["mix"]!.AsObject();
        Remove(mixer, "pad", "counterMelody", "roomSize", "echoBeats", "echoFeedback", "master");
        Remove(mixer["bass"]!.AsObject(), "volume", "pan", "reverb", "echo", "mute", "solo", "eq");
        return file;
    }

    private static void RemoveParts(JsonObject song)
    {
        foreach (string section in new[] { "intro", "a", "b", "outro" })
        {
            JsonArray tracks = song[section]!["tracks"]!.AsArray();

            foreach (JsonNode? track in tracks.Where(track => (string)track!["role"]! is "Pad" or "CounterMelody").ToList())
            {
                tracks.Remove(track);
            }
        }
    }

    private static void Remove(JsonObject group, params string[] names)
    {
        foreach (string name in names)
        {
            group.Remove(name);
        }
    }

    private static Project Create(ulong seed, string genre, string style, int tempo, int stingerVersions = 1)
    {
        Project project = Project.FromSeed(seed, genre, style);
        return project with
        {
            Song = Shorten(project.Song),
            Tempo = tempo,
            StingerDefinitions = Enum.GetValues<StingerKind>().ToDictionary(kind => kind, _ => MakeStinger(stingerVersions)),
        };
    }

    private static Project ChangeMixer(Project project, Func<Mix, Mix> change)
    {
        return project with { Mix = change(project.Mix) };
    }

    private static Song Shorten(Song song)
    {
        foreach (SectionKind kind in Enum.GetValues<SectionKind>())
        {
            Section section = song[kind];
            int bars = kind == SectionKind.A ? 2 : 1;
            song = song.With(kind, section with
            {
                Bars = bars,
                Chords = [.. section.Chords.Take(bars)],
                Tracks = [.. section.Tracks.Select(track => ShortenTrack(track, bars * Music.TicksPerBar))],
            });
        }

        return song;
    }

    private static Track ShortenTrack(Track track, int end)
    {
        return track with { Notes = [.. track.Notes.Where(note => note.Start < end)] };
    }

    private static StingerDefinition MakeStinger(int versionCount)
    {
        StingerDefinition stinger = new(
            Bars: 1,
            [new StingerNote(Role.Melody, Step: 0, Length: 4, Root: 60, Degree: 2, Velocity: 100, FollowsChord: true)],
            [new StingerDrum(Step: 8, Pitch: 36)]);
        IEnumerable<StingerDefinition> alternates = Enumerable.Range(2, versionCount - 1).Select(bars => stinger with { Bars = bars });
        return stinger with { Alternates = [.. alternates] };
    }
}
