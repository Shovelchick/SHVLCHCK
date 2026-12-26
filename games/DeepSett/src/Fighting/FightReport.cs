using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.TileMaps;

namespace Shvlchck.Games.DeepSett.Fighting;

/// <summary>Describes a fight in words and numbers, for tests and for an assistant that cannot see the picture.</summary>
internal static class FightReport
{
    /// <summary>How far the drawing of the surroundings goes from her tile. It is about as much as the picture shows.</summary>
    private const int ColumnsToEachSide = 10;
    private const int RowsUpAndDown = 6;

    /// <summary>Adds everything about a fight but where the hero is and how she moves.</summary>
    public static void Add(GameState state, AreaRun run)
    {
        Hero hero = run.Hero;
        state.Add("action", hero.Action);
        state.Add("hitsLeft", hero.HitsLeft);
        state.Add("canBeHurt", hero.CanBeHurt);
        state.Add("safeStepsLeft", hero.SafeStepsLeft);
        state.Add("isDodging", hero.IsDodging);
        state.Add("isBladeHitting", hero.IsBladeHitting);
        state.Add("beatenCount", run.BeatenCount);
        state.Add("stoodStill", run.StoodStill);
        state.AddList("enemies", run.Enemies.All, (group, enemy) => AddEnemy(group, enemy, run));
        state.AddList("spits", run.Spits.All, (group, spit) =>
        {
            group.Add("place", spit.Place);
            group.Add("direction", spit.Direction);
            group.Add("fromEnemy", spit.Toad);
        });
        state.AddList("events", run.Events.Current, AddEvent);
        state.AddList("recentEvents", run.Events.Recent, AddEvent);
        state.Add("step", run.Events.StepCount);
        AddSurroundings(state, run);
    }

    /// <summary>Draws the tiles around her with a character for each, from the top to the bottom.</summary>
    public static IReadOnlyList<string> DrawSurroundings(AreaRun run)
    {
        (int middleColumn, int middleRow) = FindTile(run.Hero.Box.Middle);
        List<string> rows = [];

        for (int row = middleRow + RowsUpAndDown; row >= middleRow - RowsUpAndDown; row--)
        {
            StringBuilder drawing = new();

            for (int column = middleColumn - ColumnsToEachSide; column <= middleColumn + ColumnsToEachSide; column++)
            {
                drawing.Append(column == middleColumn && row == middleRow ? '@' : GetSymbol(run, column, row));
            }

            rows.Add(drawing.ToString());
        }

        return rows;
    }

    private static void AddEnemy(GameState state, Enemy enemy, AreaRun run)
    {
        SwingArea swing = run.Hero.SwingArea;
        state.Add("number", enemy.Number);
        state.Add("kind", enemy.Kind);
        state.Add("feet", enemy.Walker.Feet);
        state.Add("distance", Ground.GetLength(enemy.Box.Middle - run.Hero.Box.Middle));
        state.Add("state", enemy.State);
        state.Add("hitsLeft", enemy.HitsLeft);
        state.Add("aim", enemy.Aim);
        state.Add("isInReachOfSwing", swing.FindHit(enemy.Box) is Vector2 place && run.Area.IsSightFree(swing.Middle, place));

        if (enemy.StepsUntilAttack is int steps)
        {
            state.Add("stepsUntilAttack", steps);
        }
    }

    private static void AddEvent(GameState state, FightEvent fightEvent)
    {
        state.Add("kind", fightEvent.Kind);
        state.Add("place", fightEvent.Place);

        if (fightEvent.Enemy is int enemy)
        {
            state.Add("enemy", enemy);
        }

        state.Add("step", fightEvent.Step);
    }

    private static void AddSurroundings(GameState state, AreaRun run)
    {
        GameState surroundings = state.AddGroup("surroundings");
        surroundings.Add("legend", "@ her box, r rat, b boar, t toad, * spit, # wall or another high thing, ~ water, . free, blank outside the area");
        surroundings.AddList("rows", DrawSurroundings(run), (group, row) => group.Add("tiles", row));
    }

    private static char GetSymbol(AreaRun run, int column, int row)
    {
        if (!run.Area.Map.Contains(column, row))
        {
            return ' ';
        }

        if (run.Enemies.All.FirstOrDefault(enemy => enemy.CanBeHit && FindTile(enemy.Box.Middle) == (column, row)) is Enemy found)
        {
            return found.Kind switch
            {
                EnemyKind.Rat => 'r',
                EnemyKind.Boar => 'b',
                _ => 't',
            };
        }

        return run.Spits.All.Any(spit => FindTile(spit.Place) == (column, row)) ? '*'
            : run.Area.IsHigh(column, row) ? '#'
            : run.Area.Map.GetShape(column, row) == TileShape.Solid ? '~'
            : '.';
    }

    private static (int Column, int Row) FindTile(Vector2 place)
    {
        return ((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y));
    }
}
