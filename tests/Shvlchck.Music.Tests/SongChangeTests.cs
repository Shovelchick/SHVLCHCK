using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Music.Tests;

/// <summary>Changes the states and sections of songs while they play.</summary>
public sealed class SongChangeTests
{
    private const int DeviceBlockLength = 512;

    /// <summary>The song "chiptune" has 150 beats in a minute. Its intro has one bar, and section A has two.</summary>
    private const int SamplesPerBeat = 60 * SoundMixer.SamplesPerSecond / 150;

    private const int SamplesPerBar = 4 * SamplesPerBeat;

    /// <summary>Layers fade in a quarter of a second, and the loudness looks a little back.</summary>
    private const int SamplesOfAFade = SoundMixer.SamplesPerSecond / 3;

    private readonly SoundMixer mixer = new();
    private readonly RandomNumbers random = new(1);

    /// <summary>
    /// The editor's player got the same changes at the same moments: states, sections, the break, the end and stingers, some of them
    /// together or after the end. The song "stingers" plays all versions of all stingers.
    /// </summary>
    [Theory]
    [InlineData("chiptune")]
    [InlineData("electronic")]
    [InlineData("realistic")]
    [InlineData("softpads")]
    [InlineData("retrosynth")]
    [InlineData("handheld")]
    [InlineData("stingers")]
    public void EveryChangeSoundsAsInTheEditor(string song)
    {
        SampleSummary.AssertAreEqual(ReferenceSongs.ReadLines($"{song}.changes.samples.txt"), ReferenceChanges.Play(song));
    }

    [Fact]
    public void ANewStateWaitsForTheNextBar()
    {
        SongPlayer player = Play("exploration");
        mixer.SkipLiveMusic(SamplesPerBeat);

        player.SetState("combat");
        mixer.SkipLiveMusic(SamplesPerBar - SamplesPerBeat - 1);
        Assert.Equal(("exploration", "combat"), (player.State, player.NextState));

        mixer.SkipLiveMusic(1);
        Assert.Equal(("combat", null), (player.State, player.NextState));
        Assert.Equal(new SongPosition(SongSection.A, Bar: 1, Beat: 1), player.Position);
    }

    [Fact]
    public void OnlyTheLastOfTwoStatesIsHeard()
    {
        SongPlayer player = Play("exploration");
        player.SetState("combat");
        player.SetState("safe");

        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal("safe", player.State);

        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal("safe", player.State);
    }

    [Fact]
    public void AskingForTheStateThatIsHeardTakesTheOtherOneBack()
    {
        SongPlayer player = Play("exploration");
        player.SetState("combat");
        player.SetState("exploration");
        Assert.Null(player.NextState);

        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal("exploration", player.State);
    }

    [Fact]
    public void TheStateDecidesWhichLayersAreHeard()
    {
        SongPlayer player = Play("combat");
        Assert.True(GetLoudest(player, SongLayer.Drums, SamplesPerBar) > 0.1f);

        // The state "safe" has no drums. They are silent as soon as the layer has faded out.
        player.SetState("safe");
        mixer.SkipLiveMusic(SamplesPerBar + SamplesOfAFade);
        Assert.Equal(0f, GetLoudest(player, SongLayer.Drums, SamplesPerBar));
        Assert.True(GetLoudest(player, SongLayer.Harmony, SamplesPerBar) > 0.01f);

        player.SetState("combat");
        mixer.SkipLiveMusic(SamplesPerBar + SamplesOfAFade);
        Assert.True(GetLoudest(player, SongLayer.Drums, SamplesPerBar) > 0.1f);
    }

    [Fact]
    public void ALayerThatLeavesFadesOut()
    {
        SongPlayer player = Play("combat");
        player.SetState("safe");
        mixer.SkipLiveMusic(SamplesPerBar);

        // The first drum of the bar is still heard.
        Assert.True(GetLoudest(player, SongLayer.Drums, SamplesPerBeat / 4) > 0.05f);
    }

    [Fact]
    public void WithoutAStateEverythingIsHeard()
    {
        SongPlayer player = Play(state: null);

        Assert.Null(player.State);
        Assert.Null(player.NextState);
        Assert.True(GetLoudest(player, SongLayer.CounterMelody, 7 * SamplesPerBar) > 0f);
    }

