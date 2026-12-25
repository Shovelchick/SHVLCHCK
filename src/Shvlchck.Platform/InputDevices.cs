using System.Numerics;
using System.Runtime.InteropServices;
using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform;

/// <summary>The keyboard, the mouse and all gamepads, as one window sees them.</summary>
/// <remarks>Several gamepads work together as if they were one. Gamepads can come and go at any time.</remarks>
internal sealed class InputDevices : IDisposable
{
    private readonly uint windowId;
    private readonly ControlStrengths keyboardAndMouse = new();
    private readonly Dictionary<uint, Gamepad> gamepads = [];
    private bool isDisposed;

    public InputDevices(uint windowId)
    {
        this.windowId = windowId;
        LeaveOutDirectInput();

        // SDL then sends an event for each gamepad that is already connected.
        if (!SdlPlatform.InitSubSystem(SdlInitFlags.Gamepad))
        {
            throw SdlError.Create("Could not start the part of SDL3 that reads gamepads.");
        }
    }

    /// <summary>Where the mouse last was, in units of the window, or null when it has not been over the window.</summary>
    public Vector2? MousePosition { get; private set; }

    /// <summary>Gets whether the window lost the focus since the last <see cref="EndStep"/>.</summary>
    public bool HasLostFocus { get; private set; }

    /// <summary>
    /// Gets the paths of the files that were dragged onto the window since the last <see cref="EndStep"/>. Each list stays as it is.
    /// </summary>
    public IReadOnlyList<string> DroppedFiles { get; private set; } = [];

    /// <summary>Says how far a control is pressed, from 0 to 1. A tap counts until <see cref="EndStep"/>.</summary>
    public float GetStrength(InputControl control)
    {
        float strength = keyboardAndMouse.Get(control);

        foreach (Gamepad gamepad in gamepads.Values)
        {
            strength = Math.Max(strength, gamepad.Strengths.Get(control));
        }

        return strength;
    }

    /// <summary>Call this after a simulation step has seen the input.</summary>
    public void EndStep()
    {
        HasLostFocus = false;
        DroppedFiles = [];
        keyboardAndMouse.EndStep();

        foreach (Gamepad gamepad in gamepads.Values)
        {
            gamepad.Strengths.EndStep();
        }
    }

    public void Handle(in SdlEvent sdlEvent)
    {
        switch (sdlEvent.Type)
        {
            case SdlEventType.GamepadAdded:
                AddGamepad(sdlEvent.GamepadId);
                break;
            case SdlEventType.GamepadRemoved:
                RemoveGamepad(sdlEvent.GamepadId);
                break;
            case SdlEventType.GamepadButtonDown or SdlEventType.GamepadButtonUp:
                gamepads.GetValueOrDefault(sdlEvent.GamepadId)
                    ?.SetButton(sdlEvent.GamepadButton, sdlEvent.Type == SdlEventType.GamepadButtonDown);
                break;
            case SdlEventType.GamepadAxisMotion:
                gamepads.GetValueOrDefault(sdlEvent.GamepadId)?.SetAxis(sdlEvent.GamepadAxis, sdlEvent.GamepadAxisValue);
                break;
            case SdlEventType.DropFile when sdlEvent.WindowId == windowId:
                AddDroppedFile(sdlEvent.DropData);
                break;
            default:
                HandleKeyboardAndMouse(sdlEvent);
                break;
        }
    }

    public void Dispose()
    {
        if (isDisposed)
        {
            return;
        }

        isDisposed = true;

        foreach (Gamepad gamepad in gamepads.Values)
        {
            gamepad.Dispose();
        }

        gamepads.Clear();
        SdlPlatform.QuitSubSystem(SdlInitFlags.Gamepad);
    }

    /// <summary>Keeps SDL from looking for gamepads in the one way that can hang.</summary>
    /// <remarks>
    /// Windows can take 40 seconds to answer DirectInput, even without a gamepad, and SDL waits for it on the thread of the window.
    /// SDL allows no other thread for this. Xbox, PlayStation, Nintendo and similar gamepads are found in other ways. A player whose
    /// old gamepad needs DirectInput can set the environment variable of the same name to 1, which SDL prefers to this value.
    /// </remarks>
    private static void LeaveOutDirectInput()
    {
        SdlPlatform.SetHint(SdlPlatform.DirectInputHint, "0");
    }

    private void HandleKeyboardAndMouse(in SdlEvent sdlEvent)
    {
        switch (sdlEvent.Type)
        {
            case SdlEventType.KeyDown or SdlEventType.KeyUp when sdlEvent.WindowId == windowId:
                Set(ControlTable.Find(sdlEvent.Scancode), sdlEvent.Type == SdlEventType.KeyDown);
                break;
            case SdlEventType.MouseButtonDown or SdlEventType.MouseButtonUp when sdlEvent.WindowId == windowId:
                Set(ControlTable.Find(sdlEvent.MouseButton), sdlEvent.Type == SdlEventType.MouseButtonDown);
                break;
            case SdlEventType.MouseMotion when sdlEvent.WindowId == windowId:
                MousePosition = new Vector2(sdlEvent.MouseX, sdlEvent.MouseY);
                break;
            case SdlEventType.WindowFocusLost when sdlEvent.WindowId == windowId:
                // Another window gets the news when these are let go, so they would seem to be held down forever.
                keyboardAndMouse.ReleaseAll();
                HasLostFocus = true;
                break;
        }
    }

    /// <param name="path">The path as UTF-8 text. SDL frees it soon after the event, so this copies it at once.</param>
    private void AddDroppedFile(nint path)
    {
        if (Marshal.PtrToStringUTF8(path) is { Length: > 0 } text)
        {
            DroppedFiles = [.. DroppedFiles, text];
        }
    }

    private void Set(InputControl? control, bool isDown)
    {
        if (control is InputControl knownControl)
        {
            keyboardAndMouse.Set(knownControl, isDown ? 1f : 0f);
        }
    }

    private void AddGamepad(uint id)
    {
        if (!gamepads.ContainsKey(id))
        {
            gamepads.Add(id, new Gamepad(id));
        }
    }

    private void RemoveGamepad(uint id)
    {
        if (gamepads.Remove(id, out Gamepad? gamepad))
        {
            gamepad.Dispose();
        }
    }
}
