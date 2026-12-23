using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;

namespace Shvlchck.Breakout.Tests;

public sealed class PlayerRecordsTests : IDisposable
{
    private static readonly SettingsFile NewPlayer = new() { MusicVolume = 50, EffectsVolume = 50, IsFullScreen = false };

    private readonly TemporaryFolder folder = new();
    private readonly StringWriter warnings = new();

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void ANewPlayerHasNoFilesAndNoWarnings()
    {
        PlayerRecords records = Open();

        Assert.Equal(NewPlayer, records.Settings);
        Assert.Empty(records.HighScores);
        Assert.Equal(PlayerFileProblem.None, records.Problem);
        Assert.Empty(Directory.GetFiles(folder.FullPath));
    }

    [Fact]
    public void TheBestScoresAreKeptInOrder()
    {
        PlayerRecords records = Open(mostScores: 3);

        Assert.Equal(0, records.AddScore(50, level: 1));
        Assert.Equal(0, records.AddScore(90, level: 2));
        Assert.Equal(2, records.AddScore(50, level: 3));
        Assert.Null(records.AddScore(50, level: 4));
        Assert.Equal(1, records.AddScore(70, level: 5));
        Assert.Null(records.AddScore(0, level: 1));

        Assert.Equal([(90, 2), (70, 5), (50, 1)], Open(mostScores: 3).HighScores.Select(score => (score.Score, score.Level)));
    }

    [Fact]
    public void AGameWithoutPointsIsNoHighScore()
    {
        Assert.Null(Open().AddScore(0, level: 1));
    }

    [Fact]
    public void SettingsAreWrittenOnlyWhenTheyChanged()
    {
        PlayerRecords records = Open();
        records.SaveSettings();
        Assert.Empty(Directory.GetFiles(folder.FullPath));

        records.Settings = NewPlayer with { MusicVolume = 0, IsFullScreen = true };
        records.SaveSettings();

        Assert.Equal(records.Settings, Open().Settings);
    }

    [Fact]
    public void DamagedFilesAreKeptAndTheGameStartsAnyway()
    {
        File.WriteAllText(folder.PathTo(HighScoresFile.FileName), "{ \"formatVersion\": 1, \"scores\": [ {");
        File.WriteAllText(folder.PathTo(SettingsFile.FileName), "{ \"formatVersion\": 1, \"musicVolume\": 900 }");

        PlayerRecords records = Open();

        Assert.Equal(PlayerFileProblem.Unreadable, records.Problem);
        Assert.Equal(NewPlayer, records.Settings);
        Assert.Contains("SHV3006", warnings.ToString());

        records.AddScore(10, level: 1);
        Assert.Single(Open().HighScores);
        Assert.True(File.Exists(folder.PathTo(HighScoresFile.FileName + ".unreadable")));
    }

    [Fact]
    public void AFileThatCannotBeWrittenIsReportedAndTheListGoesOn()
    {
        // A folder is in the place of the file.
        Directory.CreateDirectory(folder.PathTo(HighScoresFile.FileName));
        PlayerRecords records = Open();

        Assert.Equal(0, records.AddScore(10, level: 1));

        Assert.Equal(PlayerFileProblem.NotSaved, records.Problem);
        Assert.Single(records.HighScores);
    }

    [Fact]
    public void FilesInMemoryKeepNothingOnTheDisk()
    {
        PlayerRecords records = new(PlayerFiles.InMemory(), NewPlayer, mostScores: 5, warnings);
        records.AddScore(10, level: 1);
        records.Settings = NewPlayer with { MusicVolume = 1 };
        records.SaveSettings();

        Assert.Single(records.HighScores);
        Assert.Equal(PlayerFileProblem.None, records.Problem);
        Assert.Empty(Directory.GetFiles(folder.FullPath));
    }

    private PlayerRecords Open(int mostScores = 5)
    {
        return new PlayerRecords(PlayerFiles.InFolder(folder.FullPath), NewPlayer, mostScores, warnings);
    }
}
