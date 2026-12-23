using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Lets tests use SDL without a screen and send it events.</summary>
internal static unsafe partial class SdlTestControl
{
    /// <summary>SDL is shared by the whole program, so tests that use it must not run at the same time.</summary>
    public const string CollectionName = "SDL";

    /// <summary>A display that exists only in memory, so the tests open no real windows.</summary>
    public const string FakeDisplay = "dummy";

    /// <summary>A sound device that takes sound at the usual speed, but plays it nowhere.</summary>
    public const string FakeSpeakers = "dummy";

    /// <summary>Takes effect when the next session starts.</summary>
    public static void UseDisplayDriver(string driverName)
    {
        Assert.True(SetHint("SDL_VIDEO_DRIVER", driverName));
    }

    /// <summary>Takes effect when the next sound device is opened and no other one is open.</summary>
    public static void UseSoundDriver(string driverName)
    {
        Assert.True(SetHint("SDL_AUDIO_DRIVER", driverName));
    }

    public static void SendWindowEvent(SdlEventType type, uint windowId)
    {
        SdlEvent sdlEvent = new() { Type = type, WindowId = windowId };
        Assert.True(PushEvent(&sdlEvent));
    }

    public static void SendKey(SdlScancode scancode, uint windowId, bool isDown)
    {
        SdlEvent sdlEvent = new()
        {
            Type = isDown ? SdlEventType.KeyDown : SdlEventType.KeyUp,
            WindowId = windowId,
            Scancode = scancode,
        };
        Assert.True(PushEvent(&sdlEvent));
    }

    public static void SendMouseButton(SdlMouseButton button, uint windowId, bool isDown)
    {
        SdlEvent sdlEvent = new()
        {
            Type = isDown ? SdlEventType.MouseButtonDown : SdlEventType.MouseButtonUp,
            WindowId = windowId,
            MouseButton = button,
        };
        Assert.True(PushEvent(&sdlEvent));
    }

    public static void SendMouseMove(float x, float y, uint windowId)
    {
        SdlEvent sdlEvent = new() { Type = SdlEventType.MouseMotion, WindowId = windowId, MouseX = x, MouseY = y };
        Assert.True(PushEvent(&sdlEvent));
    }

    /// <summary>Lets the pretend gamepad work although the fake display never gives a window the focus.</summary>
    public static void AllowGamepadsInTheBackground()
    {
        Assert.True(SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS", "1"));
    }

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SetHint", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool SetHint(string name, string value);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PushEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool PushEvent(SdlEvent* sdlEvent);
}
