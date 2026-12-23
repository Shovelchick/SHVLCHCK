using System.Numerics;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>What the player wants from the menus in one step. Tests can use the menus with only this.</summary>
internal readonly record struct MenuInput
{
    public bool IsUpPressed { get; init; }

    public bool IsDownPressed { get; init; }

    public bool IsLeftPressed { get; init; }

    public bool IsRightPressed { get; init; }

    public bool IsSelectPressed { get; init; }

    public bool IsBackPressed { get; init; }

    /// <summary>Pauses the game, or goes on with it.</summary>
    public bool IsPausePressed { get; init; }

    public bool IsClickPressed { get; init; }

    /// <summary>True as long as the mouse button is held.</summary>
    public bool IsClickDown { get; init; }

    public bool HasPointerMoved { get; init; }

    /// <summary>The place of the mouse in the menus, or null when it was never over the window.</summary>
    public Vector2? Pointer { get; init; }
}
