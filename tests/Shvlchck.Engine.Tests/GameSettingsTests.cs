using Shvlchck.Cli.Tests;
using Shvlchck.Core;

namespace Shvlchck.Engine.Tests;

public sealed class GameSettingsTests
{
    private const string GameJson = """
        {
          "formatVersion": 1,
          "id": "test-game",
          "title": "Test",
          "publisher": "Shovelchick",
          "version": "0.1.0",
          "window": { "width": 640, "height": 480 },
          "stepsPerSecond": 30
        }
        """;

    [Fact]
    public void DefaultsMatchTheDesign()
    {
        GameSettings settings = new() { Title = "Test" };

        Assert.Equal(1280, settings.WindowWidth);
        Assert.Equal(720, settings.WindowHeight);
        Assert.Equal(60, settings.StepsPerSecond);
        Assert.False(settings.SmoothsEdges);
        Assert.Null(settings.WindowSize.ArtPixelsPerUnit);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void AnEmptyTitleIsRejected(string title)
    {
        ArgumentException error = Assert.Throws<ArgumentException>(() => new GameSettings { Title = title });

        Assert.Equal(nameof(GameSettings.Title), error.ParamName);
    }

    [Fact]
    public void ImpossibleNumbersAreRejectedByName()
    {
        AssertRejected(nameof(GameSettings.WindowWidth), () => new GameSettings { Title = "Test", WindowWidth = 0 });
        AssertRejected(nameof(GameSettings.WindowHeight), () => new GameSettings { Title = "Test", WindowHeight = -1 });
        AssertRejected(nameof(GameSettings.StepsPerSecond), () => new GameSettings { Title = "Test", StepsPerSecond = 0 });
        AssertRejected(nameof(GameSettings.StepsPerSecond), () => new GameSettings { Title = "Test", StepsPerSecond = 1001 });
    }

    [Fact]
    public void TheGamesDataGivesTheSettings()
    {
        using TemporaryFolder folder = new();
        File.WriteAllText(folder.PathTo("game.json"), GameJson);
        using GameData data = GameData.OpenFolder(folder.FullPath);

        GameSettings expected = new() { Title = "Test", WindowWidth = 640, WindowHeight = 480, StepsPerSecond = 30 };
        Assert.Equal(expected, GameSettings.From(data));
    }

    [Fact]
    public void PixelArtIsPartOfTheSizeOfThePicture()
    {
        using TemporaryFolder folder = new();
        File.WriteAllText(
            folder.PathTo("game.json"),
            GameJson.Replace("\"stepsPerSecond\": 30", "\"stepsPerSecond\": 30, \"pixelArt\": { \"pixelsPerUnit\": 32 }"));
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Assert.Equal(new ScreenSize(640, 480) { ArtPixelsPerUnit = 32 }, GameSettings.From(data).WindowSize);
    }

    [Fact]
    public void AnInputFileGivesTheActions()
    {
        using TemporaryFolder folder = new();
        File.WriteAllText(folder.PathTo("game.json"), GameJson);
        File.WriteAllText(folder.PathTo("input.json"), """{ "formatVersion": 1, "actions": { "jump": ["keySpace"] } }""");
        using GameData data = GameData.OpenFolder(folder.FullPath);

        Assert.Equal([InputControl.KeySpace], GameSettings.From(data).Input!.Actions["jump"]);
    }

    private static void AssertRejected
(string settingName, Func<GameSettings> create)
    {
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(create);
        Assert.Equal(settingName, error.ParamName);
    }
}
