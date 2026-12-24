using Shvlchck.Core;

namespace Shvlchck.Audio;

/// <summary>A sound in memory. Play it with a <see cref="SoundMixer"/>, as often as you like and also several times at once.</summary>
public sealed class Sound
{
    private readonly float[] samples;

    /// <param name="name">The name of its file.</param>
    /// <param name="samples">The samples from -1 to 1. A sound with two channels has left and right in turns.</param>
    /// <param name="channelCount">1 or 2.</param>
    /// <param name="samplesPerSecond">How many samples each channel has for one second.</param>
    internal Sound(string name, float[] samples, int channelCount, int samplesPerSecond)
    {
        Name = name;
        this.samples = samples;
        ChannelCount = channelCount;
        SamplesPerSecond = samplesPerSecond;
    }

    /// <summary>Gets how long the sound is at its normal pitch, in seconds.</summary>
    public float Seconds => (float)Length / SamplesPerSecond;

    /// <summary>The name of the file, such as "sounds/hit.wav".</summary>
    internal string Name { get; }

    internal int ChannelCount { get; }

    internal int SamplesPerSecond { get; }

    /// <summary>How many samples each channel has.</summary>
    internal int Length => samples.Length / ChannelCount;

    /// <summary>Reads a WAV file from the game's data.</summary>
    /// <remarks>
    /// The file can have one or two channels. The samples can be whole numbers of 8, 16, 24 or 32 bits, or floating-point
    /// numbers of 32 bits. Compressed WAV files do not work.
    /// </remarks>
    /// <param name="data">The game's data.</param>
    /// <param name="name">The name of the WAV file, such as "sounds/hit.wav".</param>
    /// <returns>The sound.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is missing, is damaged, is not a WAV file or is of a kind that is not supported.
    /// </exception>
    public static Sound Load(GameData data, string name)
    {
        ArgumentNullException.ThrowIfNull(data);
        return FromWav(data.ReadBytes(name), name);
    }

    /// <summary>Reads the contents of a WAV file. The name tells sounds and error messages apart.</summary>
    internal static Sound FromWav(ReadOnlySpan<byte> wav, string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return WavReader.Read(wav, name);
    }

    /// <summary>Gives one sample. A sound with one channel gives the same one for left and right.</summary>
    /// <param name="index">The place in the sound, from 0 up to but not including <see cref="Length"/>.</param>
    /// <param name="side">0 for left and 1 for right.</param>
    internal float GetSample(int index, int side)
    {
        return ChannelCount == 1 ? samples[index] : samples[(index * 2) + side];
    }
}
