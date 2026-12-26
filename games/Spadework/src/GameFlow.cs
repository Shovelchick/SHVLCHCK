using System.Globalization;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.Spadework;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Levels,
    Settings,
    Playing,
    Paused,
    Results,
}

/// <summary>What the menus need to know about a level.</summary>
/// <param name="FileName">The level's file, by which its progress is kept.</param>
/// <param name="Name">The name on the screen.</param>
/// <param name="SeedCount">How many seeds it has.</param>
internal sealed record LevelSummary(string FileName, string Name, int SeedCount);

/// <summary>
/// Leads from the title screen through the levels and back. It knows nothing about the level itself, keys or pictures.
/// </summary>
internal sealed class GameFlow
{
    private readonly Progress progress;
    private readonly int stepsPerSecond;
    private MenusFile menus;
    private IReadOnlyList<LevelSummary> levels;
    private int playerLevelCount;

    /// <summary>Where the settings were opened from.</summary>
    private (GameScreen Screen, Menu<MenuAction>? Menu) beforeSettings;

    private int stepsOnScreen;

    /// <summary>Counts down after the exit until the results show, or is null before that.</summary>
    private int? stepsUntilResults;

    private (int SeedCount, bool HasGoldenEgg) lastFinish;
    private bool wasLockedLevelChosen;

