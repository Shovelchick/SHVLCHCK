using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>Compares the rows of keys with SDL_scancode.h and SDL_gamepad.h, at places where a shift would show.</summary>
public sealed class ControlTableTests
{
    [Theory]
    [InlineData(4, InputControl.KeyA)]
    [InlineData(29, InputControl.KeyZ)]
    [InlineData(30, InputControl.Key1)]
    [InlineData(39, InputControl.Key0)]
    [InlineData(40, InputControl.KeyEnter)]
    [InlineData(41, InputControl.KeyEscape)]
    [InlineData(44, InputControl.KeySpace)]
    [InlineData(49, InputControl.KeyBackslash)]
    [InlineData(51, InputControl.KeySemicolon)]
    [InlineData(56, InputControl.KeySlash)]
    [InlineData(58, InputControl.KeyF1)]
    [InlineData(69, InputControl.KeyF12)]
    [InlineData(73, InputControl.KeyInsert)]
    [InlineData(79, InputControl.KeyRight)]
    [InlineData(80, InputControl.KeyLeft)]
    [InlineData(82, InputControl.KeyUp)]
    [InlineData(84, InputControl.KeypadDivide)]
    [InlineData(88, InputControl.KeypadEnter)]
    [InlineData(98, InputControl.Keypad0)]
    [InlineData(99, InputControl.KeypadPeriod)]
    [InlineData(224, InputControl.KeyLeftControl)]
    [InlineData(226, InputControl.KeyLeftAlt)]
    [InlineData(228, InputControl.KeyRightControl)]
    [InlineData(230, InputControl.KeyRightAlt)]
    public void KeysAreConnected(int scancode, InputControl expected)
    {
        Assert.Equal(expected, ControlTable.Find((SdlScancode)scancode));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(50)]
    [InlineData(83)]
    [InlineData(227)]
    [InlineData(511)]
    [InlineData(-1)]
    public void OtherKeysAreIgnored(int scancode)
    {
        Assert.Null(ControlTable.Find((SdlScancode)scancode));
    }

    [Theory]
    [InlineData(0, InputControl.GamepadSouth)]
    [InlineData(4, InputControl.GamepadBack)]
    [InlineData(6, InputControl.GamepadStart)]
    [InlineData(9, InputControl.GamepadLeftShoulder)]
    [InlineData(13, InputControl.GamepadLeft)]
    [InlineData(14, InputControl.GamepadRight)]
    [InlineData(5, null)]
    [InlineData(15, null)]
    public void GamepadButtonsAreConnected(byte button, InputControl? expected)
    {
        Assert.Equal(expected, ControlTable.Find((SdlGamepadButton)button));
    }

    [Fact]
    public void EveryKeyBelongsToOneScancode()
    {
        IEnumerable<InputControl> connected = Enumerable.Range(0, 512)
            .Select(scancode => ControlTable.Find((SdlScancode)scancode))
            .OfType<InputControl>();
        IEnumerable<InputControl> keys = Enum.GetValues<InputControl>()
            .Where(control => control.ToString().StartsWith("Key", StringComparison.Ordinal));

        Assert.Equal(keys, connected.Order());
    }
}
