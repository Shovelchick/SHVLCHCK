using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.MixedScene;

/// <summary>The contents of <c>art/scene-art.json</c>, which says where the pictures of the scene are.</summary>
internal sealed record SceneArt
{
    public const string FileName = "art/scene-art.json";

    public static DataFormat<SceneArt> Format { get; } = new(
        "scene-art", version: 1, "The pictures of the MixedScene sample.", SceneJson.Default.SceneArt);

    [DataValue("The picture on every side of the turning crate.", FileExtension = ".png")]
    public required string CratePicture { get; init; }

    [DataValue("The picture that holds all the sprites.", FileExtension = ".png")]
    public required string SpritesPicture { get; init; }

    [DataValue("How many pixels of the sprites picture make one unit in the world.", Minimum = 1, Maximum = 1024)]
    public required float SpritePixelsPerUnit { get; init; }

    [DataValue("Where each sprite is in the sprites picture.")]
    public required SceneSprites Sprites { get; init; }
}

/// <summary>The part of the picture that each sprite uses.</summary>
internal sealed record SceneSprites
{
    [DataValue("The ball in front of the crate.")]
    public required SpriteRegion Ball { get; init; }

    [DataValue("The tree behind the crate.")]
    public required SpriteRegion Tree { get; init; }

    [DataValue("The two see-through ghosts.")]
    public required SpriteRegion Ghost { get; init; }

    [DataValue("The star on a higher layer.")]
    public required SpriteRegion Star { get; init; }

    [DataValue("The arrow that passes through the crate.")]
    public required SpriteRegion Arrow { get; init; }
}

/// <summary>A rectangle in a picture.</summary>
internal sealed record SpriteRegion
{
    [DataValue("How many pixels it is from the left side of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int X { get; init; }

    [DataValue("How many pixels it is from the top of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int Y { get; init; }

    [DataValue("The width in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Width { get; init; }

    [DataValue("The height in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Height { get; init; }

    [JsonIgnore]
    public PixelRegion Pixels => new(X, Y, Width, Height);
}

/// <summary>The code that .NET generates for reading the sample's own data files.</summary>
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(SceneArt))]
internal sealed partial class SceneJson : JsonSerializerContext;
