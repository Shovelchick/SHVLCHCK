using Shvlchck.Audio;

namespace Shvlchck.Music.Rendering;

/// <summary>Weakens the frequencies above a limit, for one channel.</summary>
/// <remarks>The numbers come from the formulas in Robert Bristow-Johnson's public "Audio EQ Cookbook".</remarks>
internal sealed class LowPassFilter
{
    /// <summary>With this resonance, everything below the limit stays as loud as it was.</summary>
    private const float Resonance = 0.707f;

    private float inputFactor;
    private float lastInputFactor;
    private float olderInputFactor;
    private float lastOutputFactor;
    private float olderOutputFactor;

    private float lastInput;
    private float olderInput;
    private float lastOutput;
    private float olderOutput;

    /// <param name="cutoff">The limit, in hertz.</param>
    public LowPassFilter(float cutoff)
    {
        SetCutoff(cutoff);
    }

    /// <summary>Changes the limit. The sound goes on without a crackle, because the filter remembers its last samples.</summary>
    /// <param name="cutoff">The new limit, in hertz.</param>
    public void SetCutoff(float cutoff)
    {
        double angle = 2 * Math.PI * cutoff / SoundMixer.SamplesPerSecond;
        double cosine = Math.Cos(angle);
        double alpha = Math.Sin(angle) / (2 * Resonance);
        double scale = 1 + alpha;
        inputFactor = (float)((1 - cosine) / 2 / scale);
        lastInputFactor = (float)((1 - cosine) / scale);
        olderInputFactor = inputFactor;
        lastOutputFactor = (float)(-2 * cosine / scale);
        olderOutputFactor = (float)((1 - alpha) / scale);
    }

    public float Process(float input)
    {
        float output = (inputFactor * input)
            + (lastInputFactor * lastInput)
            + (olderInputFactor * olderInput)
            - (lastOutputFactor * lastOutput)
            - (olderOutputFactor * olderOutput);
        olderInput = lastInput;
        lastInput = input;
        olderOutput = lastOutput;
        lastOutput = output;
        return output;
    }
}
