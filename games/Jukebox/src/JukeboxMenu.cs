using Shvlchck.Menus;

namespace Shvlchck.Games.Jukebox;

/// <summary>What the game has to do after a step of the menu.</summary>
/// <param name="Action">What the player chose, or null. Opening and closing the menus is done already.</param>
/// <param name="SongIndex">The number of the song in the data file, when the player chose one.</param>
internal readonly record struct MenuChoice(MenuAction? Action, int SongIndex);

/// <summary>The menu over the music, with a second one for the songs. The music goes on behind them.</summary>
internal sealed class JukeboxMenu
{
    private readonly Menu<MenuAction> main;
    private readonly Menu<MenuAction> songs;

    /// <exception cref="Core.ShvlchckException">
    /// Thrown when a menu has a mistake, such as no lines.
    /// </exception>
    public JukeboxMenu(MenusFile menus, MusicFile music, SettingsKeeper settings)
    {
        ThrowIfPlaysSong(menus.Main);
        ThrowIfPlaysSong(menus.Songs);
        main = new Menu<MenuAction>(menus.Main, menus.Style, settings);
        songs = new Menu<MenuAction>(AddSongs(menus.Songs, music), menus.Style, settings);
    }

    /// <summary>The menu on the screen, or null while the buttons of the jukebox can be used.</summary>
    public Menu<MenuAction>? Current { get; private set; }

    public void Open()
    {
        main.Select(0);
        Current = main;
    }

    public void Close()
    {
        Current = null;
    }

    /// <summary>Lets the player use the menu that is open.</summary>
    public MenuChoice Step(in MenuInput input)
    {
        if (Current is null)
        {
            return default;
        }

        if (input.IsBackPressed || input.IsPausePressed)
        {
            GoBack();
            return default;
        }

        MenuAction? action = Current.Step(input).Chosen;
        int line = Current.SelectedIndex;

        switch (action)
        {
            case MenuAction.Songs:
                songs.Select(0);
                Current = songs;
                break;

            case MenuAction.Back:
                GoBack();
                break;

            case MenuAction.PlaySong:
                Close();
                break;
        }

        return new MenuChoice(action, line);
    }

    private void GoBack()
    {
        Current = Current == songs ? main : null;
    }

    private static MenuScreen<MenuAction> AddSongs(MenuScreen<MenuAction> screen, MusicFile music)
    {
        IEnumerable<MenuItem<MenuAction>> lines = music.Songs.Select(
            song => new MenuItem<MenuAction> { Text = song.Title, Action = MenuAction.PlaySong });
        return screen with { Items = [.. lines, .. screen.Items] };
    }

    private static void ThrowIfPlaysSong(MenuScreen<MenuAction> screen)
    {
        if (screen.Items.Any(item => item.Action == MenuAction.PlaySong))
        {
            throw DataMistake.In(
                MenusFile.FileName,
                $"The menu \"{screen.Heading}\" uses 'playSong', but the game adds those lines by itself. Name the song in "
                    + $"{MusicFile.FileName} instead.");
        }
    }
}
