using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.DeepSett;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Playing,
    Paused,
}

/// <summary>Leads from the title screen into the game and back. It knows nothing about keys, pictures or the area.</summary>
internal sealed class GameFlow
{
    private MenusFile menus;

    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines.</exception>
    public GameFlow(MenusFile menus, SettingsKeeper settings)
    {
        Settings = settings;
        UseMenus(menus);
    }

    public SettingsKeeper Settings { get; }

    public GameScreen Screen { get; private set; } = GameScreen.Title;

    /// <summary>Gets the menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>Gets whether the hero has to stand at the start again, because the player left for the title screen in the last step.</summary>
    public bool IsNewGame { get; private set; }

    /// <summary>Gets whether the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Uses other menus from now on, and stays on the same screen.</summary>
    /// <exception cref="Core.ShvlchckException">Thrown when a menu has a mistake, such as no lines. Then nothing changes.</exception>
    [System.Diagnostics.CodeAnalysis.MemberNotNull(nameof(menus))]
    public void UseMenus(MenusFile newMenus)
    {
        // A mistake in a menu is found now, and not when the player gets there.
        _ = CreateMenu(newMenus, GameScreen.Title);
        _ = CreateMenu(newMenus, GameScreen.Paused);
        menus = newMenus;
        Menu = CreateMenu(menus, Screen);
    }

    /// <summary>Plays one step of the menus.</summary>
    /// <param name="input">What the player does in the menus.</param>
    /// <returns>Whether the game goes on in this step. One press of a button never does something in both.</returns>
    public bool Step(in MenuInput input)
    {
        IsNewGame = false;
        AreLicensesRequested = false;

        if (Menu is not null)
        {
            StepMenu(Menu, input);
            return false;
        }

        if (input.IsPausePressed || input.WasFocusLost)
        {
            Open(GameScreen.Paused);
            return false;
        }

        return true;
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (Screen == GameScreen.Paused && (input.IsPausePressed || input.IsBackPressed))
        {
            Open(GameScreen.Playing);
            return;
        }

        if (menu.Step(input).Chosen is MenuAction action)
        {
            Do(action);
        }
    }

    private void Do(MenuAction action)
    {
        switch (action)
        {
            case MenuAction.Play:
            case MenuAction.Continue:
                Open(GameScreen.Playing);
                break;

            case MenuAction.Title:
                IsNewGame = true;
                Open(GameScreen.Title);
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;
        }
    }

    private void Open(GameScreen screen)
    {
        // A menu saves while nothing is held down, so a change can still be waiting when the player leaves it.
        Settings.Save();
        Screen = screen;
        Menu = CreateMenu(menus, screen);
    }

    private Menu<MenuAction>? CreateMenu(MenusFile from, GameScreen screen)
    {
        MenuScreen<MenuAction>? menuScreen = screen switch
        {
            GameScreen.Title => from.Title,
            GameScreen.Paused => from.Paused,
            _ => null,
        };
        return menuScreen is null ? null : new Menu<MenuAction>(menuScreen, from.Style, Settings);
    }
}
