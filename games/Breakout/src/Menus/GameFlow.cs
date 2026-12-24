using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Settings,
    Playing,
    Paused,
    GameLost,
    GameWon,
}

/// <summary>What the player should hear from a menu.</summary>
internal enum MenuEvent
{
    None,

    /// <summary>Another line was selected, or a volume changed.</summary>
    Moved,

    /// <summary>A line was chosen, or a menu was opened or closed.</summary>
    Chosen,
}

/// <summary>Leads from the title screen through the match and back. It needs no window, and never draws.</summary>
internal sealed class GameFlow
{
    private readonly MatchMaker matchMaker;
    private readonly MenusFile menus;
    private readonly MenuLayout layout;
    private float secondsOnScreen;

    /// <summary>Where the settings were opened from.</summary>
    private (GameScreen Screen, Menu? Menu) beforeSettings;

    /// <exception cref="Core.ShvlchckException">
    /// Thrown when a screen has no lines, because the player could never leave it.
    /// </exception>
    public GameFlow(MatchMaker matchMaker, MenusFile menus, MenuLayout layout, PlayerRecords records)
    {
        if (menus.Screens.All.FirstOrDefault(screen => screen.Items.Count == 0) is MenuScreen emptyScreen)
        {
            throw DataMistake.In(
                MenusFile.FileName, $"The screen \"{emptyScreen.Heading}\" has no 'items', so nobody could leave it. Add at least one.");
        }

        this.matchMaker = matchMaker;
        this.menus = menus;
        this.layout = layout;
        Records = records;
        Match = matchMaker.CreateMatch();
        Open(GameScreen.Title);
    }

    public PlayerRecords Records { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>The menu on the screen, or null while playing.</summary>
    public Menu? Menu { get; private set; }

    /// <summary>The match that is played, or that is behind the menu.</summary>
    public Match Match { get; private set; }

    /// <summary>The place of the last match among the high scores, where 0 is the best, or null when it is not there.</summary>
    public int? NewHighScorePlace { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>True after a step in which the player asked for the licenses.</summary>
    public bool AreLicensesRequested { get; private set; }

    /// <summary>What happened in the menus during the last step.</summary>
    public MenuEvent MenuEvent { get; private set; }

    /// <summary>What happened in the match during the last step.</summary>
    public IReadOnlyList<MatchEvent> MatchEvents { get; private set; } = [];

    /// <summary>Plays one step. A button that leads to another screen does nothing else there.</summary>
    public void Step(PlayerMove move, in MenuInput input, float seconds)
    {
        MenuEvent = MenuEvent.None;
        MatchEvents = [];
        AreLicensesRequested = false;
        secondsOnScreen += seconds;

        if (Menu is null)
        {
            StepMatch(move, input, seconds);
        }
        else
        {
            StepMenu(Menu, input);
        }
    }

    private void StepMatch(PlayerMove move, in MenuInput input, float seconds)
    {
        if (input.IsPausePressed)
        {
            MenuEvent = MenuEvent.Chosen;
            Open(GameScreen.Paused);
            return;
        }

        Match.Step(move, seconds);
        MatchEvents = Match.Events;

        if (Match.Phase is MatchPhase.GameLost or MatchPhase.GameWon)
        {
            KeepScore();
            Open(Match.Phase == MatchPhase.GameWon ? GameScreen.GameWon : GameScreen.GameLost);
        }
    }

    private void StepMenu(Menu menu, in MenuInput input)
    {
        if (input.IsBackPressed || (input.IsPausePressed && Screen == GameScreen.Paused))
        {
            GoBack();
            return;
        }

        MenuResponse response = menu.Step(input);

        if (response.HasMoved)
        {
            MenuEvent = MenuEvent.Moved;
        }

        ChangeSetting(menu.SelectedAction, response);

        if (response.Chosen is MenuAction action && !IsTooEarly())
        {
            MenuEvent = MenuEvent.Chosen;
            Do(action);
        }

        // While the mouse drags a volume, it changes in almost every step.
        if (!input.IsClickDown)
        {
            Records.SaveSettings();
        }
    }

    /// <summary>The player may still be pressing the button for the ball when the game ends.</summary>
    private bool IsTooEarly()
    {
        return Screen is GameScreen.GameLost or GameScreen.GameWon && secondsOnScreen < matchMaker.Rules.SecondsBeforeGoingOn;
    }

    private void Do(MenuAction action)
    {
        switch (action)
        {
            case MenuAction.Play:
                Match = matchMaker.CreateMatch();
                NewHighScorePlace = null;
                Open(GameScreen.Playing);
                break;

            case MenuAction.Continue:
                Open(GameScreen.Playing);
                break;

            case MenuAction.Settings:
                beforeSettings = (Screen, Menu);
                Open(GameScreen.Settings);
                break;

            case MenuAction.Back:
                GoBack();
                break;

            case MenuAction.Title:
                GoToTitle();
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;

            case MenuAction.FullScreen:
                Records.Settings = Records.Settings with { IsFullScreen = !Records.Settings.IsFullScreen };
                break;
        }
    }

    private void GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                MenuEvent = MenuEvent.Chosen;
                Open(GameScreen.Playing);
                break;

            case GameScreen.Settings:
                MenuEvent = MenuEvent.Chosen;
                Records.SaveSettings();
                Open(beforeSettings.Screen);

                // The menu still knows which line was selected.
                Menu = beforeSettings.Menu;
                break;
        }
    }

    private void GoToTitle()
    {
        // The points of a game that is given up also count.
        if (Screen == GameScreen.Paused)
        {
            KeepScore();
        }

        Open(GameScreen.Title);
    }

    private void KeepScore()
    {
        NewHighScorePlace = Records.AddScore(Match.Score, Match.LevelIndex + 1);
    }

    private void ChangeSetting(MenuAction action, in MenuResponse response)
    {
        SettingsFile before = Records.Settings;

        Records.Settings = action switch
        {
            MenuAction.MusicVolume => before with { MusicVolume = ChangeVolume(before.MusicVolume, response) },
            MenuAction.EffectsVolume => before with { EffectsVolume = ChangeVolume(before.EffectsVolume, response) },
            MenuAction.FullScreen when response.Change != 0 => before with { IsFullScreen = response.Change > 0 },
            _ => before,
        };

        if (Records.Settings != before)
        {
            MenuEvent = MenuEvent.Moved;
        }
    }

    private int ChangeVolume(int volume, in MenuResponse response)
    {
        return response.SliderPart is float part
            ? (int)MathF.Round(part * 100f)
            : Math.Clamp(volume + (response.Change * menus.VolumeStep), 0, 100);
    }

    private void Open(GameScreen screen)
    {
        Screen = screen;
        secondsOnScreen = 0f;

        MenuScreen? menuScreen = screen switch
        {
            GameScreen.Title => menus.Screens.Title,
            GameScreen.Settings => menus.Screens.Settings,
            GameScreen.Paused => menus.Screens.Paused,
            GameScreen.GameLost => menus.Screens.GameLost,
            GameScreen.GameWon => menus.Screens.GameWon,
            _ => null,
        };

        Menu = menuScreen is null ? null : new Menu(menuScreen, layout);
    }
}
