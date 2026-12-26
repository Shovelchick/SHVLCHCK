using System.Numerics;
using Shvlchck.Games.MarbleRun.Courses;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.MarbleRun;

/// <summary>What the player sees.</summary>
internal enum GameScreen
{
    Title,
    Courses,
    Settings,
    Playing,
    Paused,
    Finished,
    Lost,
}

/// <summary>
/// Leads from the title screen through the courses and back. It knows nothing about keys, cameras or pictures.
/// </summary>
internal sealed class GameFlow
{
    private readonly MenusFile menus;
    private readonly RulesFile rules;
    private float secondsOnScreen;

    /// <summary>Where the settings were opened from.</summary>
    private (GameScreen Screen, Menu<MenuAction>? Menu) beforeSettings;

    /// <param name="series">The courses, in the same order as in the rules.</param>
    /// <param name="menus">The texts and lines of the menus.</param>
    /// <param name="rules">The rules.</param>
    /// <param name="settings">The player's settings.</param>
    /// <param name="bestTimes">The player's best times.</param>
    /// <exception cref="Core.ShvlchckException">
    /// Thrown when a menu has a mistake, such as no lines.
    /// </exception>
    public GameFlow(CourseSeries series, MenusFile menus, RulesFile rules, SettingsKeeper settings, BestTimes bestTimes)
    {
        this.menus = menus;
        this.rules = rules;
        Series = series;
        Settings = settings;
        BestTimes = bestTimes;
        CheckMenus();
        Open(GameScreen.Title);
    }

    public CourseSeries Series { get; }

    public SettingsKeeper Settings { get; }

    public BestTimes BestTimes { get; }

    public GameScreen Screen { get; private set; }

    /// <summary>Gets the menu on the screen, or null while playing.</summary>
    public Menu<MenuAction>? Menu { get; private set; }

    /// <summary>Gets whether the last finish was faster than all before it on the same course.</summary>
    public bool IsNewBestTime { get; private set; }

    /// <summary>Gets whether the marble and the platforms moved in the last step. Behind most menus they stand still.</summary>
    public bool IsMoving { get; private set; }

    /// <summary>Gets whether the marble was put somewhere else in the last step, so that the camera has to jump there.</summary>
    public bool HasJumped { get; private set; }

    /// <summary>Gets whether an attempt at another course began in the last step, so that its picture has to be made.</summary>
    public bool HasNewCourse { get; private set; }

    /// <summary>Gets whether the player asked for the licenses in the last step.</summary>
    public bool AreLicensesRequested { get; private set; }

    public bool IsQuitRequested { get; private set; }

    /// <summary>Gets whether another line of a menu was selected, or a setting changed, in the last step.</summary>
    public bool HasMovedInMenu { get; private set; }

    /// <summary>Gets whether a line of a menu was chosen in the last step, or the player went back or paused.</summary>
    public bool HasChosenInMenu { get; private set; }

    /// <summary>Plays one step. A button that leads to another screen does nothing else there.</summary>
    /// <param name="direction">Where the player pushes on the ground. Its length is from 0 to 1.</param>
    /// <param name="isRestartPressed">Whether the player wants to begin the course again. It counts only while playing.</param>
    /// <param name="input">What the player does in the menus.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(Vector3 direction, bool isRestartPressed, in MenuInput input, float seconds)
    {
        IsMoving = false;
        HasJumped = false;
        HasNewCourse = false;
        AreLicensesRequested = false;
        HasMovedInMenu = false;
        HasChosenInMenu = false;
        secondsOnScreen += seconds;

        if (Menu is null)
        {
            StepCourse(direction, isRestartPressed, input, seconds);
            return;
        }

        if (Screen is GameScreen.Finished or GameScreen.Lost)
        {
            // The marble still rolls to a stop behind the menu.
            Move(Vector3.Zero, seconds);

            // The player may still be steering, or pressing a button for the course.
            if (secondsOnScreen < rules.SecondsBeforeGoingOn)
            {
                return;
            }
        }

        StepMenu(Menu, input);
    }

    /// <summary>Gives the text below the heading of the menu, with the times in it.</summary>
    public string? GetNote()
    {
        string? note = Screen == GameScreen.Finished && IsNewBestTime ? menus.NewBestTime : Menu?.Screen.Note;
        CourseAttempt attempt = Series.Attempt;

        return note?
            .Replace("{course}", attempt.Course.Name, StringComparison.Ordinal)
            .Replace("{left}", ScreenText.FormatTimeLeft(attempt.SecondsLeft), StringComparison.Ordinal)
            .Replace("{time}", ScreenText.FormatTime(attempt.SecondsUsed), StringComparison.Ordinal)
            .Replace("{best}", ScreenText.FormatTime(GetBestTime(Series.Index) ?? attempt.SecondsUsed), StringComparison.Ordinal);
    }

