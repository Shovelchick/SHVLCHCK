using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

/// <summary>Only what happens before a window opens. The rest is in <see cref="WindowedGameTests"/> and <see cref="HeadlessRunTests"/>.</summary>
public sealed class GameRunnerTests
{
    [Fact]
    public void WrongOptionsHaveTheirOwnExitCode()
    {
        Assert.Equal(2, GameRunner.Run(["--fast"], start => new RecordingGame(start)));
    }

    [Fact]
    public void AGameWithoutDataEndsWithAnErrorAndNotWithACrash()
    {
        // This project has no data folder.
        Assert.Equal(1, GameRunner.Run([], start => new RecordingGame(start)));
    }

    [Fact]
    public void APathThatCannotBeWrittenIsNoticedBeforeTheGameStarts()
    {
        using TestGameData files = new();
        bool isCreated = false;

        // A folder is in the place of the file.
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => GameRunner.Record(
            files.Data,
            GameSettings.From(files.Data),
            start =>
            {
                isCreated = true;
                return new RecordingGame(start);
            },
            files.Folder.FullPath));

        Assert.Equal("SHV4002", error.Code);
        Assert.False(isCreated);
    }

    [Fact]
    public void AGameThatCannotStartKeepsTheOlderRecording()
    {
        using TestGameData files = new();
        string path = files.WriteFile("recording.json", "an older recording");
        InvalidOperationException expected = new("The game cannot start.");

        InvalidOperationException error = Assert.Throws<InvalidOperationException>(() => GameRunner.Record(
            files.Data, GameSettings.From(files.Data), _ => throw expected, path));

        Assert.Same(expected, error);
        Assert.Equal("an older recording", File.ReadAllText(path));
    }
}
