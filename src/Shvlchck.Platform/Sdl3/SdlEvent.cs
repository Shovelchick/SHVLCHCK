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

    /// <summary>SDL_WindowEvent.windowID. Only valid for window events.</summary>
    [FieldOffset(16)]
    public uint WindowId;
}

/// <summary>The SDL_EventType values that the engine handles.</summary>
internal enum SdlEventType : uint
{
    Quit = 0x100,
    WindowCloseRequested = 0x210,
}
