using System.Text.Json.Serialization;
using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.TileMaps;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>The contents of <c>level.json</c>.</summary>
internal sealed record LevelFile
{
    public static DataFormat<LevelFile> Format { get; } = new(
        "level", version: 1, "A level and how the view moves in it.", LevelJson.Default.LevelFile);

    [DataValue("The ground.")]
    public required TileMapEntry Map { get; init; }

    [DataValue("How the view follows the character.")]
    public required LevelCameraSettings Camera { get; init; }
}

[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
[JsonSerializable(typeof(LevelFile))]
internal sealed partial class LevelJson : JsonSerializerContext;
