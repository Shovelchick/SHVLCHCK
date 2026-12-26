using System.Text;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Writes the file that tells the game where each piece is in the picture with the tiles.</summary>
internal static class TileText
{
    public static string Write(TileSheet sheet)
    {
        StringBuilder text = new();
        text.Append("{\n");
        text.Append("  \"$schema\": \"../../schemas/tiles.schema.json\",\n");
        text.Append("  \"formatVersion\": 1,\n");
        text.Append("  \"picture\": \"art/tiles.png\",\n");
        text.Append($"  \"pixelsPerTile\": {GroundShape.TileSize},\n");

        foreach ((string name, TileMaterialPieces pieces) in sheet.Materials)
        {
            text.Append($"  \"{name}\": {{\n");
            text.Append($"    \"bodies\": {WritePieces(pieces.Bodies)},\n");
            text.Append($"    \"tops\": {WritePieces(pieces.Tops)},\n");
            text.Append($"    \"bottoms\": {WritePieces(pieces.Bottoms)}");
            text.Append(string.Concat(pieces.Edges.Select(edge => $",\n    \"{edge.Key}\": {WritePiece(edge.Value)}")));
            text.Append("\n  },\n");
        }

        text.Append("  \"decorations\": {\n");
        text.AppendJoin(",\n", sheet.Decorations.OrderBy(pair => pair.Key, StringComparer.Ordinal).Select(pair => WriteDecoration(sheet, pair.Key, pair.Value)));
        text.Append("\n  }\n}\n");
        return text.ToString();
    }

    private static string WriteDecoration(TileSheet sheet, string name, TilePiece piece)
    {
        Files.DecorationArt art = sheet.DecorationArt[name];
        return $"    \"{name}\": {{\n"
            + $"      \"hangs\": {(art.Hangs ? "true" : "false")},\n"
            + $"      \"tilesWide\": {art.TilesWide},\n"
            + $"      \"tilesHigh\": {art.TilesHigh},\n"
            + $"      \"piece\": {WritePiece(piece)}\n"
            + "    }";
    }

    private static string WritePieces(IReadOnlyDictionary<string, TilePiece> pieces)
    {
        if (pieces.Count == 0)
        {
            return "{}";
        }

        return $"{{\n{string.Join(",\n", pieces.Select(pair => $"      \"{pair.Key}\": {WritePiece(pair.Value)}"))}\n    }}";
    }

    private static string WritePiece(TilePiece piece)
    {
        return $"{{ \"x\": {piece.X}, \"y\": {piece.Y}, \"width\": {piece.Width}, \"height\": {piece.Height}, "
            + $"\"left\": {piece.Left}, \"top\": {piece.Top}, \"columns\": {piece.Columns}, \"rows\": {piece.Rows} }}";
    }
}
