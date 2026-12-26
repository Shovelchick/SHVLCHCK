using Shvlchck.Core;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of a file in <c>areas/</c>.</summary>
internal sealed record AreaFile
{
    /// <summary>The name of the property with the map, for finding the place of a mistake.</summary>
    public const string MapPath = "map";

    public static DataFormat<AreaFile> Format { get; } = new(
        "area", version: 1, "One area that the hero walks through, seen from above.", DeepSettJson.Default.AreaFile);

    [DataValue("The name of the area.")]
    public required string Name { get; init; }

    [DataValue(
        "The tiles of the area. Use only the shapes 'empty', where she can walk, and 'solid', where she cannot. The mark 'start' is where "
            + "she stands at first, and the map needs exactly one. The marks 'rat', 'boar' and 'toad' are where enemies live. All other marks are names from 'grounds' or 'things' in look.json. A "
            + "solid tile without a mark is a wall.")]
    public required TileMapEntry Map { get; init; }
}
