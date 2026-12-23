using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Platform.Tests;

namespace Shvlchck.Engine.Tests;

/// <summary>Draws with the real graphics card, and skips the tests that need one on a computer without it.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class GameRunnerTests
{
    private static readonly GameSettings Settings =
        new() { Title = "Test", WindowWidth = 40, WindowHeight = 20, StepsPerSecond = 30 };

    [Fact]
    public void AScreenshotLoadsThenRunsTheStepsThenDraws()
    {
        RecordingGame game = new();

        Image picture = TakeScreenshot(game, steps: 2);

        Assert.Equal(["load", "step 0 of 30", "step 1 of 30", "draw"], game.Calls);
        Assert.Equal(1f, game.DrawnBlend);
        Assert.Equal(new ScreenSize(40, 20), game.DrawnSize);
        Assert.Equal(40, picture.Width);
        Assert.Equal(20, picture.Height);

        // The view is 10 units high, so the square covers the middle 10 of the 20 rows.
        Assert.Equal(new Color(1f, 0f, 0f), picture.GetPixel(20, 10));
        Assert.Equal(new Color(0f, 0f, 1f), picture.GetPixel(20, 2));
        Assert.Equal(new Color(0f, 0f, 1f), picture.GetPixel(2, 10));
    }

    [Fact]
    public void AScreenshotCanShowTheStart()
    {
        RecordingGame game = new();

        TakeScreenshot(game, steps: 0);

        Assert.Equal(["load", "draw"], game.Calls);
    }

    [Fact]
    public void ANegativeNumberOfStepsIsRejected()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => GameRunner.TakeScreenshot(new RecordingGame(), Settings, steps: -1));
    }

    private static Image TakeScreenshot(Game game, int steps)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);

        try
        {
            return GameRunner.TakeScreenshot(game, Settings, steps);
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }
}
