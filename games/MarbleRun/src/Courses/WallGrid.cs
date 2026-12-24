using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>The walls of a course, cut into pieces that are one tile long.</summary>
/// <remarks>A piece is named by its line and by the tile beside it, counted like the tiles.</remarks>
internal sealed class WallGrid
{
    private readonly TileGrid tiles;

    /// <summary>The pieces that go from left to right. The key is the tile whose far side the piece stands on.</summary>
    private readonly Dictionary<(int Column, int Row), WallPiece> acrossPieces = [];

    /// <summary>The pieces that go from far to near. The key is the tile whose left side the piece stands on.</summary>
    private readonly Dictionary<(int Column, int Row), WallPiece> alongPieces = [];

    private WallGrid(TileGrid tiles)
    {
        this.tiles = tiles;
    }

    public static WallGrid Read(CourseFile course, TileGrid tiles, string fileName)
    {
        if (course.Walls.Count > 0 && course.WallThickness >= course.TileSize)
        {
            throw DataMistake.In(
                fileName,
                $"The walls are {course.WallThickness} thick, but a tile has a size of only {course.TileSize}. "
                    + "Make 'wallThickness' smaller than 'tileSize'.");
        }

        WallGrid walls = new(tiles);

        for (int index = 0; index < course.Walls.Count; index++)
        {
            walls.Add(course.Walls[index], $"Wall {index}", fileName);
        }

        return walls;
    }

    /// <summary>Tells whether a wall stands on this line between two columns, or ends there.</summary>
    public bool UsesColumnLine(int column)
    {
        return alongPieces.Keys.Any(piece => piece.Column == column)
            || acrossPieces.Keys.Any(piece => IsEnd(acrossPieces, piece, column - piece.Column, columnStep: 1, rowStep: 0));
    }

    /// <summary>Tells whether a wall stands on this line between two rows, or ends there.</summary>
    public bool UsesRowLine(int row)
    {
        return acrossPieces.Keys.Any(piece => piece.Row == row)
            || alongPieces.Keys.Any(piece => IsEnd(alongPieces, piece, row - piece.Row, columnStep: 0, rowStep: 1));
    }

    /// <summary>Finds how high the wall is at a place beside a corner of the tiles, where walls can meet and end.</summary>
    /// <param name="cornerColumn">The column of the corner.</param>
    /// <param name="cornerRow">The row of the corner.</param>
    /// <param name="tileColumn">The column of the tile that the place belongs to.</param>
    /// <param name="tileRow">The row of the tile that the place belongs to.</param>
    /// <param name="across">Where the place is on this tile, from 0 at the left to 1 at the right.</param>
    /// <param name="along">Where the place is on this tile, from 0 at the far side to 1 at the near side.</param>
    /// <returns>The height, or null when no wall reaches this corner.</returns>
    public float? FindHeightAtCorner(int cornerColumn, int cornerRow, int tileColumn, int tileRow, float across, float along)
    {
        float? acrossHeight = FindHeightAcross(tileColumn, cornerRow, across);
        float? alongHeight = FindHeightAlong(cornerColumn, tileRow, along);

        // A wall that goes straight on keeps its slope. Where walls meet or end, the corner is flat.
        return (acrossHeight, alongHeight) switch
        {
            (float height, null) => height,
            (null, float height) => height,
            _ => FindHighestAtCorner(cornerColumn, cornerRow),
        };
    }

    /// <summary>Finds how high a wall from left to right is.</summary>
    /// <param name="column">The column of the tiles beside the wall.</param>
    /// <param name="rowLine">The line between two rows on which it stands.</param>
    /// <param name="across">Where the place is, from 0 at the left end of the piece to 1 at the right end.</param>
    /// <returns>The height, or null when there is no wall.</returns>
    public float? FindHeightAcross(int column, int rowLine, float across)
    {
        return acrossPieces.TryGetValue((column, rowLine), out WallPiece piece) ? piece.GetHeight(across) : null;
    }

    /// <summary>Finds how high a wall from far to near is.</summary>
    /// <param name="columnLine">The line between two columns on which it stands.</param>
    /// <param name="row">The row of the tiles beside the wall.</param>
    /// <param name="along">Where the place is, from 0 at the far end of the piece to 1 at the near end.</param>
    /// <returns>The height, or null when there is no wall.</returns>
    public float? FindHeightAlong(int columnLine, int row, float along)
    {
        return alongPieces.TryGetValue((columnLine, row), out WallPiece piece) ? piece.GetHeight(along) : null;
    }

