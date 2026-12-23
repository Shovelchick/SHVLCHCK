namespace Shvlchck.Core.Data;

/// <summary>Finds the name that someone probably meant.</summary>
internal static class CloseName
{
    /// <summary>Returns the closest name, or null when none is close enough to be a typing mistake.</summary>
    public static string? Find(string typedName, IEnumerable<string> names)
    {
        // One mistake for every three letters, so that short names are not matched with everything.
        int mostMistakes = Math.Clamp(typedName.Length / 3, 1, 4);

        return names
            .Select(name => (Name: name, Mistakes: CountMistakes(typedName.ToLowerInvariant(), name.ToLowerInvariant())))
            .Where(candidate => candidate.Mistakes <= mostMistakes)
            .OrderBy(candidate => candidate.Mistakes)
            .ThenBy(candidate => candidate.Name, StringComparer.Ordinal)
            .Select(candidate => candidate.Name)
            .FirstOrDefault();
    }

    /// <summary>Counts how many letters must be added, removed, changed or swapped to turn one name into the other.</summary>
    private static int CountMistakes(string from, string to)
    {
        int[,] mistakes = new int[from.Length + 1, to.Length + 1];

        for (int row = 0; row <= from.Length; row++)
        {
            for (int column = 0; column <= to.Length; column++)
            {
                mistakes[row, column] = CountMistakesAt(mistakes, from, to, row, column);
            }
        }

        return mistakes[from.Length, to.Length];
    }

    /// <summary>Compares the first letters of both names, using the counts for shorter parts.</summary>
    private static int CountMistakesAt(int[,] mistakes, string from, string to, int row, int column)
    {
        if (row == 0 || column == 0)
        {
            return row + column;
        }

        int changed = mistakes[row - 1, column - 1] + (from[row - 1] == to[column - 1] ? 0 : 1);
        int addedOrRemoved = Math.Min(mistakes[row - 1, column], mistakes[row, column - 1]) + 1;
        int fewest = Math.Min(changed, addedOrRemoved);
        bool isSwapped = row > 1 && column > 1 && from[row - 1] == to[column - 2] && from[row - 2] == to[column - 1];
        return isSwapped ? Math.Min(fewest, mistakes[row - 2, column - 2] + 1) : fewest;
    }
}
