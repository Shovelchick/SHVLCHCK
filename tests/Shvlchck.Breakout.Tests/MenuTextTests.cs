using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Graphics;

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
        font = Font.Load(data, menus.Font, graphics: null);
    }

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheMenuTextsFitOnTheScreen()
    {
        Assert.All(menus.Screens.All, screen =>
        {
            Assert.InRange(Measure(screen.Heading, menus.Style.Heading).X, 1f, menus.DesignWidth);
            Assert.InRange(Measure(screen.Note ?? "", menus.Style.Note).X, 0f, menus.DesignWidth);
            Assert.All(screen.Items, item => Assert.InRange(Measure(item.Text, menus.Style.Item).X, 1f, menus.Style.RowWidth));
        });
        Assert.InRange(Measure(menus.Texts.NewHighScore, menus.Style.Note).X, 1f, menus.DesignWidth);
        Assert.InRange(Measure(menus.Texts.FilesUnreadable, menus.Texts.ProblemStyle).X, 1f, menus.DesignWidth);
        Assert.InRange(Measure(menus.Texts.FilesNotSaved, menus.Texts.ProblemStyle).X, 1f, menus.DesignWidth);
    }

    [Fact]
    public void ASettingLeavesRoomForItsSlider()
    {
        MenuLayout layout = new(menus);
        MenuBox row = layout.GetRow(menus.Screens.Settings, 0);
        float textEnd = row.Left + menus.Style.RowMargin
            + menus.Screens.Settings.Items.Where(item => Menu.IsVolume(item.Action)).Max(item => Measure(item.Text, menus.Style.Item).X);

        Assert.True(textEnd < layout.GetSlider(row).Left);
        Assert.True(layout.GetSlider(row).Right < row.Right - menus.Style.RowMargin - Measure("100", menus.Style.Item).X);
    }

    [Fact]
    public void TheHighScoresEndAboveTheBottom()
    {
        float height = menus.HighScores.HeadingStyle.LineHeight + (menus.HighScores.Count * menus.HighScores.RowStyle.LineHeight);

        Assert.All(menus.Screens.All, screen =>
        {
            float itemsEnd = screen.ItemsTop + (screen.Items.Count * menus.Style.RowHeight);
            Assert.True(itemsEnd <= (screen.HighScoresTop ?? menus.DesignHeight));
            Assert.True((screen.HighScoresTop ?? 0f) + height <= menus.Texts.ProblemTop);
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

    [Theory]
    [InlineData(1280, 720, 1f, 0f, 0f)]
    [InlineData(2560, 1440, 2f, 0f, 0f)]
    [InlineData(1920, 720, 1f, 320f, 0f)]
    [InlineData(640, 720, 0.5f, 0f, 180f)]
    public void TheMenusFillTheScreenAndStayInTheMiddle(int width, int height, float scale, float left, float top)
    {
        MenuFit fit = new MenuLayout(menus with { DesignWidth = 1280f, DesignHeight = 720f }).Fit(new ScreenSize(width, height));

        Assert.Equal(new MenuFit(scale, new Vector2(left, top)), fit);
        Assert.Equal(new Vector2(100f, 50f), fit.FromScreen(fit.ToScreen(new Vector2(100f, 50f))));
    }

    /// <summary>Also fails when the font does not have a character.</summary>
    private Vector2 Measure(string content, TextStyle style)
    {
        return new Text(font, content) { LineHeight = style.LineHeight }.Measure();
    }
}
