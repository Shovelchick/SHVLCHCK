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

    /// <summary>Takes effect when the next session starts.</summary>
    public static void UseDisplayDriver(string driverName)
    {
        Assert.True(SetHint("SDL_VIDEO_DRIVER", driverName));
    }

    public static void SendWindowEvent(SdlEventType type, uint windowId)
    {
        SdlEvent sdlEvent = new() { Type = type, WindowId = windowId };
        Assert.True(PushEvent(&sdlEvent));
    }

    public static void SendKeyDown(SdlScancode scancode, uint windowId, bool isRepeat = false)
    {
        SdlEvent sdlEvent = new()
        {
            Type = SdlEventType.KeyDown,
            WindowId = windowId,
            Scancode = scancode,
            IsRepeat = (byte)(isRepeat ? 1 : 0),
        };
        Assert.True(PushEvent(&sdlEvent));
    }

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SetHint", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool SetHint(string name, string value);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PushEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool PushEvent(SdlEvent* sdlEvent);
}
