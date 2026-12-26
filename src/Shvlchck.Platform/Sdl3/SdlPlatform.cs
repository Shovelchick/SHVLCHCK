using System.Runtime.InteropServices;

namespace Shvlchck.Platform.Sdl3;

/// <summary>Stands for SDL_Window, whose contents are private to SDL.</summary>
internal struct SdlWindow;

/// <summary>Stands for SDL_Gamepad, whose contents are private to SDL.</summary>
internal struct SdlGamepad;

/// <summary>SDL_InitFlags.</summary>
[Flags]
internal enum SdlInitFlags : uint
{
    Audio = 0x10,
    Video = 0x20,
    Gamepad = 0x2000,
}

/// <summary>SDL_WindowFlags.</summary>
[Flags]
internal enum SdlWindowFlags : ulong
{
    FullScreen = 0x1,
    Resizable = 0x20,
    Minimized = 0x40,
    HighPixelDensity = 0x2000,
}

/// <summary>SDL_MessageBoxFlags.</summary>
[Flags]
internal enum SdlMessageBoxFlags : uint
{
    Error = 0x10,
}

/// <summary>The SDL3 functions for starting up, windows, gamepads and events.</summary>
internal static unsafe partial class SdlPlatform
{
    public const string LibraryName = "SDL3";

    /// <summary>SDL_HINT_JOYSTICK_DIRECTINPUT: whether SDL also looks for gamepads with DirectInput, an old part of Windows.</summary>
    public const string DirectInputHint = "SDL_JOYSTICK_DIRECTINPUT";

    /// <summary>
    /// Whether SDL keeps a list of the keyboards and mice on Windows, with their names. SDL reads this setting when its video part
    /// starts, but its documentation does not list it.
    /// </summary>
    public const string KeyboardAndMouseListHint = "SDL_WINDOWS_DETECT_DEVICE_HOTPLUG";

    [LibraryImport(LibraryName, EntryPoint = "SDL_GetVersion")]
    public static partial int GetVersion();

    /// <summary>Returns UTF-8 text that SDL owns. Read it with <see cref="SdlError"/>.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_GetError")]
    public static partial byte* GetError();

    /// <summary>
    /// Changes one of SDL's settings. Returns false when an environment variable with the same name exists, which SDL prefers.
    /// </summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_SetHint", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SetHint(string name, string value);

    [LibraryImport(LibraryName, EntryPoint = "SDL_InitSubSystem")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool InitSubSystem(SdlInitFlags flags);

    [LibraryImport(LibraryName, EntryPoint = "SDL_QuitSubSystem")]
    public static partial void QuitSubSystem(SdlInitFlags flags);

    [LibraryImport(LibraryName, EntryPoint = "SDL_CreateWindow", StringMarshalling = StringMarshalling.Utf8)]
    public static partial SdlWindow* CreateWindow(string title, int width, int height, SdlWindowFlags flags);

    [LibraryImport(LibraryName, EntryPoint = "SDL_DestroyWindow")]
    public static partial void DestroyWindow(SdlWindow* window);

    [LibraryImport(LibraryName, EntryPoint = "SDL_GetWindowID")]
    public static partial uint GetWindowId(SdlWindow* window);

    [LibraryImport(LibraryName, EntryPoint = "SDL_GetWindowFlags")]
    public static partial SdlWindowFlags GetWindowFlags(SdlWindow* window);

    [LibraryImport(LibraryName, EntryPoint = "SDL_SetWindowFullscreen")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SetWindowFullscreen(SdlWindow* window, [MarshalAs(UnmanagedType.U1)] bool isFullScreen);

    /// <summary>Waits until the system has made the changes to the window, or for a tenth of a second at most.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_SyncWindow")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool SyncWindow(SdlWindow* window);

    /// <summary>Gives the size of the drawing area in real pixels, which can differ from the size the window was given.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_GetWindowSizeInPixels")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool GetWindowSizeInPixels(SdlWindow* window, out int width, out int height);

    /// <summary>Gives how many pixels one unit of the window is wide, or 0 when it fails.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_GetWindowPixelDensity")]
    public static partial float GetWindowPixelDensity(SdlWindow* window);

    /// <summary>Makes SDL send events for a gamepad. Returns null when it was unplugged or cannot be read.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_OpenGamepad")]
    public static partial SdlGamepad* OpenGamepad(uint id);

    [LibraryImport(LibraryName, EntryPoint = "SDL_CloseGamepad")]
    public static partial void CloseGamepad(SdlGamepad* gamepad);

    /// <summary>Asks the system to open an address with the program that is meant for it.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_OpenURL", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool OpenUrl(string url);

    /// <summary>Shows a message and waits until it is closed. It works before SDL is started and without a graphics card.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_ShowSimpleMessageBox", StringMarshalling = StringMarshalling.Utf8)]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool ShowSimpleMessageBox(SdlMessageBoxFlags flags, string title, string message, SdlWindow* window);

    [LibraryImport(LibraryName, EntryPoint = "SDL_PollEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool PollEvent(out SdlEvent sdlEvent);

    /// <summary>Waits for an event. A null pointer leaves the event in the queue.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_WaitEventTimeout")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool WaitEventTimeout(SdlEvent* sdlEvent, int timeoutMilliseconds);
}
