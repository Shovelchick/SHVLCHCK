using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>Makes the triangles of a course from its cells: the top of each one, and the sides between them.</summary>
/// <remarks>
/// Neighboring triangles always share whole edges. The physics needs that to know which edges are only seams. So a side has a
/// corner at every height that another cell has there, and where the tops of two neighbors cross, both get a corner.
/// </remarks>
internal sealed class CourseShapeBuilder
{
    private readonly CellGrid grid;
    private readonly List<CourseFace> faces = [];

    private CourseShapeBuilder(CellGrid grid)
    {
        this.grid = grid;
    }

    public static CourseFace[] Build(CellGrid grid)
    {
        CourseShapeBuilder builder = new(grid);

        for (int row = 0; row < grid.Rows.Length; row++)
        {
            for (int column = 0; column < grid.Columns.Length; column++)
            {
                builder.AddTop(column, row);
            }
        }

        // The borders between the cells, with those of the outline.
        for (int row = 0; row <= grid.Rows.Length; row++)
        {
            for (int column = 0; column <= grid.Columns.Length; column++)
            {
                if (row < grid.Rows.Length)
                {
                    builder.AddSides(builder.CreateBorderAlong(column, row));
                }

                if (column < grid.Columns.Length)
                {
                    builder.AddSides(builder.CreateBorderAcross(column, row));
                }
            }
        }

        return [.. builder.faces];
    }

    private void AddTop(int column, int row)
    {
        Cell cell = grid.GetCell(column, row);

        if (cell.Part is not CoursePart part)
        {
            return;
        }

        CellSpan across = grid.Columns[column];
        CellSpan along = grid.Rows[row];
        Vector3 farLeft = new(across.Start, cell.Heights.FarLeft, along.Start);
        Vector3 farRight = new(across.End, cell.Heights.FarRight, along.Start);
        Vector3 nearLeft = new(across.Start, cell.Heights.NearLeft, along.End);
        Vector3 nearRight = new(across.End, cell.Heights.NearRight, along.End);
        Vector3? crossingNear = CreateBorderAcross(column, row + 1).FindCrossing();
        Vector3? crossingRight = CreateBorderAlong(column + 1, row).FindCrossing();
        Vector3? crossingFar = CreateBorderAcross(column, row).FindCrossing();
        Vector3? crossingLeft = CreateBorderAlong(column, row).FindCrossing();

        if ((crossingNear ?? crossingRight ?? crossingFar ?? crossingLeft) is null)
        {
            faces.Add(new CourseFace(nearLeft, nearRight, farRight, part));
            faces.Add(new CourseFace(nearLeft, farRight, farLeft, part));
            return;
        }

        Vector3?[] outline = [nearLeft, crossingNear, nearRight, crossingRight, farRight, crossingFar, farLeft, crossingLeft];
        AddFan((nearLeft + farRight) / 2f, [.. outline.OfType<Vector3>()], part);
    }

    private void AddFan(Vector3 middle, Vector3[] outline, CoursePart part)
    {
        for (int index = 0; index < outline.Length; index++)
        {
            faces.Add(new CourseFace(middle, outline[index], outline[(index + 1) % outline.Length], part));
        }
    }

    /// <summary>The border on the left side of a cell. It goes from the near end to the far end.</summary>
    private Border CreateBorderAlong(int column, int row)
    {
        Cell left = grid.GetCell(column - 1, row);
        Cell right = grid.GetCell(column, row);
        float x = column < grid.Columns.Length ? grid.Columns[column].Start : grid.Columns[^1].End;
        CellSpan along = grid.Rows[row];
        return new Border(
            new BorderEnd(new Vector2(x, along.End), left.Heights.NearRight, right.Heights.NearLeft, FindHeights(column, row + 1)),
            new BorderEnd(new Vector2(x, along.Start), left.Heights.FarRight, right.Heights.FarLeft, FindHeights(column, row)),
            left.Part,
            right.Part);
    }

    /// <summary>The border on the far side of a cell. It goes from the left end to the right end.</summary>
    private Border CreateBorderAcross(int column, int row)
    {
        Cell far = grid.GetCell(column, row - 1);
        Cell near = grid.GetCell(column, row);
        float z = row < grid.Rows.Length ? grid.Rows[row].Start : grid.Rows[^1].End;
        CellSpan across = grid.Columns[column];
        return new Border(
            new BorderEnd(new Vector2(across.Start, z), far.Heights.NearLeft, near.Heights.FarLeft, FindHeights(column, row)),
            new BorderEnd(new Vector2(across.End, z), far.Heights.NearRight, near.Heights.FarRight, FindHeights(column + 1, row)),
            far.Part,
            near.Part);
    }

