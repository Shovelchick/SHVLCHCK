using Shvlchck.Music.Rendering;

namespace Shvlchck.Music.Tests;

public sealed class SongRendererTests
{
    /// <summary>The songs differ in their mood, remix, octave, tempo, mixer, effects and equalizers too.</summary>
    [Theory]
    [InlineData("chiptune")]
    [InlineData("electronic")]
    [InlineData("realistic")]
    [InlineData("softpads")]
    [InlineData("retrosynth")]
    [InlineData("handheld")]
    public void EveryStyleSoundsAsInTheEditor(string style)
    {
        float[] samples = ReferenceSongs.Render(ReferenceSongs.Load($"{style}.json"));

        SampleSummary.AssertAreEqual(ReferenceSongs.ReadLines($"{style}.samples.txt"), samples);
    }

    [Fact]
    public void RenderingMakesNoGarbage()
    {
        SongRenderer renderer = ReferenceSongs.Load("softpads.json").CreateRenderer();
        float[] output = new float[1024];
        renderer.Render(output);

        // Long enough to play every section and to start the loop again.
        long blockCount = (renderer.IntroLength + (2 * renderer.LoopLength)) * 2 / output.Length;
        long before = GC.GetAllocatedBytesForCurrentThread();

        for (long block = 0; block < blockCount; block++)
        {
            renderer.Render(output);
        }

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    [Fact]
    public void TheLengthsFollowFromTheTempo()
    {
        // One bar, and then sections of 2, 1, 2 and 1 bars. A bar has four beats, and the song has 150 of them in a minute.
        const long SamplesPerBar = 4 * 60 * 48_000 / 150;

        SongRenderer renderer = ReferenceSongs.Load("chiptune.json").CreateRenderer();

        Assert.Equal(SamplesPerBar, renderer.IntroLength);
        Assert.Equal(6 * SamplesPerBar, renderer.LoopLength);
    }

    [Fact]
    public void TwoRenderersOfOneSongDoNotDisturbEachOther()
    {
        Song song = ReferenceSongs.Load("electronic.json");
        SongRenderer first = song.CreateRenderer();
        SongRenderer second = song.CreateRenderer();
        float[] firstOutput = new float[2048];
        float[] secondOutput = new float[2048];

        for (int block = 0; block < 20; block++)
        {
            first.Render(firstOutput);
            second.Render(secondOutput);
            Assert.Equal(firstOutput, secondOutput);
        }
    }

    [Fact]
    public void NoSampleIsLouderThanTheSpeakersCanPlay()
    {
        float[] samples = ReferenceSongs.Render(ReferenceSongs.Load("retrosynth.json"));

        Assert.InRange(samples.Max(MathF.Abs), 0.9f, 1f);
    }
}
