using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Menus;

namespace Shvlchck.Spadework.Tests;

/// <summary>What is kept of the levels that a player has finished.</summary>
public sealed class ProgressTests
{
    private const string Level = "levels/meadow.json";

    private readonly PlayerFiles playerFiles = PlayerFiles.InMemory();

    [Fact]
    public void ALevelThatWasNeverFinishedHasNothing()
    {
        Assert.Null(Open().Find(Level));
    }

    [Fact]
    public void TheMostSeedsAndTheGoldenEggStay()
    {
        Progress progress = Open();

        progress.Record(Level, seedCount: 12, hasGoldenEgg: false);
        progress.Record(Level, seedCount: 5, hasGoldenEgg: true);
        progress.Record(Level, seedCount: 8, hasGoldenEgg: false);

        Assert.Equal(new FinishedLevel { MostSeeds = 12, HasGoldenEgg = true }, Open().Find(Level));
    }

    [Fact]
    public void DamagedProgressStartsAnewAndSaysSo()
    {
        SafePlayerFiles files = new(playerFiles, TextWriter.Null);
        PlayerSettings somethingElse = new() { MusicVolume = 1, EffectsVolume = 2, IsFullScreen = false };
        files.Write(ProgressFile.FileName, somethingElse, PlayerSettings.Format);

        Progress progress = new(files);

        Assert.Null(progress.Find(Level));
        Assert.Equal(PlayerFileProblem.Unreadable, files.Problem);
    }

    private Progress Open()
    {
        return new Progress(new SafePlayerFiles(playerFiles, TextWriter.Null));
    }
}
