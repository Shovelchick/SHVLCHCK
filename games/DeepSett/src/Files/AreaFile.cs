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

    [DataValue("What it looks like there, which is a name from 'places' in world/grounds.json, such as 'forest'.")]
    public required string Place { get; init; }

    [DataValue(
        "The tiles of the area. Use only the shapes 'empty', where she can walk, and 'solid', where she cannot. The mark 'start' is where "
            + "she stands at first, and the map needs exactly one. The marks 'rat', 'boar' and 'toad' are where enemies live, and 'honeyguide' "
            + "is where the bird sits. All other marks are names of grounds from world/grounds.json, of things from world/things.json or of "
            + "villagers from look.json. A thing that covers several tiles has its mark on the lower left one, and the others have the mark "
            + "'covered'. A solid tile without a mark is a wall.")]
    public required TileMapEntry Map { get; init; }
}
