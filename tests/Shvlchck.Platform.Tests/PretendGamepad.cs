using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>A gamepad that exists only inside SDL. Disposing it unplugs it.</summary>
internal sealed unsafe partial class PretendGamepad : IDisposable
{
    private const ushort GamepadType = 1;

    private readonly uint id;
    private readonly nint joystick;

    public PretendGamepad()
    {
        VirtualJoystick description = new()
        {
            Version = (uint)sizeof(VirtualJoystick),
            Type = GamepadType,
            AxisCount = (ushort)(SdlGamepadAxis.RightTrigger + 1),
            ButtonCount = (ushort)(SdlGamepadButton.DpadRight + 1),
        };
        id = AttachVirtualJoystick(&description);
        Assert.NotEqual(0u, id);
        joystick = OpenJoystick(id);
        Assert.NotEqual(0, joystick);

        // The triggers of a pretend gamepad would otherwise start half pressed.
        SetAxis(SdlGamepadAxis.LeftTrigger, short.MinValue);
        SetAxis(SdlGamepadAxis.RightTrigger, short.MinValue);
    }

    public void SetButton(SdlGamepadButton button, bool isDown)
    {
        Assert.True(SetVirtualButton(joystick, (int)button, isDown));
    }

    public void SetAxis(SdlGamepadAxis axis, short value)
    {
        Assert.True(SetVirtualAxis(joystick, (int)axis, value));
    }

    public void Dispose()
    {
        CloseJoystick(joystick);
        Assert.True(DetachVirtualJoystick(id));
    }

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_AttachVirtualJoystick")]
    private static partial uint AttachVirtualJoystick(VirtualJoystick* description);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_DetachVirtualJoystick")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool DetachVirtualJoystick(uint id);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_OpenJoystick")]
    private static partial nint OpenJoystick(uint id);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_CloseJoystick")]
    private static partial void CloseJoystick(nint joystick);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SetJoystickVirtualButton")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool SetVirtualButton(nint joystick, int button, [MarshalAs(UnmanagedType.U1)] bool isDown);

    [LibraryImport(SdlPlatform.LibraryName, EntryPoint = "SDL_SetJoystickVirtualAxis")]
    [return: MarshalAs(UnmanagedType.U1)]
    private static partial bool SetVirtualAxis(nint joystick, int axis, short value);

    /// <summary>SDL_VirtualJoystickDesc. Everything that is not named here stays 0.</summary>
    [StructLayout(LayoutKind.Explicit, Size = 136)]
    private struct VirtualJoystick
    {
        [FieldOffset(0)]
        public uint Version;

        [FieldOffset(4)]
        public ushort Type;

        [FieldOffset(12)]
        public ushort AxisCount;

        [FieldOffset(14)]
        public ushort ButtonCount;
    }
}
