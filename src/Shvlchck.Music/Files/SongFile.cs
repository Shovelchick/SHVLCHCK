using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Core.Data;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Files;

/// <summary>A project file of the Soundtrack Editor, exactly as it was saved.</summary>
/// <remarks>
/// Values that can be null are those for which the editor has a replacement when it opens the file.
/// <see cref="SongFileCompleter"/> puts in the same ones.
/// </remarks>
internal sealed record SongFile
{
    /// <summary>The version of the files that the editor saves.</summary>
    public const int Version = 5;

    public const string AdviceForOlder =
        "The file was saved by an older version of the Soundtrack Editor. Open it in the current one and save it.";

    public static DataFormat<SongFile> Format { get; } =
        new("song", Version, "A project of the Soundtrack Editor.", SongFileJson.Default.SongFile)
        {
            Origin = new DataFileOrigin(
                "schemaVersion",
                AdviceForOlder,
                "The file was saved by a newer version of the Soundtrack Editor than this engine knows, so update the engine.")
            {
                IsOtherProgram = true,
            },
        };

    [DataValue("The song with its settings.")]
    public required SongFileProject Project { get; init; }
}

/// <summary>The song with its settings. The engine does not use every value, but it knows them all.</summary>
internal sealed record SongFileProject
{
    private const string AnyRemix = "None|Simple|Complex|Slower|Sadder|Faster|Happier|HalfTime|Swing|Muffled";

    [DataValue("The notes.")]
    public required SongFileScore Song { get; init; }

    [DataValue("The tempo in beats per minute.", Minimum = 1)]
    public required int Tempo { get; init; }

    [DataValue("How many octaves the pitched parts are moved.", Minimum = -2, Maximum = 2)]
    public required int Octave { get; init; }

    [DataValue("The name of the style that the sounds were taken from.")]
    public required string Style { get; init; }

    [DataValue("The mixer.")]
    public required SongFileMixer Mix { get; init; }

    [DataValue("A file with recorded instruments. The engine always uses its synths.")]
    public string? SoundFont { get; init; }

    [DataValue("How the song should feel.")]
    public Mood? Mood { get; init; }

    [DataValue(
        "The variants of the song that are used.",
        Pattern = $"^({AnyRemix})(, ({AnyRemix}))*$",
        PatternMeaning = "names of remixes with a comma and a space between them, such as Slower, Swing")]
    public string? Remix { get; init; }

    [DataValue("What the editor must not change. The engine does not use it.")]
    public SongFileLocks? Locks { get; init; }

    [DataValue("The name of the song.")]
    public string? Name { get; init; }

    [DataValue("What the song is for.")]
    public string? Description { get; init; }

    [DataValue("Who made the song.")]
    public string? Author { get; init; }

    [DataValue("The version of the song.")]
    public string? Version { get; init; }

    [DataValue("Notes about the song.")]
    public string? Notes { get; init; }

    [DataValue("Legal notices.")]
    public string? Notices { get; init; }

    [DataValue("A website.")]
    public string? Website { get; init; }

    [DataValue("The sounds of the parts.")]
    public SongFileInstruments? Instruments { get; init; }

    [DataValue("The song with its mood and remix, as the editor played it when it saved the file.")]
    public SongFileSnapshot? Snapshot { get; init; }

    [DataValue("The states of a game.")]
    public IReadOnlyList<StateSettings>? States { get; init; }

    [DataValue("The intensity from which each part is heard.")]
    public LayerThresholds? Layers { get; init; }

    [DataValue("The stingers, by their names.")]
    public IReadOnlyDictionary<string, SongFileStinger>? StingerDefinitions { get; init; }
}

/// <summary>The notes. Older files have no section C and no break.</summary>
internal sealed record SongFileScore(
    [property: DataValue("The number that the song was composed from.")] ulong Seed,
    [property: DataValue("The version of the composer.")] int GeneratorVersion,
    [property: DataValue("The first note of the key, from 0 for C to 11 for B.", Minimum = 0, Maximum = 11)] int Tonic,
    [property: DataValue("The scale.")] Mode Mode,
    [property: DataValue("The tempo that the song was composed for.", Minimum = 1)] int Bpm,
    [property: DataValue("Played once at the start.")] Section Intro,
    [property: DataValue("The first section of the loop.")] Section A,
    [property: DataValue("The second section of the loop.")] Section B,
    [property: DataValue("Played once to end the song.")] Section Outro,
    [property: DataValue("The last section of the loop.")] Section? C = null,
    [property: DataValue("A few quiet bars.")] Section? Break = null,
    [property: DataValue("The genre that the song was composed for.")] string Genre = "Adventure");

