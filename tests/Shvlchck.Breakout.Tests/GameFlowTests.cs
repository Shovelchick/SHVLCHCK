using System.Numerics;
using Shvlchck.Cli.Tests;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Menus;

namespace Shvlchck.Breakout.Tests;

/// <summary>Goes through the real menus, the way a player does it.</summary>
public sealed class GameFlowTests : IDisposable
{
    private readonly TemporaryFolder folder = new();
    private readonly MenuHarness harness;

    public GameFlowTests()
    {
        harness = new MenuHarness(folder.FullPath);
    }

    private GameFlow Flow => harness.Flow;

    public void Dispose()
    {
        harness.Dispose();
        folder.Dispose();
    }

    [Fact]
    public void TheGameStartsWithTheTitleAndPlayStartsAMatch()
    {
        Assert.Equal(GameScreen.Title, Flow.Screen);

        harness.Choose(MenuAction.Play);

        Assert.Equal(GameScreen.Playing, Flow.Screen);
        Assert.Null(Flow.Menu);
        Assert.Equal(MatchPhase.ReadyToLaunch, Flow.Match.Phase);
    }

    [Fact]
    public void TheSelectionGoesAroundInBothDirections()
    {
        int count = Flow.Menu!.Screen.Items.Count;

        harness.Press(new MenuInput { IsUpPressed = true });
        Assert.Equal(count - 1, Flow.Menu.SelectedIndex);
        Assert.Equal(MenuEvent.Moved, Flow.MenuEvent);

        harness.Press(new MenuInput { IsDownPressed = true });
        Assert.Equal(0, Flow.Menu.SelectedIndex);

        harness.Press(default);
        Assert.Equal(MenuEvent.None, Flow.MenuEvent);
    }

    [Fact]
    public void PausingStopsTheMatchAndContinuingGoesOn()
    {
        harness.Choose(MenuAction.Play);
        Flow.Step(new PlayerMove(IsLaunchPressed: true), default, TestFiles.StepSeconds);
        Match match = Flow.Match;

        harness.Press(new MenuInput { IsPausePressed = true });
        Assert.Equal(GameScreen.Paused, Flow.Screen);
        Vector2 ballPlace = match.Court.Ball.Position;
        Flow.Step(new PlayerMove(Direction: 1f, IsLaunchPressed: true), default, TestFiles.StepSeconds);
        Assert.Equal(ballPlace, match.Court.Ball.Position);
        Assert.Empty(Flow.MatchEvents);

        harness.Choose(MenuAction.Continue);
        Assert.Equal(GameScreen.Playing, Flow.Screen);
        Assert.Same(match, Flow.Match);
    }

    [Fact]
    public void SwitchingToAnotherWindowPausesUntilThePlayerGoesOn()
    {
        harness.Choose(MenuAction.Play);

        harness.Press(new MenuInput { WasFocusLost = true });
        Assert.Equal(GameScreen.Paused, Flow.Screen);
        Assert.Equal(MenuEvent.None, Flow.MenuEvent);

        harness.Press(default);
        harness.Press(new MenuInput { WasFocusLost = true });
        Assert.Equal(GameScreen.Paused, Flow.Screen);

        harness.Press(new MenuInput { IsPausePressed = true });
        Assert.Equal(GameScreen.Playing, Flow.Screen);
    }

    [Fact]
    public void SwitchingToAnotherWindowDoesNothingInAMenu()
    {
        harness.Press(new MenuInput { WasFocusLost = true });

        Assert.Equal(GameScreen.Title, Flow.Screen);
    }

    /// <summary>Escape means both "pause" and "back", and must not do both in one step.</summary>
    [Fact]
    public void EscapePausesAndGoesOn()
    {
        MenuInput escape = new() { IsPausePressed = true, IsBackPressed = true };
        harness.Choose(MenuAction.Play);

        harness.Press(escape);
        Assert.Equal(GameScreen.Paused, Flow.Screen);

        harness.Press(escape);
        Assert.Equal(GameScreen.Playing, Flow.Screen);
    }