    [Fact]
    public void AStateThatTheSongDoesNotHaveIsRefused()
    {
        const string States = "'exploration', 'combat', 'low health', 'safe', 'stealth', 'chase', 'boss', 'paused'";
        SongPlayer player = Play("combat");

        ShvlchckException misspelled = Assert.Throws<ShvlchckException>(() => player.SetState("Combet"));
        ShvlchckException unknown = Assert.Throws<ShvlchckException>(() => new SongPlayer(player.Song, "swimming"));

        Assert.Equal(
            $"SHV7003: The song song.json has no state named 'Combet'. Did you mean 'combat'? It has these: {States}.", misspelled.Message);
        Assert.Equal(
            "SHV7003: The song song.json has no state named 'swimming'. Use one of its states, or add this one in the Soundtrack Editor. "
                + $"It has these: {States}.",
            unknown.Message);
        Assert.Null(player.NextState);
    }

    [Fact]
    public void ASongTellsItsStates()
    {
        Assert.Equal(
            ["exploration", "combat", "low health", "safe", "stealth", "chase", "boss", "paused", "quieter"],
            ReferenceSongs.Load("stingers.json").StateNames);
    }

    [Fact]
    public void TheBreakStartsWithTheNextBarAndLeadsToA()
    {
        SongPlayer player = Play("combat");
        mixer.SkipLiveMusic(SamplesPerBar + 1);

        player.GoTo(SongSection.Break);
        mixer.SkipLiveMusic(SamplesPerBar - 2);
        Assert.Equal(new SongPosition(SongSection.A, Bar: 1, Beat: 4), player.Position);
        Assert.Equal(SongSection.Break, player.NextSection);

        mixer.SkipLiveMusic(1);
        Assert.Equal(new SongPosition(SongSection.Break, Bar: 1, Beat: 1), player.Position);
        Assert.Null(player.NextSection);

        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal(new SongPosition(SongSection.A, Bar: 1, Beat: 1), player.Position);
    }

    /// <summary>The loop is A, B, A and C, so what follows B depends on where the song was sent.</summary>
    [Theory]
    [InlineData(SongSection.Intro, SongSection.A, SongSection.B)]
    [InlineData(SongSection.A, SongSection.B, SongSection.A)]
    [InlineData(SongSection.B, SongSection.A, SongSection.C)]
    [InlineData(SongSection.C, SongSection.A, SongSection.B)]
    [InlineData(SongSection.Break, SongSection.A, SongSection.B)]
    public void TheSongGoesOnFromTheSection(SongSection section, SongSection second, SongSection third)
    {
        SongPlayer player = Play("combat");
        player.GoTo(section);
        mixer.SkipLiveMusic(SamplesPerBar);
        List<SongSection> sections = [player.Position.Section];

        for (int bar = 0; bar < 4; bar++)
        {
            mixer.SkipLiveMusic(SamplesPerBar);

            if (player.Position.Bar == 1)
            {
                sections.Add(player.Position.Section);
            }
        }

        Assert.Equal([section, second, third], sections.Take(3));
    }

    [Fact]
    public void TheSongEndsAfterTheOutro()
    {
        SongPlayer player = Play("combat");
        player.End();
        Assert.Equal(SongSection.Outro, player.NextSection);

        mixer.SkipLiveMusic((2 * SamplesPerBar) - 1);
        Assert.False(player.HasEnded);

        mixer.SkipLiveMusic(1);
        Assert.True(player.HasEnded);
        Assert.Equal(new SongPosition(SongSection.Outro, Bar: 1, Beat: 4), player.Position);

        // The echo is gone after a while.
        mixer.SkipLiveMusic(10 * SoundMixer.SamplesPerSecond);
        Assert.True(Listen(SoundMixer.SamplesPerSecond).Max(MathF.Abs) < 0.001f);
        Assert.Equal(0f, player.GetLoudness(SongLayer.Melody));
    }

    [Fact]
    public void AfterTheEndNothingWaits()
    {
        SongPlayer player = Play("combat");
        player.End();
        mixer.SkipLiveMusic((2 * SamplesPerBar) + 100);

        player.End();
        player.SetState("safe");
        player.PlayStinger(SongStinger.Victory, random);
        mixer.SkipLiveMusic(DeviceBlockLength);

        Assert.True(player.HasEnded);
        Assert.Null(player.NextSection);
        Assert.Equal("safe", player.State);
        Assert.Equal(SongStinger.Victory, player.Stinger);
        Assert.True(Listen(SamplesPerBeat).Max(MathF.Abs) > 0.05f);
    }

    [Fact]
    public void ASongThatHasEndedCanStartAgain()
    {
        SongPlayer player = Play("combat");
        player.End();
        mixer.SkipLiveMusic(3 * SamplesPerBar);

        player.GoTo(SongSection.Intro);
        mixer.SkipLiveMusic(DeviceBlockLength);
        Assert.False(player.HasEnded);
        Assert.Equal(new SongPosition(SongSection.Intro, Bar: 1, Beat: 1), player.Position);

        mixer.SkipLiveMusic(SamplesPerBar);
        Assert.Equal(new SongPosition(SongSection.A, Bar: 1, Beat: 1), player.Position);
        Assert.True(Listen(SamplesPerBar).Max(MathF.Abs) > 0.1f);
    }

