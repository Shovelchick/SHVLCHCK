using System.Numerics;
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
        Input = new InputDevices(id);
    }

    /// <summary>The SDL window, or null after the window is disposed.</summary>
    public SdlWindow* Handle { get; private set; }

    /// <summary>True once the player closes the window or the system asks the program to quit.</summary>
    public bool IsCloseRequested { get; private set; }

    public bool IsMinimized => SdlPlatform.GetWindowFlags(Handle).HasFlag(SdlWindowFlags.Minimized);

    /// <summary>
    /// Gets or sets whether the window covers the whole screen. When the system refuses, nothing changes.
    /// </summary>
    public bool IsFullScreen
    {
        get => SdlPlatform.GetWindowFlags(Handle).HasFlag(SdlWindowFlags.FullScreen);

        set
        {
            if (value != IsFullScreen && SdlPlatform.SetWindowFullscreen(Handle, value))
            {
                SdlPlatform.SyncWindow(Handle);
            }
        }
    }

    /// <summary>What the player does while the window is open. <see cref="ProcessEvents"/> brings it up to date.</summary>
    public InputDevices Input { get; }

    /// <summary>Handles everything that happened since the last call.</summary>
    public void ProcessEvents()
    {
        while (SdlPlatform.PollEvent(out SdlEvent sdlEvent))
        {
            if (IsCloseEvent(sdlEvent))
            {
                IsCloseRequested = true;
            }
            else
            {
                Input.Handle(sdlEvent);
            }
        }
    }

    /// <summary>Gives the size of the drawing area in pixels. A hidden window can have no area.</summary>
    public (int Width, int Height) GetSizeInPixels()
    {
        if (!SdlPlatform.GetWindowSizeInPixels(Handle, out int width, out int height))
        {
            throw SdlError.Create("Could not find out how large the window is.");
        }

        return (width, height);
    }

    /// <summary>Gives the place of the mouse in pixels, or null when it has not been over the window.</summary>
    public Vector2? GetPointerInPixels()
    {
        return Input.PointerPosition * SdlPlatform.GetWindowPixelDensity(Handle);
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

        Input.Dispose();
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
