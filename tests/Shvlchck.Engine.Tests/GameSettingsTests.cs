namespace Shvlchck.Engine.Tests;

public sealed class GameSettingsTests
{
    [Fact]
    public void DefaultsMatchTheDesign()
    {
        GameSettings settings = new() { Title = "Test" };

        Assert.Equal(1280, settings.WindowWidth);
        Assert.Equal(720, settings.WindowHeight);
        Assert.Equal(60, settings.StepsPerSecond);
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

    private static void AssertRejected(string settingName, Func<GameSettings> create)
    {
        ArgumentOutOfRangeException error = Assert.Throws<ArgumentOutOfRangeException>(create);
        Assert.Equal(settingName, error.ParamName);
    }
}
