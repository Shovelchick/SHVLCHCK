using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Games.Breakout.Menus;
using Shvlchck.Games.Breakout.Rules;
using Shvlchck.Graphics;

namespace Shvlchck.Breakout.Tests;

/// <summary>Draws the game without a window. The colors come from the data files, so tuning them does not break these tests.</summary>
public sealed class PictureTests : IDisposable
{
    private readonly GameData data = GameData.Open(typeof(BreakoutGame).Assembly);

    public void Dispose()
    {
        data.Dispose();
    }

    [Fact]
    public void TheWallsAndTheBackgroundAreWhereTheyBelong()
    {
        using HeadlessGame<BreakoutGame> game = StartMatch();
        Image picture = game.TakeScreenshot();

        // At 1280 x 720 one unit is 40 pixels, so the left wall is from 100 to 120.
        Assert.Equal((1280, 720), (picture.Width, picture.Height));
        AssertSimilar(game.Game.Flow.Match.Level.File.Background, picture.GetPixel(50, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(110, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(1170, 400));
    }

    [Fact]
    public void ABrokenBrickIsNoLongerDrawn()
    {
        using HeadlessGame<BreakoutGame> game = StartMatch();
        Brick brick = game.Game.Flow.Match.Court.Bricks[0];
        Color whole = GetPixelAt(brick, game.TakeScreenshot());

        brick.Hit();

        Assert.NotEqual(whole, GetPixelAt(brick, game.TakeScreenshot()));
    }

    [Fact]
    public void TheScoreIsWrittenAboveTheField()
    {
        using HeadlessGame<BreakoutGame> game = StartMatch();
        Color[] before = GetStatusRow(game.TakeScreenshot());

        while (game.Game.Flow.Match.Score == 0)
        {
            game.Play("press launch");
        }

        Assert.Contains(before, color => color != before[0]);
        Assert.NotEqual(before, GetStatusRow(game.TakeScreenshot()));
    }

    [Fact]
    public void AMenuCoversTheGame()
    {
        MenusFile menus = data.Read(MenusFile.FileName, MenusFile.Format);
        MenuBox selectedRow = new MenuLayout(menus).GetRow(menus.Screens.Title, index: 0);

        using HeadlessGame<BreakoutGame> game = Start();
        Image title = game.TakeScreenshot();
        game.Play("press menu-select");
        Image match = game.TakeScreenshot();

        // At this size a pixel is one unit of the menus. The left end of a line has no text.
        Color atRow = title.GetPixel((int)selectedRow.Left + 5, (int)selectedRow.Center.Y);
        Color besideRow = title.GetPixel((int)selectedRow.Left - 5, (int)selectedRow.Center.Y);
        Assert.NotEqual(besideRow, atRow);
        Assert.NotEqual(match.GetPixel(110, 400), title.GetPixel(110, 400));
    }

    /// <summary>The pixels through the middle of the score.</summary>
    private static Color[] GetStatusRow(Image picture)
    {
        return [.. Enumerable.Range(120, 300).Select(x => picture.GetPixel(x, 30))];
    }

    private static Color GetPixelAt(Brick brick, Image picture)
    {
        return picture.GetPixel((int)(640f + (brick.Box.Center.X * 40f)), (int)(360f - (brick.Box.Center.Y * 40f)));
    }

    /// <summary>Starts a match, without a menu in front of it.</summary>
    private HeadlessGame<BreakoutGame> StartMatch()
    {
        HeadlessGame<BreakoutGame> game = Start();
        game.Play("press menu-select");
        Assert.Equal(GameScreen.Playing, game.Game.Flow.Screen);
        return game;
    }

    private HeadlessGame<BreakoutGame> Start()
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            return HeadlessGame.Start(
                start => new BreakoutGame(start), canTakeScreenshots: true, screenSize: new ScreenSize(1280, 720), data: data);
        }
        catch (ShvlchckException exception) when (exception.Code == "SHV2001")
        {
            Assert.Skip(exception.Message);
            throw;
        }
    }

    /// <summary>Graphics cards may round colors differently.</summary>
    private static void AssertSimilar(Color expected, Color actual)
    {
        Assert.Equal(expected.Red, actual.Red, tolerance: 2f / 255f);
        Assert.Equal(expected.Green, actual.Green, tolerance: 2f / 255f);
        Assert.Equal(expected.Blue, actual.Blue, tolerance: 2f / 255f);
    }
}
