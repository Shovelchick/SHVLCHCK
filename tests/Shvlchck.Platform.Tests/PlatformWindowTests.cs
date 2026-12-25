using System.Diagnostics;
using System.Numerics;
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
    public void TheSizeInPixelsIsKnown()
    {
        // The fake display has no scaling, so a pixel is as large as a unit of the window.
        Assert.Equal((320, 200), window.GetSizeInPixels());
    }

    [Fact]
    public void TheMouseIsGivenInPixels()
    {
        Assert.Null(window.GetPointerInPixels());
        SdlTestControl.SendMouseMove(12.5f, 30f, SdlPlatform.GetWindowId(window.Handle));

        window.ProcessEvents();

        Assert.Equal(new Vector2(12.5f, 30f), window.GetPointerInPixels());
    }

    [Fact]
    public void DroppedFilesAreKeptUntilTheEndOfTheStep()
    {
        uint id = SdlPlatform.GetWindowId(window.Handle);
        Assert.Empty(window.Input.DroppedFiles);

        SdlTestControl.DropFile("C:/My songs/Käfer 危険.txt", id, window.ProcessEvents);
        SdlTestControl.DropFile("C:/second.txt", id, window.ProcessEvents);
        SdlTestControl.DropFile("C:/other window.txt", id + 1, window.ProcessEvents);
        Assert.Equal(["C:/My songs/Käfer 危険.txt", "C:/second.txt"], window.Input.DroppedFiles);

        window.Input.EndStep();
        Assert.Empty(window.Input.DroppedFiles);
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
    public void TheWindowCanCoverTheScreenAndComeBack()
    {
        Assert.False(window.IsFullScreen);

        window.IsFullScreen = true;
        Assert.True(window.IsFullScreen);

        window.IsFullScreen = false;
        Assert.False(window.IsFullScreen);
    }

    [Fact]
    public void DisposingTwiceIsSafe()
    {
        window.Dispose();
        window.Dispose();

        Assert.True(window.Handle == null);
    }
}
