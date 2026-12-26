namespace Shvlchck.Audio.Tests;

/// <summary>Listens to loops without a sound device, by looking at the numbers that would go to the speakers.</summary>
public sealed class SoundLoopTests
{
    private const int Rate = SoundMixer.SamplesPerSecond;

    /// <summary>Longer than a loop needs to rise, to change or to fade out.</summary>
    private const int LongEnoughToSettle = Rate / 50;

    /// <summary>What a game with 60 steps for each second hears between two of its steps.</summary>
    private const int FramesPerStep = Rate / 60;

    /// <summary>
    /// The loops here play one value all the time, so that every change of the output comes from the mixer. No change from one
    /// sample to the next may be larger than this, which is far below what is heard as a click.
    /// </summary>
    private const float LargestQuietJump = 0.0025f;

    private readonly SoundMixer mixer = new();

    [Fact]
    public void ALoopGoesOnUntilItIsStopped()
    {
        SoundLoop loop = mixer.PlayLoop(CreateSound(0.5f));
        Mix(Rate);
        Assert.True(loop.IsPlaying);
        Assert.Equal(0.5f, GetLeft(Mix(1))[0], tolerance: 0.0001f);

        loop.Stop();
        float[] end = GetLeft(Mix(LongEnoughToSettle));

        Assert.False(loop.IsPlaying);
        Assert.Equal(0f, end[^1]);
        Assert.InRange(GetLargestJump(end), 0f, LargestQuietJump);
    }

    [Fact]
    public void ALoopRisesFromSilence()
    {
        mixer.PlayLoop(CreateSound(1f), volume: 0.7f);

        float[] start = GetLeft(Mix(LongEnoughToSettle));

        Assert.InRange(start[0], 0f, LargestQuietJump);
        Assert.InRange(GetLargestJump(start), 0f, LargestQuietJump);
        Assert.Equal(0.7f, start[^1], tolerance: 0.0001f);
    }

    [Fact]
    public void VolumeAndSideChangeWithoutAClick()
    {
        SoundLoop loop = mixer.PlayLoop(CreateSound(0.7f));
        Mix(LongEnoughToSettle);

        loop.Volume = 0.5f;
        loop.Pan = 1f;
        float[] output = Mix(LongEnoughToSettle);

        Assert.InRange(GetLargestJump(GetLeft(output)), 0f, LargestQuietJump);
        Assert.InRange(GetLargestJump(GetRight(output)), 0f, LargestQuietJump);
        Assert.Equal(0f, output[^2], tolerance: 0.0001f);
        Assert.Equal(0.35f, output[^1], tolerance: 0.0001f);
    }

    /// <summary>A volume that rises a little in each step must sound like one long rise, not like a stair.</summary>
    [Fact]
    public void ChangesInEveryStepJoinToOneLine()
    {
        const float RisePerStep = 0.05f;
        SoundLoop loop = mixer.PlayLoop(CreateSound(0.7f), volume: 0f);
        List<float> left = [];

        for (int step = 1; step <= 10; step++)
        {
            loop.Volume = step * RisePerStep;
            left.AddRange(GetLeft(Mix(FramesPerStep)));
        }

        const float RisePerSample = 0.7f * RisePerStep / FramesPerStep;
        float[] rises = [.. left.Zip(left.Skip(1), (first, second) => second - first)];
        Assert.All(rises, rise => Assert.Equal(RisePerSample, rise, tolerance: RisePerSample * 0.2f));
    }

    [Fact]
    public void ThePitchGlidesToItsNewValue()
    {
        SoundLoop loop = mixer.PlayLoop(CreateRisingSound());
        Mix(LongEnoughToSettle);

        loop.Pitch = 2f;
        float[] left = GetLeft(Mix(LongEnoughToSettle * 2));
        float[] rises = [.. left.Zip(left.Skip(1), (first, second) => (second - first) * Rate)];

        Assert.Equal(1f, rises[0], tolerance: 0.05f);
        Assert.InRange(rises[GlidingValue.SamplesPerChange / 2], 1.4f, 1.6f);
        Assert.Equal(2f, rises[^1], tolerance: 0.05f);
    }

    [Fact]
    public void TheVolumeOfAllEffectsCountsForLoops()
    {
        mixer.PlayLoop(CreateSound(0.5f));

        mixer.EffectsVolume = 0.5f;
        Mix(LongEnoughToSettle);

        Assert.Equal(0.25f, GetLeft(Mix(1))[0], tolerance: 0.0001f);
    }

    [Fact]
    public void AStoppedLoopLeavesOtherSoundsAlone()
    {
        SoundLoop old = mixer.PlayLoop(CreateSound(0.5f));
        old.Stop();
        old.Stop();
        Mix(LongEnoughToSettle);
        mixer.PlayLoop(CreateSound(0.25f));

        old.Volume = 0f;
        old.Pan = -1f;
        old.Pitch = 4f;
        old.Stop();
        Mix(LongEnoughToSettle);

        Assert.Equal([0.25f, 0.25f], Mix(1));
    }

