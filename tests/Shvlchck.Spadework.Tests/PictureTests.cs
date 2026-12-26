using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Spadework.Tests;

/// <summary>Looks at the picture of a level that is larger than the window, in windows of many sizes and shapes.</summary>
/// <remarks>The look, the world, the level and the camera are copies, so that new ones of the real game do not change these pictures.</remarks>
[Collection(SavedPicture.CollectionName)]
public sealed class PictureTests : IDisposable
{
    /// <summary>Ends on the steps behind the start, in the middle of a jump.</summary>
    private const string RunAndJump = "hold move-right for 80 steps\nhold move-right and jump for 24 steps";

    /// <summary>The data folder keeps the list of its files, so a plain picture must replace one that is there.</summary>
    private const string PlainPicture = "art/near.png";

    private readonly TemporaryDataFolder files = new(TestData.PictureFiles);

    public void Dispose()
    {
        files.Dispose();
    }

    /// <summary>The usual window, a maximized one with its title bar, a very wide one, a square one, and a small one with odd sizes.</summary>
    [Theory]
    [InlineData(1280, 720)]
    [InlineData(1920, 1009)]
    [InlineData(2560, 1080)]
    [InlineData(1000, 1000)]
    [InlineData(801, 603)]
    public void TheLevelLooksLikeTheSavedPicture(int width, int height)
    {
        Image picture = Draw(new ScreenSize(width, height), RunAndJump);

        SavedPicture.AssertLooksLike($"Scrolling-{width}x{height}.png", picture);
    }

    /// <summary>Everything that a level can have is here, and she has just dug a hole into the earth.</summary>
    [Fact]
    public void EveryPieceOfALevelLooksLikeInTheSavedPicture()
    {
        UseLevelWithPieces();
        files.ChangeJson("look.json", look => look["texts"]!["status"] = "Seeds: {seeds} of {allSeeds}");

        Image picture = Draw(new ScreenSize(1280, 720), "wait 20 steps\nhold dig for 14 steps");

        SavedPicture.AssertLooksLike("Pieces-1280x720.png", picture);
    }

    [Fact]
    public void TheAnimationScreenFitsAnyWindow()
    {
        Image picture = Draw(new ScreenSize(1000, 1000), "press show-animations");

        SavedPicture.AssertLooksLike("Animations-1000x1000.png", picture);
    }

    /// <summary>What is outside the view costs time, but nobody would see it.</summary>
    [Theory]
    [InlineData(1280, 720, 20f, 11.25f)]
    [InlineData(801, 603, 25.03125f, 18.84375f)]
    public void OnlyTheTilesInViewAreDrawn(int width, int height, float tilesWide, float tilesHigh)
    {
        ScreenSize screen = new(width, height) { ArtPixelsPerUnit = 32 };
        using HeadlessGame<SpadeworkGame> game = Start(new ScreenSize(width, height), canTakeScreenshots: false);
        game.Play(RunAndJump);

        TileRange visible = RoomPainter.FindVisibleTiles(game.Game.View.GetCamera(blend: 1f, screen), screen);

        Assert.InRange(visible.LastColumn - visible.FirstColumn + 1, tilesWide, tilesWide + 2f);
        Assert.InRange(visible.LastRow - visible.FirstRow + 1, tilesHigh, tilesHigh + 2f);

        // Half a pixel is what the camera moves by to stand on whole pixels.
        const float HalfPixel = 0.5f / 32f;
        Vector2 center = game.Game.View.Center;
        Assert.InRange(visible.FirstColumn, center.X - (tilesWide / 2f) - 1f, center.X - (tilesWide / 2f) + HalfPixel);
        Assert.InRange(visible.LastColumn + 1, center.X + (tilesWide / 2f) - HalfPixel, center.X + (tilesWide / 2f) + 1f + HalfPixel);
    }

    /// <summary>The picture behind the level is repeated. While it scrolls, the air must not shine through between two copies.</summary>
    [Fact]
    public void ThereIsNeverAGapInTheBackground()
    {
        // The air has the color of the pixel at the upper left, which is higher than the window shows.
        Color air = new(1f, 0f, 0f);
        Color hills = new(0f, 0f, 1f);
        SavePlainPicture(width: 96, height: 1000, hills, upperLeft: air);
        files.ChangeJson("look.json", look =>
        {
            look["decorations"]!["kinds"] = new JsonArray();
            look["background"] = new JsonArray(new JsonObject { ["speed"] = 0.3, ["picture"] = PlainPicture });
        });
        int pixelsOfAir = 0;

        Image lastPicture = SavedPicture.Draw(() =>
        {
            using HeadlessGame<SpadeworkGame> game = Start(new ScreenSize(1000, 600), canTakeScreenshots: true);
            game.Play(RunAndJump, afterStep: () => pixelsOfAir += CountPixels(game.TakeScreenshot(), air));
            return game.TakeScreenshot();
        });

        Assert.Equal(0, pixelsOfAir);
        Assert.True(CountPixels(lastPicture, hills) > 100_000);
    }

