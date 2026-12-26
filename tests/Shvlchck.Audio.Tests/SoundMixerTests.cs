namespace Shvlchck.Audio.Tests;

/// <summary>Listens to the mixer without a sound device, by looking at the numbers that would go to the speakers.</summary>
public sealed class SoundMixerTests
{
    private const int Rate = SoundMixer.SamplesPerSecond;

    /// <summary>Longer than the mixer needs to change a volume without a click.</summary>
    private const int LongEnoughToSettle = Rate / 50;

    private readonly SoundMixer mixer = new();

    [Fact]
    public void WithoutSoundsThereIsSilence()
    {
        float[] output = [1f, 1f, 1f, 1f];

        mixer.Mix(output);

        Assert.Equal([0f, 0f, 0f, 0f], output);
    }

    [Fact]
    public void AnEffectPlaysOnceExactlyAsInItsFile()
    {
        mixer.PlayEffect(CreateSound(0.1f, -0.2f, 0.3f));

        Assert.Equal([0.1f, 0.1f, -0.2f, -0.2f, 0.3f, 0.3f, 0f, 0f, 0f, 0f], Mix(frames: 5));
        Assert.Equal(0, mixer.PlayingEffects);
    }

    [Fact]
    public void ASoundGoesOnWhereTheLastPartEnded()
    {
        mixer.PlayEffect(CreateSound(0.1f, 0.2f, 0.3f));

        Assert.Equal([0.1f, 0.1f], Mix(frames: 1));
        Assert.Equal([0.2f, 0.2f, 0.3f, 0.3f], Mix(frames: 2));
    }

    [Fact]
    public void BothChannelsOfASoundStayOnTheirSide()
    {
        mixer.PlayEffect(new Sound("test.wav", [0.1f, 0.2f, 0.3f, 0.4f], channelCount: 2, Rate));

        Assert.Equal([0.1f, 0.2f, 0.3f, 0.4f], Mix(frames: 2));
    }

    [Fact]
    public void SoundsThatPlayTogetherAreAdded()
    {
        mixer.PlayEffect(CreateSound(0.1f, 0.1f, 0.1f));
        mixer.PlayEffect(CreateSound(0.25f, 0.25f));

        AssertSimilar([0.35f, 0.35f, 0.1f], GetLeft(Mix(frames: 3)));
    }

    [Theory]
    [InlineData(0f, 0.5f, 0.5f)]
    [InlineData(-1f, 0.5f, 0f)]
    [InlineData(1f, 0f, 0.5f)]
    [InlineData(-0.5f, 0.5f, 0.25f)]
    public void PanMakesTheOtherSideQuieter(float pan, float left, float right)
    {
        mixer.PlayEffect(CreateSound(0.5f), pan: pan);

        AssertSimilar([left, right], Mix(frames: 1));
    }

    [Fact]
    public void ThreeVolumesAreMultiplied()
    {
        mixer.EffectsVolume = 0.5f;
        mixer.PlayEffect(CreateSound(0.8f), volume: 0.5f);

        AssertSimilar([0.2f, 0.2f], Mix(frames: 1));
    }

    [Fact]
    public void AHigherPitchIsFasterAndALowerOneFillsTheGaps()
    {
        mixer.PlayEffect(CreateSound(0.1f, 0.2f, 0.3f, 0.4f), pitch: 2f);
        AssertSimilar([0.1f, 0.3f, 0f], GetLeft(Mix(frames: 3)));

        mixer.PlayEffect(CreateSound(0.2f, 0.4f), pitch: 0.5f);
        AssertSimilar([0.2f, 0.3f, 0.4f, 0.2f, 0f], GetLeft(Mix(frames: 5)));
    }

    [Fact]
    public void AFileWithFewerSamplesPerSecondLastsAsLong()
    {
        mixer.PlayEffect(new Sound("test.wav", [0.2f, 0.4f], channelCount: 1, Rate / 2));

        AssertSimilar([0.2f, 0.3f, 0.4f, 0.2f, 0f], GetLeft(Mix(frames: 5)));
    }

    [Fact]
    public void MusicRepeatsWithoutAGap()
    {
        mixer.PlayMusic(CreateSound(0.1f, 0.2f, 0.3f));

        AssertSimilar([0.1f, 0.2f, 0.3f, 0.1f, 0.2f, 0.3f, 0.1f], GetLeft(Mix(frames: 7)));
    }

