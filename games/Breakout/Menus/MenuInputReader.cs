using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>Turns keys, buttons and the mouse into what the menus understand.</summary>
internal sealed class MenuInputReader(MenuLayout layout)
{
    public MenuInput Read(InputState input)
    {
        return new MenuInput
        {
            IsUpPressed = input.WasPressed("menu-up"),
            IsDownPressed = input.WasPressed("menu-down"),
            IsLeftPressed = input.WasPressed("menu-left"),
            IsRightPressed = input.WasPressed("menu-right"),
            IsSelectPressed = input.WasPressed("menu-select"),
            IsBackPressed = input.WasPressed("menu-back"),
            IsPausePressed = input.WasPressed("pause"),
            IsClickPressed = input.WasPressed("menu-click"),
            IsClickDown = input.IsDown("menu-click"),
            HasPointerMoved = input.HasPointerMoved,
            Pointer = input.PointerPosition is Vector2 pointer ? layout.Fit(input.ScreenSize).FromScreen(pointer) : null,
        };
    }
}
