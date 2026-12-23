using System.Runtime.InteropServices;

namespace Shvlchck.Platform.Sdl3;

/// <summary>The parts of the SDL_Event union that the engine reads.</summary>
/// <remarks>SDL writes up to 128 bytes, so the size must match even though few fields are listed.</remarks>
[StructLayout(LayoutKind.Explicit, Size = 128)]
internal struct SdlEvent
{
    [FieldOffset(0)]
    public SdlEventType Type;

    /// <summary>Nanoseconds since SDL started. This also gives the structure the 8-byte alignment SDL expects.</summary>
    [FieldOffset(8)]
    public ulong Timestamp;

    /// <summary>The windowID of SDL_WindowEvent and SDL_KeyboardEvent. Only valid for window and keyboard events.</summary>
    [FieldOffset(16)]
    public uint WindowId;

    /// <summary>SDL_KeyboardEvent.scancode. Only valid for keyboard events.</summary>
    [FieldOffset(24)]
    public SdlScancode Scancode;

    /// <summary>
    /// SDL_KeyboardEvent.repeat, a C bool that is not 0 when the key was already down. Only valid for keyboard events.
    /// </summary>
    [FieldOffset(37)]
    public byte IsRepeat;
}

/// <summary>The SDL_EventType values that the engine handles.</summary>
internal enum SdlEventType : uint
{
    Quit = 0x100,
    WindowCloseRequested = 0x210,
    KeyDown = 0x300,
}

/// <summary>The SDL_Scancode values that the engine handles. They stand for places on the keyboard, not for letters.</summary>
internal enum SdlScancode
{
    Space = 44,
}
