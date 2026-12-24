using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>One connected gamepad.</summary>
internal sealed unsafe class Gamepad : IDisposable
{
    /// <summary>A stick at rest is rarely exactly in the middle, so small movements do not count.</summary>
    private const float IgnoredMovement = 0.2f;

    private SdlGamepad* handle;

    /// <summary>Starts to listen to a gamepad.</summary>
    /// <param name="id">The number that SDL gave it when it was connected.</param>
    public Gamepad(uint id)
    {
        handle = SdlPlatform.OpenGamepad(id);
    }

    public ControlStrengths Strengths { get; } = new();

    public void SetButton(SdlGamepadButton button, bool isDown)
    {
        if (ControlTable.Find(button) is InputControl control)
        {
            Strengths.Set(control, isDown ? 1f : 0f);
        }
    }

    public void SetAxis(SdlGamepadAxis axis, short value)
    {
        switch (axis)
        {
            case SdlGamepadAxis.LeftX:
                SetStick(InputControl.GamepadLeftStickLeft, InputControl.GamepadLeftStickRight, value);
                break;
            case SdlGamepadAxis.LeftY:
                SetStick(InputControl.GamepadLeftStickUp, InputControl.GamepadLeftStickDown, value);
                break;
            case SdlGamepadAxis.RightX:
                SetStick(InputControl.GamepadRightStickLeft, InputControl.GamepadRightStickRight, value);
                break;
            case SdlGamepadAxis.RightY:
                SetStick(InputControl.GamepadRightStickUp, InputControl.GamepadRightStickDown, value);
                break;
            case SdlGamepadAxis.LeftTrigger:
                Strengths.Set(InputControl.GamepadLeftTrigger, ToStrength(value));
                break;
            case SdlGamepadAxis.RightTrigger:
                Strengths.Set(InputControl.GamepadRightTrigger, ToStrength(value));
                break;
        }
    }

    public void Dispose()
    {
        if (handle == null)
        {
            return;
        }

        SdlPlatform.CloseGamepad(handle);
        handle = null;
    }

    private void SetStick(InputControl negative, InputControl positive, short value)
    {
        Strengths.Set(negative, ToStrength(-value));
        Strengths.Set(positive, ToStrength(value));
    }

    private static float ToStrength(int value)
    {
        float part = (float)value / short.MaxValue;
        return Math.Clamp((part - IgnoredMovement) / (1f - IgnoredMovement), 0f, 1f);
    }
}
