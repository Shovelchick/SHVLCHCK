namespace Shvlchck.Audio.Tests;

/// <summary>Plays music that is made while it plays, and looks at what would go to the speakers.</summary>
public sealed class LiveMusicTests
{
    private const int Rate = SoundMixer.SamplesPerSecond;

    /// <summary>Longer than the mixer needs to fade a sound in or out.</summary>
    private const int LongEnoughToFade = Rate / 50;

    /// <summary>Almost as loud as the speakers can play, so louder than what the mixer leaves alone in other sounds.</summary>
    private const float Loud = 0.95f;

    private readonly SoundMixer mixer = new();

    [Theory]
    [InlineData(1)]
    [InlineData(300)]
    [InlineData(512)]
    [InlineData(5000)]
    public void AloneAndAtFullVolumeEverySampleStaysAsItIs(int samplesPerCall)
    {
        float[] samples = CreateNoise(seed: 1, length: 3000, loudest: 1f);
        mixer.PlayMusic(new CountingMusic(samples));

        float[] output = MixInParts(samples.Length / SoundMixer.ChannelCount, samplesPerCall);

        Assert.Equal(samples, output);
    }

    [Fact]
    public void ItsVolumeAndTheMusicVolumeAreMultiplied()
    {
        mixer.MusicVolume = 0.5f;
        mixer.EffectsVolume = 0f;
        mixer.PlayMusic(CreateSteadyMusic(0.8f), volume: 0.5f);

        Assert.Equal([0.2f, 0.2f], Mix(1));
    }

    [Fact]
    public void WithAnEffectNothingIsTooLoudAndNothingJumps()
    {
        // The effect rises and falls slowly, so every jump would come from the mixer.
        float[] effect = [.. Enumerable.Range(0, 2000).Select(index => MathF.Sin(MathF.PI * index / 2000))];
        mixer.PlayMusic(CreateSteadyMusic(Loud));
        mixer.PlayEffect(new Sound("effect.wav", effect, channelCount: 1, Rate));

        float[] left = GetLeft(Mix(2100));

        Assert.All(left, sample => Assert.InRange(sample, Loud, 1f));
        Assert.True(left.Max() > Loud, "The effect is not heard.");
        Assert.InRange(GetLargestJump(left), 0f, 0.002f);
        Assert.Equal(Loud, left[^1]);
    }

    [Fact]
    public void AnEffectOverQuietMusicIsJustAdded()
    {
        mixer.PlayMusic(CreateSteadyMusic(0.25f));
        mixer.PlayEffect(new Sound("effect.wav", [0.5f, -0.5f], channelCount: 1, Rate));

        Assert.Equal([0.75f, -0.25f, 0.25f], GetLeft(Mix(3)));
    }

    [Fact]
    public void AnEffectAgainstTheLoudestSamplesIsStillHeard()
    {
        mixer.PlayMusic(CreateSteadyMusic(1f));
        mixer.PlayEffect(new Sound("effect.wav", [0.5f, -0.5f, -3f], channelCount: 1, Rate));

        float[] left = GetLeft(Mix(3));

        Assert.Equal([1f, 0.5f, -1f], left);
    }

    [Fact]
    public void ManySoundsOverItNeverGoAboveTheLimit()
    {
        float[] noise = CreateNoise(seed: 2, length: 2000, loudest: 1f);
        mixer.PlayMusic(new CountingMusic(CreateNoise(seed: 3, length: 3000, loudest: 1f)));

        for (int effect = 0; effect < 20; effect++)
        {
            mixer.PlayEffect(new Sound("noise.wav", noise, channelCount: 1, Rate), pitch: 0.5f + (effect * 0.1f));
        }

        Assert.All(Mix(1000), sample => Assert.InRange(sample, -1f, 1f));
    }

