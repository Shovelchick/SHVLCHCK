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
        BreakoutGame game = CreateGame();
        Image picture = Draw(game);

        // At 1280 x 720 one unit is 40 pixels, so the left wall is from 100 to 120.
        Assert.Equal((1280, 720), (picture.Width, picture.Height));
        AssertSimilar(game.Flow.Match.Level.File.Background, picture.GetPixel(50, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(110, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(1170, 400));
    }

    [Fact]
    public void ABrokenBrickIsNoLongerDrawn()
    {
        BreakoutGame game = CreateGame();
        Color whole = GetPixelAtFirstBrick(game);

        game.Flow.Match.Court.Bricks[0].Hit();

        Assert.NotEqual(whole, GetPixelAtFirstBrick(game));
    }

    [Fact]
    public void TheScoreIsWrittenAboveTheField()
    {
        BreakoutGame game = CreateGame();
        Color[] before = GetStatusRow(Draw(game));

        while (game.Flow.Match.Score == 0)
        {
            game.Flow.Step(new PlayerMove(IsLaunchPressed: true), default, TestFiles.StepSeconds);
        }

        Assert.Contains(before, color => color != before[0]);
        Assert.NotEqual(before, GetStatusRow(Draw(game)));
    }

    [Fact]
    public void AMenuCoversTheGame()
    {
        BreakoutGame title = new(data, playerFiles: null);
        MenusFile menus = data.Read(MenusFile.FileName, MenusFile.Format);
        MenuBox selectedRow = new MenuLayout(menus).GetRow(menus.Screens.Title, index: 0);

        Image picture = Draw(title);
        Image game = Draw(CreateGame());

        // At this size a pixel is one unit of the menus. The left end of a line has no text.
        Color atRow = picture.GetPixel((int)selectedRow.Left + 5, (int)selectedRow.Center.Y);
        Color besideRow = picture.GetPixel((int)selectedRow.Left - 5, (int)selectedRow.Center.Y);
        Assert.NotEqual(besideRow, atRow);
        Assert.NotEqual(game.GetPixel(110, 400), picture.GetPixel(110, 400));
    }

    /// <summary>The pixels through the middle of the score.</summary>
    private static Color[] GetStatusRow(Image picture)
    {
        return [.. Enumerable.Range(120, 300).Select(x => picture.GetPixel(x, 30))];
    }

    /// <summary>A new match without a menu in front of it.</summary>
    private BreakoutGame CreateGame()
    {
        BreakoutGame game = new(data, playerFiles: null);
        game.Flow.Step(default, new MenuInput { IsSelectPressed = true }, TestFiles.StepSeconds);
        Assert.Equal(GameScreen.Playing, game.Flow.Screen);
        return game;
    }

    private Color GetPixelAtFirstBrick(BreakoutGame game)
    {
        Box box = game.Flow.Match.Court.Bricks[0].Box;
        return Draw(game).GetPixel((int)(640f + (box.Center.X * 40f)), (int)(360f - (box.Center.Y * 40f)));
    }

    private Image Draw(BreakoutGame game)
    {
        Assert.SkipWhen(OperatingSystem.IsMacOS(), "macOS allows this only on the thread that started the program.");

        try
        {
            GameSettings settings = GameSettings.From(data) with { WindowWidth = 1280, WindowHeight = 720 };
            return GameRunner.TakeScreenshot(game, settings, steps: 0);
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
