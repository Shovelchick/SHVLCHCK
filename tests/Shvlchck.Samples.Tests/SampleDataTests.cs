using Shvlchck.Core;
using Shvlchck.Samples.ManySprites;
using Shvlchck.Samples.MixedScene;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Samples.Tests;

/// <summary>Checks that the samples find and read their data the way a game does.</summary>
public sealed class SampleDataTests
{
    [Fact]
    public void TheSavedSchemaOfTheSceneIsCurrent()
    {
        SavedSchema.AssertIsCurrent(SceneArt.Format.CreateSchema(), "samples/MixedScene/schemas/scene-art.schema.json");
    }

    [Fact]
    public void EachSampleStartsFromItsOwnGameFile()
    {
        using GameData manySprites = GameData.Open(typeof(ManySpritesGame).Assembly);
        using GameData mixedScene = GameData.Open(typeof(MixedSceneGame).Assembly);

        Assert.Equal("many-sprites-sample", manySprites.ReadGameFile().Id);
        Assert.Equal("mixed-scene-sample", mixedScene.ReadGameFile().Id);
    }

    [Fact]
    public void ThePartsOfTheScenePictureAreRead()
    {
        using GameData data = GameData.Open(typeof(MixedSceneGame).Assembly);
        SceneArt art = data.Read(SceneArt.FileName, SceneArt.Format);

        Assert.Equal(64f, art.SpritePixelsPerUnit);
        Assert.Equal(new SpriteRegion { X = 0, Y = 128, Width = 384, Height = 64 }, art.Sprites.Arrow);
    }
}