    [Fact]
    public void TheSettingsLeadBackToWhereTheyWereOpened()
    {
        harness.Choose(MenuAction.Settings);
        harness.Choose(MenuAction.Back);
        Assert.Equal(GameScreen.Title, Flow.Screen);
        Assert.Equal(MenuAction.Settings, Flow.Menu!.SelectedItem.Action);

        harness.Choose(MenuAction.Play);
        harness.Press(new MenuInput { IsPausePressed = true });
        harness.Choose(MenuAction.Settings);
        harness.Press(new MenuInput { IsBackPressed = true });
        Assert.Equal(GameScreen.Paused, Flow.Screen);
    }

    [Fact]
    public void KeysChangeAVolumeUntilTheEnds()
    {
        harness.Choose(MenuAction.Settings);
        harness.Select(MenuSetting.EffectsVolume);
        int before = Flow.Records.Settings.Current.EffectsVolume;

        harness.Press(new MenuInput { IsLeftPressed = true });
        Assert.Equal(before - harness.Menus.Style.VolumeStep, Flow.Records.Settings.Current.EffectsVolume);
        Assert.Equal(MenuEvent.Moved, Flow.MenuEvent);

        PressOften(new MenuInput { IsRightPressed = true });
        Assert.Equal(100, Flow.Records.Settings.Current.EffectsVolume);
        Assert.Equal(MenuEvent.None, Flow.MenuEvent);

        PressOften(new MenuInput { IsLeftPressed = true });
        Assert.Equal(0, Flow.Records.Settings.Current.EffectsVolume);
        Assert.Equal(harness.NewPlayerSettings.MusicVolume, Flow.Records.Settings.Current.MusicVolume);
    }

    [Fact]
    public void TheMouseDragsAVolumeAlsoOutsideOfTheLine()
    {
        harness.Choose(MenuAction.Settings);
        MenuBox slider = harness.GetSlider(MenuSetting.MusicVolume);
        Vector2 quarter = new(slider.Left + (slider.Width / 4f), slider.Center.Y);

        harness.Press(new MenuInput { Pointer = quarter, IsClickPressed = true, IsClickDown = true });
        Assert.Equal(25, Flow.Records.Settings.Current.MusicVolume);

        // Down over the other lines, and far beyond the right end.
        Vector2 outside = new(slider.Right + 500f, harness.GetPlace(MenuAction.Back).Y);
        harness.Press(new MenuInput { Pointer = outside, HasMouseMoved = true, IsClickDown = true });
        Assert.Equal(100, Flow.Records.Settings.Current.MusicVolume);
        Assert.Equal(MenuSetting.MusicVolume, Flow.Menu!.SelectedItem.Setting);

        harness.Press(new MenuInput { Pointer = quarter, HasMouseMoved = true });
        Assert.Equal(100, Flow.Records.Settings.Current.MusicVolume);
    }

    [Fact]
    public void AClickBesideTheSliderOnlySelectsTheLine()
    {
        harness.Choose(MenuAction.Settings);
        MenuBox slider = harness.GetSlider(MenuSetting.EffectsVolume);

        harness.Press(new MenuInput
        {
            Pointer = new Vector2(slider.Left - 20f, slider.Center.Y),
            IsClickPressed = true,
            IsClickDown = true,
        });

        Assert.Equal(harness.NewPlayerSettings, Flow.Records.Settings.Current);
        Assert.Equal(MenuSetting.EffectsVolume, Flow.Menu!.SelectedItem.Setting);
    }

    [Fact]
    public void FullScreenIsSwitchedWithEachWayToChooseIt()
    {
        harness.Choose(MenuAction.Settings);

        harness.Choose(MenuSetting.FullScreen);
        Assert.True(Flow.Records.Settings.Current.IsFullScreen);

        harness.Press(new MenuInput { IsLeftPressed = true });
        Assert.False(Flow.Records.Settings.Current.IsFullScreen);

        harness.Press(new MenuInput { Pointer = harness.GetPlace(MenuSetting.FullScreen), IsClickPressed = true, IsClickDown = true });
        Assert.True(Flow.Records.Settings.Current.IsFullScreen);
    }

    [Fact]
    public void TheLicensesAreRequestedForOneStep()
    {
        harness.Choose(MenuAction.Settings);

        harness.Choose(MenuAction.Licenses);
        Assert.True(Flow.AreLicensesRequested);
        Assert.Equal(GameScreen.Settings, Flow.Screen);

        harness.Press(default);
        Assert.False(Flow.AreLicensesRequested);
    }

