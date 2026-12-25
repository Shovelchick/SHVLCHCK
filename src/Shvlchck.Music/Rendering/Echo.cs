using Shvlchck.Audio;

namespace Shvlchck.Music.Rendering;

/// <summary>Repeats a sound, quieter each time. It gives only the repetitions, without the sound itself.</summary>
internal sealed class Echo
{
    private const int LongestDelayInSamples = 5 * SoundMixer.SamplesPerSecond;
    private const float SamplesPerMillisecond = SoundMixer.SamplesPerSecond / 1000f;

    private readonly DelayLine left = new(LongestDelayInSamples);
    private readonly DelayLine right = new(LongestDelayInSamples);
    private readonly float delay;
    private readonly float feedback;

    /// <param name="milliseconds">The time from one repetition to the next.</param>
    /// <param name="feedback">How loud each repetition is compared to the one before it, from 0 to 1.</param>
    public Echo(float milliseconds, float feedback)
    {
        delay = milliseconds * SamplesPerMillisecond;
        this.feedback = feedback;
    }

    /// <summary>Replaces left and right samples, which are in turns, with their repetitions.</summary>
    public void Process(Span<float> stereo)
    {
        for (int index = 0; index < stereo.Length; index += 2)
        {
            stereo[index] = Repeat(left, stereo[index]);
            stereo[index + 1] = Repeat(right, stereo[index + 1]);
        }
    }

    private float Repeat(DelayLine line, float sample)
    {
        float repetition = line.Read(delay);
        line.Write(sample + (repetition * feedback));
        return repetition;
    }
}