    [Fact]
    public void MusicAndEffectsHaveTheirOwnVolumes()
    {
        mixer.MusicVolume = 0f;
        mixer.PlayMusic(CreateSound(0.5f));
        mixer.PlayEffect(CreateSound(0.25f));
        AssertSimilar([0.25f, 0f], GetLeft(Mix(frames: 2)));

        mixer.MusicVolume = 1f;
        mixer.EffectsVolume = 0f;
        Mix(LongEnoughToSettle);
        mixer.PlayEffect(CreateSound(0.25f));
        AssertSimilar([0.5f], GetLeft(Mix(frames: 1)));
    }

    [Fact]
    public void ChangingAVolumeMakesNoClick()
    {
        mixer.PlayMusic(CreateSound(0.5f));
        Mix(frames: 10);

        mixer.MusicVolume = 0f;
        float[] left = GetLeft(Mix(LongEnoughToSettle));

        Assert.InRange(GetLargestJump(left), 0f, 0.002f);
        Assert.Equal(0f, left[^1]);
    }

    [Fact]
    public void StoppedMusicFadesOutAndCanStartAgain()
    {
        Sound tune = CreateSound(0.5f);
        mixer.PlayMusic(tune);
        Mix(frames: 10);

        mixer.StopMusic();
        float[] left = GetLeft(Mix(LongEnoughToSettle));
        Assert.InRange(GetLargestJump(left), 0f, 0.002f);
        Assert.Equal(0f, left[^1]);

        mixer.PlayMusic(tune);
        AssertSimilar([0.5f], GetLeft(Mix(frames: 1)));
    }

    [Fact]
    public void TheSameMusicGoesOnAndOnlyItsVolumeChanges()
    {
        float[] samples = [.. Enumerable.Range(0, Rate).Select(index => (float)index / Rate)];
        Sound rising = CreateSound(samples);
        mixer.PlayMusic(rising);
        Mix(frames: 1000);

        mixer.PlayMusic(rising, volume: 0.5f);
        float[] left = GetLeft(Mix(LongEnoughToSettle));

        Assert.Equal(samples[1000 + LongEnoughToSettle - 1] * 0.5f, left[^1], tolerance: 0.0001f);
    }

    [Fact]
    public void OtherMusicTakesThePlaceOfTheOldOne()
    {
        mixer.PlayMusic(CreateSound(0.5f));
        Mix(frames: 10);

        mixer.PlayMusic(CreateSound(0.2f));
        Mix(LongEnoughToSettle);

        AssertSimilar([0.2f], GetLeft(Mix(frames: 1)));
    }

    [Fact]
    public void StoppingWithoutMusicDoesNothing()
    {
        mixer.StopMusic();
        mixer.PlayEffect(CreateSound(0.5f));

        AssertSimilar([0.5f], GetLeft(Mix(frames: 1)));
    }

    [Fact]
    public void ManyLoudSoundsNeverGoAboveTheLimit()
    {
        for (int count = 0; count < 40; count++)
        {
            mixer.PlayEffect(CreateSound(1f, -1f));
        }

        float[] output = Mix(frames: 2);

        Assert.All(output, sample => Assert.InRange(MathF.Abs(sample), 0.95f, 1f));
        Assert.True(output[0] > 0f && output[2] < 0f);
    }

    [Fact]
    public void LouderStaysLouderNearTheLimit()
    {
        float[] steps = [.. Enumerable.Range(0, 11).Select(step => 0.5f + (step * 0.05f))];
        mixer.PlayEffect(CreateSound(steps));

        float[] left = GetLeft(Mix(steps.Length));

        Assert.Equal(left.Order(), left);
        Assert.Equal(steps.Length, left.Distinct().Count());
        Assert.Equal(0.8f, left[6], tolerance: 0.0001f);
    }

    [Fact]
    public void OneEffectTooManyReplacesTheOldest()
    {
        mixer.PlayEffect(CreateSound(0.5f, 0.5f));

        for (int count = 1; count < SoundMixer.MostEffects; count++)
        {
            mixer.PlayEffect(CreateSound(0f, 0f));
        }

        mixer.PlayEffect(CreateSound(0.125f, 0.125f));

        Assert.Equal(SoundMixer.MostEffects, mixer.PlayingEffects);
        AssertSimilar([0.125f], GetLeft(Mix(frames: 1)));
    }

