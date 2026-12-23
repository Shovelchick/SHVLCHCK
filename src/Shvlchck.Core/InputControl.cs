using System.Text.Json.Serialization;

namespace Shvlchck.Core;

/// <summary>Something that a player can press or move. <c>input.json</c> connects them to a game's actions.</summary>
/// <remarks>
/// Keys are named after their place on a US keyboard, so the keys around W stay together on every keyboard.<br/>
/// In data files the names start with a lowercase letter, such as "keyLeft".
/// </remarks>
[JsonConverter(typeof(DataNameConverter<InputControl>))]
public enum InputControl
{
    /// <summary>The A key.</summary>
    KeyA,

    /// <summary>The B key.</summary>
    KeyB,

    /// <summary>The C key.</summary>
    KeyC,

    /// <summary>The D key.</summary>
    KeyD,

    /// <summary>The E key.</summary>
    KeyE,

    /// <summary>The F key.</summary>
    KeyF,

    /// <summary>The G key.</summary>
    KeyG,

    /// <summary>The H key.</summary>
    KeyH,

    /// <summary>The I key.</summary>
    KeyI,

    /// <summary>The J key.</summary>
    KeyJ,

    /// <summary>The K key.</summary>
    KeyK,

    /// <summary>The L key.</summary>
    KeyL,

    /// <summary>The M key.</summary>
    KeyM,

    /// <summary>The N key.</summary>
    KeyN,

    /// <summary>The O key.</summary>
    KeyO,

    /// <summary>The P key.</summary>
    KeyP,

    /// <summary>The Q key.</summary>
    KeyQ,

    /// <summary>The R key.</summary>
    KeyR,

    /// <summary>The S key.</summary>
    KeyS,

    /// <summary>The T key.</summary>
    KeyT,

    /// <summary>The U key.</summary>
    KeyU,

    /// <summary>The V key.</summary>
    KeyV,

    /// <summary>The W key.</summary>
    KeyW,

    /// <summary>The X key.</summary>
    KeyX,

    /// <summary>The Y key.</summary>
    KeyY,

    /// <summary>The Z key.</summary>
    KeyZ,

    /// <summary>The 1 key above the letters.</summary>
    Key1,

    /// <summary>The 2 key above the letters.</summary>
    Key2,

    /// <summary>The 3 key above the letters.</summary>
    Key3,

    /// <summary>The 4 key above the letters.</summary>
    Key4,

    /// <summary>The 5 key above the letters.</summary>
    Key5,

    /// <summary>The 6 key above the letters.</summary>
    Key6,

    /// <summary>The 7 key above the letters.</summary>
    Key7,

    /// <summary>The 8 key above the letters.</summary>
    Key8,

    /// <summary>The 9 key above the letters.</summary>
    Key9,

    /// <summary>The 0 key above the letters.</summary>
    Key0,

    /// <summary>The Enter key, called Return on a Mac.</summary>
    KeyEnter,

    /// <summary>The Escape key.</summary>
    KeyEscape,

    /// <summary>The Backspace key, called Delete on a Mac.</summary>
    KeyBackspace,

    /// <summary>The Tab key.</summary>
    KeyTab,

    /// <summary>The space bar.</summary>
    KeySpace,

    /// <summary>The minus key.</summary>
    KeyMinus,

    /// <summary>The equals key.</summary>
    KeyEquals,

    /// <summary>The [ key.</summary>
    KeyLeftBracket,

    /// <summary>The ] key.</summary>
    KeyRightBracket,

    /// <summary>The backslash key.</summary>
    KeyBackslash,

    /// <summary>The semicolon key.</summary>
    KeySemicolon,

    /// <summary>The apostrophe key.</summary>
    KeyApostrophe,

    /// <summary>The key to the left of 1.</summary>
    KeyGrave,

    /// <summary>The comma key.</summary>
    KeyComma,

    /// <summary>The period key.</summary>
    KeyPeriod,

    /// <summary>The slash key.</summary>
    KeySlash,

    /// <summary>The F1 key.</summary>
    KeyF1,

    /// <summary>The F2 key.</summary>
    KeyF2,

    /// <summary>The F3 key.</summary>
    KeyF3,

    /// <summary>The F4 key.</summary>
    KeyF4,

    /// <summary>The F5 key.</summary>
    KeyF5,

    /// <summary>The F6 key.</summary>
    KeyF6,

    /// <summary>The F7 key.</summary>
    KeyF7,

    /// <summary>The F8 key.</summary>
    KeyF8,

    /// <summary>The F9 key.</summary>
    KeyF9,

    /// <summary>The F10 key.</summary>
    KeyF10,

    /// <summary>The F11 key.</summary>
    KeyF11,

    /// <summary>The F12 key.</summary>
    KeyF12,

    /// <summary>The Insert key.</summary>
    KeyInsert,

    /// <summary>The Home key.</summary>
    KeyHome,

    /// <summary>The Page Up key.</summary>
    KeyPageUp,

    /// <summary>The key that deletes forward.</summary>
    KeyDelete,

