using System.Diagnostics;
using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Opens windows while Windows' DirectInput hangs, which made every game wait for about 40 seconds.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class SlowGamepadSearchTests : IDisposable
{
    private static readonly TimeSpan Delay = TimeSpan.FromSeconds(1);

    private readonly PlatformSession session;
    private readonly SlowDirectInput directInput;

    public SlowGamepadSearchTests()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "Only Windows has DirectInput.");
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);
        SdlTestControl.UseOnlyPretendGamepads();
        session = new PlatformSession();
        directInput = new SlowDirectInput(Delay);
    }

    public void Dispose()
    {
        directInput.Dispose();
        session.Dispose();
    }

    /// <summary>Without this, the other tests could pass because the slow search does not work.</summary>
    [Fact]
    public void SdlWaitsForDirectInputWhenItIsNotLeftOut()
    {
        Assert.True(SdlPlatform.SetHint(SdlPlatform.DirectInputHint, "1"));
        Stopwatch stopwatch = Stopwatch.StartNew();

        Assert.True(SdlPlatform.InitSubSystem(SdlInitFlags.Gamepad));

        SdlPlatform.QuitSubSystem(SdlInitFlags.Gamepad);
        Assert.Equal(1, directInput.RequestCount);
        Assert.True(stopwatch.Elapsed >= Delay * 0.9);
    }

    [Fact]
    public void AWindowOpensAndClosesWithoutAskingDirectInput()
    {
        using (PlatformWindow window = new("Test", 320, 200))
        {
            window.ProcessEvents();
        }

        Assert.Equal(0, directInput.RequestCount);
    }

    [Fact]
    public void AGamepadThatIsPluggedInLaterWorks()
    {
        using PlatformWindow window = new("Test", 320, 200);
        window.ProcessEvents();
        using PretendGamepad gamepad = new();
        window.ProcessEvents();

        gamepad.SetButton(SdlGamepadButton.South, isDown: true);
        window.ProcessEvents();

        Assert.Equal(1f, window.Input.GetStrength(InputControl.GamepadSouth));
        Assert.Equal(0, directInput.RequestCount);
    }
}