    [Fact]
    public void ManyEffectsNeverEndALoop()
    {
        SoundLoop loop = mixer.PlayLoop(CreateSound(0.5f));

        for (int count = 0; count <= SoundMixer.MostEffects; count++)
        {
            mixer.PlayEffect(CreateSound(0f, 0f));
        }

        Mix(LongEnoughToSettle);
        Assert.True(loop.IsPlaying);
        Assert.Equal(0.5f, GetLeft(Mix(1))[0], tolerance: 0.0001f);
    }

    [Fact]
    public void OneLoopTooManyIsRefused()
    {
        SoundLoop[] loops = [.. Enumerable.Range(0, SoundMixer.MostLoops).Select(_ => mixer.PlayLoop(CreateSound(0f)))];

        InvalidOperationException exception = Assert.Throws<InvalidOperationException>(() => mixer.PlayLoop(CreateSound(0f)));
        Assert.Contains("Stop", exception.Message);

        // Nothing was mixed, as in a game without a window, so the stopped loop had no time to fade out.
        loops[5].Stop();
        Assert.True(mixer.PlayLoop(CreateSound(0f)).IsPlaying);
    }

    [Fact]
    public void StartAndStopAreToldWithTheSameNumber()
    {
        List<StartedSound> started = [];
        List<long> stopped = [];
        SoundMixer told = new() { SoundStarted = started.Add, SoundStopped = stopped.Add };

        SoundLoop first = told.PlayLoop(CreateSound(0.1f), volume: 0.5f, pan: -0.5f, pitch: 2f);
        SoundLoop second = told.PlayLoop(CreateSound(0.1f));
        second.Stop();
        second.Stop();
        first.Stop();

        Assert.Equal(
            new StartedSound("test.wav", IsMusic: false, Volume: 0.5f, Pan: -0.5f, Pitch: 2f) { IsLoop = true, Number = 1 },
            started[0]);
        Assert.Equal([2, 1], stopped);
    }

    [Fact]
    public void ImpossibleNumbersAreRefusedAndChangeNothing()
    {
        Sound sound = CreateSound(0f);
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayLoop(sound, volume: 2f));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayLoop(sound, pan: float.NaN));
        Assert.Throws<ArgumentOutOfRangeException>(() => mixer.PlayLoop(sound, pitch: 9f));

        SoundLoop loop = mixer.PlayLoop(sound, volume: 0.5f, pan: 0.25f, pitch: 2f);
        Assert.Throws<ArgumentOutOfRangeException>(() => loop.Volume = -0.1f);
        Assert.Throws<ArgumentOutOfRangeException>(() => loop.Pan = 1.5f);
        Assert.Throws<ArgumentOutOfRangeException>(() => loop.Pitch = 0f);

        Assert.Equal((0.5f, 0.25f, 2f), (loop.Volume, loop.Pan, loop.Pitch));
    }

    [Fact]
    public void ChangingALoopMakesNoGarbage()
    {
        SoundLoop loop = mixer.PlayLoop(CreateSound(0.1f));
        float[] output = new float[512];
        ChangeAndMix(loop, output);

        long allocatedBefore = GC.GetAllocatedBytesForCurrentThread();

        for (int count = 0; count < 100; count++)
        {
            ChangeAndMix(loop, output);
        }

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - allocatedBefore);
    }

    private void ChangeAndMix(SoundLoop loop, float[] output)
    {
        loop.Volume = 0.5f;
        loop.Pan = 0.5f;
        loop.Pitch = 1.5f;
        mixer.Mix(output);
    }

    private static Sound CreateSound(params float[] samples)
    {
        return new Sound("test.wav", samples, channelCount: 1, Rate);
    }

    /// <summary>Goes from 0 to 1 within a second, so that the speed of the output is the pitch.</summary>
    private static Sound CreateRisingSound()
    {
        return CreateSound([.. Enumerable.Range(0, Rate).Select(index => (float)index / Rate)]);
    }

    private static float[] GetLeft(float[] output)
    {
        return [.. output.Where((_, index) => index % 2 == 0)];
    }

    private static float[] GetRight(float[] output)
    {
        return [.. output.Where((_, index) => index % 2 == 1)];
    }

    private static float GetLargestJump(float[] samples)
    {
        return samples.Zip(samples.Skip(1), (first, second) => MathF.Abs(second - first)).Max();
    }

    private float[] Mix(int frames)
    {
        float[] output = new float[frames * SoundMixer.ChannelCount];
        mixer.Mix(output);
        return output;
    }
}
