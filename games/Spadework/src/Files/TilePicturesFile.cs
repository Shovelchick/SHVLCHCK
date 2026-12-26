using Shvlchck.Core;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>A file in <c>tiles/</c> with its picture, read and checked together.</summary>
/// <param name="Entry">The contents of the file.</param>
/// <param name="Picture">The picture with all pieces.</param>
internal sealed record TilePicturesFile(TilePicturesEntry Entry, Image Picture)
{
    /// <summary>The shapes that only hard ground can have, and loose earth cannot.</summary>
    private static readonly TileShape[] GroundShapes =
        [.. Enum.GetValues<TileShape>().Where(shape => shape is not (TileShape.Empty or TileShape.Ledge))];

    public static DataFormat<TilePicturesEntry> Format { get; } = new(
        "tiles",
        version: 1,
        "Where the pieces of the tiles and decorations are in their picture. The program in the folder art of the game writes this "
            + "file and the picture.",
        SpadeworkJson.Default.TilePicturesEntry);

    /// <summary>Gives the name that a shape has in the file.</summary>
    public static string GetName(TileShape shape)
    {
        string name = shape.ToString();
        return char.ToLowerInvariant(name[0]) + name[1..];
    }

    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file in the data folder.</param>
    /// <exception cref="ShvlchckException">Thrown when the file or the picture has a mistake.</exception>
    public static TilePicturesFile Read(GameData data, string fileName)
    {
        TilePicturesEntry entry = data.Read(fileName, Format);
        Image picture = Image.Load(data, entry.Picture);

        return FindMistake(entry, picture) is string mistake
            ? throw DataMistake.In(fileName, mistake)
            : new TilePicturesFile(entry, picture);
    }

    private static string? FindMistake(TilePicturesEntry entry, Image picture)
    {
        return FindMissingShape("ground", entry.Ground, GroundShapes)
            ?? FindMissingShape("looseEarth", entry.LooseEarth, [TileShape.Solid])
            ?? FindMissingShape("ledge", entry.Ledge, [TileShape.Ledge])
            ?? FindPieceOutsidePicture(entry, picture);
    }

    private static string? FindMissingShape(string materialName, TileMaterialEntry material, IEnumerable<TileShape> shapes)
    {
        string? missing = shapes.Select(GetName).FirstOrDefault(name => !material.Bodies.ContainsKey(name));
        return missing is null ? null : $"The 'bodies' of '{materialName}' need a piece '{missing}'.";
    }

    private static string? FindPieceOutsidePicture(TilePicturesEntry entry, Image picture)
    {
        IEnumerable<TilePieceEntry> pieces =
        [
            .. entry.Ground.GetPieces(),
            .. entry.LooseEarth.GetPieces(),
            .. entry.Ledge.GetPieces(),
            .. entry.Decorations.Values.Select(decoration => decoration.Piece),
        ];

        TilePieceEntry? outside = pieces.FirstOrDefault(piece =>
            piece.X + (piece.Width * piece.Columns) > picture.Width || piece.Y + (piece.Height * piece.Rows) > picture.Height);

        return outside is null
            ? null
            : $"The piece at x {outside.X} and y {outside.Y} reaches beyond the picture, which has {picture.Width} x {picture.Height} pixels.";
    }
}

/// <summary>The contents of a file in <c>tiles/</c>.</summary>
internal sealed record TilePicturesEntry
{
    [DataValue("The picture with all pieces.", FileExtension = ".png")]
    public required string Picture { get; init; }

    [DataValue("How many pixels a tile is wide and high.", Minimum = 4, Maximum = 256)]
    public required int PixelsPerTile { get; init; }

    [DataValue("Hard ground, which can have every shape.")]
    public required TileMaterialEntry Ground { get; init; }

    [DataValue("Loose earth, which a shovel can dig. It is always a whole tile.")]
    public required TileMaterialEntry LooseEarth { get; init; }

    [DataValue("Ledges, which hold only what comes from above.")]
    public required TileMaterialEntry Ledge { get; init; }

