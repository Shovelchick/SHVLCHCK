using Shvlchck.Cli.Tests;
using Shvlchck.Core.Data;

namespace Shvlchck.Core.Tests.Data;

public sealed class PlayerFilesTests : IDisposable
{
    private static readonly LevelFile FirstSave = new()
    {
        Name = "First",
        IsSecret = false,
        BallSpeed = 7.5f,
        Lives = 3,
        Mood = Mood.Tense,
        Picture = "art/wall.png",
        Background = Color.Black,
        Bricks = [],
        Scores = new Dictionary<string, int>(),
    };

    private readonly TemporaryFolder folder = new();
    private readonly PlayerFiles files;

    public PlayerFilesTests()
    {
        files = PlayerFiles.InFolder(folder.PathTo("Shovelchick", "test-game"));
    }

    private string SavePath => Path.Combine(files.Folder, "saves", "first.json");

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void AFileThatDoesNotExistYetIsNull()
    {
        Assert.Null(files.Read("saves/first.json", LevelFile.Format));
        Assert.False(Directory.Exists(files.Folder));
    }

    [Fact]
    public void AWrittenFileCanBeReadAndReplaced()
    {
        Write(FirstSave);
        Write(FirstSave with { Lives = 2 });

        Assert.Equal(2, Read()?.Lives);
        Assert.Equal([SavePath], GetAllFiles());
    }

    [Fact]
    public void FilesInMemoryWorkTheSameWithoutTheDisk()
    {
        PlayerFiles memory = PlayerFiles.InMemory();
        Assert.Null(memory.Read("saves/first.json", LevelFile.Format));

        memory.Write("saves/first.json", FirstSave, LevelFile.Format);
        memory.Write("saves/first.json", FirstSave with { Lives = 1 }, LevelFile.Format);

        Assert.Equal(1, memory.Read("saves/first.json", LevelFile.Format)?.Lives);
        Assert.Null(memory.Read("saves/second.json", LevelFile.Format));
        Assert.Null(PlayerFiles.InMemory().Read("saves/first.json", LevelFile.Format));
    }

    [Fact]
    public void AWriteThatStoppedHalfwayDoesNotTouchTheOldFile()
    {
        Write(FirstSave);
        File.WriteAllText(SavePath + ".unfinished", "{ \"formatVer");

        Assert.Equal(3, Read()?.Lives);

        Write(FirstSave with { Lives = 2 });
        Assert.Equal(2, Read()?.Lives);
        Assert.Equal([SavePath], GetAllFiles());
    }

    [Fact]
    public void AWriteThatFailsKeepsTheOldFile()
    {
        Write(FirstSave);

        // A folder with the name of the temporary file makes the write fail on every system.
        Directory.CreateDirectory(SavePath + ".unfinished");

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Write(FirstSave with { Lives = 2 }));
        Assert.Equal("SHV3006", error.Code);
        Assert.Contains(SavePath, error.Message);
        Assert.Equal(3, Read()?.Lives);
    }

    [Fact]
    public void ContentsThatBreakARuleAreNotWritten()
    {
        Write(FirstSave);

        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Write(FirstSave with { Lives = 100 }));

        Assert.Equal("SHV3006", error.Code);
        Assert.Contains("'lives' is 100. It must be a whole number from 1 to 9.", error.Message);
        Assert.Equal(3, Read()?.Lives);
    }

    [Theory]
    [InlineData("{ damaged")]
    [InlineData("""{ "formatVersion": 99 }""")]
    public void AFileThatCannotBeReadIsKeptWhenANewOneIsWritten(string unreadable)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(SavePath)!);

        for (int count = 0; count < 2; count++)
        {
            File.WriteAllText(SavePath, unreadable);
            Assert.Equal("SHV3006", Assert.Throws<ShvlchckException>(Read).Code);
            Write(FirstSave);
        }

        Assert.Equal(3, Read()?.Lives);
        Assert.Equal(unreadable, File.ReadAllText(SavePath + ".unreadable"));
        Assert.Equal(unreadable, File.ReadAllText(SavePath + ".unreadable-2"));
    }

    [Theory]
    [InlineData("../other-game/save.json")]
    [InlineData("Settings.json")]
    public void NamesFollowTheRulesOfDataFiles(string name)
    {
        Assert.Equal("SHV3003", Assert.Throws<ShvlchckException>(() => files.Read(name, LevelFile.Format)).Code);
        Assert.Equal("SHV3003", Assert.Throws<ShvlchckException>(() => files.Write(name, FirstSave, LevelFile.Format)).Code);
    }

    [Fact]
    public void TheFolderIsNamedAfterThePublisherAndTheGame()
    {
        GameFile game = new()
        {
            Id = "test-game",
            Title = "Test",
            Publisher = "Shovelchick",
            Version = "0.1.0",
            Window = new WindowSize { Width = 1, Height = 1 },
            StepsPerSecond = 60,
        };

        string expectedStart = OperatingSystem.IsMacOS()
            ? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Library", "Application Support")
            : Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        // Only the path is compared. The test never writes to the real folder.
        Assert.Equal(Path.Combine(expectedStart, "Shovelchick", "test-game"), PlayerFiles.ForGame(game).Folder);
    }

    private LevelFile? Read()
    {
        return files.Read("saves/first.json", LevelFile.Format);
    }

    private void Write(LevelFile save)
    {
        files.Write("saves/first.json", save, LevelFile.Format);
    }

    private string[] GetAllFiles()
    {
        return Directory.GetFiles(files.Folder, "*", SearchOption.AllDirectories);
    }
}
