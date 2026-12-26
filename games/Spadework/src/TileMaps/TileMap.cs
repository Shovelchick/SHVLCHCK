namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>A grid of tiles. Row 0 is the lowest one, because Y points up in the world.</summary>
/// <remarks>
/// Beside the map everything is solid, so nothing leaves it to the left or the right. Above and below it everything is empty.
/// </remarks>
internal sealed class TileMap
{
    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly TileShape[,] shapes;

    /// <param name="shapes">The tiles. The first number is the column, and the second one the row from the bottom.</param>
    /// <param name="marks">The tiles that have a name, in reading order.</param>
    public TileMap(TileShape[,] shapes, IReadOnlyList<TileMark> marks)
    {
        this.shapes = shapes;
        Marks = marks;
    }

    /// <summary>Makes a map that can change without changing this one.</summary>
    public TileMap Copy()
    {
        return new TileMap((TileShape[,])shapes.Clone(), Marks);
    }

    public int Columns => shapes.GetLength(0);

    public int Rows => shapes.GetLength(1);

    public IReadOnlyList<TileMark> Marks { get; }

    public TileShape GetShape(int column, int row)
    {
        if (column < 0 || column >= Columns)
        {
            return TileShape.Solid;
        }

        return row >= 0 && row < Rows ? shapes[column, row] : TileShape.Empty;
    }

    /// <summary>Takes a tile away, so that nothing is there. Every box in the map notices it in its next move.</summary>
    /// <remarks>Only taking away is possible, because a new tile could be where a box is.</remarks>
    /// <param name="column">The column of the tile, which must be in the map.</param>
    /// <param name="row">The row of the tile, which must be in the map.</param>
    public void Clear(int column, int row)
    {
        shapes[column, row] = TileShape.Empty;
    }
}
