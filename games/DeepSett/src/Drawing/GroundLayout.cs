using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Knows which ground lies where in an area, and where it ends.</summary>
internal sealed class GroundLayout
{
    private readonly Area area;
    private readonly string?[,] grounds;

    /// <param name="area">The area.</param>
    /// <param name="marks">The marks that are grounds with an edge, such as a path.</param>
    public GroundLayout(Area area, IReadOnlyCollection<string> marks)
    {
        this.area = area;
        grounds = new string?[area.Map.Columns, area.Map.Rows];

        foreach (TileMark mark in area.Map.Marks)
        {
            grounds[mark.Column, mark.Row] = marks.Contains(mark.Name) ? mark.Name : FindGroundAround(mark, marks);
        }
    }

    /// <summary>Gives the ground of a tile, or null for the usual one and outside.</summary>
    public string? GetGround(int column, int row)
    {
        return area.Map.Contains(column, row) ? grounds[column, row] : null;
    }

    /// <summary>Finds the edges of a ground. It goes on below a wall, so it has none there.</summary>
    public QuarterCase FindCaseOfGround(string ground, int column, int row, TileQuarter quarter)
    {
        return TileQuarter.FindCase(
            GoesOn(ground, column + quarter.Side, row),
            GoesOn(ground, column, row + quarter.End),
            GoesOn(ground, column + quarter.Side, row + quarter.End));
    }

    /// <summary>Finds the edges of the upper side of a wall.</summary>
    public QuarterCase FindCaseOfWall(int column, int row, TileQuarter quarter)
    {
        return TileQuarter.FindCase(
            IsWall(column + quarter.Side, row),
            IsWall(column, row + quarter.End),
            IsWall(column + quarter.Side, row + quarter.End));
    }

    /// <summary>Says whether a wall shows. Outside of the area everything is wall.</summary>
    public bool IsWall(int column, int row)
    {
        return !area.Map.Contains(column, row) || area.IsWall(column, row);
    }

    private bool GoesOn(string ground, int column, int row)
    {
        return IsWall(column, row) || grounds[column, row] == ground;
    }

    /// <summary>
    /// A tile has only one mark, so a barrel on a path or a stone in the water does not say what is below it. The ground on two sides of
    /// it does. Soft ground is left out, because a place that looks soft must be soft.
    /// </summary>
    private string? FindGroundAround(TileMark mark, IReadOnlyCollection<string> marks)
    {
        return marks.FirstOrDefault(ground => ground != AreaMark.SoftGround
            && ((Is(ground, -1, 0) && Is(ground, 1, 0)) || (Is(ground, 0, -1) && Is(ground, 0, 1))));

        bool Is(string ground, int right, int up)
        {
            return area.GetMark(mark.Column + right, mark.Row + up) == ground;
        }
    }
}
