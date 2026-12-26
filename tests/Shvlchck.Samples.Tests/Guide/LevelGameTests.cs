using System.Numerics;
using System.Text.Json.Nodes;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;
using Shvlchck.TileMaps;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Plays the examples of the guide for 2D levels.</summary>
[Collection(SavedPicture.CollectionName)]
public sealed class LevelGameTests
{
    [Fact]
    public void TheCharacterStandsWalksAndJumps()
    {
        using GuideGameData folder = new("level-game");
        using HeadlessGame<LevelGame> game = Start(folder);

        game.Play("wait 30 steps");
        AssertState(game, x: 3.5f, y: 2f, "stand");
        game.Play("hold move-right for 30 steps");
        AssertState(game, x: 6.5f, y: 2f, "walk");
        game.Play("press start\nwait 10 steps");
        Assert.Contains("\"jump\"", game.GetState().ToJson());
        game.Play("wait 60 steps");
        AssertState(game, x: 6.5f, y: 2f, "stand");
    }

    /// <summary>The way leads up and down a hill, to a wall.</summary>
    [Fact]
    public void SheWalksOverTheHillToTheWall()
    {
        using GuideGameData folder = new("level-game");
        using HeadlessGame<LevelGame> game = Start(folder);

        game.Play("hold move-right for 240 steps");

        AssertState(game, x: 21.7f, y: 2f, "stand");
    }

    [Fact]
    public void SheJumpsOntoTheLedge()
    {
        using GuideGameData folder = new("level-game");
        using HeadlessGame<LevelGame> game = Start(folder);

        game.Play("hold move-right for 80 steps\nhold move-right and start for 45 steps\nwait 60 steps");

        AssertState(game, x: 16f, y: 5f, "stand");
    }

    [Fact]
    public void TheLevelLooksLikeTheSavedPicture()
    {
        Image picture = SavedPicture.Draw(() =>
        {
            using GuideGameData folder = new("level-game");
            using HeadlessGame<LevelGame> game = Start(folder, canTakeScreenshots: true);
            game.Play("hold move-right for 57 steps");
            return game.TakeScreenshot();
        });

        SavedPicture.AssertLooksLike("Level.png", picture);
    }

    [Fact]
    public void ThePictureOfTheWalkerIsSaved()
    {
        using GuideGameData folder = new("level-game");

        Assert.Null(PictureComparison.DescribeDifference(Image.Load(folder.Data, "art/walker.png"), WalkerArt.Draw()));
    }

    [Fact]
    public void SeenFromAboveNobodyFallsAndWallsLeadAlong()
    {
        TileMap map = new(new TileShape[5, 4]);
        TopDownWalk walk = new(map, start: new Vector2(2.5f, 1f));

        walk.Walk(Vector2.Zero);
        Assert.Equal(new Vector2(2.5f, 1f), walk.Walker.BottomCenter);

        for (int step = 0; step < 30; step++)
        {
            walk.Walk(new Vector2(-0.125f, 0.0625f));
        }

        Assert.Equal(0.3f, walk.Walker.BottomCenter.X, TileBox.SmallestMove);
        Assert.Equal(2.875f, walk.Walker.BottomCenter.Y);
    }

    private static HeadlessGame<LevelGame> Start(GuideGameData folder, bool canTakeScreenshots = false)
    {
        return HeadlessGame.Start(
            start => new LevelGame(start),
            canTakeScreenshots: canTakeScreenshots,
            screenSize: new ScreenSize(640, 360),
            data: folder.Data);
    }

    private static void AssertState(HeadlessGame<LevelGame> game, float x, float y, string animation)
    {
        JsonNode state = JsonNode.Parse(game.GetState().ToJson())!;
        Assert.Equal(x, (float)state["x"]!, 0.05f);
        Assert.Equal(y, (float)state["y"]!, 0.01f);
        Assert.Equal(animation, (string?)state["animation"]);
    }
}
