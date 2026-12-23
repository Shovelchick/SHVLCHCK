using System.Runtime.InteropServices;

namespace Shvlchck.Platform.Sdl3;

/// <summary>Stands for SDL_Window, whose contents are private to SDL.</summary>
internal struct SdlWindow;

/// <summary>SDL_InitFlags.</summary>
[Flags]
internal enum SdlInitFlags : uint
{
    Video = 0x20,
}

/// <summary>SDL_WindowFlags.</summary>
[Flags]
internal enum SdlWindowFlags : ulong
{
    Resizable = 0x20,
    Minimized = 0x40,
    HighPixelDensity = 0x2000,
}

/// <summary>The SDL3 functions for starting up, windows and events.</summary>
internal static unsafe partial class SdlPlatform
{
    public const string LibraryName = "SDL3";

    [LibraryImport(LibraryName, EntryPoint = "SDL_GetVersion")]
    public static partial int GetVersion();

    /// <summary>Returns UTF-8 text that SDL owns. Read it with <see cref="SdlError"/>.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_GetError")]
    public static partial byte* GetError();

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

    /// <summary>Gives the size of the drawing area in real pixels, which can differ from the size the window was given.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_GetWindowSizeInPixels")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool GetWindowSizeInPixels(SdlWindow* window, out int width, out int height);

    [LibraryImport(LibraryName, EntryPoint = "SDL_PollEvent")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool PollEvent(out SdlEvent sdlEvent);

    /// <summary>Waits for an event. A null pointer leaves the event in the queue.</summary>
    [LibraryImport(LibraryName, EntryPoint = "SDL_WaitEventTimeout")]
    [return: MarshalAs(UnmanagedType.U1)]
    public static partial bool WaitEventTimeout(SdlEvent* sdlEvent, int timeoutMilliseconds);
}