    [DataValue("Plants and other things that only look nice, by name.")]
    public required IReadOnlyDictionary<string, DecorationEntry> Decorations { get; init; }
}

/// <summary>The pieces of one kind of ground. What is left out has nothing to show there.</summary>
internal sealed record TileMaterialEntry
{
    [DataValue("The whole tile, by its shape.")]
    public required IReadOnlyDictionary<string, TilePieceEntry> Bodies { get; init; }

    [DataValue("The upper edge, by the shape of the tile. It can reach into the tile below, and into the air.")]
    public required IReadOnlyDictionary<string, TilePieceEntry> Tops { get; init; }

    [DataValue("The lower edge, by the shape of the tile.")]
    public required IReadOnlyDictionary<string, TilePieceEntry> Bottoms { get; init; }

    [DataValue("The wall at the left side.")]
    public TilePieceEntry? Left { get; init; }

    [DataValue("The wall at the right side.")]
    public TilePieceEntry? Right { get; init; }

    [DataValue("What hangs over the edge where the upper edge ends at the left wall.")]
    public TilePieceEntry? TopLeftEnd { get; init; }

    [DataValue("What hangs over the edge where the upper edge ends at the right wall.")]
    public TilePieceEntry? TopRightEnd { get; init; }

    [DataValue("The corner of a tile whose neighbors above and to the left go on, but not the one between them.")]
    public TilePieceEntry? UpperLeftCorner { get; init; }

    [DataValue("The same at the upper right.")]
    public TilePieceEntry? UpperRightCorner { get; init; }

    [DataValue("The same at the lower left.")]
    public TilePieceEntry? LowerLeftCorner { get; init; }

    [DataValue("The same at the lower right.")]
    public TilePieceEntry? LowerRightCorner { get; init; }

    public IEnumerable<TilePieceEntry> GetPieces()
    {
        IEnumerable<TilePieceEntry?> edges =
            [Left, Right, TopLeftEnd, TopRightEnd, UpperLeftCorner, UpperRightCorner, LowerLeftCorner, LowerRightCorner];
        return [.. Bodies.Values, .. Tops.Values, .. Bottoms.Values, .. edges.OfType<TilePieceEntry>()];
    }
}

/// <summary>A part of the picture, and where it belongs on a tile. All numbers are pixels.</summary>
internal sealed record TilePieceEntry
{
    [DataValue("How far it is from the left side of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int X { get; init; }

    [DataValue("How far it is from the top of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int Y { get; init; }

    [DataValue("The width of one version.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Width { get; init; }

    [DataValue("The height of one version.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Height { get; init; }

    [DataValue("How far its left side is to the right of the left side of the tile. Below 0 it begins before the tile.")]
    public required int Left { get; init; }

    [DataValue("How far its upper side is above the lower side of the tile.")]
    public required int Top { get; init; }

    [DataValue(
        "How many versions stand side by side in the picture. Tiles that stand side by side show one after the other.",
        Minimum = 1,
        Maximum = 64)]
    public required int Columns { get; init; }

    [DataValue(
        "How many versions stand above each other in the picture. Tiles that stand above each other show one after the other.",
        Minimum = 1,
        Maximum = 64)]
    public required int Rows { get; init; }
}

/// <summary>A plant or another thing that only looks nice.</summary>
internal sealed record DecorationEntry
{
    [DataValue("Whether it hangs from a ceiling. Otherwise it stands on the ground.")]
    public required bool Hangs { get; init; }

    [DataValue("How many tiles of flat ground or ceiling it needs side by side.", Minimum = 1, Maximum = 8)]
    public required int TilesWide { get; init; }

    [DataValue("How many tiles of air it needs.", Minimum = 1, Maximum = 8)]
    public required int TilesHigh { get; init; }

    [DataValue("The part of the picture. Its place counts from the first tile of the ground or ceiling.")]
    public required TilePieceEntry Piece { get; init; }
}
