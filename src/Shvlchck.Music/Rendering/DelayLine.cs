namespace Shvlchck.Music.Rendering;

/// <summary>Remembers the last samples, and gives back one that was written some time ago.</summary>
internal sealed class DelayLine(int longestDelay)
{
    private readonly float[] samples = new float[longestDelay + 1];
    private int nextPlace;

    public void Write(float sample)
    {
        samples[nextPlace] = sample;
        nextPlace++;

        if (nextPlace == samples.Length)
        {
            nextPlace = 0;
        }
    }

    /// <summary>Reads a sample from the past.</summary>
    /// <param name="delay">
    /// How many samples ago it was written, where 1 is the last one. Between two samples, it gives a mix of both.
    /// </param>
    public float Read(float delay)
    {
        delay = Math.Clamp(delay, 1, samples.Length - 2);
        int wholeDelay = (int)delay;
        float fraction = delay - wholeDelay;
        float newer = GetSample(wholeDelay);
        return fraction == 0 ? newer : newer + ((GetSample(wholeDelay + 1) - newer) * fraction);
    }

    private float GetSample(int delay)
    {
        int place = nextPlace - delay;
        return samples[place < 0 ? place + samples.Length : place];
    }
}
