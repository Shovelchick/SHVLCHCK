using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Cli.Sounds;

/// <summary>The contents of a file that describes a simple sound. The sounds command makes a WAV file from it.</summary>
internal sealed record SoundDescription
{
    public static DataFormat<SoundDescription> Format { get; } = new(
        "sound", version: 1, "Describes a simple sound. The sounds command makes a WAV file from it.", SoundJson.Default.SoundDescription);

    [DataValue("How long the sound is, in seconds.", Minimum = 0.01, Maximum = 60)]
    public required double Seconds { get; init; }

    [DataValue(
        "How loud the loudest moment is. 1 is the most that a file can hold. Sounds that play at the same time need some room, so "
            + "0.5 to 0.8 is good for most.",
        Minimum = 0.01,
        Maximum = 1)]
    public required double Loudness { get; init; }

    [DataValue(
        "true for a sound that plays again and again, such as music. What still rings at the end then goes on at the beginning, so "
            + "that nobody hears where it repeats. Leave it out for a sound that plays once.")]
    public bool? Repeats { get; init; }

    [DataValue("The tones that are heard together or one after the other.")]
    public required IReadOnlyList<ToneDescription> Tones { get; init; }
}

/// <summary>One tone or noise, or a row of notes that all sound the same way.</summary>
internal sealed record ToneDescription
{
    [DataValue(
        "sine is soft and pure, triangle is a little brighter, square is sharp like an old game, and noise hisses or rumbles without "
            + "a note.")]
    public required ToneKind Kind { get; init; }

    [DataValue("How loud it is compared to the other tones. Only the difference between them counts.", Minimum = 0.001, Maximum = 1)]
    public required double Volume { get; init; }

    [DataValue("When it starts, in seconds from the beginning of the sound. Leave it out for right away.", Minimum = 0, Maximum = 60)]
    public double? Start { get; init; }

    [DataValue(
        "How long it is heard, with its fades, in seconds. In a row of notes this is each note, which can ring into the next one.",
        Minimum = 0.001,
        Maximum = 60)]
    public required double Seconds { get; init; }

    [DataValue(
        "How high it is at its start, in vibrations per second. 440 is the note A4, and twice as much is one octave higher. For noise "
            + "it is how bright it is: 200 rumbles, and 8000 hisses. A row of notes does not need it, except for noise.",
        Minimum = 20,
        Maximum = 20000)]
    public double? Pitch { get; init; }

    [DataValue("How high it is at its end. It gets there evenly. Leave it out when the pitch stays the same.", Minimum = 20, Maximum = 20000)]
    public double? EndPitch { get; init; }

    [DataValue("How long it takes to get loud, in seconds. Leave it out for a sudden start.", Minimum = 0, Maximum = 60)]
    public double? FadeIn { get; init; }

    [DataValue(
        "How long it takes to get silent at its end, in seconds. It falls fast at first and then slowly, like a bell. Without it the "
            + "end can click.",
        Minimum = 0,
        Maximum = 60)]
    public double? FadeOut { get; init; }

    [DataValue(
        "Plays it several times, as a row of notes with spaces between them, such as \"C4 E4 G4 - Bb4 F#5\". A number is the octave, # "
            + "is a half step higher, b is a half step lower, and - is a pause. For noise, only the pauses count.")]
    public string? Notes { get; init; }

    [DataValue("How long after each note the next one starts, in seconds. Only a row of notes has it.", Minimum = 0.01, Maximum = 60)]
    public double? SecondsPerNote { get; init; }
}

/// <summary>What a tone sounds like.</summary>
[JsonConverter(typeof(DataEnumConverter<ToneKind>))]
internal enum ToneKind
{
    Sine,
    Triangle,
    Square,
    Noise,
}

/// <summary>The code that .NET generates for reading sound descriptions.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SoundDescription))]
internal sealed partial class SoundJson : JsonSerializerContext;