/// <summary>The mixer. Older files have no pad and no counter-melody.</summary>
internal sealed record SongFileMixer(
    [property: DataValue("The drums.")] MixerChannel Drums,
    [property: DataValue("The bass.")] MixerChannel Bass,
    [property: DataValue("The harmony.")] MixerChannel Harmony,
    [property: DataValue("The melody.")] MixerChannel Melody,
    [property: DataValue("The percussion.")] MixerChannel Percussion,
    [property: DataValue("The pad.")] MixerChannel? Pad = null,
    [property: DataValue("The counter-melody.")] MixerChannel? CounterMelody = null,
    [property: DataValue("How long the reverb lasts, from 0 to 1.")] float RoomSize = 0.5f,
    [property: DataValue("The time from one echo to the next, in beats.")] float EchoBeats = 0.75f,
    [property: DataValue("How much quieter each echo gets, from 0 to 1.")] float EchoFeedback = 0.3f,
    [property: DataValue("The equalizer of the whole song.")] EqualizerBands Master = default);

/// <summary>
/// The sounds of the parts. The programs choose recorded instruments, which the engine does not have. Older files have no pad
/// and no counter-melody.
/// </summary>
internal sealed record SongFileInstruments(
    [property: DataValue("The drum sounds.")] DrumKit DrumKit,
    [property: DataValue("The bass.")] SynthVoice Bass,
    [property: DataValue("The harmony.")] SynthVoice Harmony,
    [property: DataValue("The melody.")] SynthVoice Melody,
    [property: DataValue("Whether the editor can play it with recorded instruments.")] bool Sampled,
    [property: DataValue("The recorded bass.", Minimum = 0, Maximum = 127)] int BassProgram,
    [property: DataValue("The recorded harmony.", Minimum = 0, Maximum = 127)] int HarmonyProgram,
    [property: DataValue("The recorded melody.", Minimum = 0, Maximum = 127)] int MelodyProgram,
    [property: DataValue("The pad.")] SynthVoice? Pad = null,
    [property: DataValue("The counter-melody.")] SynthVoice? CounterMelody = null,
    [property: DataValue("The recorded pad.", Minimum = 0, Maximum = 127)] int? PadProgram = null,
    [property: DataValue("The recorded counter-melody.", Minimum = 0, Maximum = 127)] int? CounterProgram = null);

/// <summary>The song with its mood and remix. It counts only while the fingerprint fits to the rest of the file.</summary>
internal sealed record SongFileSnapshot(
    [property: DataValue("The version of the code that made it.")] int ArrangerVersion,
    [property: DataValue("Tells which notes, mood and remix it was made from.")] string Fingerprint,
    [property: DataValue("What the tempo is multiplied with.")] double TempoScale,
    [property: DataValue("Frequencies above this one are weakened, in hertz.")] float Cutoff,
    [property: DataValue("The changed notes. Null when only the tempo or the frequencies change.")] SongFileScore? Song = null);

/// <summary>A stinger with its other versions.</summary>
internal sealed record SongFileStinger(
    [property: DataValue("How many bars it has.", Minimum = 1, Maximum = MusicTime.MostBars)] int Bars,
    [property: DataValue("Its notes.")] IReadOnlyList<StingerNote> Notes,
    [property: DataValue("Its drums.")] IReadOnlyList<StingerDrum> Drums,
    [property: DataValue("Its other versions.")] IReadOnlyList<StingerVersion> Alternates);

/// <summary>What the editor must not change.</summary>
internal sealed record SongFileLocks(
    [property: DataValue("The locked parts, as one bit for each.")] int Parts = 0,
    [property: DataValue("The locked bars, as one bit for each.")] ulong Bars = 0);

/// <summary>The code that .NET generates to read songs and styles.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase, UseStringEnumConverter = true)]
[JsonSerializable(typeof(SongFile))]
[JsonSerializable(typeof(BuiltInStyle))]
internal sealed partial class SongFileJson : JsonSerializerContext;
