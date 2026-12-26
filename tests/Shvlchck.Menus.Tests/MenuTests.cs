using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Core;

namespace Shvlchck.Menus.Tests;

public sealed class MenuTests
{
    private static readonly MenuInput Up = new() { IsUpPressed = true };
    private static readonly MenuInput Down = new() { IsDownPressed = true };
    private static readonly MenuInput Left = new() { IsLeftPressed = true };
    private static readonly MenuInput Right = new() { IsRightPressed = true };
    private static readonly MenuInput Select = new() { IsSelectPressed = true };

    private readonly PlayerFiles playerFiles = PlayerFiles.InMemory();
    private readonly SettingsKeeper settings;
    private readonly Menu<TestAction> menu;

    public MenuTests()
    {
        settings = new SettingsKeeper(new SafePlayerFiles(playerFiles), TestMenus.NewPlayer);
        menu = new Menu<TestAction>(TestMenus.Screen, TestMenus.Style, settings);
    }

    [Fact]
    public void TheSelectionGoesAroundInBothDirections()
    {
        Assert.Equal(new MenuResponse<TestAction>(HasMoved: true, HasChosen: false, null), menu.Step(Up));
        Assert.Equal(3, menu.SelectedIndex);

        menu.Step(Down);
        Assert.Equal(0, menu.SelectedIndex);
        Assert.Equal(default, menu.Step(default));
    }

    [Fact]
    public void AKeyChoosesTheSelectedLine()
    {
        Assert.Equal(new MenuResponse<TestAction>(HasMoved: false, HasChosen: true, TestAction.Play), menu.Step(Select));

        menu.Step(Up);
        Assert.Equal(TestAction.Quit, menu.Step(Select).Chosen);
    }

    [Fact]
    public void TheGameCanSelectALine()
    {
        menu.Select(3);
        Assert.Equal(TestAction.Quit, menu.Step(Select).Chosen);

        menu.Select(0);
        Assert.Equal(TestAction.Play, menu.Step(Select).Chosen);
        Assert.Throws<ArgumentOutOfRangeException>(() => menu.Select(4));
    }

    [Fact]
    public void TheMouseSelectsWhenItMovesAndChoosesWhenItClicks()
    {
        Vector2 quit = menu.GetRow(3).Center;

        Assert.True(menu.Step(PointAt(quit) with { HasMouseMoved = true }).HasMoved);
        Assert.Equal(3, menu.SelectedIndex);

        // A mouse that rests there does not take the selection back.
        menu.Step(PointAt(quit) with { IsUpPressed = true });
        Assert.Equal(2, menu.SelectedIndex);

        Assert.Equal(TestAction.Quit, menu.Step(Click(quit)).Chosen);
        Assert.Equal(default, menu.Step(Click(new Vector2(3f, 3f))));
    }

    /// <summary>The picture is twice as large, and has a border of 100 pixels on the left and right.</summary>
    [Fact]
    public void TheMouseFindsTheLinesOnAWideScreen()
    {
        MenuInput click = Click(new Vector2(100f + (150f * 2f), 360f * 2f)) with { ScreenSize = new ScreenSize(1400, 800) };

        Assert.Equal(TestAction.Quit, menu.Step(click).Chosen);
    }

    [Fact]
    public void KeysChangeAVolumeUntilTheEnds()
    {
        menu.Step(Down);

        Assert.True(menu.Step(Right).HasMoved);
        Assert.Equal(70, settings.Current.MusicVolume);
        menu.Step(Right);
        menu.Step(Right);
        Assert.Equal(100, settings.Current.MusicVolume);
        Assert.False(menu.Step(Right).HasMoved);

        for (int count = 0; count < 6; count++)
        {
            menu.Step(Left);
        }

        Assert.Equal(TestMenus.NewPlayer with { MusicVolume = 0 }, settings.Current);

        // A volume can only be changed, and not chosen.
        Assert.Equal(default, menu.Step(Select));
    }

