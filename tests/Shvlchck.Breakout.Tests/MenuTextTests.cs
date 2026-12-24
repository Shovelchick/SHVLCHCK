using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Graphics;
using Shvlchck.Menus;

namespace Shvlchck.Breakout.Tests;

/// <summary>Checks that the texts and places in <c>menus.json</c> fit together.</summary>
public sealed class MenuTextTests : IDisposable
{
    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
    private readonly MenusFile menus;
    private readonly Font font;

    public MenuTextTests()
    {
        menus = data.Read(MenusFile.FileName, MenusFile.Format);
        font = Font.Load(data, menus.Style.Font, graphics: null);
    }

    private BreakoutScreen[] AllScreens =>
        [menus.Screens.Title, menus.Screens.Settings, menus.Screens.Paused, menus.Screens.GameLost, menus.Screens.GameWon];

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheMenuTextsFitOnTheScreen()
    {
        Assert.All(AllScreens, screen =>
        {
            Assert.InRange(Measure(screen.Heading, menus.Style.Heading).X, 1f, menus.Style.DesignWidth);
            Assert.InRange(Measure(screen.Note ?? "", menus.Style.Note).X, 0f, menus.Style.DesignWidth);
            Assert.All(screen.Items, item => Assert.InRange(Measure(item.Text, menus.Style.Item).X, 1f, menus.Style.RowWidth));
        });
        Assert.InRange(Measure(menus.NewHighScore, menus.Style.Note).X, 1f, menus.Style.DesignWidth);
        Assert.InRange(Measure(menus.PlayerFiles.Unreadable, menus.PlayerFiles.Style).X, 1f, menus.Style.DesignWidth);
        Assert.InRange(Measure(menus.PlayerFiles.NotSaved, menus.PlayerFiles.Style).X, 1f, menus.Style.DesignWidth);
    }

    [Fact]
    public void ASettingLeavesRoomForItsSlider()
    {
        SettingsKeeper settings = new(
            new SafePlayerFiles(PlayerFiles.InMemory()), data.Read(PlayerSettings.FileName, PlayerSettings.Format));
        Menu<MenuAction> menu = new(menus.Screens.Settings, menus.Style, settings);
        MenuBox row = menu.GetRow(0);
        MenuBox slider = menu.GetSlider(0);
        float textEnd = row.Left + menus.Style.RowMargin
            + menus.Screens.Settings.Items.Where(item => item.Setting is not null).Max(item => Measure(item.Text, menus.Style.Item).X);

        Assert.True(textEnd < slider.Left);
        Assert.True(slider.Right < row.Right - menus.Style.RowMargin - Measure("100", menus.Style.Item).X);
    }

    [Fact]
    public void TheHighScoresEndAboveTheBottom()
    {
        float height = menus.HighScores.HeadingStyle.LineHeight + (menus.HighScores.Count * menus.HighScores.RowStyle.LineHeight);

        Assert.All(AllScreens, screen =>
        {
            float itemsEnd = screen.ItemsTop + (screen.Items.Count * menus.Style.RowHeight);
            Assert.True(itemsEnd <= (screen.HighScoresTop ?? menus.Style.DesignHeight));
            Assert.True((screen.HighScoresTop ?? 0f) + height <= menus.PlayerFiles.Top);
        });
    }

    [Fact]
    public void TheLineAboveTheFieldHasRoomForAllThreeTexts()
    {
        StatusStyle status = menus.Status;
        FieldFile field = data.Read(FieldFile.FileName, FieldFile.Format);
        float sides = 2f * Math.Max(Measure("Score 999999", status.Line).X, Measure(status.Lives, status.Line).X);

        Assert.True(sides + Measure(status.Level, status.Line).X < field.Width);
        Assert.InRange(Measure(status.Ready, status.Message).X, 1f, field.Width);
        Assert.InRange(Measure(status.LevelWon, status.Message).X, 1f, field.Width);
    }

    /// <summary>Also fails when the font does not have a character.</summary>
    private Vector2 Measure(string content, TextStyle style)
    {
        return new Text(font, content) { LineHeight = style.LineHeight }.Measure();
    }
}