    /// <summary>Gives the best time for a course in seconds, or null when it was never finished.</summary>
    /// <param name="courseIndex">The number of the course, counted from 0.</param>
    public double? GetBestTime(int courseIndex)
    {
        return BestTimes.Get(rules.Courses[courseIndex]);
    }

    private void StepCourse(Vector3 direction, bool isRestartPressed, in MenuInput input, float seconds)
    {
        if (input.IsPausePressed || input.WasFocusLost)
        {
            // Only the player's own press makes a sound.
            HasChosenInMenu = input.IsPausePressed;
            Open(GameScreen.Paused);
            return;
        }

        if (isRestartPressed)
        {
            Restart();
        }

        Move(direction, seconds);
        CourseAttempt attempt = Series.Attempt;

        if (attempt.State == AttemptState.Finished)
        {
            IsNewBestTime = BestTimes.Offer(rules.Courses[Series.Index], attempt.SecondsUsed);
            Open(GameScreen.Finished);
        }
        else if (attempt.State == AttemptState.Lost)
        {
            Open(GameScreen.Lost);
        }
    }

    private void Move(Vector3 direction, float seconds)
    {
        IsMoving = true;
        HasJumped |= Series.Attempt.Step(direction, seconds);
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

        if (response.Chosen is MenuAction action)
        {
            Do(action, menu.SelectedIndex);
        }
    }

    private void Do(MenuAction action, int line)
    {
        switch (action)
        {
            case MenuAction.Courses:
                Open(GameScreen.Courses);
                break;

            case MenuAction.StartCourse:
                Start(line);
                break;

            case MenuAction.NextCourse:
                Start((Series.Index + 1) % Series.Count);
                break;

            case MenuAction.Continue:
                Open(GameScreen.Playing);
                break;

            case MenuAction.Restart:
                Restart();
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

    private void GoBack()
    {
        switch (Screen)
        {
            case GameScreen.Paused:
                Open(GameScreen.Playing);
                break;

            case GameScreen.Courses:
                Open(GameScreen.Title);
                break;

            case GameScreen.Finished or GameScreen.Lost:
                Open(GameScreen.Courses);
                break;

            case GameScreen.Settings:
                Settings.Save();

                // The menu still knows which line was selected.
                (Screen, Menu) = beforeSettings;
                break;
        }
    }

    private void Start(int courseIndex)
    {
        // Its picture is already there when the same course is played again.
        if (courseIndex == Series.Index)
        {
            Restart();
        }
        else
        {
            Series.Start(courseIndex);
            HasNewCourse = true;
            HasJumped = true;
        }

        Open(GameScreen.Playing);
    }

    private void Restart()
    {
        Series.Attempt.Restart();
        HasJumped = true;
    }

    private void Open(GameScreen screen)
    {
        Screen = screen;
        secondsOnScreen = 0f;

        MenuScreen<MenuAction>? menuScreen = screen switch
        {
            GameScreen.Title => menus.Screens.Title,
            GameScreen.Courses => CreateCourseChoice(),
            GameScreen.Settings => menus.Screens.Settings,
            GameScreen.Paused => menus.Screens.Paused,
            GameScreen.Finished => Series.IsLast ? menus.Screens.LastFinished : menus.Screens.Finished,
            GameScreen.Lost => menus.Screens.Lost,
            _ => null,
        };
        Menu = menuScreen is null ? null : new Menu<MenuAction>(menuScreen, menus.Style, Settings);

        if (screen == GameScreen.Courses)
        {
            // Most players go on with the course that they played last.
            Menu?.Select(Series.Index);
        }
    }

    /// <summary>Puts a line with the best time for each course above the lines from the file.</summary>
    private MenuScreen<MenuAction> CreateCourseChoice()
    {
        IEnumerable<MenuItem<MenuAction>> courses = Series.Courses.Select((course, index) => new MenuItem<MenuAction>
        {
            Text = course.Name,
            Action = MenuAction.StartCourse,
            Value = GetBestTime(index) is double seconds
                ? menus.BestTime.Replace("{best}", ScreenText.FormatTime(seconds), StringComparison.Ordinal)
                : menus.NoBestTime,
        });
        return menus.Screens.Courses with { Items = [.. courses, .. menus.Screens.Courses.Items] };
    }

    /// <summary>Finds a mistake in a menu at the start, and not when the player gets there.</summary>
    private void CheckMenus()
    {
        foreach (MenuScreen<MenuAction> screen in menus.Screens.All)
        {
            _ = new Menu<MenuAction>(screen, menus.Style, Settings);

            if (screen.Items.Any(item => item.Action == MenuAction.StartCourse))
            {
                throw DataMistake.In(
                    MenusFile.FileName,
                    $"The screen \"{screen.Heading}\" uses 'startCourse', but the game adds those lines by itself. Use 'courses' to "
                        + "open the choice of a course.");
            }
        }
    }
}