    /// <summary>Finds the heights of all cells that meet at a corner of the cells.</summary>
    private float[] FindHeights(int column, int row)
    {
        return
        [
            grid.GetCell(column - 1, row - 1).Heights.NearRight, grid.GetCell(column, row - 1).Heights.NearLeft,
            grid.GetCell(column - 1, row).Heights.FarRight, grid.GetCell(column, row).Heights.FarLeft,
        ];
    }

    private void AddSides(Border border)
    {
        if (border.FindCrossing() is Vector3 crossing)
        {
            Vector3[] middle = [crossing];
            AddSide(border, border.Start.CreateLine(), middle, border.Start.IsBackHigher);
            AddSide(border, middle, border.End.CreateLine(), border.End.IsBackHigher);
        }
        else
        {
            AddSide(border, border.Start.CreateLine(), border.End.CreateLine(), border.Start.IsBackHigher || border.End.IsBackHigher);
        }
    }

    /// <summary>Fills the space between two upright lines of points with triangles.</summary>
    private void AddSide(Border border, Vector3[] start, Vector3[] end, bool isBackHigher)
    {
        // Seen from the lower cell, the first line has to be on the left.
        (Vector3[] left, Vector3[] right) = isBackHigher ? (start, end) : (end, start);
        CoursePart? higherPart = isBackHigher ? border.BackPart : border.FrontPart;
        CoursePart sidePart = higherPart == CoursePart.Wall ? CoursePart.Wall : CoursePart.GroundSide;
        int leftIndex = 0;
        int rightIndex = 0;

        while (leftIndex < left.Length - 1 || rightIndex < right.Length - 1)
        {
            bool goesUpLeft = rightIndex == right.Length - 1
                || (leftIndex < left.Length - 1 && left[leftIndex + 1].Y <= right[rightIndex + 1].Y);
            Vector3 next = goesUpLeft ? left[leftIndex + 1] : right[rightIndex + 1];
            faces.Add(new CourseFace(left[leftIndex], right[rightIndex], next, sidePart));

            if (goesUpLeft)
            {
                leftIndex++;
            }
            else
            {
                rightIndex++;
            }
        }
    }

    /// <summary>
    /// The line between two neighboring cells. Someone who stands on the front cell and looks at the back one has the start at
    /// the left.
    /// </summary>
    private readonly record struct Border(BorderEnd Start, BorderEnd End, CoursePart? BackPart, CoursePart? FrontPart)
    {
        /// <summary>Finds where the tops of the two cells cross, if one is higher at the start and the other one at the end.</summary>
        public Vector3? FindCrossing()
        {
            float differenceAtStart = Start.BackHeight - Start.FrontHeight;
            float differenceAtEnd = End.BackHeight - End.FrontHeight;

            if (differenceAtStart * differenceAtEnd >= 0f)
            {
                return null;
            }

            float share = differenceAtStart / (differenceAtStart - differenceAtEnd);
            Vector2 place = Vector2.Lerp(Start.Place, End.Place, share);
            return new Vector3(place.X, Tile.Between(Start.BackHeight, End.BackHeight, share), place.Y);
        }
    }

    /// <param name="Place">Its X and Z.</param>
    /// <param name="BackHeight">The height of the back cell here.</param>
    /// <param name="FrontHeight">The height of the front cell here.</param>
    /// <param name="Heights">The heights of all four cells that meet here.</param>
    private readonly record struct BorderEnd(Vector2 Place, float BackHeight, float FrontHeight, float[] Heights)
    {
        public bool IsBackHigher => BackHeight > FrontHeight;

        /// <summary>All corners between the lower cell and the higher one, from the bottom up.</summary>
        public Vector3[] CreateLine()
        {
            Vector2 place = Place;
            float lowest = Math.Min(BackHeight, FrontHeight);
            float highest = Math.Max(BackHeight, FrontHeight);
            return
            [
                .. Heights
                    .Where(height => height >= lowest && height <= highest)
                    .Distinct()
                    .Order()
                    .Select(height => new Vector3(place.X, height, place.Y)),
            ];
        }
    }
}
