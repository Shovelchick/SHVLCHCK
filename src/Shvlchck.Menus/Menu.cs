using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Menus;

/// <summary>What the player did in a menu during one step.</summary>
/// <typeparam name="TAction">The game's enum with everything that a line can do.</typeparam>
/// <param name="HasMoved">Whether another line is selected now, or a setting changed. This is the moment for a soft sound.</param>
/// <param name="HasChosen">Whether the player chose a line. It can also be a setting that is switched, which has no action.</param>
/// <param name="Chosen">What the game has to do now, or null.</param>
public readonly record struct MenuResponse<TAction>(bool HasMoved, bool HasChosen, TAction? Chosen)
    where TAction : struct, Enum;

/// <summary>
/// A list of lines on a screen. The player selects and chooses them with keys, the mouse or a gamepad, and changes settings.
/// </summary>
/// <remarks>
/// Call <see cref="Step"/> in each step while the menu is on the screen, and do what it returns. Draw it with a
/// <see cref="MenuPainter"/>. The menu itself needs no window, so tests can use it.
/// </remarks>
/// <typeparam name="TAction">An enum of the game with everything that a line can do, such as Play and Quit.</typeparam>
public sealed class Menu<TAction>
    where TAction : struct, Enum
{
    /// <summary>True from the click on a volume until the button is released, wherever the mouse goes.</summary>
    private bool isDragging;

    /// <summary>Creates a menu. Its first line is selected.</summary>
    /// <param name="screen">The texts and lines.</param>
    /// <param name="style">The sizes and colors.</param>
    /// <param name="settings">The settings that lines can change. A menu without such lines does not need them.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the screen has no lines, a line has neither an action nor a setting, or there are no settings to change.
    /// </exception>
    public Menu(MenuScreen<TAction> screen, MenuStyle style, SettingsKeeper? settings = null)
    {
        ArgumentNullException.ThrowIfNull(screen);
        ArgumentNullException.ThrowIfNull(style);

        if (FindMistake(screen, settings) is string mistake)
        {
            throw new ShvlchckException(MenuErrorCodes.MistakeInMenu, $"The menu \"{screen.Heading}\" {mistake}");
        }

        Screen = screen;
        Style = style;
        Settings = settings;
    }

    /// <summary>Gets the texts and lines.</summary>
    public MenuScreen<TAction> Screen { get; }

    /// <summary>Gets the number of the selected line, where 0 is the first one.</summary>
    public int SelectedIndex { get; private set; }

    /// <summary>Gets the selected line.</summary>
    public MenuItem<TAction> SelectedItem => Screen.Items[SelectedIndex];

    internal MenuStyle Style { get; }

    internal SettingsKeeper? Settings { get; }

    /// <summary>Lets the player use the menu for one step.</summary>
    /// <param name="input">What the player does.</param>
    /// <returns>What happened. The settings have already changed, and are saved.</returns>
    public MenuResponse<TAction> Step(in MenuInput input)
    {
        int selectedBefore = SelectedIndex;
        PlayerSettings? settingsBefore = Settings?.Current;
        Vector2? pointer = input.Pointer is Vector2 pixel ? MenuFit.Create(Style, input.ScreenSize).FromScreen(pixel) : null;
        int? pointedIndex = pointer is Vector2 place ? FindRow(place) : null;
        isDragging = isDragging && input.IsClickDown;

        if (!isDragging)
        {
            MoveSelection(input, pointedIndex);
        }

        bool isClicked = input.IsClickPressed && pointedIndex is not null;
        bool hasSlider = IsVolume(SelectedItem.Setting);

        if (isClicked && hasSlider)
        {
            // Only the left and right end count, because the bar is too thin to hit.
            MenuBox slider = GetSlider(SelectedIndex);
            isDragging = pointer!.Value.X >= slider.Left && pointer.Value.X <= slider.Right;
        }

        bool isChosen = (isClicked || input.IsSelectPressed) && !hasSlider;
        ChangeSetting(input, isChosen, isDragging ? pointer : null);

        // While the mouse drags a volume, it changes in almost every step.
        if (!input.IsClickDown)
        {
            Settings?.Save();
        }

        bool hasMoved = SelectedIndex != selectedBefore || Settings?.Current != settingsBefore;
        return new MenuResponse<TAction>(hasMoved, isChosen, isChosen ? SelectedItem.Action : null);
    }

    /// <summary>Selects a line, such as the first one of a menu that is opened again.</summary>
    /// <param name="index">The number of the line, where 0 is the first one.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when there is no such line.
    /// </exception>
    public void Select(int index)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        ArgumentOutOfRangeException.ThrowIfGreaterThanOrEqual(index, Screen.Items.Count);
        SelectedIndex = index;
        isDragging = false;
    }

    /// <summary>Gives the area of a line, to draw something beside it or to click on it in a test.</summary>
    /// <param name="index">The number of the line, where 0 is the first one.</param>
    /// <returns>The area, in the unit of <see cref="MenuStyle.DesignWidth"/>.</returns>
    public MenuBox GetRow(int index)
    {
        return new MenuBox(
            (Style.DesignWidth / 2f) - (Style.RowWidth / 2f),
            Screen.ItemsTop + (index * Style.RowHeight),
            Style.RowWidth,
            Style.RowHeight);
    }

    /// <summary>Gives the area of the bar in a line that shows a volume.</summary>
    /// <param name="index">The number of the line, where 0 is the first one.</param>
    /// <returns>The area, in the unit of <see cref="MenuStyle.DesignWidth"/>.</returns>
    public MenuBox GetSlider(int index)
    {
        MenuBox row = GetRow(index);
        SliderStyle slider = Style.Slider;
        return new MenuBox(
            row.Right - slider.RightSpace - slider.Width, row.Center.Y - (slider.Height / 2f), slider.Width, slider.Height);
    }

    /// <summary>Adds the action or setting of the selected line, as "selectedMenuItem", to what a game reports about itself.</summary>
    /// <param name="state">What the game adds the rest to.</param>
    public void ReportState(GameState state)
    {
        ArgumentNullException.ThrowIfNull(state);

        if (SelectedItem.Action is TAction action)
        {
            state.Add("selectedMenuItem", action);
        }
        else if (SelectedItem.Setting is MenuSetting setting)
        {
            state.Add("selectedMenuItem", setting);
        }
    }

    internal static bool IsVolume(MenuSetting? setting)
    {
        return setting is MenuSetting.MusicVolume or MenuSetting.EffectsVolume;
    }

    private static string? FindMistake(MenuScreen<TAction> screen, SettingsKeeper? settings)
    {
        if (screen.Items.Count == 0)
        {
            return "has no 'items', so nobody could leave it. Add at least one.";
        }

        if (screen.Items.FirstOrDefault(item => item.Action is null == item.Setting is null) is MenuItem<TAction> unclear)
        {
            return $"has the line \"{unclear.Text}\", which needs either an 'action' or a 'setting'. Give it one of them, and not both.";
        }

        return settings is null && screen.Items.FirstOrDefault(item => item.Setting is not null) is MenuItem<TAction> setting
            ? $"has the line \"{setting.Text}\" for a setting, but the game gave it none. Give the Menu a SettingsKeeper."
            : null;
    }

    /// <summary>Finds the line at a place, or null when there is none.</summary>
    private int? FindRow(Vector2 place)
    {
        for (int index = 0; index < Screen.Items.Count; index++)
        {
            if (GetRow(index).Contains(place))
            {
                return index;
            }
        }

        return null;
    }

    /// <summary>A mouse that rests on a line does not take the selection back from the keys.</summary>
    private void MoveSelection(in MenuInput input, int? pointedIndex)
    {
        int count = Screen.Items.Count;
        int steps = (input.IsDownPressed ? 1 : 0) - (input.IsUpPressed ? 1 : 0);
        SelectedIndex = (SelectedIndex + steps + count) % count;

        if ((input.HasMouseMoved || input.IsClickPressed) && pointedIndex is int index)
        {
            SelectedIndex = index;
        }
    }

    private void ChangeSetting(in MenuInput input, bool isChosen, Vector2? draggedTo)
    {
        if (Settings is null || SelectedItem.Setting is not MenuSetting setting)
        {
            return;
        }

        PlayerSettings current = Settings.Current;
        int change = (input.IsRightPressed ? 1 : 0) - (input.IsLeftPressed ? 1 : 0);

        Settings.Current = setting switch
        {
            MenuSetting.MusicVolume => current with { MusicVolume = ChangeVolume(current.MusicVolume, change, draggedTo) },
            MenuSetting.EffectsVolume => current with { EffectsVolume = ChangeVolume(current.EffectsVolume, change, draggedTo) },
            _ => current with { IsFullScreen = Switch(current.IsFullScreen, change, isChosen) },
        };
    }

    private int ChangeVolume(int volume, int change, Vector2? draggedTo)
    {
        if (draggedTo is Vector2 place)
        {
            MenuBox slider = GetSlider(SelectedIndex);
            return (int)MathF.Round(Math.Clamp((place.X - slider.Left) / slider.Width, 0f, 1f) * 100f);
        }

        return Math.Clamp(volume + (change * Style.VolumeStep), 0, 100);
    }

    /// <summary>Right turns it on and left turns it off. Choosing the line changes it from one to the other.</summary>
    private static bool Switch(bool isOn, int change, bool isChosen)
    {
        bool isOnNow = change == 0 ? isOn : change > 0;
        return isChosen ? !isOnNow : isOnNow;
    }
}