    /// <summary>A window that is higher than the farthest picture shows the same sky above it, without a line.</summary>
    [Fact]
    public void TheAirAboveThePictureHasItsColor()
    {
        Color sky = new(0f, 1f, 0f);
        SavePlainPicture(width: 64, height: 64, sky, upperLeft: sky);
        files.ChangeJson("look.json", look => look["background"] = new JsonArray(new JsonObject { ["speed"] = 0, ["picture"] = PlainPicture }));

        Image picture = Draw(new ScreenSize(640, 1000), "wait 1 step");

        // The help is at the top, and the ground begins at two thirds of the height.
        Assert.All(Enumerable.Range(200, 300), y => Assert.Equal(sky, picture.GetPixel(5, y)));
    }

    [Theory]
    [InlineData(false, "hold move-right for 60 steps")]
    [InlineData(true, "hold move-right and dig for 60 steps")]
    public void PlayingAndDrawingMakeNoGarbage(bool hasPieces, string script)
    {
        // The line at the bottom is empty in this look. In the game it is a new text each time when something in it changes.
        if (hasPieces)
        {
            UseLevelWithPieces();
        }

        ScreenSize screen = new(640, 360);
        List<long> allocated = new(capacity: 100);

        SavedPicture.Draw(() =>
        {
            using HeadlessGame<SpadeworkGame> game = Start(screen, canTakeScreenshots: true);
            long allocatedBefore = 0;
            int soundsBefore = 0;
            game.Play(script, afterStep: () =>
            {
                game.TakeScreenshot();
                long allocatedNow = GC.GetAllocatedBytesForCurrentThread();

                // Without a window every sound is written down for the test, which the game itself does not do.
                if (game.PlayedSounds.Count == soundsBefore)
                {
                    allocated.Add(allocatedNow - allocatedBefore);
                }

                soundsBefore = game.PlayedSounds.Count;
                allocatedBefore = allocatedNow;
            });
            return game.TakeScreenshot();
        });

        // Reading a picture back makes an image, which is garbage that only screenshots have.
        long allocatedBeforeImage = GC.GetAllocatedBytesForCurrentThread();
        GC.KeepAlive(new Image(screen.Width, screen.Height));
        long allocatedByImage = GC.GetAllocatedBytesForCurrentThread() - allocatedBeforeImage;

        // The first pictures make the lists and buffers large enough.
        Assert.All(allocated.Skip(30), bytes => Assert.InRange(bytes, 0, allocatedByImage));
    }

    private void UseLevelWithPieces()
    {
        files.ChangeJson("levels.json", list => list["levels"] = new JsonArray("levels/pieces.json"));
    }

    private void SavePlainPicture(int width, int height, Color color, Color upperLeft)
    {
        Image picture = new(width, height);

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                picture.SetPixel(x, y, color);
            }
        }

        picture.SetPixel(0, 0, upperLeft);
        picture.SavePng(files.GetPath(PlainPicture));
    }

    private static int CountPixels(Image picture, Color color)
    {
        int count = 0;

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                count += picture.GetPixel(x, y) == color ? 1 : 0;
            }
        }

        return count;
    }

    /// <summary>Starts the game and goes into the level, which the pictures are of.</summary>
    private HeadlessGame<SpadeworkGame> Start(ScreenSize screen, bool canTakeScreenshots)
    {
        HeadlessGame<SpadeworkGame> game = HeadlessGame.Start(
            start => new SpadeworkGame(start), canTakeScreenshots: canTakeScreenshots, screenSize: screen, data: files.Data);
        game.EnterFirstLevel();
        return game;
    }

    private Image Draw(ScreenSize screen, string script)
    {
        return SavedPicture.Draw(() =>
        {
            using HeadlessGame<SpadeworkGame> game = Start(screen, canTakeScreenshots: true);
            game.Play(script);
            return game.TakeScreenshot();
        });
    }
}
