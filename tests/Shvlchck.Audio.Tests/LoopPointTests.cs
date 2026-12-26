using Shvlchck.Core;

namespace Shvlchck.Audio.Tests;

/// <summary>Plays files with loop points and compares every sample that would go to the speakers.</summary>
public sealed class LoopPointTests
{
    private const int LongEnoughToFadeIn = SoundMixer.SamplesPerSecond / 50;

    private readonly SoundMixer mixer = new();

    /// <summary>The Soundtrack Editor writes an intro and then two passes, of which the second one repeats.</summary>
    [Fact]
    public void MusicPlaysItsIntroOnceAndThenRepeatsOnlyTheLoop()
    {
        const int IntroLength = 700;
        const int PassLength = 1000;
        const int LoopStart = IntroLength + PassLength;
        const int FileLength = LoopStart + PassLength;
        const int LoopsToHear = 5;
        short[] samples = CreateDifferentSamples(FileLength);
        byte[] comment = WavFileBuilder.CreateChunk("LIST", [1, 2, 3]);
        byte[] loopPoints = WavFileBuilder.CreateLoopChunk(LoopStart, FileLength - 1);

        mixer.PlayMusic(Read(WavFileBuilder.CreateWithChunks(samples, channels: 2, comment, loopPoints)));
        float[] output = Mix(FileLength + (LoopsToHear * PassLength));

        float[] file = [.. samples.Select(sample => sample / 32_768f)];
        float[] loop = file[(LoopStart * SoundMixer.ChannelCount)..];
        Assert.Equal([.. file, .. Enumerable.Repeat(loop, LoopsToHear).SelectMany(pass => pass)], output);
    }

    [Fact]
    public void WhatComesAfterTheLoopIsNeverHeard()
    {
        mixer.PlayMusic(Read(CreateFile(first: 1, last: 2)));

        Assert.Equal([0.125f, 0.25f, 0.375f, 0.25f, 0.375f, 0.25f], GetLeft(Mix(6)));
    }

    [Fact]
    public void ALoopCanBeASingleSample()
    {
        mixer.PlayMusic(Read(CreateFile(first: 2, last: 2)));

        Assert.Equal([0.125f, 0.25f, 0.375f, 0.375f, 0.375f], GetLeft(Mix(5)));
    }

    /// <summary>Between two samples of the file, the last one of the loop has to blend into the first one of the loop.</summary>
    [Fact]
    public void TheSeamIsSmoothWhenTheFileHasFewerSamplesPerSecond()
    {
        Sound sound = new(
            "test.wav", [0.1f, 0.2f, 0.4f, 0.9f], channelCount: 1, SoundMixer.SamplesPerSecond / 2, new LoopRange(Start: 1, End: 3));
        mixer.PlayMusic(sound);

        float[] expected = [0.1f, 0.15f, 0.2f, 0.3f, 0.4f, 0.3f, 0.2f, 0.3f, 0.4f, 0.3f];
        Assert.All(expected.Zip(GetLeft(Mix(expected.Length))), pair => Assert.Equal(pair.First, pair.Second, tolerance: 0.00001f));
    }

    [Fact]
    public void ALoopFromPlayLoopAlsoPlaysItsBeginningOnce()
    {
        float[] samples = [.. Enumerable.Repeat(0.5f, LongEnoughToFadeIn), 0.1f, 0.2f, 0.3f];
        LoopRange lastThree = new(LongEnoughToFadeIn, samples.Length);
        mixer.PlayLoop(new Sound("test.wav", samples, channelCount: 1, SoundMixer.SamplesPerSecond, lastThree));

        Mix(LongEnoughToFadeIn);

        Assert.Equal([0.1f, 0.2f, 0.3f, 0.1f, 0.2f, 0.3f, 0.1f], GetLeft(Mix(7)));
    }

    [Fact]
    public void AnEffectPlaysTheWholeFileOnce()
    {
        mixer.PlayEffect(Read(CreateFile(first: 1, last: 2)));

        Assert.Equal([0.125f, 0.25f, 0.375f, 0.5f, 0f, 0f], GetLeft(Mix(6)));
        Assert.Equal(0, mixer.PlayingEffects);
    }

