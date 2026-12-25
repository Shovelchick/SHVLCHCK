using System.Globalization;
using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Goes through the real menus, the way a player does it. The three small courses are those of the recorded game.</summary>
public sealed class MenuTests : IDisposable
{
    private const string FinishFirstCourse = "hold push-right for 80 steps\nwait 60 steps";

    private readonly GameData data = GameData.OpenFolder(Path.Combine(TestData.Recordings, "series"));
    private readonly PlayerFiles playerFiles = PlayerFiles.InMemory();
    private HeadlessGame<MarbleRunGame> game;

    public MenuTests()
    {
        game = Start();
    }

    private GameFlow Flow => game.Game.Flow;

    public void Dispose()
    {
        game.Dispose();
        data.Dispose();
    }

    [Fact]
    public void PlayLeadsToTheCoursesAndBackLeadsToTheTitle()
    {
        Assert.Equal(GameScreen.Title, Flow.Screen);

        game.Play("press menu-select");
        Assert.Equal(GameScreen.Courses, Flow.Screen);

        game.Play("press menu-back");
        Assert.Equal(GameScreen.Title, Flow.Screen);
    }

    [Fact]
    public void AnyCourseCanBeChosen()
    {
        game.Play("press menu-select\npress menu-down\npress menu-down\npress menu-select");

        Assert.Equal((GameScreen.Playing, 2), (Flow.Screen, Flow.Series.Index));
        Assert.Equal(AttemptState.Ready, Flow.Series.Attempt.State);
        Assert.Equal(game.Game.Run.Marble.Position, game.Game.Camera.Target);
    }

    [Fact]
    public void EverythingStandsStillWhileTheGameIsPaused()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-right for 20 steps\nhold pause for 1 step");
        Assert.Equal(GameScreen.Paused, Flow.Screen);
        (Vector3, double) before = (game.Game.Run.Marble.Position, Flow.Series.Attempt.SecondsLeft);

        // The arrow keys and the stick also push the marble, but not behind a menu.
        game.Play("hold push-right for 60 steps");
        Assert.False(Flow.IsMoving);
        Assert.Equal(before, (game.Game.Run.Marble.Position, Flow.Series.Attempt.SecondsLeft));

