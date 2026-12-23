using System.Numerics;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>What the player did in a menu during one step.</summary>
/// <param name="HasMoved">True when another line is selected now.</param>
/// <param name="Chosen">What to do, or null when no line was chosen.</param>
/// <param name="Change">1 to raise the selected setting, -1 to lower it, or else 0.</param>
/// <param name="SliderPart">Where the mouse holds the selected volume, from 0 to 1, or null when it does not.</param>
internal readonly record struct MenuResponse(bool HasMoved, MenuAction? Chosen, int Change, float? SliderPart);

/// <summary>Lets the player select and choose the lines of one screen.</summary>
internal sealed class Menu(MenuScreen screen, MenuLayout layout)
{
    /// <summary>True from the click on a volume until the button is released, wherever the mouse goes.</summary>
    private bool isDragging;

    public MenuScreen Screen { get; } = screen;

    public int SelectedIndex { get; private set; }

    public MenuAction SelectedAction => Screen.Items[SelectedIndex].Action;

    public MenuResponse Step(in MenuInput input)
    {
        int selectedBefore = SelectedIndex;
        int? pointedIndex = input.Pointer is Vector2 pointer ? layout.FindRow(Screen, pointer) : null;
        isDragging = isDragging && input.IsClickDown;

        if (!isDragging)
        {
            Select(input, pointedIndex);
        }

        bool isClicked = input.IsClickPressed && pointedIndex is not null;

        if (isClicked && IsVolume(SelectedAction) && layout.GetSlider(GetSelectedRow()) is MenuBox slider)
        {
            // Only the left and right end count, because the bar is too thin to hit.
            isDragging = input.Pointer!.Value.X >= slider.Left && input.Pointer.Value.X <= slider.Right;
        }

        bool isChosen = (isClicked || input.IsSelectPressed) && !IsVolume(SelectedAction);
        return new MenuResponse(
            SelectedIndex != selectedBefore,
            isChosen ? SelectedAction : null,
            (input.IsRightPressed ? 1 : 0) - (input.IsLeftPressed ? 1 : 0),
            isDragging && input.Pointer is Vector2 place ? GetSliderPart(place) : null);
    }

    public static bool IsVolume(MenuAction action)
    {
        return action is MenuAction.MusicVolume or MenuAction.EffectsVolume;
    }

    /// <summary>A mouse that rests on a line does not take the selection back from the keys.</summary>
    private void Select(in MenuInput input, int? pointedIndex)
    {
        int count = Screen.Items.Count;
        int steps = (input.IsDownPressed ? 1 : 0) - (input.IsUpPressed ? 1 : 0);
        SelectedIndex = (SelectedIndex + steps + count) % count;

        if ((input.HasPointerMoved || input.IsClickPressed) && pointedIndex is int index)
        {
            SelectedIndex = index;
        }
    }

    private MenuBox GetSelectedRow()
    {
        return layout.GetRow(Screen, SelectedIndex);
    }

    private float GetSliderPart(Vector2 place)
    {
        MenuBox slider = layout.GetSlider(GetSelectedRow());
        return Math.Clamp((place.X - slider.Left) / slider.Width, 0f, 1f);
    }
}
