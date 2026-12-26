using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Menus;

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
    private readonly Dictionary<GameScreen, Menu<MenuAction>> menusByScreen;
    private float secondsOnScreen;

    /// <summary>Where the settings were opened from.</summary>
    private GameScreen screenBeforeSettings;

    /// <exception cref="Core.ShvlchckException">
    /// Thrown when a screen has no lines, because the player could never leave it.
    /// </exception>
    public GameFlow(MatchMaker matchMaker, MenusFile menus, PlayerRecords records)
    {
        // All of them at once, so that a mistake in a file is noticed at the start.
        menusByScreen = new Dictionary<GameScreen, Menu<MenuAction>>
        {
            [GameScreen.Title] = new(menus.Screens.Title, menus.Style, records.Settings),
            [GameScreen.Settings] = new(menus.Screens.Settings, menus.Style, records.Settings),
            [GameScreen.Paused] = new(menus.Screens.Paused, menus.Style, records.Settings),
            [GameScreen.GameLost] = new(menus.Screens.GameLost, menus.Style, records.Settings),
            [GameScreen.GameWon] = new(menus.Screens.GameWon, menus.Style, records.Settings),
        };

        this.matchMaker = matchMaker;
        Records = records;
        Match = matchMaker.CreateMatch();
        Open(GameScreen.Title);
    }

    public PlayerRecords Records { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>The menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu => menusByScreen.GetValueOrDefault(Screen);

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
        if (input.IsPausePressed || input.WasFocusLost)
        {
            // Only the player's own press makes a sound.
            MenuEvent = input.IsPausePressed ? MenuEvent.Chosen : MenuEvent.None;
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

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (input.IsBackPressed || (input.IsPausePressed && Screen == GameScreen.Paused))
        {
            GoBack();
            return;
        }

        MenuResponse<MenuAction> response = menu.Step(input);

        if (response.HasMoved)
        {
            MenuEvent = MenuEvent.Moved;
        }

        if (response.HasChosen && !IsTooEarly())
        {
            MenuEvent = MenuEvent.Chosen;
            Do(response.Chosen);
        }
    }

    /// <summary>The player may still be pressing the button for the ball when the game ends.</summary>
    private bool IsTooEarly()
    {
        return Screen is GameScreen.GameLost or GameScreen.GameWon && secondsOnScreen < matchMaker.Rules.SecondsBeforeGoingOn;
    }

    private void Do(MenuAction? action)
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
                screenBeforeSettings = Screen;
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
                Records.Settings.Save();

                // The line that was selected there stays selected.
                Show(screenBeforeSettings);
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

    private void Open(GameScreen screen)
    {
        Show(screen);
        Menu?.Select(0);
    }

    private void Show(GameScreen screen)
    {
        Screen = screen;
        secondsOnScreen = 0f;
    }
}
