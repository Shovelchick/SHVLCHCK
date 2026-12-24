using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>Translates SDL's keys and buttons into the engine's.</summary>
internal static class ControlTable
{
    /// <summary>The number of controls, for arrays that have a place for each one.</summary>
    public static int ControlCount { get; } = Enum.GetValues<InputControl>().Length;

    private static readonly InputControl?[] Keys = CreateKeys();

    private static readonly InputControl?[] GamepadButtons = CreateGamepadButtons();

    public static InputControl? Find(SdlScancode key)
    {
        return (int)key >= 0 && (int)key < Keys.Length ? Keys[(int)key] : null;
    }

    public static InputControl? Find(SdlMouseButton button)
    {
        return button switch
        {
            SdlMouseButton.Left => InputControl.MouseLeft,
            SdlMouseButton.Middle => InputControl.MouseMiddle,
            SdlMouseButton.Right => InputControl.MouseRight,
            _ => null,
        };
    }

    public static InputControl? Find(SdlGamepadButton button)
    {
        return (int)button < GamepadButtons.Length ? GamepadButtons[(int)button] : null;
    }

    private static InputControl?[] CreateKeys()
    {
        InputControl?[] keys = new InputControl?[(int)SdlScancode.RightAlt + 1];
        Connect(keys, (int)SdlScancode.A, InputControl.KeyA, InputControl.KeyZ);
        Connect(keys, (int)SdlScancode.Digit1, InputControl.Key1, InputControl.Key0);
        Connect(keys, (int)SdlScancode.Return, InputControl.KeyEnter, InputControl.KeyBackslash);
        Connect(keys, (int)SdlScancode.Semicolon, InputControl.KeySemicolon, InputControl.KeySlash);
        Connect(keys, (int)SdlScancode.F1, InputControl.KeyF1, InputControl.KeyF12);
        Connect(keys, (int)SdlScancode.Insert, InputControl.KeyInsert, InputControl.KeyUp);
        Connect(keys, (int)SdlScancode.KeypadDivide, InputControl.KeypadDivide, InputControl.KeypadPeriod);
        Connect(keys, (int)SdlScancode.LeftControl, InputControl.KeyLeftControl, InputControl.KeyLeftAlt);
        Connect(keys, (int)SdlScancode.RightControl, InputControl.KeyRightControl, InputControl.KeyRightAlt);
        return keys;
    }

    private static InputControl?[] CreateGamepadButtons()
    {
        InputControl?[] buttons = new InputControl?[(int)SdlGamepadButton.DpadRight + 1];
        Connect(buttons, (int)SdlGamepadButton.South, InputControl.GamepadSouth, InputControl.GamepadBack);
        Connect(buttons, (int)SdlGamepadButton.Start, InputControl.GamepadStart, InputControl.GamepadRight);
        return buttons;
    }

    /// <summary>Connects a row of controls that SDL and the engine list in the same order.</summary>
    private static void Connect(InputControl?[] table, int firstSdlNumber, InputControl first, InputControl last)
    {
        for (InputControl control = first; control <= last; control++)
        {
            table[firstSdlNumber + (control - first)] = control;
        }
    }
}
