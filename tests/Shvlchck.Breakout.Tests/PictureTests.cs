using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;
using Shvlchck.Games.Breakout.Files;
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
        BreakoutGame game = new(data);
        Image picture = Draw(game);

        // At 1280 x 720 one unit is 40 pixels, so the left wall is from 100 to 120.
        Assert.Equal((1280, 720), (picture.Width, picture.Height));
        AssertSimilar(game.Match.Level.File.Background, picture.GetPixel(50, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(110, 400));
        AssertSimilar(data.Read(LookFile.FileName, LookFile.Format).Colors.Walls, picture.GetPixel(1170, 400));
    }

    [Fact]
    public void ABrokenBrickIsNoLongerDrawn()
    {
        BreakoutGame game = new(data);
        Color whole = GetPixelAtFirstBrick(game);

        game.Match.Court.Bricks[0].Hit();

        Assert.NotEqual(whole, GetPixelAtFirstBrick(game));
    }

    [Fact]
    public void LosingTheGameIsShown()
    {
        BreakoutGame game = new(data);
        Color before = Draw(game).GetPixel(640, 400);

        while (game.Match.Phase != MatchPhase.GameLost)
        {
            // Running into the wall loses every ball sooner or later.
            game.Match.Step(new PlayerMove(Direction: 1f, IsLaunchPressed: true), TestFiles.StepSeconds);
        }

        Assert.NotEqual(before, Draw(game).GetPixel(640, 400));
    }

    private Color GetPixelAtFirstBrick(BreakoutGame game)
    {
        Box box = game.Match.Court.Bricks[0].Box;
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