    [Fact]
    public void StoppedMusicFadesOutAndKeepsItsPlace()
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);
        Mix(100);

        mixer.StopMusic();
        float[] fading = GetLeft(Mix(LongEnoughToFade));
        long placeAfterFading = music.Played;
        Mix(1000);

        Assert.InRange(GetLargestJump(fading), 0f, 0.002f);
        Assert.Equal(0f, fading[^1]);
        Assert.InRange(placeAfterFading, 101, 100 + LongEnoughToFade);
        Assert.Equal(placeAfterFading, music.Played);
    }

    [Fact]
    public void MusicThatGoesOnFadesIn()
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);
        mixer.StopMusic();
        Mix(LongEnoughToFade);

        mixer.PlayMusic(music);
        float[] rising = GetLeft(Mix(LongEnoughToFade));

        Assert.InRange(rising[0], 0f, 0.002f);
        Assert.InRange(GetLargestJump(rising), 0f, 0.002f);
        Assert.Equal(0.5f, rising[^1], tolerance: 0.0001f);
    }

    [Fact]
    public void MusicThatStillFadesOutGoesOnWithoutPlayingTwice()
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);
        Mix(100);
        mixer.StopMusic();
        Mix(100);

        mixer.PlayMusic(music);
        float[] rising = GetLeft(Mix(LongEnoughToFade));

        Assert.InRange(GetLargestJump(rising), 0f, 0.002f);
        Assert.Equal(200 + LongEnoughToFade, music.Played);
    }

    [Fact]
    public void TheSameMusicGoesOnAndOnlyItsVolumeChanges()
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);
        Mix(100);

        mixer.PlayMusic(music, volume: 0.5f);
        float[] quieter = GetLeft(Mix(LongEnoughToFade));

        Assert.InRange(GetLargestJump(quieter), 0f, 0.002f);
        Assert.Equal(0.25f, quieter[^1], tolerance: 0.0001f);
        Assert.Equal(100 + LongEnoughToFade, music.Played);
    }

    [Fact]
    public void OtherLiveMusicTakesThePlaceOfTheOldOne()
    {
        CountingMusic older = CreateSteadyMusic(Loud);
        CountingMusic newer = CreateSteadyMusic(0.25f);
        mixer.PlayMusic(older);
        Mix(100);

        mixer.PlayMusic(newer);
        float[] change = Mix(LongEnoughToFade);
        long placeOfOlder = older.Played;
        Mix(100);

        Assert.All(change, sample => Assert.InRange(sample, 0.25f, 1f));
        Assert.Equal(0.25f, change[^1]);
        Assert.Equal(placeOfOlder, older.Played);
        Assert.Equal(LongEnoughToFade + 100, newer.Played);
    }

    [Fact]
    public void GoingBackToOlderMusicThatStillFadesOutPlaysItOnce()
    {
        CountingMusic older = CreateSteadyMusic(0.5f);
        CountingMusic newer = CreateSteadyMusic(0.25f);
        mixer.PlayMusic(older);
        Mix(100);
        mixer.PlayMusic(newer);
        Mix(100);

        mixer.PlayMusic(older);
        float[] change = Mix(LongEnoughToFade);

        Assert.InRange(GetLargestJump(GetLeft(change)), 0f, 0.005f);
        Assert.Equal(0.5f, change[^1], tolerance: 0.0001f);
        Assert.Equal(200 + LongEnoughToFade, older.Played);
    }

    [Fact]
    public void MusicFromAFileAndLiveMusicReplaceEachOther()
    {
        CountingMusic live = CreateSteadyMusic(0.25f);
        Sound file = new("music.wav", [0.5f, 0.5f], channelCount: 1, Rate);

        mixer.PlayMusic(file);
        Mix(100);
        mixer.PlayMusic(live);
        float[] withLive = Mix(LongEnoughToFade);
        mixer.PlayMusic(file);
        float[] withFile = Mix(LongEnoughToFade);

        Assert.Equal(0.25f, withLive[^1]);
        Assert.Equal(0.5f, withFile[^1], tolerance: 0.0001f);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(800)]
    [InlineData(5000)]
    public void SkippingMovesItOnAsIfItWasHeard(int samplesPerChannel)
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);

        mixer.SkipLiveMusic(samplesPerChannel);

        Assert.Equal(samplesPerChannel, music.Played);
    }

    [Fact]
    public void SkippingAlsoEndsMusicThatFadesOut()
    {
        CountingMusic music = CreateSteadyMusic(0.5f);
        mixer.PlayMusic(music);
        mixer.StopMusic();

        mixer.SkipLiveMusic(10 * LongEnoughToFade);

        Assert.InRange(music.Played, 1, LongEnoughToFade);
        Assert.Equal([0f, 0f], Mix(1));
    }

    [Fact]
    public void ItTellsOnceThatItStartedAndStopped()
    {
        List<StartedSound> started = [];
        List<long> stopped = [];
        SoundMixer telling = new() { SoundStarted = started.Add, SoundStopped = stopped.Add };
        CountingMusic music = CreateSteadyMusic(0.5f);

        telling.PlayMusic(music, volume: 0.5f);
        telling.PlayMusic(music, volume: 0.25f);
        telling.PlayMusic(new Sound("music.wav", [0.5f], channelCount: 1, Rate));
        telling.StopMusic();

        Assert.Equal(["songs/test.song", "music.wav"], started.Select(sound => sound.File));
        Assert.Equal(new StartedSound("songs/test.song", IsMusic: true, 0.5f, Pan: 0f, Pitch: 1f) { Number = 1 }, started[0]);
        Assert.Equal([1L, 2L], stopped);
    }

    [Theory]
    [InlineData(-0.1f)]
    [InlineData(1.1f)]
    [InlineData(float.NaN)]
    public void AnImpossibleVolumeIsRefused(float volume)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayMusic(CreateSteadyMusic(0.5f), volume));
    }

    [Fact]
    public void PlayingItMakesNoGarbage()
    {
        CountingMusic first = CreateSteadyMusic(0.5f);
        CountingMusic second = CreateSteadyMusic(0.25f);
        float[] output = new float[1024];
        PlayInTurns(first, second, output);

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();
        PlayInTurns(first, second, output);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
    }

    private void PlayInTurns(LiveMusic first, LiveMusic second, float[] output)
    {
        mixer.PlayMusic(first);
        mixer.Mix(output);
        mixer.PlayMusic(second, volume: 0.5f);
        mixer.Mix(output);
        mixer.StopMusic();
        mixer.SkipLiveMusic(1000);
    }

    private float[] Mix(int samplesPerChannel)
    {
        float[] output = new float[samplesPerChannel * SoundMixer.ChannelCount];
        mixer.Mix(output);
        return output;
    }

    private float[] MixInParts(int samplesPerChannel, int samplesPerCall)
    {
        float[] output = new float[samplesPerChannel * SoundMixer.ChannelCount];

        foreach (int start in Enumerable.Range(0, samplesPerChannel).Where(index => index % samplesPerCall == 0))
        {
            int length = Math.Min(samplesPerCall, samplesPerChannel - start);
            mixer.Mix(output.AsSpan(start * SoundMixer.ChannelCount, length * SoundMixer.ChannelCount));
        }

        return output;
    }

    /// <summary>Every sample is the same, so that each change in the output comes from the mixer.</summary>
    private static CountingMusic CreateSteadyMusic(float sample)
    {
        return new CountingMusic([.. Enumerable.Repeat(sample, 100)]);
    }

    private static float[] CreateNoise(int seed, int length, float loudest)
    {
        Random random = new(seed);
        return [.. Enumerable.Range(0, length).Select(_ => ((random.NextSingle() * 2f) - 1f) * loudest)];
    }

    private static float[] GetLeft(float[] output)
    {
        return [.. output.Where((_, index) => index % SoundMixer.ChannelCount == 0)];
    }

    private static float GetLargestJump(float[] samples)
    {
        return samples.Zip(samples.Skip(1), (before, after) => MathF.Abs(after - before)).Max();
    }
}
