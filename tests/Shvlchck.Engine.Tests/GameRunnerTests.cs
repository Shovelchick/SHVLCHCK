using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Core.Input;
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

    [Fact]
    public void AScreenshotCanFollowARecording()
    {
        RecordingGame game = new();

        TakeScreenshot(game, steps: 3, CreateRecording(Settings.StepsPerSecond));

        Assert.Equal([0f, 1f, 0.25f], game.JumpStrengths);
    }

    [Fact]
    public void ARecordingWithTooFewStepsOrAnotherSpeedIsRefused()
    {
        Assert.Throws<ArgumentOutOfRangeException>(
            () => GameRunner.TakeScreenshot(new RecordingGame(), Settings, steps: 5, CreateRecording(Settings.StepsPerSecond)));

        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => GameRunner.PlayBack(new RecordingGame(), Settings, CreateRecording(stepsPerSecond: 60)));
        Assert.Equal("SHV4002", error.Code);
        Assert.Contains("made with 60 steps per second, but the game now runs with 30", error.Message);
    }

    [Fact]
    public void APathThatCannotBeWrittenIsNoticedBeforeTheGameStarts()
    {
        RecordingGame game = new();
        using TemporaryFolder folder = new();

        // A folder is in the place of the file.
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => GameRunner.Record(game, Settings, folder.FullPath));

        Assert.Equal("SHV4002", error.Code);
        Assert.Empty(game.Calls);
    }

    /// <summary>Four steps in which "jump" has the strengths 0, 1, a quarter and a quarter.</summary>
    private static InputRecording CreateRecording(int stepsPerSecond)
    {
        InputState input = new(["jump"]);
        InputRecorder recorder = new(input.ActionNames, stepsPerSecond);

        foreach (float strength in (float[])[0f, 1f, 0.25f, 0.25f])
        {
            input.Advance([strength], pointerPosition: null, new ScreenSize(40, 20));
            recorder.Add(input);
        }

        return recorder.Finish();
    }

    private static Image TakeScreenshot(Game game, int steps, InputRecording? recording = null)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);

        try
        {
            return GameRunner.TakeScreenshot(game, Settings, steps, recording);
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }
}
