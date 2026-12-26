using Shvlchck.Audio;

namespace Shvlchck.Music.Rendering;

/// <summary>Makes a sound thicker by adding a copy whose delay slowly gets longer and shorter.</summary>
/// <param name="strength">How much of the copy replaces the sound itself, from 0 to 1.</param>
internal sealed class Chorus(float strength)
{
    private const float ShortestDelay = 15;
    private const float DelayChange = 8;
    private const float ChangesPerSecond = 0.8f;
    private const float SamplesPerMillisecond = SoundMixer.SamplesPerSecond / 1000f;
    private const int LongestDelayInSamples = SoundMixer.SamplesPerSecond / 20;

    private readonly DelayLine left = new(LongestDelayInSamples);
    private readonly DelayLine right = new(LongestDelayInSamples);
    private float phase;

    /// <summary>Changes left and right samples, which are in turns.</summary>
    public void Process(Span<float> stereo)
    {
        const float PhaseStep = ChangesPerSecond / SoundMixer.SamplesPerSecond;

        for (int index = 0; index < stereo.Length; index += 2)
        {
            float wave = (float)Math.Sin(Math.Tau * phase);
            float delay = (ShortestDelay + (DelayChange * 0.5f * (1 + wave))) * SamplesPerMillisecond;
            stereo[index] = AddCopy(left, stereo[index], delay);
            stereo[index + 1] = AddCopy(right, stereo[index + 1], delay);
            phase += PhaseStep;

            if (phase >= 1)
            {
                phase -= 1;
            }
        }
    }

    private float AddCopy(DelayLine line, float sample, float delay)
    {
        float copy = line.Read(delay);
        line.Write(sample);
        return (sample * (1 - strength)) + (copy * strength);
    }
}
