using Shvlchck.Audio;

namespace Shvlchck.Music.Rendering;

/// <summary>Lowers the music for a while, so that a stinger is heard over it.</summary>
internal sealed class VolumeDip
{
    /// <summary>What is left of the volume.</summary>
    private const float LowVolume = 0.35f;

    /// <summary>How much the volume changes with each sample. All the way down would take 0.05 seconds, and all the way up 0.4.</summary>
    private const float FallStep = 1f / (0.05f * SoundMixer.SamplesPerSecond);
    private const float RiseStep = 1f / (0.4f * SoundMixer.SamplesPerSecond);

    private float volume = 1f;
    private int samplesLeft;

    /// <summary>Lowers the music from the next sample on.</summary>
    /// <param name="length">How many samples of each channel it stays low, from now on. It replaces what was left of the last time.</param>
    public void Start(int length)
    {
        samplesLeft = length;
    }

    /// <summary>Changes the volume of the next samples.</summary>
    /// <param name="music">Left and right samples in turns.</param>
    public void Apply(Span<float> music)
    {
        if (samplesLeft == 0 && volume == 1f)
        {
            return;
        }

        for (int index = 0; index < music.Length; index += SoundMixer.ChannelCount)
        {
            float target = samplesLeft > 0 ? LowVolume : 1f;
            samplesLeft = Math.Max(0, samplesLeft - 1);
            float step = target < volume ? FallStep : RiseStep;
            volume += Math.Clamp(target - volume, -step, step);
            music[index] *= volume;
            music[index + 1] *= volume;
        }
    }
}
