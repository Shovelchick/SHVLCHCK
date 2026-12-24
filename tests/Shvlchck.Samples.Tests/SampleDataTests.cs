using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.ManySprites;
using Shvlchck.Games.MixedScene;
using Shvlchck.Games.Window;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

/// <summary>Checks that the samples find and read their data the way a game does.</summary>
public sealed class SampleDataTests
{
    [Fact]
    public void TheSavedSchemaOfTheSceneIsCurrent()
    {
        SavedSchema.AssertAreCurrent((SceneArt.Format.CreateSchema(), "games/MixedScene/src/schemas/scene-art.schema.json"));
    }

    [Fact]
    public void EachSampleStartsFromItsOwnGameFile()
    {
        using GameData manySprites = GameData.Open(typeof(ManySpritesGame).Assembly);
        using GameData mixedScene = GameData.Open(typeof(MixedSceneGame).Assembly);

        Assert.Equal("many-sprites-sample", manySprites.ReadGameFile().Id);
        Assert.Equal("mixed-scene-sample", mixedScene.ReadGameFile().Id);
    }

    /// <summary>Without a window nothing opens, but the action must exist and the program must go on.</summary>
    [Fact]
    public void EachSampleHasAKeyForItsLicenses()
    {
        AssertHasLicensesKey(HeadlessGame.Start(_ => new ColorCycleGame()));
        AssertHasLicensesKey(HeadlessGame.Start(start => new ManySpritesGame(start, spriteCount: 10)));
        AssertHasLicensesKey(HeadlessGame.Start(start => new MixedSceneGame(start.Data, CameraView.Flat)));
    }

    [Fact]
    public void ThePartsOfTheScenePictureAreRead()
    {
        using GameData data = GameData.Open(typeof(MixedSceneGame).Assembly);
        SceneArt art = data.Read(SceneArt.FileName, SceneArt.Format);

        Assert.Equal(64f, art.SpritePixelsPerUnit);
        Assert.Equal(new SpriteRegion { X = 0, Y = 128, Width = 384, Height = 64 }, art.Sprites.Arrow);
    }

    private static void AssertHasLicensesKey<TGame>(HeadlessGame<TGame> startedGame)
        where TGame : Game
    {
        using HeadlessGame<TGame> game = startedGame;
        game.Play("press show-licenses\nwait 1 step");
        Assert.Equal(3, game.StepCount);
    }
}
