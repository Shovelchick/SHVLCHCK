using Shvlchck.TileMaps;

namespace Shvlchck.Tests.Shared;

/// <summary>Makes maps for tests from the same kind of drawings that level files have.</summary>
internal static class MapDrawing
{
    /// <summary>The legend of the drawings in the tests.</summary>
    public static IReadOnlyDictionary<char, TileShape> Legend { get; } = new Dictionary<char, TileShape>
    {
        ['.'] = TileShape.Empty,
        ['#'] = TileShape.Solid,
        ['='] = TileShape.Ledge,
        ['d'] = TileShape.SteepUpRight,
        ['b'] = TileShape.SteepUpLeft,
        ['r'] = TileShape.GentleUpRightLow,
        ['R'] = TileShape.GentleUpRightHigh,
        ['L'] = TileShape.GentleUpLeftHigh,
        ['l'] = TileShape.GentleUpLeftLow,
    };

    /// <param name="rows">The rows from the top to the bottom.</param>
    public static TileMap Read(params string[] rows)
    {
        return new TileMap(ReadShapes(rows));
    }

    /// <param name="rows">The rows from the top to the bottom.</param>
    /// <returns>The tiles, for a test that adds marks to them.</returns>
    public static TileShape[,] ReadShapes(IReadOnlyList<string> rows)
    {
        TileShape[,] shapes = new TileShape[rows[0].Length, rows.Count];

        for (int index = 0; index < rows.Count; index++)
        {
            for (int column = 0; column < rows[index].Length; column++)
            {
                shapes[column, rows.Count - 1 - index] = Legend[rows[index][column]];
            }
        }

        return shapes;
    }
}
