using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>What the player wants from a menu in one step. A test can fill it in without a game.</summary>
public readonly record struct MenuInput
{
    /// <summary>Gets whether the player goes to the line above.</summary>
    public bool IsUpPressed { get; init; }

    /// <summary>Gets whether the player goes to the line below.</summary>
    public bool IsDownPressed { get; init; }

    /// <summary>Gets whether the player lowers the selected setting.</summary>
    public bool IsLeftPressed { get; init; }

    /// <summary>Gets whether the player raises the selected setting.</summary>
    public bool IsRightPressed { get; init; }

    /// <summary>Gets whether the player chooses the selected line.</summary>
    public bool IsSelectPressed { get; init; }

    /// <summary>Gets whether the player wants to leave the menu. The menu does not use this, because only the game knows where to go.</summary>
    public bool IsBackPressed { get; init; }

    /// <summary>Gets whether the player wants to pause the game, or to go on with it. The menu does not use this either.</summary>
    public bool IsPausePressed { get; init; }

    /// <summary>Gets whether the window lost the focus. A game that is being played should pause. The menu does not use this.</summary>
    public bool WasFocusLost { get; init; }

    /// <summary>Gets whether the mouse button went down in this step.</summary>
    public bool IsClickPressed { get; init; }

    /// <summary>Gets whether the mouse button is held.</summary>
    public bool IsClickDown { get; init; }

    /// <summary>Gets whether the mouse moved since the step before.</summary>
    public bool HasMouseMoved { get; init; }

    /// <summary>Gets where the mouse is in pixels from the top left corner, or null when it was never over the window.</summary>
    public Vector2? Pointer { get; init; }

    /// <summary>Gets the size of the picture that <see cref="Pointer"/> is on.</summary>
    public ScreenSize ScreenSize { get; init; }

    /// <summary>Reads what the player does.</summary>
    /// <param name="input">
    /// The input of this step. The game's <c>input.json</c> needs the actions menu-up, menu-down, menu-left, menu-right,
    /// menu-select, menu-back, menu-click and pause.
    /// </param>
    /// <returns>What it means for a menu.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when one of the actions is missing.
    /// </exception>
    public static MenuInput Read(InputState input)
    {
        ArgumentNullException.ThrowIfNull(input);

        return new MenuInput
        {
            IsUpPressed = input.WasPressed("menu-up"),
            IsDownPressed = input.WasPressed("menu-down"),
            IsLeftPressed = input.WasPressed("menu-left"),
            IsRightPressed = input.WasPressed("menu-right"),
            IsSelectPressed = input.WasPressed("menu-select"),
            IsBackPressed = input.WasPressed("menu-back"),
            IsPausePressed = input.WasPressed("pause"),
            WasFocusLost = input.WasFocusLost,
            IsClickPressed = input.WasPressed("menu-click"),
            IsClickDown = input.IsDown("menu-click"),
            HasMouseMoved = input.HasMouseMoved,
            Pointer = input.MousePosition,
            ScreenSize = input.ScreenSize,
        };
    }
}
