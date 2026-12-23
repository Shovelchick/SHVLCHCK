using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Core.Input;
using Shvlchck.Platform;
using Shvlchck.Platform.Sdl3;
using Shvlchck.Platform.Tests;

namespace Shvlchck.Engine.Tests;

/// <summary>Runs the real SDL3 library against its fake display.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class WindowedGameTests : IDisposable
{
    private static readonly InputFile Input = new()
    {
        Actions = new Dictionary<string, IReadOnlyList<InputControl>>
        {
            ["jump"] = [InputControl.KeySpace, InputControl.MouseLeft],
            ["duck"] = [InputControl.KeyDown],
        },
    };

    private readonly PlatformSession platform;
    private readonly PlatformWindow window;
    private readonly RecordingGame game = new();

    public WindowedGameTests()
    {
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);
        platform = new PlatformSession();
        window = new PlatformWindow("Test", 320, 200);
    }

    private unsafe uint WindowId => SdlPlatform.GetWindowId(window.Handle);

    public void Dispose()
    {
        window.Dispose();
        platform.Dispose();
    }

    [Fact]
    public void KeysAndButtonsReachTheGameAsActions()
    {
        WindowedGame windowedGame = Create(new LiveInput(window, Input));

        SdlTestControl.SendKey(SdlScancode.Space, WindowId, isDown: true);
        RunStep(windowedGame);
        SdlTestControl.SendMouseButton(SdlMouseButton.Left, WindowId, isDown: true);
        SdlTestControl.SendKey(SdlScancode.Space, WindowId, isDown: false);
        RunStep(windowedGame);
        SdlTestControl.SendMouseButton(SdlMouseButton.Left, WindowId, isDown: false);
        RunStep(windowedGame);

        Assert.Equal([1f, 1f, 0f], game.JumpStrengths);
    }

    [Fact]
    public void TheMouseAndTheSizeOfThePictureReachTheGame()
    {
        LiveInput input = new(window, Input);
        SdlTestControl.SendMouseMove(30f, 40f, WindowId);
        window.ProcessEvents();

        InputState state = input.Next();

        Assert.Equal(new Vector2(30f, 40f), state.PointerPosition);
        Assert.Equal(new ScreenSize(320, 200), state.ScreenSize);
    }

    [Fact]
    public void ARecordedGameGetsTheSameInputAgain()
    {
        InputRecorder recorder = new(Input.Actions.Keys, stepsPerSecond: 60);
        WindowedGame windowedGame = Create(new RecordingInput(new LiveInput(window, Input), recorder));
        RunStep(windowedGame);
        SdlTestControl.SendKey(SdlScancode.Space, WindowId, isDown: true);
        RunStep(windowedGame);
        SdlTestControl.SendKey(SdlScancode.Space, WindowId, isDown: false);
        RunStep(windowedGame);
        Assert.Equal([0f, 1f, 0f], game.JumpStrengths);

        game.JumpStrengths.Clear();
        windowedGame = Create(new RecordedInput(recorder.Finish()));

        for (int step = 0; step < 3; step++)
        {
            Assert.False(windowedGame.IsCloseRequested);
            RunStep(windowedGame);
        }

        Assert.True(windowedGame.IsCloseRequested);

        // The loop may still have a step to run in the same frame.
        RunStep(windowedGame);
        Assert.Equal([0f, 1f, 0f], game.JumpStrengths);
    }

    /// <summary>Steps do not draw, so this needs no graphics card.</summary>
    private WindowedGame Create(IStepInput input)
    {
        return new WindowedGame(game, window, input, renderer: null!, frame: null!);
    }

    private static void RunStep(WindowedGame windowedGame)
    {
        windowedGame.ReadInput();
        windowedGame.RunStep(new StepTime(0, 60));
    }
}
