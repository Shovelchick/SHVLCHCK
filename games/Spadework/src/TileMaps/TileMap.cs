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
}