    /// <param name="menus">The texts and lines of the menus.</param>
    /// <param name="levels">All levels that can be reached, those of the players first.</param>
    /// <param name="playerLevelCount">How many of them players go through.</param>
    /// <param name="settings">The player's settings.</param>
    /// <param name="progress">What the player has finished.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public GameFlow(
        MenusFile menus,
        IReadOnlyList<LevelSummary> levels,
        int playerLevelCount,
        SettingsKeeper settings,
        Progress progress,
        int stepsPerSecond)
    {
        this.menus = menus;
        this.levels = levels;
        this.playerLevelCount = playerLevelCount;
        this.progress = progress;
        this.stepsPerSecond = stepsPerSecond;
        Settings = settings;
        Open(GameScreen.Title);
    }

    public SettingsKeeper Settings { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>Gets the menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>Gets which level is played, or was played last, as its place in the list.</summary>
    public int LevelIndex { get; private set; }

    /// <summary>Gets whether no other level of the players comes after this one.</summary>
    public bool IsLastLevel => LevelIndex >= playerLevelCount - 1;

    /// <summary>Gets whether the level goes on. Behind the results the hero stands at the exit while the world goes on.</summary>
    public bool IsLevelRunning => Screen is GameScreen.Playing or GameScreen.Results;

    /// <summary>Gets whether a level began in the last step, so that it has to be set up.</summary>
    public bool HasStartedLevel { get; private set; }

    /// <summary>Gets whether another line of a menu was selected, or a setting changed, in the last step.</summary>
    public bool HasMovedInMenu { get; private set; }

    /// <summary>Gets whether a line of a menu was chosen in the last step, or the player went back or paused.</summary>
    public bool HasChosenInMenu { get; private set; }

    /// <summary>Gets whether the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>A level is open when the one before it is finished.</summary>
    public bool IsOpen(int levelIndex)
    {
        return levelIndex == 0
            || progress.Find(levels[levelIndex - 1].FileName) is not null
            || progress.Find(levels[levelIndex].FileName) is not null;
    }

    public FinishedLevel? FindFinished(int levelIndex)
    {
        return progress.Find(levels[levelIndex].FileName);
    }

    /// <summary>Starts a level, open or not. The menus only start open ones.</summary>
    public void StartLevel(int levelIndex)
    {
        LevelIndex = levelIndex;
        Screen = GameScreen.Playing;
        Menu = null;
        stepsUntilResults = null;
        HasStartedLevel = true;
    }

    /// <summary>Keeps what the player reached at the exit, and shows the results a moment later.</summary>
    public void FinishLevel(int seedCount, bool hasGoldenEgg)
    {
        lastFinish = (seedCount, hasGoldenEgg);
        stepsUntilResults = CountSteps(menus.SecondsBeforeResults);

        // Levels for trying things out are not a part of the player's progress.
        if (LevelIndex < playerLevelCount)
        {
            progress.Record(levels[LevelIndex].FileName, seedCount, hasGoldenEgg);
        }
    }

    /// <summary>Goes on by one step. A button that leads to another screen does nothing else there.</summary>
    /// <param name="input">What the player does in the menus.</param>
    /// <param name="isRestartPressed">Whether the player wants to start the level again. It counts only in a level.</param>
    public void Step(in MenuInput input, bool isRestartPressed)
    {
        HasStartedLevel = false;
        HasMovedInMenu = false;
        HasChosenInMenu = false;
        AreLicensesRequested = false;
        stepsOnScreen++;

        if (Menu is null)
        {
            StepPlaying(input, isRestartPressed);
            return;
        }

        if (Screen == GameScreen.Results)
        {
            // The player may still be running, or pressing jump for the level.
            if (stepsOnScreen <= CountSteps(menus.SecondsBeforeChoosing))
            {
                return;
            }

            if (isRestartPressed)
            {
                StartLevel(LevelIndex);
                return;
            }
        }

        StepMenu(Menu, input);
    }

    /// <summary>Takes new data files, and stays on the screen. The results end, because the level starts again.</summary>
    public void UseData(MenusFile newMenus, IReadOnlyList<LevelSummary> newLevels, int newPlayerLevelCount)
    {
        menus = newMenus;
        levels = newLevels;
        playerLevelCount = newPlayerLevelCount;

        // The list of levels can be shorter now.
        LevelIndex = Math.Min(LevelIndex, levels.Count - 1);
        stepsUntilResults = null;

        if (Screen == GameScreen.Settings)
        {
            (GameScreen before, _) = beforeSettings;
            beforeSettings = (before, CreateMenu(before));
            Menu = CreateMenu(GameScreen.Settings);
        }
        else
        {
            Screen = Screen == GameScreen.Results ? GameScreen.Playing : Screen;
            Menu = CreateMenu(Screen);
        }
    }

    /// <summary>Gives the text below the heading of the menu, with the level and its results in it.</summary>
    public string? GetNote()
    {
        if (Menu is null)
        {
            return null;
        }

        string? note = wasLockedLevelChosen ? menus.LockedNote : Menu.Screen.Note;
        LevelSummary level = levels[LevelIndex];

        return note is null ? null : FillIn(note, level, lastFinish.SeedCount, lastFinish.HasGoldenEgg);
    }

    private void StepPlaying(in MenuInput input, bool isRestartPressed)
    {
        if (input.IsPausePressed || input.WasFocusLost)
        {
            // Only the player's own press makes a sound.
            HasChosenInMenu = input.IsPausePressed;
            Open(GameScreen.Paused);
        }
        else if (isRestartPressed)
        {
            StartLevel(LevelIndex);
        }
        else if (stepsUntilResults is int stepsLeft)
        {
            if (stepsLeft > 0)
            {
                stepsUntilResults = stepsLeft - 1;
            }
            else
            {
                Open(GameScreen.Results);
            }
        }
    }

    private void StepMenu(Menu<MenuAction> menu, in MenuInput input)
    {
        if (input.IsBackPressed || (input.IsPausePressed && Screen == GameScreen.Paused))
        {
            // The title screen is the first one, so there is nothing to go back to.
            HasChosenInMenu = Screen != GameScreen.Title;
            GoBack();
            return;
        }

        MenuResponse<MenuAction> response = menu.Step(input);
        HasMovedInMenu = response.HasMoved;
        HasChosenInMenu = response.HasChosen;
        wasLockedLevelChosen &= !response.HasMoved;

        if (response.Chosen is MenuAction action)
        {
            Do(action, menu.SelectedIndex);
        }
    }

    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.Levels:
                Open(GameScreen.Levels);
                break;

            case MenuAction.StartLevel:
                ChooseLevel(line);
                break;

            case MenuAction.Continue:
                Screen = GameScreen.Playing;
                Menu = null;
                break;

            case MenuAction.Restart:
                StartLevel(LevelIndex);
                break;

            case MenuAction.NextLevel:
                StartLevel(IsLastLevel ? 0 : LevelIndex + 1);
                break;

            case MenuAction.Settings:
                beforeSettings = (Screen, Menu);
                Open(GameScreen.Settings);
                break;

            case MenuAction.Back:
                GoBack();
                break;

            case MenuAction.Title:
                Open(GameScreen.Title);
                break;

            case MenuAction.Quit:
                IsQuitRequested = true;
                break;

            case MenuAction.Licenses:
                AreLicensesRequested = true;
                break;
        }
    }

    private void ChooseLevel(int levelIndex)
    {
        if (IsOpen(levelIndex))
        {
            StartLevel(levelIndex);
        }
        else
        {
            // Nothing happens, so it must not sound as if something did.
            HasChosenInMenu = false;
            wasLockedLevelChosen = true;
        }
    }

    private void GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                Screen = GameScreen.Playing;
                Menu = null;
                break;

            case GameScreen.Levels:
                Open(GameScreen.Title);
                break;

            case GameScreen.Results:
                Open(GameScreen.Levels);
                break;

            case GameScreen.Settings:
                Settings.Save();

                // The menu still knows which line was selected.
                (Screen, Menu) = beforeSettings;
                break;
        }
    }

    private void Open(GameScreen screen)
    {
        Screen = screen;
        stepsOnScreen = 0;
        wasLockedLevelChosen = false;
        Menu = CreateMenu(screen);

        if (screen == GameScreen.Levels)
        {
            Menu?.Select(FindLevelToSelect());
        }
    }

    private Menu<MenuAction>? CreateMenu(GameScreen screen)
    {
        MenuScreen<MenuAction>? menuScreen = screen switch
        {
            GameScreen.Title => menus.Screens.Title,
            GameScreen.Levels => CreateLevelChoice(),
            GameScreen.Settings => menus.Screens.Settings,
            GameScreen.Paused => menus.Screens.Paused,
            GameScreen.Results => IsLastLevel ? menus.Screens.LastResults : menus.Screens.Results,
            _ => null,
        };

        return menuScreen is null ? null : new Menu<MenuAction>(menuScreen, menus.Style, Settings);
    }

    /// <summary>Most players go on with the first level that they have not finished.</summary>
    private int FindLevelToSelect()
    {
        for (int index = 0; index < playerLevelCount; index++)
        {
            if (IsOpen(index) && FindFinished(index) is null)
            {
                return index;
            }
        }

        return Math.Min(LevelIndex, playerLevelCount - 1);
    }

    /// <summary>Puts a line for each level of the players above the lines from the file.</summary>
    private MenuScreen<MenuAction> CreateLevelChoice()
    {
        IEnumerable<MenuItem<MenuAction>> lines = levels.Take(playerLevelCount).Select((level, index) => new MenuItem<MenuAction>
        {
            Text = level.Name,
            Action = MenuAction.StartLevel,
            Value = DescribeLevel(index),
        });
        return menus.Screens.Levels with { Items = [.. lines, .. menus.Screens.Levels.Items] };
    }

    private string DescribeLevel(int levelIndex)
    {
        if (!IsOpen(levelIndex))
        {
            return menus.LockedLevel;
        }

        LevelSummary level = levels[levelIndex];

        // A level that was changed can have fewer seeds than the player once had.
        return FindFinished(levelIndex) is FinishedLevel finished
            ? FillIn(menus.FinishedLevel, level, Math.Min(finished.MostSeeds, level.SeedCount), finished.HasGoldenEgg)
            : menus.OpenLevel;
    }

    private string FillIn(string text, LevelSummary level, int seedCount, bool hasGoldenEgg)
    {
        return text
            .Replace("{level}", level.Name, StringComparison.Ordinal)
            .Replace("{seeds}", seedCount.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{allSeeds}", level.SeedCount.ToString(CultureInfo.InvariantCulture), StringComparison.Ordinal)
            .Replace("{goldenEgg}", hasGoldenEgg ? menus.GoldenEggFound : menus.GoldenEggMissing, StringComparison.Ordinal);
    }

    private int CountSteps(float seconds)
    {
        return (int)MathF.Round(seconds * stepsPerSecond);
    }
}