    [Fact]
    public void ImpossibleNumbersAreRefused()
    {
        Sound sound = CreateSound(0f);

        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayEffect(sound, volume: 1.1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayEffect(sound, volume: float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayEffect(sound, pan: -2f));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayEffect(sound, pitch: 0f));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayMusic(sound, volume: -1f));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.MusicVolume = 2f);
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.EffectsVolume = -0.1f);
        Assert.Equal(0, mixer.PlayingEffects);
    }

    [Fact]
    public void PlayingAndMixingMakeNoGarbage()
    {
        Sound sound = CreateSound(0.1f, 0.2f);
        float[] output = new float[512];
        mixer.PlayMusic(sound);
        mixer.PlayEffect(sound);
        mixer.Mix(output);

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        for (int count = 0; count < 100; count++)
        {
            mixer.PlayEffect(sound);
            mixer.Mix(output);
        }

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
    }

    [Fact]
    public void EveryEffectThatStartsIsTold()
    {
        List<StartedSound> started = [];
        SoundMixer told = new() { SoundStarted = started.Add, EffectsVolume = 0.5f };
        Sound sound = CreateSound(0.1f);

        told.PlayEffect(sound);
        told.PlayEffect(sound, volume: 0.25f, pan: -1f, pitch: 2f);

        Assert.Equal(
            [
                new StartedSound("test.wav", IsMusic: false, Volume: 1f, Pan: 0f, Pitch: 1f),
                new StartedSound("test.wav", IsMusic: false, Volume: 0.25f, Pan: -1f, Pitch: 2f),
            ],
            started);
    }

    [Fact]
    public void MusicIsToldOnlyWhenItStarts()
    {
        List<StartedSound> started = [];
        SoundMixer told = new() { SoundStarted = started.Add };
        Sound tune = CreateSound(0.1f);
        Sound otherTune = CreateSound(0.2f);

        told.PlayMusic(tune, volume: 0.5f);
        told.PlayMusic(tune, volume: 0.25f);
        Assert.Equal([new StartedSound("test.wav", IsMusic: true, Volume: 0.5f, Pan: 0f, Pitch: 1f) { Number = 1 }], started);

        told.PlayMusic(otherTune);
        told.StopMusic();
        told.StopMusic();
        told.PlayMusic(otherTune);
        Assert.Equal([0.5f, 1f, 1f], started.Select(sound => sound.Volume));
    }

    [Fact]
    public void MusicTellsOnceThatItStopped()
    {
        List<long> stopped = [];
        SoundMixer told = new() { SoundStopped = stopped.Add };

        told.StopMusic();
        told.PlayMusic(CreateSound(0.1f));
        Assert.Empty(stopped);

        told.PlayMusic(CreateSound(0.2f));
        Assert.Equal([1], stopped);

        told.StopMusic();
        told.StopMusic();
        Assert.Equal([1, 2], stopped);
    }

    /// <summary>The speakers ask for sound on another thread than the one of the game.</summary>
    [Fact]
    public async Task TheGameCanPlayWhileTheSpeakersListen()
    {
        Sound sound = CreateSound([.. Enumerable.Repeat(0.01f, 100)]);
        Task listening = Task.Run(
            () =>
            {
                float[] output = new float[256];

                for (int count = 0; count < 2000; count++)
                {
                    mixer.Mix(output);
                    Assert.DoesNotContain(output, sample => sample is < 0f or > 1f);
                }
            },
            TestContext.Current.CancellationToken);

        for (int count = 0; count < 20_000; count++)
        {
            mixer.PlayEffect(sound, pan: (count % 3) - 1);
            mixer.EffectsVolume = count % 2;
        }

        await listening;
    }

    private static Sound CreateSound(params float[] samples)
    {
        return new Sound("test.wav", samples, channelCount: 1, Rate);
    }

    private static float[] GetLeft(float[] output)
    {
        return [.. output.Where((_, index) => index % 2 == 0)];
    }

    private static float GetLargestJump(float[] samples)
    {
        return samples.Zip(samples.Skip(1), (first, second) => MathF.Abs(second - first)).Max();
    }

    private static void AssertSimilar(float[] expected, float[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);

        for (int index = 0; index < expected.Length; index++)
        {
            Assert.Equal(expected[index], actual[index], tolerance: 0.00001f);
        }
    }

    private float[] Mix(int frames)
    {
        float[] output = new float[frames * SoundMixer.ChannelCount];
        mixer.Mix(output);
        return output;
    }
}