    [Fact]
    public void TheMouseSelectsWhenItMovesAndChoosesWhenItClicks()
    {
        Vector2 place = harness.GetPlace(MenuAction.Quit);

        harness.Press(new MenuInput { Pointer = place, HasMouseMoved = true });
        Assert.Equal(MenuAction.Quit, Flow.Menu!.SelectedItem.Action);
        Assert.False(Flow.IsQuitRequested);

        // A mouse that rests there does not take the selection back.
        harness.Press(new MenuInput { Pointer = place, IsUpPressed = true });
        Assert.NotEqual(MenuAction.Quit, Flow.Menu.SelectedItem.Action);

        harness.Press(new MenuInput { Pointer = place, IsClickPressed = true, IsClickDown = true });
        Assert.True(Flow.IsQuitRequested);
    }

    [Fact]
    public void AClickBesideTheLinesDoesNothing()
    {
        harness.Press(new MenuInput { Pointer = new Vector2(3f, 3f), IsClickPressed = true, IsClickDown = true });

        Assert.Equal(GameScreen.Title, Flow.Screen);
        Assert.Equal(MenuEvent.None, Flow.MenuEvent);
    }

    [Fact]
    public void LosingShowsTheScoreAndANewGameStartsFromTheBeginning()
    {
        harness.Choose(MenuAction.Play);
        harness.LoseGame();

        Assert.True(Flow.Match.Score > 0);
        Assert.Equal(0, Flow.NewHighScorePlace);
        Assert.Equal(new HighScore { Score = Flow.Match.Score, Level = 1 }, Assert.Single(Flow.Records.HighScores));

        harness.Press(default);
        harness.Choose(MenuAction.Play);
        Assert.Equal(GameScreen.Playing, Flow.Screen);
        Assert.Equal((0, MatchPhase.ReadyToLaunch), (Flow.Match.Score, Flow.Match.Phase));
        Assert.Null(Flow.NewHighScorePlace);
    }

    /// <summary>The player may press the button for the ball at the moment when the game ends.</summary>
    [Fact]
    public void TheResultStaysForAMomentWhenTheButtonIsPressed()
    {
        harness.Choose(MenuAction.Play);
        harness.LoseGame();

        Flow.Step(default, new MenuInput { IsSelectPressed = true }, TestFiles.StepSeconds);

        Assert.Equal(GameScreen.GameLost, Flow.Screen);
    }

    [Fact]
    public void EndingAPausedGameKeepsItsScore()
    {
        harness.Choose(MenuAction.Play);

        while (Flow.Match.Score == 0)
        {
            Flow.Step(new PlayerMove(IsLaunchPressed: true), default, TestFiles.StepSeconds);
        }

        harness.Press(new MenuInput { IsPausePressed = true });
        harness.Choose(MenuAction.Title);

        Assert.Equal(GameScreen.Title, Flow.Screen);
        Assert.Equal(Flow.Match.Score, Assert.Single(Flow.Records.HighScores).Score);
    }

    [Fact]
    public void SettingsAndHighScoresAreStillThereAfterARestart()
    {
        harness.Choose(MenuAction.Settings);
        harness.Select(MenuSetting.MusicVolume);
        harness.Press(new MenuInput { IsLeftPressed = true });
        harness.Choose(MenuAction.Back);
        harness.Choose(MenuAction.Play);
        harness.LoseGame();
        Assert.NotEqual(harness.NewPlayerSettings, Flow.Records.Settings.Current);

        using MenuHarness restarted = new(folder.FullPath);

        Assert.Equal(Flow.Records.Settings.Current, restarted.Flow.Records.Settings.Current);
        Assert.Equal(Flow.Records.HighScores, restarted.Flow.Records.HighScores);
        Assert.Empty(restarted.Warnings.ToString());
    }

    [Fact]
    public void AScreenWithoutLinesIsReported()
    {
        MenusFile menus = harness.Menus;
        MenusFile broken = menus with
        {
            Screens = menus.Screens with { Paused = menus.Screens.Paused with { Items = [] } },
        };

        Core.ShvlchckException error = Assert.Throws<Core.ShvlchckException>(
            () => new GameFlow(matchMaker: null!, broken, Flow.Records));

        Assert.Contains("SHV6001: The menu \"Paused\" has no 'items'", error.Message);
    }

    private void PressOften(MenuInput input)
    {
        for (int count = 0; count < 101; count++)
        {
            harness.Press(input);
        }
    }
}
