using System.Text.Json.Nodes;
using Shvlchck.Audio;

namespace Shvlchck.Music.Tests;

/// <summary>Plays songs through the mixer, and follows them.</summary>
public sealed class SongPlayerTests
{
    /// <summary>What the speakers ask for at once.</summary>
    private const int DeviceBlockLength = 512;

    /// <summary>The song "chiptune" has 150 beats in a minute.</summary>
    private const int SamplesPerBeat = 60 * SoundMixer.SamplesPerSecond / 150;

    private const int SamplesPerBar = 4 * SamplesPerBeat;
    private const int StepsPerSecond = 60;

    private readonly SoundMixer mixer = new();

    /// <summary>
    /// The numbers come from the editor. Its player and its export give the same samples, and the tool that wrote the numbers
    /// checks that.
    /// </summary>
    [Theory]
    [InlineData("chiptune")]
    [InlineData("electronic")]
    [InlineData("realistic")]
    [InlineData("softpads")]
    [InlineData("retrosynth")]
    [InlineData("handheld")]
    public void TheSpeakersGetExactlyWhatTheEditorPlays(string style)
    {
        Song song = ReferenceSongs.Load($"{style}.json");
        mixer.PlayMusic(new SongPlayer(song));

        float[] samples = Listen(ReferenceSongs.CountSamples(song), DeviceBlockLength);

        SampleSummary.AssertAreEqual(ReferenceSongs.ReadLines($"{style}.samples.txt"), samples);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(441)]
    [InlineData(4096)]
    public void HowMuchTheSpeakersAskForChangesNothing(int samplesPerCall)
    {
        const int Length = SoundMixer.SamplesPerSecond;
        Song song = ReferenceSongs.Load("electronic.json");
        mixer.PlayMusic(new SongPlayer(song));
        float[] expected = Listen(Length, DeviceBlockLength);

        SoundMixer other = new();
        other.PlayMusic(new SongPlayer(song));

        Assert.Equal(expected, Listen(other, Length, samplesPerCall));
    }

    [Fact]
    public void ItCountsTheBarsAndBeatsOfEverySection()
    {
        SongPlayer player = Play("chiptune.json");
        List<SongPosition> positions = [];

        // The intro, sections A, B, A and C, and then A again.
        for (int beat = 0; beat < 9 * 4; beat++)
        {
            positions.Add(player.Position);
            mixer.SkipLiveMusic(SamplesPerBeat);
        }

        (SongSection Section, int BarCount)[] expected =
        [
            (SongSection.Intro, 1), (SongSection.A, 2), (SongSection.B, 1), (SongSection.A, 2), (SongSection.C, 1),
            (SongSection.A, 2),
        ];
        Assert.Equal(
            from part in expected
            from bar in Enumerable.Range(1, part.BarCount)
            from beat in Enumerable.Range(1, 4)
            select new SongPosition(part.Section, bar, beat),
            positions);
    }

