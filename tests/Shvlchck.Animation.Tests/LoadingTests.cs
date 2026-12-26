using System.Numerics;
using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Animation.Tests;

/// <summary>Reads animations from files, as a game does.</summary>
public sealed class LoadingTests : IDisposable
{
    private const string FileName = "animations/chick.json";

    /// <summary>Two rows of three frames, and an animation that shows the last one of them.</summary>
    private const string Chick = """
        {
          "formatVersion": 1,
          "picture": "art/chick.png",
          "pixelsPerUnit": 8,
          "frame": { "width": 8, "height": 4, "originX": 2, "originY": 4 },
          "animations": {
            "stand": { "framesPerSecond": 10, "repeats": true, "moments": [], "cells": [0] },
            "peck": { "framesPerSecond": 10, "repeats": false, "moments": [{ "name": "hit", "frame": 1 }], "cells": [4, 5] }
          }
        }
        """;

    private readonly TemporaryFolder folder = new();

    public LoadingTests()
    {
        Directory.CreateDirectory(folder.PathTo("animations"));
        Directory.CreateDirectory(folder.PathTo("art"));
        new Image(24, 8).SavePng(folder.PathTo("art", "chick.png"));
    }

    public void Dispose()
    {
        folder.Dispose();
    }

    [Fact]
    public void AFileAndItsPictureBecomeAnimations()
    {
        AnimationSheet sheet = Load(Chick, "stand", "peck");

        Assert.Equal(["peck", "stand"], sheet.Names);
        Assert.Equal(5, sheet["peck"].GetCell(1));
        Assert.Equal(["hit"], sheet["peck"].GetMoments(1));
        Assert.Empty(sheet["peck"].GetMoments(0));
        Assert.True(sheet.Contains("stand"));
        Assert.False(sheet.Contains("fly"));
    }

    /// <summary>A game can make a copy of the picture in another color, such as a white one for somebody who is hit.</summary>
    [Fact]
    public void AGameCanReadThePicture()
    {
        AnimationSheet sheet = Load(Chick);
        FrameEntry frame = sheet.Entry.Frame;

        Assert.Equal((0, 0), (sheet.Picture.Width % frame.Width, sheet.Picture.Height % frame.Height));
        Assert.Equal(6, sheet.Picture.Width / frame.Width * (sheet.Picture.Height / frame.Height));
    }

    [Fact]
    public void AMissingAnimationIsNamedWithAllThatTheGameNeeds()
    {
        AssertMistake(Chick, "The game needs an animation 'fly'. It needs all of these: stand, fly.");
    }

    [Fact]
    public void AMistakeNamesTheFileAndTheAnimation()
    {
        AssertMistake(
            Chick.Replace("[4, 5]", "[4, 6]", StringComparison.Ordinal),
            "The animation 'peck': The picture has no cell 6. Its cells are 0 to 5.",
            "stand");
    }

    [Fact]
    public void AWrongNameInCodeListsTheRightOnes()
    {
        AnimationSheet sheet = Load(Chick);

        Assert.Contains("The animations are peck, stand.", Assert.Throws<ArgumentException>(() => sheet["fly"]).Message);
        Assert.Throws<ArgumentOutOfRangeException>(() => sheet["peck"].GetCell(2));
    }

    /// <summary>The point between the feet stays at the place, also when the sprite is mirrored or larger.</summary>
    [Theory]
    [InlineData(false, 1f, 0.25f, 0.25f)]
    [InlineData(true, 1f, -0.25f, 0.25f)]
    [InlineData(true, 2f, -0.5f, 0.5f)]
    public void ASpriteStandsOnItsPlace(bool isMirrored, float scale, float centerX, float centerY)
    {
        using GraphicsDevice graphics = GraphicsDevice.CreateWithoutCard();
        using AnimationPicture picture = new(Load(Chick), graphics);
        Vector2 feet = new(10f, 20f);

        Sprite sprite = picture.CreateSprite(cell: 5, feet, isMirrored, scale);

        Assert.Equal(new Vector3(feet + new Vector2(centerX, centerY), 0f), sprite.Position);
        Assert.Equal(new Vector2(isMirrored ? -scale : scale, 0.5f * scale), sprite.Size);
        Assert.Equal(new PixelRegion(16, 4, 8, 4), sprite.Region);
    }

    /// <summary>When a record of the file changes, this fails and says how to save its schema again.</summary>
    [Fact]
    public void TheSavedSchemaIsCurrent()
    {
        SavedSchema.AssertAreCurrent((AnimationSheet.Format.CreateSchema(), "schemas/animations.schema.json"));
    }

    private void AssertMistake(string json, string expected, params string[] neededNames)
    {
        string[] names = neededNames.Length > 0 ? neededNames : ["stand", "fly"];
        ShvlchckException error = Assert.Throws<ShvlchckException>(() => Load(json, names));

        Assert.Equal($"SHV9001: {FileName}: {expected}", error.Message);
    }

    private AnimationSheet Load(string json, params string[] neededNames)
    {
        File.WriteAllText(folder.PathTo("animations", "chick.json"), json);
        using GameData data = GameData.OpenFolder(folder.FullPath);
        return AnimationSheet.Load(data, FileName, neededNames);
    }
}
