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

    /// <summary>A maker and a model that no real gamepad has, in the way that SDL writes them.</summary>
    private const string NoRealGamepad = "0xfffe/0xfffe";

    /// <summary>The display driver for real windows on Windows.</summary>
    public const string WindowsDisplay = "windows";

    /// <summary>SDL_INIT_EVENTS: the queue of events, which the other parts of SDL also start.</summary>
    private const SdlInitFlags EventQueue = (SdlInitFlags)0x4000;

    /// <summary>Takes effect when the next session starts.</summary>
    public static void UseDisplayDriver(string driverName)
    {
        Assert.True(SdlPlatform.SetHint("SDL_VIDEO_DRIVER", driverName));
    }

    /// <summary>Takes effect when the next sound device is opened and no other one is open.</summary>
    public static void UseSoundDriver(string driverName)
    {
        Assert.True(SdlPlatform.SetHint("SDL_AUDIO_DRIVER", driverName));
    }

    /// <summary>Does something, and gives the type of each event that SDL sent meanwhile, also while it stopped its other parts.</summary>
    public static List<SdlEventType> CollectEventTypes(Action action)
    {
        Assert.True(SdlPlatform.InitSubSystem(EventQueue));

        try
        {
            action();
            List<SdlEventType> eventTypes = [];

            while (SdlPlatform.PollEvent(out SdlEvent sdlEvent))
            {
                eventTypes.Add(sdlEvent.Type);
            }

            return eventTypes;
        }
        finally
        {
            SdlPlatform.QuitSubSystem(EventQueue);
        }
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

    /// <summary>Drags a file onto a window. The window has to handle the event before this gives the path back to the system.</summary>
    /// <param name="path">The path of the file.</param>
    /// <param name="windowId">The window.</param>
    /// <param name="handleEvents">Makes the window handle its events.</param>
    public static void DropFile(string path, uint windowId, Action handleEvents)
    {
        nint text = Marshal.StringToCoTaskMemUTF8(path);

        try
        {
            SdlEvent sdlEvent = new() { Type = SdlEventType.DropFile, WindowId = windowId, DropData = text };
            Assert.True(PushEvent(&sdlEvent));
            handleEvents();
        }
        finally
        {
            Marshal.FreeCoTaskMem(text);
        }
    }

    /// <summary>Makes SDL see only pretend gamepads. Takes effect when the next window is opened.</summary>
    /// <remarks>
    /// A real gamepad can be connected to the PC, and someone can be playing with it while the tests run. All gamepads work
    /// together as one, so its sticks would change what a test reads.
    /// </remarks>
    public static void UseOnlyPretendGamepads()
    {
        // SDL never ignores the pretend ones, so nothing else is left.
        Assert.True(SdlPlatform.SetHint("SDL_GAMECONTROLLER_IGNORE_DEVICES_EXCEPT", NoRealGamepad));

        // The fake display never gives a window the focus.
        Assert.True(SdlPlatform.SetHint("SDL_JOYSTICK_ALLOW_BACKGROUND_EVENTS", "1"));
    }

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_PushEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool PushEvent(SdlEvent* sdlEvent);
}
