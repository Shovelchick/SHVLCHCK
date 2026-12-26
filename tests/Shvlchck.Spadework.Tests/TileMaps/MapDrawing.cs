using System.Numerics;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.TileMaps;

/// <summary>Makes maps for tests from the same drawings that level files have.</summary>
internal static class MapDrawing
{
    private const string LooseEarthMark = "loose-earth";

    /// <summary>The legend of the drawings in the tests. It is that of the levels, where '%' is loose earth.</summary>
    public static IReadOnlyDictionary<char, TileShape> Legend { get; } = new Dictionary<char, TileShape>
    {
        ['.'] = TileShape.Empty,
        ['#'] = TileShape.Solid,
        ['%'] = TileShape.Solid,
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

        return new TileMap(shapes, FindLooseEarth(rows));
    }

    /// <summary>Makes a level, in which nobody has a place to start.</summary>
    /// <param name="rows">The rows from the top to the bottom.</param>
    public static Level ReadLevel(params string[] rows)
    {
        TileMap map = Read(rows);
        return new Level("Drawing", map, Vector2.Zero, new MarkedTiles(map, LooseEarthMark), new LevelContents());
    }

    private static IReadOnlyList<TileMark> FindLooseEarth(string[] rows)
    {
        return
        [
            .. from row in Enumerable.Range(0, rows.Length)
               from column in Enumerable.Range(0, rows[0].Length)
               where rows[row][column] == '%'
               select new TileMark(LooseEarthMark, column, rows.Length - 1 - row, new FilePlace(row + 1, column + 1)),
        ];
    }
}
