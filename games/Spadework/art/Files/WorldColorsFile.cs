using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Art.Files;

/// <summary>The contents of <c>colors.json</c> of the world. The hero has a file of her own.</summary>
internal sealed record WorldColorsFile
{
    public const string FileName = "colors.json";

    public static DataFormat<WorldColorsFile> Format { get; } = new(
        "world-colors", version: 1, "The colors of the tiles, the decorations and the background.", ArtJson.Default.WorldColorsFile);

    [DataValue("Where the light comes from. For the world, 'x' is how far it comes from the right, and below 0 from the left.")]
    public required LightDirection Light { get; init; }

    [DataValue(
        "The colors of each material, by its name. 'light' is where the light falls, 'dark' is the shadow, and 'line' is the thin line "
            + "at an edge. The names 'earth', 'stone', 'grass', 'looseEarth', 'pebble', 'plank' and 'iron' belong to the tiles. The other "
            + "files name the rest.")]
    public required IReadOnlyDictionary<string, MaterialColors> Materials { get; init; }
}
