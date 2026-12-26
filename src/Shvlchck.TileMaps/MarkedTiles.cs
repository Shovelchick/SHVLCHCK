namespace Shvlchck.TileMaps;

/// <summary>All tiles of a map that have one of some marks, for looking up single ones quickly while the game runs.</summary>
public sealed class MarkedTiles
{
    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly bool[,] isMarked;

    /// <summary>Finds the tiles.</summary>
    /// <param name="map">The map.</param>
    /// <param name="marks">The names of the marks.</param>
    public MarkedTiles(TileMap map, params IReadOnlyCollection<string> marks)
    {
        ArgumentNullException.ThrowIfNull(map);
        ArgumentNullException.ThrowIfNull(marks);
        isMarked = new bool[map.Columns, map.Rows];

        foreach (TileMark tile in map.Marks.Where(tile => marks.Contains(tile.Name)))
        {
            isMarked[tile.Column, tile.Row] = true;
        }
    }

    /// <summary>Says whether a tile has one of the marks. A tile outside the map has none.</summary>
    /// <param name="column">The column, counted from 0 at the left.</param>
    /// <param name="row">The row, counted from 0 at the bottom.</param>
    /// <returns>Whether it has.</returns>
    public bool Contains(int column, int row)
    {
        return column >= 0 && column < isMarked.GetLength(0) && row >= 0 && row < isMarked.GetLength(1) && isMarked[column, row];
    }
}
