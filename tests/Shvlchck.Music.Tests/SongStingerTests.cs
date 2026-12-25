using Shvlchck.Audio;
using Shvlchck.Core;

namespace Shvlchck.Music.Tests;

/// <summary>Plays stingers over songs.</summary>
public sealed class SongStingerTests
{
    /// <summary>The song "chiptune" has 150 beats in a minute, and three versions of each stinger with one, two and three bars.</summary>
    private const int SamplesPerBeat = 60 * SoundMixer.SamplesPerSecond / 150;

    private const int SamplesPerBar = 4 * SamplesPerBeat;

    private readonly SoundMixer mixer = new();
    private readonly RandomNumbers random = new(1);

    [Fact]
    public void AStingerStartsWithTheNextBeatAndLastsItsBars()
    {
        SongPlayer player = Play();
        mixer.SkipLiveMusic(100);

        // This version has two bars.
        player.PlayStinger(SongStinger.Victory, version: 1);
        mixer.SkipLiveMusic(SamplesPerBeat - 101);
        Assert.Equal((null, SongStinger.Victory), (player.Stinger, player.NextStinger));

        mixer.SkipLiveMusic(1);
        Assert.Equal((SongStinger.Victory, null), (player.Stinger, player.NextStinger));

        mixer.SkipLiveMusic((2 * SamplesPerBar) - 1);
        Assert.Equal(SongStinger.Victory, player.Stinger);

        mixer.SkipLiveMusic(SamplesPerBeat);
        Assert.Null(player.Stinger);
    }

    [Fact]
    public void TheMusicIsQuieterUnderAStinger()
    {
        double normal = MeasureSecondBar(_ => { });
        double lowered = MeasureSecondBar(player => player.PlayStinger(SongStinger.ItemGet, version: 0));

        Assert.InRange(lowered / normal, 0.3, 0.75);
    }

    [Fact]
    public void NoVersionIsHeardTwiceInARow()
    {
        SongPlayer player = Play();
        List<int> barCounts = [];

        for (int count = 0; count < 40; count++)
        {
            player.PlayStinger(SongStinger.Victory, random);
            mixer.SkipLiveMusic(SamplesPerBeat);
            Assert.Equal(SongStinger.Victory, player.Stinger);
            barCounts.Add(CountBarsOfStinger(player));
        }

        Assert.Equal([1, 2, 3], barCounts.Distinct().Order());
        Assert.All(barCounts.Zip(barCounts.Skip(1)), pair => Assert.NotEqual(pair.First, pair.Second));
    }

    [Fact]
    public void AStingerThatNeverPlayedDoesNotCount()
    {
        SongPlayer player = Play();
        HashSet<int> barCounts = [];

        for (int count = 0; count < 20; count++)
        {
            player.PlayStinger(SongStinger.Victory, version: 2);
            mixer.SkipLiveMusic(SamplesPerBeat);

            // The danger takes the place of the victory before its beat comes, so the version with three bars was the last one.
            player.PlayStinger(SongStinger.Victory, random);
            player.PlayStinger(SongStinger.Danger, version: 0);
            mixer.SkipLiveMusic(SamplesPerBeat);

            player.PlayStinger(SongStinger.Victory, random);
            mixer.SkipLiveMusic(SamplesPerBeat);
            barCounts.Add(CountBarsOfStinger(player));
        }

        Assert.Equal([1, 2], barCounts.Order());
    }

    /// <summary>The next numbers of the game must not depend on which stingers were heard before.</summary>
    [Fact]
    public void AStingerTakesOneRandomNumberWhateverPlayedBefore()
    {
        RandomNumbers expected = new(random.Seed);
        SongPlayer player = Play();

        for (int count = 0; count < 5; count++)
        {
            player.PlayStinger(SongStinger.Victory, random);
            mixer.SkipLiveMusic(count * SamplesPerBeat);
            expected.NextFloat();
        }

        Assert.Equal(expected.NextFloat(), random.NextFloat());
    }

    [Fact]
    public void AStingerWithOneVersionPlaysAgainAndAgain()
    {
        SongPlayer player = new(ReferenceSongs.Load("electronic.json"));
        mixer.PlayMusic(player);

        for (int count = 0; count < 3; count++)
        {
            player.PlayStinger(SongStinger.Danger, random);
            mixer.SkipLiveMusic(SamplesPerBeat);
            Assert.Equal(SongStinger.Danger, player.Stinger);
        }

        Assert.Equal(new RandomNumbers(random.Seed).NextFloat(), random.NextFloat());
    }

    /// <summary>Measures the second bar of a song in which only the bass can be heard, so that the stinger's melody is silent.</summary>
    private static double MeasureSecondBar(Action<SongPlayer> change)
    {
        Song song = ReferenceSongs.Read(ReferenceSongs.Change("chiptune.json", project => project["mix"]!["bass"]!["solo"] = true));
        SoundMixer mixer = new();
        SongPlayer player = new(song);
        mixer.PlayMusic(player);
        change(player);
        mixer.SkipLiveMusic(SamplesPerBar - SamplesPerBeat);
        float[] samples = new float[SamplesPerBar * SoundMixer.ChannelCount];
        mixer.Mix(samples);
        return SampleSummary.Create(samples).Loudness;
    }

    private int CountBarsOfStinger(SongPlayer player)
    {
        int beats = 0;

        while (player.Stinger is not null)
        {
            mixer.SkipLiveMusic(SamplesPerBeat);
            beats++;
        }

        return (int)Math.Round(beats / 4.0);
    }

    private SongPlayer Play()
    {
        SongPlayer player = new(ReferenceSongs.Load("chiptune.json"));
        mixer.PlayMusic(player);
        return player;
    }
}
