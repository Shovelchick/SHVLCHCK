using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The pieces of one kind of ground, sorted so that the one for a shape is found quickly.</summary>
internal sealed class TileMaterialPieces
{
    private static readonly TileShape[] Shapes = Enum.GetValues<TileShape>();

    private readonly TilePieceEntry?[] bodies;
    private readonly TilePieceEntry?[] tops;
    private readonly TilePieceEntry?[] bottoms;

    public TileMaterialPieces(TileMaterialEntry entry)
    {
        Entry = entry;
        bodies = SortByShape(entry.Bodies);
        tops = SortByShape(entry.Tops);
        bottoms = SortByShape(entry.Bottoms);
    }

    /// <summary>Gets the walls and corners.</summary>
    public TileMaterialEntry Entry { get; }

    public TilePieceEntry? GetBody(TileShape shape)
    {
        return bodies[(int)shape];
    }

    public TilePieceEntry? GetTop(TileShape shape)
    {
        return tops[(int)shape];
    }

    public TilePieceEntry? GetBottom(TileShape shape)
    {
        return bottoms[(int)shape];
    }

    private static TilePieceEntry?[] SortByShape(IReadOnlyDictionary<string, TilePieceEntry> pieces)
    {
        return [.. Shapes.Select(shape => pieces.GetValueOrDefault(TilePicturesFile.GetName(shape)))];
    }
}
