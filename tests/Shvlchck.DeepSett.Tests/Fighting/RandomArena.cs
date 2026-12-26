using Shvlchck.Games.DeepSett;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Makes areas with walls, water and enemies in random places.</summary>
internal static class RandomArena
{
    /// <param name="random">What decides where everything is.</param>
    /// <param name="wallShare">How much of the area is walls and water.</param>
    /// <param name="enemies">The characters of the enemies.</param>
    /// <param name="columns">How wide the area is.</param>
    /// <param name="rows">How high the area is.</param>
    public static Area Draw(Random random, float wallShare, string enemies = "", int columns = 14, int rows = 12)
    {
        char[][] tiles = [.. Enumerable.Range(0, rows).Select(_ => new char[columns])];

        foreach (char[] row in tiles)
        {
            for (int column = 0; column < columns; column++)
            {
                row[column] = random.NextSingle() >= wallShare ? '.' : random.Next(5) == 0 ? '~' : '#';
            }
        }

        foreach (char character in $"S{enemies}")
        {
            int row;
            int column;

            do
            {
                row = random.Next(rows);
                column = random.Next(columns);
            }
            while (tiles[row][column] is not ('.' or '#' or '~'));

            tiles[row][column] = character;
        }

        return Arena.Draw([.. tiles.Select(row => new string(row))]);
    }
}