    /// <summary>The End key.</summary>
    KeyEnd,

    /// <summary>The Page Down key.</summary>
    KeyPageDown,

    /// <summary>The right arrow key.</summary>
    KeyRight,

    /// <summary>The left arrow key.</summary>
    KeyLeft,

    /// <summary>The down arrow key.</summary>
    KeyDown,

    /// <summary>The up arrow key.</summary>
    KeyUp,

    /// <summary>The divide key on the number pad.</summary>
    KeypadDivide,

    /// <summary>The multiply key on the number pad.</summary>
    KeypadMultiply,

    /// <summary>The minus key on the number pad.</summary>
    KeypadMinus,

    /// <summary>The plus key on the number pad.</summary>
    KeypadPlus,

    /// <summary>The Enter key on the number pad.</summary>
    KeypadEnter,

    /// <summary>The 1 key on the number pad.</summary>
    Keypad1,

    /// <summary>The 2 key on the number pad.</summary>
    Keypad2,

    /// <summary>The 3 key on the number pad.</summary>
    Keypad3,

    /// <summary>The 4 key on the number pad.</summary>
    Keypad4,

    /// <summary>The 5 key on the number pad.</summary>
    Keypad5,

    /// <summary>The 6 key on the number pad.</summary>
    Keypad6,

    /// <summary>The 7 key on the number pad.</summary>
    Keypad7,

    /// <summary>The 8 key on the number pad.</summary>
    Keypad8,

    /// <summary>The 9 key on the number pad.</summary>
    Keypad9,

    /// <summary>The 0 key on the number pad.</summary>
    Keypad0,

    /// <summary>The decimal point key on the number pad.</summary>
    KeypadPeriod,

    /// <summary>The left Control key.</summary>
    KeyLeftControl,

    /// <summary>The left Shift key.</summary>
    KeyLeftShift,

    /// <summary>The left Alt key, called Option on a Mac.</summary>
    KeyLeftAlt,

    /// <summary>The right Control key.</summary>
    KeyRightControl,

    /// <summary>The right Shift key.</summary>
    KeyRightShift,

    /// <summary>The right Alt key, called Option on a Mac.</summary>
    KeyRightAlt,

    /// <summary>The left mouse button.</summary>
    MouseLeft,

    /// <summary>The middle mouse button, which is often the wheel.</summary>
    MouseMiddle,

    /// <summary>The right mouse button.</summary>
    MouseRight,

    /// <summary>The bottom one of the four main buttons: A on an Xbox gamepad and cross on a PlayStation one.</summary>
    GamepadSouth,

    /// <summary>The right one of the four main buttons: B on an Xbox gamepad and circle on a PlayStation one.</summary>
    GamepadEast,

    /// <summary>The left one of the four main buttons: X on an Xbox gamepad and square on a PlayStation one.</summary>
    GamepadWest,

    /// <summary>The top one of the four main buttons: Y on an Xbox gamepad and triangle on a PlayStation one.</summary>
    GamepadNorth,

    /// <summary>The small button left of the middle, called View, Create or Share.</summary>
    GamepadBack,

    /// <summary>The small button right of the middle, called Menu or Options.</summary>
    GamepadStart,

    /// <summary>Pressing the left stick in.</summary>
    GamepadLeftStickPress,

    /// <summary>Pressing the right stick in.</summary>
    GamepadRightStickPress,

    /// <summary>The upper left shoulder button.</summary>
    GamepadLeftShoulder,

    /// <summary>The upper right shoulder button.</summary>
    GamepadRightShoulder,

    /// <summary>Up on the direction pad.</summary>
    GamepadUp,

    /// <summary>Down on the direction pad.</summary>
    GamepadDown,

    /// <summary>Left on the direction pad.</summary>
    GamepadLeft,

    /// <summary>Right on the direction pad.</summary>
    GamepadRight,

    /// <summary>Moving the left stick left. It has a strength between 0 and 1.</summary>
    GamepadLeftStickLeft,

    /// <summary>Moving the left stick right. It has a strength between 0 and 1.</summary>
    GamepadLeftStickRight,

    /// <summary>Moving the left stick up. It has a strength between 0 and 1.</summary>
    GamepadLeftStickUp,

    /// <summary>Moving the left stick down. It has a strength between 0 and 1.</summary>
    GamepadLeftStickDown,

    /// <summary>Moving the right stick left. It has a strength between 0 and 1.</summary>
    GamepadRightStickLeft,

    /// <summary>Moving the right stick right. It has a strength between 0 and 1.</summary>
    GamepadRightStickRight,

    /// <summary>Moving the right stick up. It has a strength between 0 and 1.</summary>
    GamepadRightStickUp,

    /// <summary>Moving the right stick down. It has a strength between 0 and 1.</summary>
    GamepadRightStickDown,

    /// <summary>The left trigger. It has a strength between 0 and 1.</summary>
    GamepadLeftTrigger,

    /// <summary>The right trigger. It has a strength between 0 and 1.</summary>
    GamepadRightTrigger,
}
