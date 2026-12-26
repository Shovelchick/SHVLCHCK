using System.Text;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Writes the files that tell the game where each ground and each thing is in its picture.</summary>
internal static class WorldText
{
    private const int PixelsPerTile = 2 * QuarterEdge.Size;

    public static string Write(GroundSheet sheet)
    {
        StringBuilder text = Begin("grounds");
        text.Append($"  \"patternTiles\": {GroundsFile.PatternSize / PixelsPerTile},\n");
        text.Append($"  \"groundTiles\": {GroundsFile.GroundSize / PixelsPerTile},\n");
        text.Append("  \"places\": {\n");
        text.AppendJoin(",\n", sheet.Places.Select(place => WritePlace(place.Key, place.Value)));
        return text.Append("\n  }\n}\n").ToString();
    }

    public static string Write(ThingSheet sheet)
    {
        StringBuilder text = Begin("things");
        text.Append("  \"things\": {\n");
        text.AppendJoin(",\n", sheet.Art.Keys.Order(StringComparer.Ordinal).Select(name => WriteThing(name, sheet.Art[name], sheet.Places[name])));
        return text.Append("\n  }\n}\n").ToString();
    }

    private static StringBuilder Begin(string name)
    {
        return new StringBuilder()
            .Append("{\n")
            .Append($"  \"$schema\": \"../../schemas/{name}.schema.json\",\n")
            .Append("  \"formatVersion\": 1,\n")
            .Append($"  \"picture\": \"art/{name}.png\",\n")
            .Append($"  \"pixelsPerTile\": {PixelsPerTile},\n");
    }

    private static string WritePlace(string name, PlacePieces pieces)
    {
        IEnumerable<string> marks = pieces.Marks.Select(mark =>
            $"        \"{mark.Key}\": {{ \"x\": {mark.Value.Place.X}, \"y\": {mark.Value.Place.Y}, \"pictures\": {mark.Value.Pictures} }}");
        return $"    \"{name}\": {{\n"
            + $"      \"ground\": {WriteSheetPlace(pieces.Ground)},\n"
            + $"      \"marks\": {{\n{string.Join(",\n", marks)}\n      }},\n"
            + $"      \"wallTop\": {WriteSheetPlace(pieces.WallTop)},\n"
            + $"      \"wallFront\": {WriteSheetPlace(pieces.WallFront)}\n"
            + "    }";
    }

    private static string WriteThing(string name, ThingArt art, SheetPlace place)
    {
        return $"    \"{name}\": {{ \"x\": {place.X}, \"y\": {place.Y}, \"width\": {art.Width}, \"height\": {art.Height}, \"below\": {art.Below}, "
            + $"\"tilesWide\": {art.TilesWide}, \"tilesDeep\": {art.TilesDeep}, \"isFlat\": {(art.IsFlat ? "true" : "false")} }}";
    }

    private static string WriteSheetPlace(SheetPlace place)
    {
        return $"{{ \"x\": {place.X}, \"y\": {place.Y} }}";
    }
}