    [Fact]
    public void ABeatBeginsWithItsFirstSample()
    {
        SongPlayer player = Play("chiptune.json");

        mixer.SkipLiveMusic(SamplesPerBeat - 1);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), player.Position);

        mixer.SkipLiveMusic(1);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 2), player.Position);
    }

    /// <summary>With these tempos a beat does not begin exactly at a sample, so the time is rounded all the time.</summary>
    [Theory]
    [InlineData(61)]
    [InlineData(113)]
    [InlineData(179)]
    public void NoBeatIsLeftOutOrCountedTwice(int tempo)
    {
        SongPlayer player = new(ReferenceSongs.Read(ReferenceSongs.Change("chiptune.json", project => project["tempo"] = tempo)));
        mixer.PlayMusic(player);
        int samplesPerBeat = 60 * SoundMixer.SamplesPerSecond / tempo;
        List<SongPosition> positions = [player.Position];

        // The intro, twice the loop and two more bars, up to the middle of the last beat. The pieces are much shorter than a beat.
        const int BeatCount = 15 * 4;

        for (int skipped = 0; skipped < (BeatCount * samplesPerBeat) - (samplesPerBeat / 2); skipped += 100)
        {
            mixer.SkipLiveMusic(100);

            if (player.Position != positions[^1])
            {
                positions.Add(player.Position);
            }
        }

        Assert.Equal(BeatCount, positions.Count);
        Assert.All(positions.Index(), entry => Assert.Equal((entry.Index % 4) + 1, entry.Item.Beat));
    }

    [Fact]
    public void ASongThatWasStoppedKeepsItsPlace()
    {
        SongPlayer player = Play("chiptune.json");
        mixer.SkipLiveMusic(SamplesPerBar + 100);
        mixer.StopMusic();
        mixer.SkipLiveMusic(3 * SamplesPerBar);

        Assert.Equal(new SongPosition(SongSection.A, Bar: 1, Beat: 1), player.Position);

        mixer.PlayMusic(player);
        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal(new SongPosition(SongSection.A, Bar: 2, Beat: 1), player.Position);
    }

    [Fact]
    public void TheLoudnessOfALayerIsWhatIsHeardOfIt()
    {
        // The bass is alone and has no echo, so the whole song is almost the same as this layer.
        SongPlayer player = new(ReferenceSongs.Read(ReferenceSongs.Change(
            "chiptune.json", project => GetChannel(project, "bass")["solo"] = true)));
        mixer.PlayMusic(player);
        float loudest = 0f;

        for (int step = 0; step < 4 * StepsPerSecond; step++)
        {
            float heard = Listen(SoundMixer.SamplesPerSecond / StepsPerSecond, DeviceBlockLength).Max(MathF.Abs);
            float loudness = player.GetLoudness(SongLayer.Bass);

            Assert.True(loudness >= heard * 0.9f, $"In step {step}, {heard} was heard, but the loudness is only {loudness}.");
            loudest = MathF.Max(loudest, heard);
            Assert.InRange(loudness, 0f, 1f);
            Assert.All(
                Enum.GetValues<SongLayer>().Where(layer => layer != SongLayer.Bass),
                layer => Assert.Equal(0f, player.GetLoudness(layer)));
        }

        Assert.True(loudest > 0.1f, "The bass was not heard.");
    }

    [Fact]
    public void ALayerThatPausesGetsSilent()
    {
        SongPlayer player = Play("chiptune.json");
        List<float> drums = [];

        for (int step = 0; step < 4 * StepsPerSecond; step++)
        {
            mixer.SkipLiveMusic(SoundMixer.SamplesPerSecond / StepsPerSecond);
            drums.Add(player.GetLoudness(SongLayer.Drums));
        }

        Assert.True(drums.Max() > 0.2f);
        Assert.True(drums.Min() < 0.05f);
    }

    [Fact]
    public void ALayerThatDoesNotExistIsRefused()
    {
        SongPlayer player = Play("chiptune.json");

        Assert.Throws<ArgumentOutOfRangeException>(() => player.GetLoudness((SongLayer)7));
    }

    [Fact]
    public void PlayingAndFollowingMakeNoGarbage()
    {
        SongPlayer player = Play("softpads.json");
        float[] output = new float[DeviceBlockLength * SoundMixer.ChannelCount];
        FollowForOneBlock(player, output);

        long before = GC.GetAllocatedBytesForCurrentThread();

        for (int block = 0; block < 2000; block++)
        {
            FollowForOneBlock(player, output);
        }

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    /// <summary>The speakers ask for sound on another thread than the one of the game.</summary>
    [Fact]
    public async Task AGameCanFollowWhileTheSpeakersListen()
    {
        SongPlayer player = Play("chiptune.json");
        Task listening = Task.Run(
            () => Listen(mixer, 9 * SamplesPerBar, DeviceBlockLength), TestContext.Current.CancellationToken);
        HashSet<SongPosition> positions = [];

        while (!listening.IsCompleted)
        {
            positions.Add(player.Position);
            Assert.InRange(player.GetLoudness(SongLayer.Drums), 0f, 1f);
        }

        await listening;

        // Every section has at most two bars, so a mix of two moments would be seen.
        Assert.All(positions, position => Assert.InRange(position.Bar, 1, position.Section == SongSection.A ? 2 : 1));
    }

    private static JsonObject GetChannel(JsonObject project, string layer)
    {
        return project["mix"]![layer]!.AsObject();
    }

    private void FollowForOneBlock(SongPlayer player, float[] output)
    {
        mixer.Mix(output);
        _ = player.Position;

        for (SongLayer layer = SongLayer.Drums; layer <= SongLayer.CounterMelody; layer++)
        {
            player.GetLoudness(layer);
        }
    }

    private SongPlayer Play(string name)
    {
        SongPlayer player = new(ReferenceSongs.Load(name));
        mixer.PlayMusic(player);
        return player;
    }

    private float[] Listen(int samplesPerChannel, int samplesPerCall)
    {
        return Listen(mixer, samplesPerChannel, samplesPerCall);
    }

    private static float[] Listen(SoundMixer mixer, int samplesPerChannel, int samplesPerCall)
    {
        float[] samples = new float[samplesPerChannel * SoundMixer.ChannelCount];
        int valuesPerCall = samplesPerCall * SoundMixer.ChannelCount;

        for (int start = 0; start < samples.Length; start += valuesPerCall)
        {
            mixer.Mix(samples.AsSpan(start, Math.Min(valuesPerCall, samples.Length - start)));
        }

        return samples;
    }
}