    [Fact]
    public void WithoutLoopPointsTheWholeFileRepeats()
    {
        byte[] noLoops = WavFileBuilder.CreateChunk("smpl", new byte[36]);

        Assert.Equal(new LoopRange(0, 4), Read(CreateFile()).Loop);
        Assert.Equal(new LoopRange(0, 4), Read(CreateFile(noLoops)).Loop);
    }

    /// <summary>Such files could always be played, so looking for loop points must not refuse them.</summary>
    [Fact]
    public void UselessBytesAfterTheSamplesAreIgnored()
    {
        byte[] unfinishedChunk = [.. "junk"u8, 0xFF, 0xFF, 0xFF, 0x7F, 1, 2];

        Assert.Equal(new LoopRange(0, 4), Read(CreateFile(unfinishedChunk)).Loop);
    }

    [Theory]
    [InlineData(2, 1, 0, "Its loop ends at sample 1, before it starts at sample 2.")]
    [InlineData(1, 4, 0, "Its loop goes from sample 1 to 4, but the last sample of the file is 3.")]
    [InlineData(9, 12, 0, "Its loop goes from sample 9 to 12, but the last sample of the file is 3.")]
    [InlineData(0, uint.MaxValue, 0, "Its loop goes from sample 0 to 4294967295")]
    [InlineData(1, 2, 1, "also played backward")]
    public void ImpossibleLoopPointsAreRefusedWithAdvice(uint first, uint last, uint kind, string expected)
    {
        byte[] file = CreateFile(WavFileBuilder.CreateLoopChunk(first, last, kind));

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read(file));

        Assert.Equal("SHV5001", error.Code);
        Assert.Contains("'test.wav'", error.Message);
        Assert.Contains(expected, error.Message);
        Assert.Contains("Correct the loop points in a sound editor, or remove them", error.Message);
    }

    /// <summary>A damaged file must give the engine's own error at every length, and never another one.</summary>
    [Fact]
    public void ADamagedDescriptionOfALoopIsRefused()
    {
        const int ChunkHeaderLength = 8;
        byte[] complete = WavFileBuilder.CreateLoopChunk(first: 1, last: 2)[ChunkHeaderLength..];

        for (int length = 0; length < complete.Length; length++)
        {
            byte[] tooShort = WavFileBuilder.CreateChunk("smpl", complete[..length]);
            ShvlchckException error = Assert.Throws<ShvlchckException>(() => Read(CreateFile(tooShort)));
            Assert.Contains("The description of its loop points is damaged.", error.Message);
        }

        byte[] file = CreateFile(first: 1, last: 2);
        Assert.Contains("It ends too early", Assert.Throws<ShvlchckException>(() => Read(file[..^1])).Message);
    }

    private static Sound Read(byte[] file)
    {
        return Sound.FromWav(file, "test.wav");
    }

    private static byte[] CreateFile(uint first, uint last)
    {
        return CreateFile(WavFileBuilder.CreateLoopChunk(first, last));
    }

    /// <summary>Makes a file with the samples 0.125, 0.25, 0.375 and 0.5.</summary>
    private static byte[] CreateFile(params byte[][] laterChunks)
    {
        return WavFileBuilder.CreateWithChunks([4096, 8192, 12288, 16384], channels: 1, laterChunks);
    }

    /// <summary>
    /// No two of them are equal, so that a sample too many or too few is always found. They are quiet, because the mixer bends
    /// loud ones.
    /// </summary>
    private static short[] CreateDifferentSamples(int frames)
    {
        return [.. Enumerable.Range(1, frames * SoundMixer.ChannelCount).Select(index => (short)(index % 2 == 0 ? index : -index))];
    }

    private static float[] GetLeft(float[] output)
    {
        return [.. output.Where((_, index) => index % SoundMixer.ChannelCount == 0)];
    }

    private float[] Mix(int frames)
    {
        float[] output = new float[frames * SoundMixer.ChannelCount];
        mixer.Mix(output);
        return output;
    }
}
