using System.Runtime.InteropServices;

namespace Shvlchck.Platform.Sdl3;

/// <summary>The parts of the SDL_Event union that the engine reads.</summary>
/// <remarks>
/// SDL writes up to 128 bytes, so the size must match even though few fields are listed. Several fields share the same
/// place, because each kind of event uses it for something else.
/// </remarks>
[StructLayout(LayoutKind.Explicit, Size = 128)]
internal struct SdlEvent
{
    [FieldOffset(0)]
    public SdlEventType Type;

    /// <summary>Nanoseconds since SDL started. This also gives the structure the 8-byte alignment SDL expects.</summary>
    [FieldOffset(8)]
    public ulong Timestamp;

    /// <summary>The windowID of window, keyboard and mouse events.</summary>
    [FieldOffset(16)]
    public uint WindowId;

    /// <summary>The which field of gamepad events, which says which gamepad it is.</summary>
    [FieldOffset(16)]
    public uint GamepadId;

    /// <summary>SDL_GamepadButtonEvent.button.</summary>
    [FieldOffset(20)]
    public SdlGamepadButton GamepadButton;

    /// <summary>SDL_GamepadAxisEvent.axis.</summary>
    [FieldOffset(20)]
    public SdlGamepadAxis GamepadAxis;

    /// <summary>SDL_KeyboardEvent.scancode.</summary>
    [FieldOffset(24)]
    public SdlScancode Scancode;

    /// <summary>SDL_MouseButtonEvent.button.</summary>
    [FieldOffset(24)]
    public SdlMouseButton MouseButton;

    /// <summary>SDL_GamepadAxisEvent.value, from -32768 to 32767. Down and right are above 0.</summary>
    [FieldOffset(24)]
    public short GamepadAxisValue;

    /// <summary>The x of SDL_MouseMotionEvent, in units of the window.</summary>
    [FieldOffset(28)]
    public float MouseX;

    /// <summary>The y of SDL_MouseMotionEvent, in units of the window.</summary>
    [FieldOffset(32)]
    public float MouseY;

    /// <summary>The data of SDL_DropEvent, which is the path of a dropped file as UTF-8 text.</summary>
    [FieldOffset(40)]
    public nint DropData;
}

/// <summary>The SDL_EventType values that the engine handles.</summary>
internal enum SdlEventType : uint
{
    Quit = 0x100,
    WindowFocusLost = 0x20F,
    WindowCloseRequested = 0x210,
    KeyDown = 0x300,
    KeyUp = 0x301,
    MouseMotion = 0x400,
    MouseButtonDown = 0x401,
    MouseButtonUp = 0x402,
    GamepadAxisMotion = 0x650,
    GamepadButtonDown = 0x651,
    GamepadButtonUp = 0x652,
    GamepadAdded = 0x653,
    GamepadRemoved = 0x654,
    DropFile = 0x1000,
}

/// <summary>The SDL_Scancode values that start or end a row of keys. They stand for places on the keyboard, not for letters.</summary>
internal enum SdlScancode
{
    A = 4,
    Digit1 = 30,
    Return = 40,
    Space = 44,
    Semicolon = 51,
    F1 = 58,
    Insert = 73,
    Left = 80,
    KeypadDivide = 84,
    LeftControl = 224,
    RightControl = 228,
    RightAlt = 230,
}

/// <summary>The SDL_BUTTON values that the engine handles.</summary>
internal enum SdlMouseButton : byte
{
    Left = 1,
    Middle = 2,
    Right = 3,
}

/// <summary>The SDL_GamepadButton values that the engine handles, as the one byte that events use.</summary>
internal enum SdlGamepadButton : byte
{
    South = 0,
    Back = 4,
    Start = 6,
    DpadRight = 14,
}

/// <summary>SDL_GamepadAxis, as the one byte that events use.</summary>
internal enum SdlGamepadAxis : byte
{
    LeftX = 0,
    LeftY = 1,
    RightX = 2,
    RightY = 3,
    LeftTrigger = 4,
    RightTrigger = 5,
}
