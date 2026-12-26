using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.TileMaps;

namespace Shvlchck.DeepSett.Tests.Fighting;

/// <summary>Makes areas for the tests of fighting from drawings, without any file.</summary>
internal static class Arena
{
    public const int StepsPerSecond = 60;

    private static readonly Dictionary<char, (TileShape Shape, string? Mark)> Legend = new()
    {
        ['.'] = (TileShape.Empty, null),
        ['S'] = (TileShape.Empty, "start"),
        ['#'] = (TileShape.Solid, null),
        ['~'] = (TileShape.Solid, "water"),
        ['r'] = (TileShape.Empty, "rat"),
        ['b'] = (TileShape.Empty, "boar"),
        ['t'] = (TileShape.Empty, "toad"),
    };

    /// <param name="rows">The rows from the top to the bottom. Outside of them everything is solid.</param>
    public static Area Draw(params string[] rows)
    {
        TileShape[,] shapes = new TileShape[rows[0].Length, rows.Length];
        List<TileMark> marks = [];

        for (int index = 0; index < rows.Length; index++)
        {
            int row = rows.Length - 1 - index;

            for (int column = 0; column < rows[index].Length; column++)
            {
                (shapes[column, row], string? mark) = Legend[rows[index][column]];

                if (mark is not null)
                {
                    marks.Add(new TileMark(mark, column, row));
                }
            }
        }

        TileMap map = new(shapes, marks) { IsSolidAboveAndBelow = true };
        return new Area("Arena", "forest", map, marks.Single(mark => mark.Name == "start").BottomCenter);
    }

    /// <summary>Makes an empty field with the hero in its middle.</summary>
    public static Area DrawField(int size)
    {
        string[] rows = [.. Enumerable.Repeat(new string('.', size), size)];
        int middle = size / 2;
        rows[middle] = string.Concat(rows[middle].AsSpan(0, middle), "S", rows[middle].AsSpan(middle + 1));
        return Draw(rows);
    }

    public static AreaRun Start(RunRules rules, Area area, int seed = 1)
    {
        return new AreaRun(area, rules, new RandomNumbers(seed), StepsPerSecond);
    }

    public static AreaRun Start(RunRules rules, params string[] rows)
    {
        return Start(rules, Draw(rows));
    }

    /// <summary>Plays the same input for some steps.</summary>
    /// <param name="run">The run.</param>
    /// <param name="steps">How many steps.</param>
    /// <param name="input">What the player does. Nothing when it is left out.</param>
    /// <param name="afterStep">What to look at after each step.</param>
    public static void Play(this AreaRun run, int steps, HeroInput input = default, Action? afterStep = null)
    {
        for (int step = 0; step < steps; step++)
        {
            run.Step(input);
            afterStep?.Invoke();
        }
    }

    /// <summary>Plays without any input until something is true.</summary>
    /// <returns>How many steps it took.</returns>
    public static int PlayUntil(this AreaRun run, Func<bool> isReached, HeroInput input = default, int mostSteps = 3600)
    {
        for (int step = 1; step <= mostSteps; step++)
        {
            run.Step(input);

            if (isReached())
            {
                return step;
            }
        }

        throw new Xunit.Sdk.XunitException($"It did not happen within {mostSteps} steps.");
    }

    /// <summary>Counts how often something happened in the last step.</summary>
    public static int Count(this AreaRun run, FightEventKind kind)
    {
        return run.Events.Current.Count(happened => happened.Kind == kind);
    }

    public static bool Has(this AreaRun run, FightEventKind kind)
    {
        return run.Count(kind) > 0;
    }
}