        game.Play("hold pause for 1 step");
        Assert.Equal(GameScreen.Playing, Flow.Screen);
        game.Play("wait 1 step");
        Assert.NotEqual(before.Item1, game.Game.Run.Marble.Position);
        Assert.Equal(before.Item2 - (1d / 60d), Flow.Series.Attempt.SecondsLeft, 0.0001);
    }

    [Fact]
    public void SwitchingToAnotherWindowPausesUntilThePlayerGoesOn()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-right for 20 steps\nlose focus\nwait 1 step");
        Assert.Equal(GameScreen.Paused, Flow.Screen);
        Assert.False(Flow.HasChosenInMenu);
        (Vector3, double) before = (game.Game.Run.Marble.Position, Flow.Series.Attempt.SecondsLeft);

        // Neither coming back nor switching away again goes on.
        game.Play("wait 60 steps\nlose focus\nwait 60 steps");
        Assert.Equal(GameScreen.Paused, Flow.Screen);
        Assert.Equal(before, (game.Game.Run.Marble.Position, Flow.Series.Attempt.SecondsLeft));

        game.Play("press pause");
        Assert.Equal(GameScreen.Playing, Flow.Screen);
    }

    [Fact]
    public void SwitchingToAnotherWindowDoesNothingInAMenu()
    {
        game.Play("lose focus\nwait 1 step");

        Assert.Equal(GameScreen.Title, Flow.Screen);
    }

    [Fact]
    public void APausedCourseCanBeginAgainOrEnd()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("hold push-right for 20 steps\npress pause");
        Choose(MenuAction.Restart);
        Assert.Equal((GameScreen.Playing, AttemptState.Ready), (Flow.Screen, Flow.Series.Attempt.State));

        game.Play("press pause");
        Choose(MenuAction.Title);
        Assert.Equal(GameScreen.Title, Flow.Screen);
        game.Play("press menu-back");
        Assert.Equal(GameScreen.Title, Flow.Screen);
    }

    [Fact]
    public void AFinishShowsTheTimeAndLeadsToTheNextCourse()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play(FinishFirstCourse);

        Assert.Equal(GameScreen.Finished, Flow.Screen);
        Assert.True(Flow.IsNewBestTime);
        Assert.Contains(ScreenText.FormatTime(Flow.Series.Attempt.SecondsUsed), Flow.GetNote());
        Assert.Equal(MenuAction.NextCourse, Flow.Menu!.SelectedItem.Action);

        game.Play("press menu-select");
        Assert.Equal((GameScreen.Playing, 1), (Flow.Screen, Flow.Series.Index));
    }

    /// <summary>The rules of the test say half a second. The player may still press a button for the course.</summary>
    [Fact]
    public void TheResultIgnoresThePlayerForAMoment()
    {
        game.Play(TestData.StartFirstCourse);

        while (Flow.Screen == GameScreen.Playing)
        {
            game.Play("hold push-right for 1 step");
        }

        game.Play("press menu-down\npress menu-select");
        Assert.Equal((GameScreen.Finished, 0), (Flow.Screen, Flow.Menu!.SelectedIndex));

        game.Play("wait 30 steps\npress menu-back");
        Assert.Equal(GameScreen.Courses, Flow.Screen);
    }

    [Fact]
    public void AfterTheTimeRanOutThePlayerCanTryAgain()
    {
        LoseThirdCourse();
        Assert.Contains(Flow.Series.Attempt.Course.Name, Flow.GetNote());

        Choose(MenuAction.Restart);

        Assert.Equal((GameScreen.Playing, 2, AttemptState.Ready), (Flow.Screen, Flow.Series.Index, Flow.Series.Attempt.State));
        Assert.Null(Flow.GetBestTime(2));
    }

    [Fact]
    public void NoCourseFollowsTheLastOne()
    {
        LoseThirdCourse();
        Choose(MenuAction.Restart);
        game.Play(FinishFirstCourse);

        Assert.Equal((GameScreen.Finished, true), (Flow.Screen, Flow.Series.IsLast));
        Assert.DoesNotContain(Flow.Menu!.Screen.Items, item => item.Action == MenuAction.NextCourse);
    }

    [Fact]
    public void BestTimesAndSettingsAreStillThereAfterARestart()
    {
        ChooseSettings();
        game.Play("press menu-left\npress menu-back");
        Choose(MenuAction.Courses);
        Choose(MenuAction.StartCourse);
        game.Play(FinishFirstCourse);
        double? best = Flow.GetBestTime(0);
        PlayerSettings settings = Flow.Settings.Current;
        Assert.NotNull(best);
        Assert.NotEqual(data.Read(PlayerSettings.FileName, PlayerSettings.Format), settings);

        Restart();

        Assert.Equal(settings, Flow.Settings.Current);
        Assert.Equal(best, Flow.GetBestTime(0));
        game.Play("press menu-select");
        Assert.Contains(ScreenText.FormatTime(best.Value), Flow.Menu!.Screen.Items[0].Value);
        Assert.Equal(ReadMenus().NoBestTime, Flow.Menu.Screen.Items[1].Value);
    }

    [Fact]
    public void ASlowerFinishKeepsTheBestTime()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play(FinishFirstCourse);
        double? best = Flow.GetBestTime(0);

        Choose(MenuAction.Restart);
        game.Play("hold push-right at 0.7 for 120 steps\nwait 60 steps");

        Assert.Equal(GameScreen.Finished, Flow.Screen);
        Assert.False(Flow.IsNewBestTime);
        Assert.Equal(best, Flow.GetBestTime(0));
        Assert.Contains(ScreenText.FormatTime(best!.Value), Flow.GetNote());
    }

    [Fact]
    public void TheSettingsLeadBackToTheSameLine()
    {
        game.Play(TestData.StartFirstCourse);
        game.Play("press pause");
        ChooseSettings();
        Assert.Equal(GameScreen.Settings, Flow.Screen);

        game.Play("press menu-back");

        Assert.Equal((GameScreen.Paused, MenuAction.Settings), (Flow.Screen, Flow.Menu!.SelectedItem.Action));
    }

    [Fact]
    public void TheLicensesAreInTheSettings()
    {
        ChooseSettings();

        // Without a window nothing opens, but the game must go on.
        Select(item => item.Action == MenuAction.Licenses);
        game.Play("hold menu-select for 1 step");
        Assert.True(Flow.AreLicensesRequested);

        game.Play("wait 1 step");
        Assert.False(Flow.AreLicensesRequested);
    }

    [Fact]
    public void QuitEndsTheGame()
    {
        Select(item => item.Action == MenuAction.Quit);
        game.Play("hold menu-select for 1 step");

        Assert.True(game.IsClosed);
    }

    /// <summary>At 1280 by 720 a pixel is one unit of the menus.</summary>
    [Fact]
    public void TheMouseCanDoEverything()
    {
        Click(FindLine(item => item.Action == MenuAction.Settings));
        Assert.Equal(GameScreen.Settings, Flow.Screen);

        MenuBox slider = Flow.Menu!.GetSlider(0);
        Point(new Vector2(slider.Left + (slider.Width / 4f), slider.Center.Y));
        game.Play("hold menu-click for 5 steps");
        Assert.Equal(25, Flow.Settings.Current.MusicVolume);
        Click(FindLine(item => item.Setting == MenuSetting.FullScreen));
        Assert.True(Flow.Settings.Current.IsFullScreen);
        Click(FindLine(item => item.Action == MenuAction.Back));

        Click(FindLine(item => item.Action == MenuAction.Courses));
        Click(1);
        Assert.Equal((GameScreen.Playing, 1), (Flow.Screen, Flow.Series.Index));
    }

    /// <summary>A script presses actions, so this makes sure that both the keyboard and a gamepad have a button for each.</summary>
    [Fact]
    public void KeysAndAGamepadReachEveryAction()
    {
        IEnumerable<string> actions = data.ReadInputFile()!.Actions.Keys;
        Assert.Equal(
            [
                "menu-back", "menu-click", "menu-down", "menu-left", "menu-right", "menu-select", "menu-up", "pause", "push-down",
                "push-left", "push-right", "push-up", "restart",
            ],
            actions.Order());

        Assert.All(actions.Where(action => action != "menu-click"), action =>
        {
            string[] controls = [.. data.ReadInputFile()!.Actions[action].Select(control => control.ToString())];
            Assert.Contains(controls, control => control.StartsWith("Key", StringComparison.Ordinal));
            Assert.Contains(controls, control => control.StartsWith("Gamepad", StringComparison.Ordinal));
        });
        Assert.Equal([InputControl.MouseLeft], data.ReadInputFile()!.Actions["menu-click"]);
    }

    [Fact]
    public void TheStateSaysWhatIsOnTheScreen()
    {
        game.Play("press menu-select");

        JsonNode state = JsonNode.Parse(game.GetState().ToJson())!;

        Assert.Equal("courses", (string?)state["screen"]);
        Assert.Equal("startCourse", (string?)state["selectedMenuItem"]);
        Assert.Equal(Flow.Series.Courses[0].Name, (string?)state["selectedMenuText"]);
        Assert.Equal(3, state["bestTimes"]!.AsArray().Count);
        Assert.False((bool)state["bestTimes"]![0]!["isFinished"]!);
    }

    [Fact]
    public void AMenuCoversTheGameUntilACourseStarts()
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");
        game.Dispose();

        try
        {
            game = Start(canTakeScreenshots: true);
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
        }

        MenuBox row = Flow.Menu!.GetRow(0);
        Image title = game.TakeScreenshot();
        game.Play(TestData.StartFirstCourse);
        Image course = game.TakeScreenshot();
        game.Play(FinishFirstCourse);
        Image finished = game.TakeScreenshot();

        // The left end of the selected line has no text, and the pixel beside it has only the shade.
        Color selected = title.GetPixel((int)row.Left + 5, (int)row.Center.Y);
        Color beside = title.GetPixel((int)row.Left - 5, (int)row.Center.Y);
        Assert.NotEqual(beside, selected);
        Assert.NotEqual(beside, course.GetPixel((int)row.Left - 5, (int)row.Center.Y));
        Assert.NotEqual(course.GetPixel(5, 5), finished.GetPixel(5, 5));
    }

    /// <summary>Checks the texts of the real menus with the names of the real courses.</summary>
    [Fact]
    public void TheTextsFitOnTheScreen()
    {
        using GameData realData = GameData.Open(typeof(MarbleRunGame).Assembly);
        MenusFile menus = realData.Read(MenusFile.FileName, MenusFile.Format);
        MenuStyle style = menus.Style;
        Font font = Font.Load(realData, style.Font, graphics: null);
        string[] courses =
        [
            .. realData.Read(RulesFile.FileName, RulesFile.Format).Courses.Select(name => realData.Read(name, CourseFile.Format).Name),
        ];
        string longestCourse = courses.MaxBy(name => Measure(font, name, style.Item))!;

        Assert.All(menus.Screens.All, screen =>
        {
            Assert.InRange(Measure(font, screen.Heading, style.Heading), 1f, style.DesignWidth);
            Assert.InRange(Measure(font, FillIn(screen.Note ?? ""), style.Note), 0f, style.DesignWidth);
            Assert.All(screen.Items, item => Assert.InRange(Measure(font, item.Text, style.Item), 1f, style.RowWidth));
            int lineCount = screen.Items.Count + (screen == menus.Screens.Courses ? courses.Length : 0);
            Assert.True(screen.ItemsTop + (lineCount * style.RowHeight) <= menus.PlayerFiles.Top, $"{screen.Heading} has too many lines.");
        });
        Assert.InRange(Measure(font, FillIn(menus.NewBestTime), style.Note), 1f, style.DesignWidth);
        Assert.InRange(Measure(font, menus.PlayerFiles.Unreadable, menus.PlayerFiles.Style), 1f, style.DesignWidth);
        Assert.InRange(Measure(font, menus.PlayerFiles.NotSaved, menus.PlayerFiles.Style), 1f, style.DesignWidth);

        float valueWidth = Math.Max(Measure(font, FillIn(menus.BestTime), style.Item), Measure(font, menus.NoBestTime, style.Item));
        Assert.True(Measure(font, longestCourse, style.Item) + valueWidth + (3f * style.RowMargin) < style.RowWidth);

        string FillIn(string text)
        {
            return text.Replace("{course}", longestCourse).Replace("{time}", "10:00.00").Replace("{best}", "10:00.00").Replace("{left}", "10:00");
        }
    }

    private static float Measure(Font font, string content, TextStyle style)
    {
        return new Text(font, content) { LineHeight = style.LineHeight }.Measure().X;
    }

    private HeadlessGame<MarbleRunGame> Start(bool canTakeScreenshots = false)
    {
        return HeadlessGame.Start(
            start => new MarbleRunGame(start), canTakeScreenshots: canTakeScreenshots,
            screenSize: new ScreenSize(1280, 720), data: data, playerFiles: playerFiles);
    }

    /// <summary>Starts another game with the files that the player already has.</summary>
    private void Restart()
    {
        game.Dispose();
        game = Start();
    }

    private MenusFile ReadMenus()
    {
        return data.Read(MenusFile.FileName, MenusFile.Format);
    }

    private void LoseThirdCourse()
    {
        game.Play("press menu-select\npress menu-down\npress menu-down\npress menu-select");
        game.Play("hold push-up at 0.02 for 1 step\nwait 240 steps");
        Assert.Equal(GameScreen.Lost, Flow.Screen);
    }

    private void ChooseSettings()
    {
        Choose(MenuAction.Settings);
    }

    private void Choose(MenuAction action)
    {
        Select(item => item.Action == action);
        game.Play("press menu-select");
    }

    private void Select(Func<MenuItem<MenuAction>, bool> isWanted)
    {
        int line = FindLine(isWanted);

        while (Flow.Menu!.SelectedIndex != line)
        {
            game.Play("press menu-down");
        }
    }

    private int FindLine(Func<MenuItem<MenuAction>, bool> isWanted)
    {
        return Flow.Menu!.Screen.Items.Index().First(line => isWanted(line.Item)).Index;
    }

    private void Click(int line)
    {
        Point(Flow.Menu!.GetRow(line).Center);
        game.Play("press menu-click");
    }

    private void Point(Vector2 place)
    {
        game.Play(string.Create(CultureInfo.InvariantCulture, $"move mouse to {place.X:0} {place.Y:0}\nwait 1 step"));
    }
}
