using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

/// <summary>Makes maps for tests from the same drawings that level files have.</summary>
internal static class MapDrawing
{
    /// <summary>The legend of the drawings in the tests. It is that of the test room.</summary>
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
        TileShape[,] shapes = new TileShape[rows[0].Length, rows.Length];

        for (int index = 0; index < rows.Length; index++)
        {
            for (int column = 0; column < rows[index].Length; column++)
            {
                shapes[column, rows.Length - 1 - index] = Legend[rows[index][column]];
            }
        }

        return new TileMap(shapes, []);
    }
}