    /// <summary>Tells whether a line goes through one end of a piece where the wall does not go on.</summary>
    private static bool IsEnd(
        Dictionary<(int Column, int Row), WallPiece> pieces, (int Column, int Row) piece, int lineOffset, int columnStep, int rowStep)
    {
        return lineOffset switch
        {
            0 => !pieces.ContainsKey((piece.Column - columnStep, piece.Row - rowStep)),
            1 => !pieces.ContainsKey((piece.Column + columnStep, piece.Row + rowStep)),
            _ => false,
        };
    }

    private float? FindHighestAtCorner(int column, int row)
    {
        float?[] heights =
        [
            FindHeightAcross(column - 1, row, 1f), FindHeightAcross(column, row, 0f),
            FindHeightAlong(column, row - 1, 1f), FindHeightAlong(column, row, 0f),
        ];
        return heights.Max();
    }

    private void Add(WallLine wall, string wallName, string fileName)
    {
        ThrowIfOutside(wall.From, wallName, fileName);
        ThrowIfOutside(wall.To, wallName, fileName);
        bool isAcross = wall.From.Row == wall.To.Row;
        bool isAlong = wall.From.Column == wall.To.Column;

        if (isAcross == isAlong)
        {
            throw DataMistake.In(
                fileName,
                $"{wallName} goes {Describe(wall.From)} to {Describe(wall.To)}. The two corners must be different, and in the same "
                    + "column or in the same row. Use two walls for a corner.");
        }

        if (isAcross)
        {
            for (int column = Math.Min(wall.From.Column, wall.To.Column); column < Math.Max(wall.From.Column, wall.To.Column); column++)
            {
                Tile? far = tiles.GetTile(column, wall.From.Row - 1);
                Tile? near = tiles.GetTile(column, wall.From.Row);
                AddPiece(
                    acrossPieces, (column, wall.From.Row), wall.Height,
                    FindHigher(far?.NearLeft, near?.FarLeft), FindHigher(far?.NearRight, near?.FarRight), wallName, fileName);
            }
        }
        else
        {
            for (int row = Math.Min(wall.From.Row, wall.To.Row); row < Math.Max(wall.From.Row, wall.To.Row); row++)
            {
                Tile? left = tiles.GetTile(wall.From.Column - 1, row);
                Tile? right = tiles.GetTile(wall.From.Column, row);
                AddPiece(
                    alongPieces, (wall.From.Column, row), wall.Height,
                    FindHigher(left?.FarRight, right?.FarLeft), FindHigher(left?.NearRight, right?.NearLeft), wallName, fileName);
            }
        }
    }

    private static void AddPiece(
        Dictionary<(int Column, int Row), WallPiece> pieces,
        (int Column, int Row) place,
        float wallHeight,
        float? groundAtStart,
        float? groundAtEnd,
        string wallName,
        string fileName)
    {
        if (groundAtStart is not float start || groundAtEnd is not float end)
        {
            throw DataMistake.In(
                fileName,
                $"{wallName} has only gaps on both sides at column {place.Column}, row {place.Row}. Let it end where the ground ends.");
        }

        WallPiece piece = new(start + wallHeight, end + wallHeight);
        pieces[place] = pieces.TryGetValue(place, out WallPiece other) ? piece.CombineWith(other) : piece;
    }

    private void ThrowIfOutside(GridPlace corner, string wallName, string fileName)
    {
        if (corner.Column > tiles.Columns || corner.Row > tiles.Rows)
        {
            throw DataMistake.In(
                fileName,
                $"{wallName} goes to {Describe(corner)}, but the last corner is column {tiles.Columns}, row {tiles.Rows}.");
        }
    }

    private static string Describe(GridPlace corner)
    {
        return $"column {corner.Column}, row {corner.Row}";
    }

    private static float? FindHigher(float? first, float? second)
    {
        return first is float height ? Math.Max(height, second ?? height) : second;
    }

    /// <summary>A piece of a wall with the height of its top at both ends.</summary>
    private readonly record struct WallPiece(float Start, float End)
    {
        public float GetHeight(float share)
        {
            return Tile.Between(Start, End, share);
        }

        public WallPiece CombineWith(WallPiece other)
        {
            return new WallPiece(Math.Max(Start, other.Start), Math.Max(End, other.End));
        }
    }
}
