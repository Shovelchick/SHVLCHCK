namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>All tiles of a map that have one of some marks, for looking up single ones quickly.</summary>
internal sealed class MarkedTiles
{
    /// <summary>The first number is the column and the second one the row.</summary>
    private readonly bool[,] isMarked;

    /// <param name="map">The map.</param>
    /// <param name="marks">The names of the marks.</param>
    public MarkedTiles(TileMap map, params IReadOnlyCollection<string> marks)
    {
        isMarked = new bool[map.Columns, map.Rows];

        foreach (TileMark tile in map.Marks.Where(tile => marks.Contains(tile.Name)))
        {
            isMarked[tile.Column, tile.Row] = true;
        }
    }

    /// <summary>Says whether a tile has one of the marks. A tile outside the map has none.</summary>
    public bool Contains(int column, int row)
    {
        return column >= 0 && column < isMarked.GetLength(0) && row >= 0 && row < isMarked.GetLength(1) && isMarked[column, row];
    }
}
