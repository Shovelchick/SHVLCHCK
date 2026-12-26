using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Draws the pixel art example of the guide in windows of several sizes.</summary>
[Collection(SavedPicture.CollectionName)]
public sealed class PixelArtGameTests
{
    /// <summary>
    /// In a window of 640 by 360 every pixel of the art is 2 pixels wide, and in one of 1000 by 600 it is 3. The last one has room
    /// for only 1, and odd sizes.
    /// </summary>
    [Theory]
    [InlineData(640, 360)]
    [InlineData(1000, 600)]
    [InlineData(333, 251)]
    public void TheWallLooksLikeTheSavedPicture(int width, int height)
    {
        Image picture = SavedPicture.Draw(() =>
        {
            using GuideGameData folder = new("pixel-art-game");
            using HeadlessGame<PixelArtGame> game = HeadlessGame.Start(
                start => new PixelArtGame(start),
                canTakeScreenshots: true,
                screenSize: new ScreenSize(width, height),
                data: folder.Data);
            game.Play("hold move-right for 50 steps");
            return game.TakeScreenshot();
        });

        SavedPicture.AssertLooksLike($"PixelArt-{width}x{height}.png", picture);
    }
}
