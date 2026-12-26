using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Sends pretend input through the real SDL3 library.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed unsafe class InputDevicesTests : IDisposable
{
    private readonly PlatformSession session;
    private readonly PlatformWindow window;
    private readonly uint windowId;

    public InputDevicesTests()
    {
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);
        SdlTestControl.UseOnlyPretendGamepads();
        session = new PlatformSession();
        window = new PlatformWindow("Test", 320, 200);
        windowId = SdlPlatform.GetWindowId(window.Handle);
    }

    public void Dispose()
    {
        window.Dispose();
        session.Dispose();
    }

    [Fact]
    public void AKeyIsDownUntilItIsLetGo()
    {
        Assert.Equal(0f, Read(InputControl.KeySpace));

        SdlTestControl.SendKey(SdlScancode.Space, windowId, isDown: true);
        Assert.Equal(1f, Read(InputControl.KeySpace));
        Assert.Equal(1f, Read(InputControl.KeySpace));

        SdlTestControl.SendKey(SdlScancode.Space, windowId, isDown: false);
        Assert.Equal(0f, Read(InputControl.KeySpace));
    }

    [Fact]
    public void ATapBetweenTwoStepsCountsForOneStep()
    {
        SdlTestControl.SendKey(SdlScancode.Space, windowId, isDown: true);
        SdlTestControl.SendKey(SdlScancode.Space, windowId, isDown: false);

        Assert.Equal(1f, Read(InputControl.KeySpace));
        Assert.Equal(0f, Read(InputControl.KeySpace));
    }

    [Fact]
    public void KeysForAnotherWindowAreIgnored()
    {
        SdlTestControl.SendKey(SdlScancode.Space, windowId + 1, isDown: true);

        Assert.Equal(0f, Read(InputControl.KeySpace));
    }

    [Fact]
    public void LosingTheFocusLetsGoOfEverything()
    {
        SdlTestControl.SendKey(SdlScancode.Space, windowId, isDown: true);
        SdlTestControl.SendMouseButton(SdlMouseButton.Left, windowId, isDown: true);
        Read(InputControl.KeySpace);

        SdlTestControl.SendWindowEvent(SdlEventType.WindowFocusLost, windowId);

        Assert.Equal(0f, Read(InputControl.KeySpace));
        Assert.Equal(0f, Read(InputControl.MouseLeft));
    }

    [Fact]
    public void LosingTheFocusIsRememberedUntilTheStepEnds()
    {
        SdlTestControl.SendWindowEvent(SdlEventType.WindowFocusLost, windowId + 1);
        window.ProcessEvents();
        Assert.False(window.Input.HasLostFocus);

        SdlTestControl.SendWindowEvent(SdlEventType.WindowFocusLost, windowId);
        window.ProcessEvents();
        window.ProcessEvents();
        Assert.True(window.Input.HasLostFocus);

        window.Input.EndStep();
        Assert.False(window.Input.HasLostFocus);
    }

    [Fact]
    public void MouseButtonsAreRead()
    {
        SdlTestControl.SendMouseButton(SdlMouseButton.Right, windowId, isDown: true);

        window.ProcessEvents();

        Assert.Equal(1f, window.Input.GetStrength(InputControl.MouseRight));
        Assert.Equal(0f, window.Input.GetStrength(InputControl.MouseLeft));
    }

    [Fact]
    public void AGamepadCanBePluggedInUsedAndUnplugged()
    {
        using (PretendGamepad gamepad = new())
        {
            Read(InputControl.GamepadSouth);
            gamepad.SetButton(SdlGamepadButton.South, isDown: true);
            gamepad.SetAxis(SdlGamepadAxis.LeftX, short.MinValue);

            Assert.Equal(1f, Read(InputControl.GamepadSouth));
            Assert.Equal(1f, Read(InputControl.GamepadLeftStickLeft));
            Assert.Equal(0f, Read(InputControl.GamepadLeftStickRight));
        }

        Assert.Equal(0f, Read(InputControl.GamepadSouth));
        Assert.Equal(0f, Read(InputControl.GamepadLeftStickLeft));
    }

    [Fact]
    public void AStickHasAStrengthAndIgnoresSmallMovements()
    {
        using PretendGamepad gamepad = new();
        Read(InputControl.GamepadLeftStickUp);

        gamepad.SetAxis(SdlGamepadAxis.LeftY, -19660);
        Assert.Equal(0.5f, Read(InputControl.GamepadLeftStickUp), tolerance: 0.001f);

        gamepad.SetAxis(SdlGamepadAxis.LeftY, 6000);
        Assert.Equal(0f, Read(InputControl.GamepadLeftStickUp));
        Assert.Equal(0f, Read(InputControl.GamepadLeftStickDown));
    }

    /// <summary>
    /// Someone can play with a real gamepad while the tests run, which would change what they read. This can only fail on a PC
    /// that has one.
    /// </summary>
    [Fact]
    public void TheTestsDoNotSeeRealGamepads()
    {
        List<SdlEventType> events = [];

        while (SdlPlatform.PollEvent(out SdlEvent sdlEvent))
        {
            events.Add(sdlEvent.Type);
        }

        Assert.DoesNotContain(SdlEventType.GamepadAdded, events);
    }

    [Fact]
    public void DisposingTwiceIsSafe()
    {
        window.Input.Dispose();
        window.Input.Dispose();
    }

    /// <summary>Reads a control the way a simulation step does.</summary>
    private float Read(InputControl control)
    {
        window.ProcessEvents();
        float strength = window.Input.GetStrength(control);
        window.Input.EndStep();
        return strength;
    }
}
