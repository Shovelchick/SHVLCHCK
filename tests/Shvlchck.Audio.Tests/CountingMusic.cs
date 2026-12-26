namespace Shvlchck.Audio.Tests;

/// <summary>Live music with samples that a test chooses. After the last one it starts again.</summary>
/// <param name="samples">Left and right samples in turns.</param>
/// <param name="longestPart">The most samples of each side that it gives at once.</param>
internal sealed class CountingMusic(float[] samples, int longestPart = 7) : LiveMusic("songs/test.song")
{
    /// <summary>How many samples of each side were played.</summary>
    public long Played { get; private set; }

    internal override ReadOnlySpan<float> NextSamples
    {
        get
        {
            int start = (int)(Played * SoundMixer.ChannelCount % samples.Length);
            return samples.AsSpan(start, Math.Min(samples.Length - start, longestPart * SoundMixer.ChannelCount));
        }
    }

    private protected override void Skip(int samplesPerChannel)
    {
        Played += samplesPerChannel;
    }
}
