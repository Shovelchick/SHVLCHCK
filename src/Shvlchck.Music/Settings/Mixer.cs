using Shvlchck.Core;
using Shvlchck.Music.Notes;

namespace Shvlchck.Music.Settings;

/// <summary>What an equalizer adds or takes away at five frequencies, in decibels.</summary>
[method: System.Text.Json.Serialization.JsonConstructor]
internal readonly record struct EqualizerBands(
    [property: DataValue("At 80 Hz, in decibels.")] float Low = 0,
    [property: DataValue("At 300 Hz, in decibels.")] float LowMid = 0,
    [property: DataValue("At 1000 Hz, in decibels.")] float Mid = 0,
    [property: DataValue("At 3500 Hz, in decibels.")] float HighMid = 0,
    [property: DataValue("At 10000 Hz, in decibels.")] float High = 0)
{
    public const int Count = 5;

    /// <summary>Whether it changes nothing.</summary>
    [System.Text.Json.Serialization.JsonIgnore]
    public bool IsFlat => this == default;

    [System.Text.Json.Serialization.JsonIgnore]
    public float this[int band] => band switch
    {
        0 => Low,
        1 => LowMid,
        2 => Mid,
        3 => HighMid,
        4 => High,
        _ => throw new ArgumentOutOfRangeException(nameof(band), band, "There is no such band."),
    };
}

/// <summary>The mixer's settings for one part.</summary>
internal sealed record MixerChannel(
    [property: DataValue("How loud the part is. 1 leaves it as it is.")] float Volume = 1,
    [property: DataValue("From -1 for left to 1 for right.")] float Pan = 0,
    [property: DataValue("How much of it gets a reverb, from 0 to 1.")] float Reverb = 0,
    [property: DataValue("How much of it gets an echo, from 0 to 1.")] float Echo = 0,
    [property: DataValue("Whether the part is silent.")] bool Mute = false,
    [property: DataValue("Whether only this part and others like it are heard.")] bool Solo = false,
    [property: DataValue("The part's equalizer.")] EqualizerBands Eq = default);

/// <summary>How the parts are put together.</summary>
/// <param name="Drums">The settings of the drums.</param>
/// <param name="Bass">The settings of the bass.</param>
/// <param name="Harmony">The settings of the harmony.</param>
/// <param name="Melody">The settings of the melody.</param>
/// <param name="Percussion">The settings of the percussion.</param>
/// <param name="Pad">The settings of the pad.</param>
/// <param name="CounterMelody">The settings of the counter-melody.</param>
/// <param name="RoomSize">How long the reverb lasts, from 0 to 1.</param>
/// <param name="EchoBeats">The time from one echo to the next, in beats.</param>
/// <param name="EchoFeedback">How much quieter each echo gets, from 0 to 1.</param>
/// <param name="Master">The equalizer of the whole song.</param>
internal sealed record Mixer(
    MixerChannel Drums,
    MixerChannel Bass,
    MixerChannel Harmony,
    MixerChannel Melody,
    MixerChannel Percussion,
    MixerChannel Pad,
    MixerChannel CounterMelody,
    float RoomSize,
    float EchoBeats,
    float EchoFeedback,
    EqualizerBands Master)
{
    private const float LargestVolume = 2;

    public MixerChannel this[SongLayer role] => role switch
    {
        SongLayer.Drums => Drums,
        SongLayer.Bass => Bass,
        SongLayer.Harmony => Harmony,
        SongLayer.Melody => Melody,
        SongLayer.Percussion => Percussion,
        SongLayer.Pad => Pad,
        SongLayer.CounterMelody => CounterMelody,
        _ => throw new ArgumentOutOfRangeException(nameof(role), role, "There is no such part."),
    };

    /// <summary>Gives how loud a part is heard, after looking at which parts are muted or solo.</summary>
    public float GetVolume(SongLayer role)
    {
        MixerChannel channel = this[role];
        bool isSilent = channel.Mute || (!channel.Solo && SongLayers.All.Any(other => this[other].Solo));
        return isSilent ? 0 : Math.Clamp(channel.Volume, 0, LargestVolume);
    }
}
