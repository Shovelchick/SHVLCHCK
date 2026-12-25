using Shvlchck.Music.Rendering;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Tests;

public sealed class EqualizerTests
{
    /// <summary>The filters overlap, so this fails when their gains are not corrected for each other.</summary>
    [Theory]
    [InlineData(80, 6)]
    [InlineData(300, -2)]
    [InlineData(1000, -5)]
    [InlineData(3500, 1.5)]
    [InlineData(10_000, 7)]
    public void ATonePlayedAtABandChangesAsTheBandSays(int frequency, double expectedDecibels)
    {
        Equalizer equalizer = new(new EqualizerBands(Low: 6, LowMid: -2, Mid: -5, HighMid: 1.5f, High: 7));
        float[] original = MakeTone(frequency);
        float[] changed = [.. original];

        equalizer.Process(changed);

        Assert.Equal(expectedDecibels, 20 * Math.Log10(GetLoudness(changed) / GetLoudness(original)), tolerance: 0.05);
    }

    [Fact]
    public void AFlatEqualizerChangesNothing()
    {
        float[] original = MakeTone(440);
        float[] changed = [.. original];

        new Equalizer(default).Process(changed);

        Assert.Equal(original, changed);
    }

    /// <summary>Makes two seconds of a tone, the same on both sides.</summary>
    private static float[] MakeTone(int frequency)
    {
        return
        [
            .. Enumerable.Range(0, 96_000 * 2)
                .Select(index => 0.1f * (float)Math.Sin(Math.Tau * frequency * (index / 2) / 48_000)),
        ];
    }

    /// <summary>Leaves out the first half, in which the filters are still starting.</summary>
    private static double GetLoudness(float[] samples)
    {
        return Math.Sqrt(samples.Skip(samples.Length / 2).Average(sample => (double)sample * sample));
    }
}
