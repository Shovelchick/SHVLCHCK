namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>Tiles and walls together, as cells that each have one flat or sloping top.</summary>
internal sealed class CellGrid
{
    /// <summary>Heights at the same corner that differ by less come from rounding, and are made equal.</summary>
    private const float SameHeight = 0.0005f;

    private readonly TileGrid tiles;
    private readonly WallGrid walls;
    private readonly float? pitHeight;
    private readonly Cell gap;
    private readonly CellSpan[] columns;
    private readonly CellSpan[] rows;
    private readonly Cell[,] cells;

    /// <param name="tiles">The tiles.</param>
    /// <param name="walls">The walls.</param>
    /// <param name="tileSize">The size of a tile.</param>
    /// <param name="wallThickness">The thickness of a wall.</param>
    /// <param name="bottom">Where the sides of the ground end.</param>
    /// <param name="pitHeight">Ground that is no higher than this is a pit, or null when there is none.</param>
    public CellGrid(
        TileGrid tiles, WallGrid walls, float tileSize, float wallThickness, float bottom, float? pitHeight = null)
    {
        this.tiles = tiles;
        this.walls = walls;
        this.pitHeight = pitHeight;
        gap = new Cell(Part: null, new Tile(bottom, bottom, bottom, bottom));
        columns = CellSpan.Create(tiles.Columns, tileSize, wallThickness / 2f, walls.UsesColumnLine);
        rows = CellSpan.Create(tiles.Rows, tileSize, wallThickness / 2f, walls.UsesRowLine);
        cells = new Cell[columns.Length, rows.Length];

        for (int column = 0; column < columns.Length; column++)
        {
            for (int row = 0; row < rows.Length; row++)
            {
                cells[column, row] = CreateCell(columns[column], rows[row]);
            }
        }

        MakeSameHeightsEqual();
    }

    public ReadOnlySpan<CellSpan> Columns => columns;

    public ReadOnlySpan<CellSpan> Rows => rows;

    /// <summary>Gets a cell. Everything outside the grid is a gap.</summary>
    public Cell GetCell(int column, int row)
    {
        return column >= 0 && column < columns.Length && row >= 0 && row < rows.Length ? cells[column, row] : gap;
    }

    private Cell CreateCell(in CellSpan column, in CellSpan row)
    {
        if (CreateWall(column, row) is Tile wall)
        {
            return new Cell(CoursePart.Wall, wall);
        }

        return tiles.GetTile(column.Tile, row.Tile) is Tile tile
            ? new Cell(GetGroundPart(tile, column.Tile, row.Tile), CutOut(tile, column, row))
            : gap;
    }

    private CoursePart GetGroundPart(Tile tile, int column, int row)
    {
        if (tile.HighestCorner <= pitHeight)
        {
            return CoursePart.Pit;
        }

        return (column + row) % 2 == 0 ? CoursePart.LightTile : CoursePart.DarkTile;
    }

    /// <returns>The top of the wall in this cell, or null when there is none.</returns>
    private Tile? CreateWall(CellSpan column, CellSpan row)
    {
        Func<float, float, float?>? findHeight = (column.WallLine, row.WallLine) switch
        {
            (int columnLine, int rowLine) =>
                (across, along) => walls.FindHeightAtCorner(columnLine, rowLine, column.Tile, row.Tile, across, along),
            (int columnLine, null) => (_, along) => walls.FindHeightAlong(columnLine, row.Tile, along),
            (null, int rowLine) => (across, _) => walls.FindHeightAcross(column.Tile, rowLine, across),
            _ => null,
        };

        if (findHeight?.Invoke(column.StartShare, row.StartShare) is not float farLeft)
        {
            return null;
        }

        return new Tile(
            farLeft,
            findHeight(column.EndShare, row.StartShare) ?? farLeft,
            findHeight(column.StartShare, row.EndShare) ?? farLeft,
            findHeight(column.EndShare, row.EndShare) ?? farLeft);
    }

    private static Tile CutOut(Tile tile, in CellSpan column, in CellSpan row)
    {
        return new Tile(
            tile.GetHeight(column.StartShare, row.StartShare),
            tile.GetHeight(column.EndShare, row.StartShare),
            tile.GetHeight(column.StartShare, row.EndShare),
            tile.GetHeight(column.EndShare, row.EndShare));
    }

    /// <summary>Two cells are only connected when their corners have exactly the same height.</summary>
    private void MakeSameHeightsEqual()
    {
        for (int column = 0; column <= columns.Length; column++)
        {
            for (int row = 0; row <= rows.Length; row++)
            {
                float farLeft = GetCell(column - 1, row - 1).Heights.NearRight;
                float farRight = MatchOne(GetCell(column, row - 1).Heights.NearLeft, farLeft);
                float nearLeft = MatchOne(GetCell(column - 1, row).Heights.FarRight, farLeft, farRight);
                float nearRight = MatchOne(GetCell(column, row).Heights.FarLeft, farLeft, farRight, nearLeft);
                Change(column, row - 1, heights => heights with { NearLeft = farRight });
                Change(column - 1, row, heights => heights with { FarRight = nearLeft });
                Change(column, row, heights => heights with { FarLeft = nearRight });
            }
        }
    }

    private static float MatchOne(float height, params ReadOnlySpan<float> others)
    {
        foreach (float other in others)
        {
            if (Math.Abs(height - other) < SameHeight)
            {
                return other;
            }
        }

        return height;
    }

    private void Change(int column, int row, Func<Tile, Tile> change)
    {
        if (column >= 0 && column < columns.Length && row >= 0 && row < rows.Length && cells[column, row].Part is not null)
        {
            cells[column, row] = cells[column, row] with { Heights = change(cells[column, row].Heights) };
        }
    }
}
