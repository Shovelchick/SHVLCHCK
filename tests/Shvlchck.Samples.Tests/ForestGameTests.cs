using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Samples.Tests.Guide;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

/// <summary>Draws the guide's example of light, shadows and standing sprites, and compares it with pictures that a person has checked.</summary>
[Collection(SavedPicture.CollectionName)]
public sealed class ForestGameTests
{
    [Theory]
    [InlineData(CameraView.Flat)]
    [InlineData(CameraView.Perspective)]
    public void TheClearingLooksLikeTheSavedPicture(CameraView view)
    {
        SavedPicture.AssertLooksLike($"Forest-{view}.png", SavedPicture.Draw(() => DrawClearing(view)));
    }

    [Fact]
    public void ALevelPictureIsFreedWhenTheNextOneStarts()
    {
        SavedPicture.Draw(() =>
        {
            using GameData data = OpenSpritesData();
            using HeadlessGame<LevelGame> game = HeadlessGame.Start(
                start => new LevelGame(start), canTakeScreenshots: true, data: data);
            LevelBackground background = game.Game.Background!;

            background.Show("art/sprites.png");
            Texture first = background.Picture!;
            background.Show("art/crate.png");

            game.Game.Shown = first;
            Assert.Throws<ObjectDisposedException>(game.TakeScreenshot);
            game.Game.Shown = background.Picture;
            return game.TakeScreenshot();
        });
    }

    private static Image DrawClearing(CameraView view)
    {
        using GameData data = OpenSpritesData();
        using HeadlessGame<ForestGame> game = HeadlessGame.Start(
            start => new ForestGame(start), canTakeScreenshots: true, screenSize: new ScreenSize(960, 540), data: data);
        game.Game.Camera.View = view;
        game.Play("wait 10 steps");
        return game.TakeScreenshot();
    }

    /// <summary>The Starter game has no picture of a tree, so this uses the pictures of MixedScene.</summary>
    private static GameData OpenSpritesData()
    {
        return GameData.OpenFolder(Path.Combine(SavedSchema.FindRepository(), "games/MixedScene/src/data"));
    }

    /// <summary>Shows one texture, which may have been freed.</summary>
    private sealed class LevelGame(GameStart start) : Game
    {
        public LevelBackground? Background { get; private set; }

        public Texture? Shown { get; set; }

        protected override void Load(GameDevices devices)
        {
            Background = new LevelBackground(start.Data, devices.Graphics);
        }

        protected override void Update(StepTime time, InputState input)
        {
        }

        protected override void Draw(Frame frame)
        {
            if (Shown is not null)
            {
                frame.Draw(new Sprite(new SpriteSheet(Shown, pixelsPerUnit: 100f)));
            }
        }
    }
}
