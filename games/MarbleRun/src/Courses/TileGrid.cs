using System.Globalization;
using System.Text.RegularExpressions;
using Shvlchck.Games.MarbleRun.Files;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>All tiles of a course.</summary>
/// <remarks>
/// Column 0 is at the left and row 0 at the far end. The corners are counted the same way, so there is one more of them in each
/// direction. Everything outside the grid is a gap.
/// </remarks>
internal sealed partial class TileGrid
{
    private readonly Tile?[,] tiles;

    private TileGrid(Tile?[,] tiles)
    {
        this.tiles = tiles;
    }

    public int Columns => tiles.GetLength(0);

    public int Rows => tiles.GetLength(1);

    /// <summary>Reads the ground of a course.</summary>
    /// <param name="course">The course.</param>
    /// <param name="fileName">The name of its file, for error messages.</param>
    public static TileGrid Read(CourseFile course, string fileName)
    {
        string[][] rows = [.. course.Ground.Select(SplitRow)];

        if (rows.Length == 0)
        {
            throw DataMistake.In(fileName, "'ground' has no rows. Write one text for each row of tiles, such as \"0 0 0\".");
        }

        Tile?[,] tiles = new Tile?[rows[0].Length, rows.Length];

        for (int row = 0; row < rows.Length; row++)
        {
            if (rows[row].Length != rows[0].Length)
            {
                throw DataMistake.In(
                    fileName,
                    $"Row {row} of 'ground' has {rows[row].Length} tiles, but row 0 has {rows[0].Length}. "
                        + "Every row needs the same number of tiles. A gap is a dot.");
            }

            for (int column = 0; column < rows[row].Length; column++)
            {
                tiles[column, row] = ReadTile(rows[row][column], course.HeightStep, column, row, fileName);
            }
        }

        return new TileGrid(tiles);
    }

    /// <returns>The tile, or null for a gap.</returns>
    public Tile? GetTile(int column, int row)
    {
        return column >= 0 && column < Columns && row >= 0 && row < Rows ? tiles[column, row] : null;
    }

    /// <summary>Finds the lowest corner of all tiles.</summary>
    /// <returns>Its height, or null when there are only gaps.</returns>
    public float? FindLowestHeight()
    {
        float? lowest = null;

        foreach (Tile? tile in tiles)
        {
            if (tile is Tile ground)
            {
                float lowestCorner = Math.Min(
                    Math.Min(ground.FarLeft, ground.FarRight), Math.Min(ground.NearLeft, ground.NearRight));
                lowest = Math.Min(lowest ?? lowestCorner, lowestCorner);
            }
        }

        return lowest;
    }

    private static string[] SplitRow(string row)
    {
        return row.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    }

    private static Tile? ReadTile(string text, float heightStep, int column, int row, string fileName)
    {
        if (text == ".")
        {
            return null;
        }

        Match match = TileText().Match(text);

        if (!match.Success)
        {
            throw DataMistake.In(
                fileName,
                $"The tile '{text}' in column {column} of row {row} is not one. Write a height such as 2, a slope such as 0^1, or a "
                    + "dot for a gap.");
        }

        int lower = int.Parse(match.Groups["Lower"].ValueSpan, CultureInfo.InvariantCulture);

        if (!match.Groups["Arrow"].Success)
        {
            float height = lower * heightStep;
            return new Tile(height, height, height, height);
        }

        int upper = int.Parse(match.Groups["Upper"].ValueSpan, CultureInfo.InvariantCulture);

        if (upper <= lower)
        {
            throw DataMistake.In(
                fileName,
                $"The slope '{text}' in column {column} of row {row} does not go up. Write its lower height, an arrow that points "
                    + "uphill, and its upper height, such as 0^1.");
        }

        return CreateSlope(lower * heightStep, upper * heightStep, match.Groups["Arrow"].ValueSpan[0]);
    }

    private static Tile CreateSlope(float lower, float upper, char arrow)
    {
        return arrow switch
        {
            '^' => new Tile(FarLeft: upper, FarRight: upper, NearLeft: lower, NearRight: lower),
            'v' => new Tile(FarLeft: lower, FarRight: lower, NearLeft: upper, NearRight: upper),
            '<' => new Tile(FarLeft: upper, FarRight: lower, NearLeft: upper, NearRight: lower),
            _ => new Tile(FarLeft: lower, FarRight: upper, NearLeft: lower, NearRight: upper),
        };
    }

    [GeneratedRegex(@"^(?<Lower>-?[0-9]{1,2})((?<Arrow>[<>^v])(?<Upper>-?[0-9]{1,2}))?$", RegexOptions.ExplicitCapture)]
    private static partial Regex TileText();
}
