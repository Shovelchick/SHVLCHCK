using Shvlchck.Core;
using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Settings;

/// <summary>How a song sounds while the game is in a state, such as "combat".</summary>
internal sealed record StateSettings(
    [property: DataValue("The name that the game uses.")]
    string Name,
    [property: DataValue("How much is going on. Higher values bring in more parts.", Minimum = 0, Maximum = 1)]
    float Intensity,
    [property: DataValue("Frequencies above this one are weakened, in hertz.", Maximum = 16_000)]
    float Cutoff,
    [property: DataValue("The parts that are silent whatever the intensity is.")]
    IReadOnlyList<SongLayer> Muted)
{
    /// <summary>The states that every song has. The editor cannot remove them.</summary>
    public static IReadOnlyList<string> RequiredNames { get; } = ["exploration", "combat", "low health"];

    /// <summary>The editor's own states. Songs that do not have them get them.</summary>
    public static IReadOnlyList<StateSettings> BuiltIn { get; } =
    [
        new("exploration", 0.4f, 16_000, []),
        new("combat", 1, 16_000, [SongLayer.CounterMelody]),
        new("low health", 0.55f, 800, [SongLayer.Melody, SongLayer.CounterMelody]),
        new("safe", 0.35f, 16_000, [SongLayer.Drums, SongLayer.Bass, SongLayer.Percussion, SongLayer.Pad, SongLayer.CounterMelody]),
        new("stealth", 0.8f, 16_000, [SongLayer.Drums, SongLayer.Harmony, SongLayer.Melody, SongLayer.Pad, SongLayer.CounterMelody]),
        new("chase", 1, 16_000, [SongLayer.Melody, SongLayer.Pad, SongLayer.CounterMelody]),
        new("boss", 1, 16_000, []),
        new("paused", 0.2f, 600, [SongLayer.Drums, SongLayer.Melody, SongLayer.Percussion, SongLayer.Pad, SongLayer.CounterMelody]),
    ];
}

/// <summary>The intensity from which each part is heard.</summary>
internal sealed record LayerThresholds(
    [property: DataValue("The intensity from which the drums are heard.", Minimum = 0, Maximum = 1)]
    float Drums = 0.5f,
    [property: DataValue("The intensity from which the bass is heard.", Minimum = 0, Maximum = 1)]
    float Bass = 0.15f,
    [property: DataValue("The intensity from which the harmony is heard.", Minimum = 0, Maximum = 1)]
    float Harmony = 0,
    [property: DataValue("The intensity from which the melody is heard.", Minimum = 0, Maximum = 1)]
    float Melody = 0.3f,
    [property: DataValue("The intensity from which the percussion is heard.", Minimum = 0, Maximum = 1)]
    float Percussion = 0.75f,
    [property: DataValue("The intensity from which the pad is heard.", Minimum = 0, Maximum = 1)]
    float Pad = 0.1f,
    [property: DataValue("The intensity from which the counter-melody is heard.", Minimum = 0, Maximum = 1)]
    float CounterMelody = 0.55f,
    [property: DataValue("How far the intensity must fall below it before a part stops again.", Minimum = 0, Maximum = 1)]
    float Hysteresis = 0.05f)
{
    /// <summary>Gives the intensity from which a layer is heard.</summary>
    public float Get(SongLayer layer)
    {
        return layer switch
        {
            SongLayer.Drums => Drums,
            SongLayer.Bass => Bass,
            SongLayer.Harmony => Harmony,
            SongLayer.Melody => Melody,
            SongLayer.Percussion => Percussion,
            SongLayer.Pad => Pad,
            SongLayer.CounterMelody => CounterMelody,
            _ => throw new ArgumentOutOfRangeException(nameof(layer), layer, "There is no such layer."),
        };
    }
}