    [Fact]
    public void TheMouseDragsAVolumeAlsoOutsideOfTheLine()
    {
        MenuBox slider = menu.GetSlider(1);
        Assert.Equal(new MenuBox(250f, 270f, 200f, 10f), slider);

        menu.Step(Click(new Vector2(300f, slider.Center.Y)));
        Assert.Equal(25, settings.Current.MusicVolume);

        // Down over the last line, and far beyond the right end.
        menu.Step(PointAt(new Vector2(590f, 360f)) with { HasMouseMoved = true, IsClickDown = true });
        Assert.Equal((100, 1), (settings.Current.MusicVolume, menu.SelectedIndex));

        // The button is up again.
        menu.Step(PointAt(new Vector2(300f, slider.Center.Y)) with { HasMouseMoved = true });
        Assert.Equal(100, settings.Current.MusicVolume);
    }

    [Fact]
    public void AClickBesideTheSliderOnlySelectsTheLine()
    {
        MenuResponse<TestAction> response = menu.Step(Click(new Vector2(240f, 275f)));

        Assert.Equal(new MenuResponse<TestAction>(HasMoved: true, HasChosen: false, null), response);
        Assert.Equal(TestMenus.NewPlayer, settings.Current);
    }

    [Fact]
    public void ASwitchCanBeSetAndChosen()
    {
        menu.Step(Up);
        menu.Step(Up);

        Assert.Equal(new MenuResponse<TestAction>(HasMoved: true, HasChosen: true, null), menu.Step(Select));
        Assert.True(settings.Current.IsFullScreen);
        menu.Step(Right);
        Assert.True(settings.Current.IsFullScreen);
        menu.Step(Left);
        Assert.False(settings.Current.IsFullScreen);
        menu.Step(Click(menu.GetRow(2).Center));
        Assert.True(settings.Current.IsFullScreen);
    }

    [Fact]
    public void ChangesAreSavedExceptWhileTheMouseDrags()
    {
        menu.Step(Click(new Vector2(300f, 275f)));
        Assert.Null(ReadSaved());

        menu.Step(default);
        Assert.Equal(25, ReadSaved()?.MusicVolume);
    }

    [Theory]
    [InlineData(600, 400, 1f, 0f, 0f)]
    [InlineData(1200, 800, 2f, 0f, 0f)]
    [InlineData(800, 400, 1f, 100f, 0f)]
    [InlineData(300, 400, 0.5f, 0f, 100f)]
    public void TheMenusFillTheScreenAndStayInTheMiddle(int width, int height, float scale, float left, float top)
    {
        MenuFit fit = MenuFit.Create(TestMenus.Style, new ScreenSize(width, height));

        Assert.Equal(new MenuFit(scale, new Vector2(left, top)), fit);
        Assert.Equal(new Vector2(100f, 50f), fit.FromScreen(fit.ToScreen(new Vector2(100f, 50f))));
    }

    [Fact]
    public void AMistakeInAMenuIsReportedWhenItIsMade()
    {
        AssertMistake("has no 'items', so nobody could leave it");
        AssertMistake("has the line \"Play\", which needs either", new MenuItem<TestAction> { Text = "Play" });
        AssertMistake(
            "has the line \"Play\", which needs either",
            new MenuItem<TestAction> { Text = "Play", Action = TestAction.Play, Setting = MenuSetting.FullScreen });
        AssertMistake(
            "Give the Menu a SettingsKeeper", new MenuItem<TestAction> { Text = "Music", Setting = MenuSetting.MusicVolume });
    }

    [Fact]
    public void TheStateNamesTheSelectedLine()
    {
        Assert.Equal("play", ReportSelected());

        menu.Step(Down);
        Assert.Equal("musicVolume", ReportSelected());
    }

    private static MenuInput PointAt(Vector2 place)
    {
        return new MenuInput { Pointer = place, ScreenSize = TestMenus.ScreenSize };
    }

    private static MenuInput Click(Vector2 place)
    {
        return PointAt(place) with { IsClickPressed = true, IsClickDown = true };
    }

    private static void AssertMistake(string expected, params MenuItem<TestAction>[] items)
    {
        ShvlchckException error = Assert.Throws<ShvlchckException>(
            () => new Menu<TestAction>(TestMenus.Screen with { Items = items }, TestMenus.Style));
        Assert.Equal("SHV6001", error.Code);
        Assert.Contains(expected, error.Message);
    }

    private PlayerSettings? ReadSaved()
    {
        return playerFiles.Read(PlayerSettings.FileName, PlayerSettings.Format);
    }

    private string? ReportSelected()
    {
        GameState state = new();
        menu.ReportState(state);
        return (string?)JsonNode.Parse(state.ToJson())!["selectedMenuItem"];
    }
}
