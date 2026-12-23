using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>A window on the desktop.</summary>
/// <remarks>Use it only on the thread that created the <see cref="PlatformSession"/>.</remarks>
internal sealed unsafe class PlatformWindow : IDisposable
{
    private readonly uint id;
    private readonly List<Key> pressedKeys = [];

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

    /// <summary>The keys that went down during the last <see cref="ProcessEvents"/>, in order.</summary>
    public IReadOnlyList<Key> PressedKeys => pressedKeys;

    /// <summary>Handles everything that happened since the last call.</summary>
    public void ProcessEvents()
    {
        pressedKeys.Clear();

        while (SdlPlatform.PollEvent(out SdlEvent sdlEvent))
        {
            if (IsCloseEvent(sdlEvent))
            {
                IsCloseRequested = true;
            }
            else if (TryGetPressedKey(sdlEvent, out Key key))
            {
                pressedKeys.Add(key);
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

    /// <summary>Ignores the repeats that the system sends while a key is held down.</summary>
    private bool TryGetPressedKey(in SdlEvent sdlEvent, out Key key)
    {
        key = default;

        if (sdlEvent.Type != SdlEventType.KeyDown || sdlEvent.WindowId != id || sdlEvent.IsRepeat != 0)
        {
            return false;
        }

        switch (sdlEvent.Scancode)
        {
            case SdlScancode.Space:
                key = Key.Space;
                return true;
            default:
                return false;
        }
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