    [Fact]
    public void TheSameChangesGiveTheSameSamples()
    {
        Assert.Equal(PlayWithChanges(), PlayWithChanges());
    }

    [Fact]
    public void WhatDoesNotExistIsRefused()
    {
        SongPlayer player = Play("combat");

        Assert.Throws<ArgumentOutOfRangeException>(() => player.GoTo((SongSection)6));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.GoTo((SongSection)(-1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.PlayStinger((SongStinger)15, random));
        Assert.Throws<ArgumentOutOfRangeException>(() => player.PlayStinger((SongStinger)(-1), random));
    }

    [Fact]
    public void ChangingASongMakesNoGarbage()
    {
        SongPlayer player = Play("exploration");
        float[] output = new float[DeviceBlockLength * SoundMixer.ChannelCount];
        ChangeAndListen(player, output);

        long before = GC.GetAllocatedBytesForCurrentThread();
        ChangeAndListen(player, output);

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);
    }

    /// <summary>The speakers ask for sound on another thread than the one of the game.</summary>
    [Fact]
    public async Task AGameCanChangeTheSongWhileTheSpeakersListen()
    {
        SongPlayer player = Play("exploration");
        Task listening = Task.Run(() => Listen(40 * SamplesPerBar), TestContext.Current.CancellationToken);
        int count = 0;

        while (!listening.IsCompleted)
        {
            player.SetState(player.Song.StateNames[count % player.Song.StateNames.Count]);
            player.PlayStinger((SongStinger)(count % 15), random);
            player.GoTo((SongSection)(count % 6));
            Assert.NotNull(player.State);
            count++;
            await Task.Yield();
        }

        await listening;
        Assert.True(count > 0);
    }

    private static void ChangeSong(SongPlayer player, int count, RandomNumbers random)
    {
        IReadOnlyList<string> states = player.Song.StateNames;
        player.SetState(states[count % states.Count]);
        player.PlayStinger((SongStinger)(count % 15), random);

        if (count % 5 == 0)
        {
            player.GoTo((SongSection)(count % 6));
        }
    }

    private void ChangeAndListen(SongPlayer player, float[] output)
    {
        for (int block = 0; block < 1500; block++)
        {
            if (block % 40 == 0)
            {
                ChangeSong(player, block / 40, random);
            }

            mixer.Mix(output);
            _ = player.State;
            _ = player.NextState;
            _ = player.NextSection;
            _ = player.Stinger;
            _ = player.NextStinger;
            _ = player.HasEnded;
        }
    }

    private static float[] PlayWithChanges()
    {
        const int StepLength = SoundMixer.SamplesPerSecond / 60;
        SoundMixer mixer = new();
        RandomNumbers random = new(5);
        SongPlayer player = new(ReferenceSongs.Load("chiptune.json"), "exploration");
        mixer.PlayMusic(player);
        float[] samples = new float[600 * StepLength * SoundMixer.ChannelCount];

        for (int step = 0; step < 600; step++)
        {
            if (step % 50 == 0)
            {
                ChangeSong(player, step / 50, random);
            }

            int start = step * StepLength * SoundMixer.ChannelCount;
            mixer.Mix(samples.AsSpan(start, StepLength * SoundMixer.ChannelCount));
        }

        return samples;
    }

    private float GetLoudest(SongPlayer player, SongLayer layer, int length)
    {
        const int StepLength = 800;
        float loudest = 0f;

        for (int skipped = 0; skipped < length; skipped += StepLength)
        {
            mixer.SkipLiveMusic(StepLength);
            loudest = MathF.Max(loudest, player.GetLoudness(layer));
        }

        return loudest;
    }

    private SongPlayer Play(string? state)
    {
        SongPlayer player = new(ReferenceSongs.Load("chiptune.json"), state);
        mixer.PlayMusic(player);
        return player;
    }

    private float[] Listen(int samplesPerChannel)
    {
        float[] samples = new float[samplesPerChannel * SoundMixer.ChannelCount];

        foreach (int start in Enumerable.Range(0, samples.Length).Where(index => index % (2 * DeviceBlockLength) == 0))
        {
            mixer.Mix(samples.AsSpan(start, Math.Min(2 * DeviceBlockLength, samples.Length - start)));
        }

        return samples;
    }
}
