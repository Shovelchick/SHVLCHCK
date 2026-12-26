using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Compares our structures with SDL_events.h, SDL_scancode.h, SDL_mouse.h, SDL_gamepad.h and SDL_video.h from SDL 3.4.</summary>
public sealed class SdlEventLayoutTests
{
    [Fact]
    public void EventIsAsLargeAsTheSdlUnion()
    {
        Assert.Equal(128, Unsafe.SizeOf<SdlEvent>());
        Assert.Equal(128, Marshal.SizeOf<SdlEvent>());
    }

    [Theory]
    [InlineData(nameof(SdlEvent.Type), 0)]
    [InlineData(nameof(SdlEvent.Timestamp), 8)]
    [InlineData(nameof(SdlEvent.WindowId), 16)]
    [InlineData(nameof(SdlEvent.Scancode), 24)]
    [InlineData(nameof(SdlEvent.GamepadId), 16)]
    [InlineData(nameof(SdlEvent.GamepadButton), 20)]
    [InlineData(nameof(SdlEvent.GamepadAxis), 20)]
    [InlineData(nameof(SdlEvent.GamepadAxisValue), 24)]
    [InlineData(nameof(SdlEvent.MouseButton), 24)]
    [InlineData(nameof(SdlEvent.MouseX), 28)]
    [InlineData(nameof(SdlEvent.MouseY), 32)]
    [InlineData(nameof(SdlEvent.DropData), 40)]
    public void EventFieldsAreWhereSdlPutsThem(string fieldName, int expectedOffset)
    {
        Assert.Equal(expectedOffset, (int)Marshal.OffsetOf<SdlEvent>(fieldName));
    }

    [Fact]
    public void FlagsAndEventTypesAreAsWideAsInSdl()
    {
        Assert.Equal(4, Unsafe.SizeOf<SdlEventType>());
        Assert.Equal(4, Unsafe.SizeOf<SdlScancode>());
        Assert.Equal(1, Unsafe.SizeOf<SdlMouseButton>());
        Assert.Equal(1, Unsafe.SizeOf<SdlGamepadButton>());
        Assert.Equal(1, Unsafe.SizeOf<SdlGamepadAxis>());
        Assert.Equal(4, Unsafe.SizeOf<SdlInitFlags>());
        Assert.Equal(8, Unsafe.SizeOf<SdlWindowFlags>());
    }
}
