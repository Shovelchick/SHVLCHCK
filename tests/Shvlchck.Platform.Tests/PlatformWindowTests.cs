using System.Diagnostics;
using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Runs the real SDL3 library against its fake display.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed unsafe class PlatformWindowTests : IDisposable
{
    private readonly PlatformSession session;
    private readonly PlatformWindow window;

    public PlatformWindowTests()
    {
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);
        session = new PlatformSession();
        window = new PlatformWindow("Test", 320, 200);
    }

    public void Dispose()
    {
        window.Dispose();
        session.Dispose();
    }

    [Fact]
    public void NewWindowIsOpenAndNotMinimized()
    {
        window.ProcessEvents();

        Assert.False(window.IsCloseRequested);
        Assert.False(window.IsMinimized);
    }

    [Fact]
    public void ClosingTheWindowIsNoticed()
    {
        SdlTestControl.SendWindowEvent(SdlEventType.WindowCloseRequested, SdlPlatform.GetWindowId(window.Handle));

        window.ProcessEvents();

        Assert.True(window.IsCloseRequested);
    }

    [Fact]
    public void ClosingAnotherWindowIsIgnored()
    {
        SdlTestControl.SendWindowEvent(SdlEventType.WindowCloseRequested, SdlPlatform.GetWindowId(window.Handle) + 1);

        window.ProcessEvents();

        Assert.False(window.IsCloseRequested);
    }

    [Fact]
    public void QuittingTheProgramIsNoticed()
    {
        SdlTestControl.SendWindowEvent(SdlEventType.Quit, windowId: 0);

        window.ProcessEvents();

        Assert.True(window.IsCloseRequested);
    }

    [Fact]
    public void AKeyIsReportedOnceForEachPress()
    {
        uint windowId = SdlPlatform.GetWindowId(window.Handle);
        SdlTestControl.SendKeyDown(SdlScancode.Space, windowId);
        SdlTestControl.SendKeyDown(SdlScancode.Space, windowId, isRepeat: true);

        window.ProcessEvents();
        Assert.Equal([Key.Space], window.PressedKeys);

        window.ProcessEvents();
        Assert.Empty(window.PressedKeys);
    }

    [Fact]
    public void OtherKeysAndOtherWindowsAreIgnored()
    {
        uint windowId = SdlPlatform.GetWindowId(window.Handle);
        SdlTestControl.SendKeyDown((SdlScancode)4, windowId);
        SdlTestControl.SendKeyDown(SdlScancode.Space, windowId + 1);

        window.ProcessEvents();

        Assert.Empty(window.PressedKeys);
    }

    [Fact]
    public void TheSizeInPixelsIsKnown()
    {
        // The fake display has no scaling, so a pixel is as large as a unit of the window.
        Assert.Equal((320, 200), window.GetSizeInPixels());
    }

    [Fact]
    public void WaitingLeavesTheEventForProcessEvents()
    {
        window.ProcessEvents();
        SdlTestControl.SendWindowEvent(SdlEventType.Quit, windowId: 0);

        PlatformWindow.WaitForEvent(TimeSpan.FromSeconds(30));
        window.ProcessEvents();

        Assert.True(window.IsCloseRequested);
    }

    [Fact]
    public void WaitingEndsWhenNothingHappens()
    {
        window.ProcessEvents();
        Stopwatch stopwatch = Stopwatch.StartNew();

        PlatformWindow.WaitForEvent(TimeSpan.FromMilliseconds(20));

        Assert.True(stopwatch.Elapsed < TimeSpan.FromSeconds(10));
    }

    [Fact]
    public void DisposingTwiceIsSafe()
    {
        window.Dispose();
        window.Dispose();

        Assert.True(window.Handle == null);
    }
}
