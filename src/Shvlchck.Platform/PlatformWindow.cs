using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>A window on the desktop.</summary>
/// <remarks>Use it only on the thread that created the <see cref="PlatformSession"/>.</remarks>
internal sealed unsafe class PlatformWindow : IDisposable
{
    private readonly uint id;

    public PlatformWindow(string title, int width, int height)
    {
        Handle = SdlPlatform.CreateWindow(
            title, width, height, SdlWindowFlags.Resizable | SdlWindowFlags.HighPixelDensity);

        if (Handle == null)
        {
            throw SdlError.Create($"Could not open a {width} by {height} window.");
        }

        id = SdlPlatform.GetWindowId(Handle);
    }

    /// <summary>The SDL window, or null after the window is disposed.</summary>
    public SdlWindow* Handle { get; private set; }

    /// <summary>True once the player closes the window or the system asks the program to quit.</summary>
    public bool IsCloseRequested { get; private set; }

    public bool IsMinimized => SdlPlatform.GetWindowFlags(Handle).HasFlag(SdlWindowFlags.Minimized);

    /// <summary>Handles everything that happened since the last call.</summary>
    public void ProcessEvents()
    {
        while (SdlPlatform.PollEvent(out SdlEvent sdlEvent))
        {
            if (IsCloseEvent(sdlEvent))
            {
                IsCloseRequested = true;
            }
        }
    }

    /// <summary>Rests until something happens or the time is up. The event stays queued for <see cref="ProcessEvents"/>.</summary>
    public static void WaitForEvent(TimeSpan longestWait)
    {
        SdlPlatform.WaitEventTimeout(null, (int)longestWait.TotalMilliseconds);
    }

    public void Dispose()
    {
        if (Handle == null)
        {
            return;
        }

        SdlPlatform.DestroyWindow(Handle);
        Handle = null;
    }

    private bool IsCloseEvent(in SdlEvent sdlEvent)
    {
        return sdlEvent.Type switch
        {
            SdlEventType.Quit => true,
            SdlEventType.WindowCloseRequested => sdlEvent.WindowId == id,
            _ => false,
        };
    }
}
