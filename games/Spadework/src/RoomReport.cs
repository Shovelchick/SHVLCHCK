using System.Numerics;
using System.Text;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Games.Spadework;

/// <summary>Describes a level in words and numbers, for tests and for an assistant that cannot see the picture.</summary>
internal static class RoomReport
{
    /// <summary>How far the drawing of the surroundings goes from her tile. It is about as much as the picture shows.</summary>
    private const int ColumnsToEachSide = 14;
    private const int RowsUpAndDown = 6;

    /// <summary>Adds everything about a level but where the hero is and how she moves.</summary>
    public static void Add(GameState state, RoomRun room)
    {
        LevelContents contents = room.Level.Contents;
        state.Add("action", GetAction(room));
        state.Add("hitsLeft", room.Health.HitsLeft);
        state.Add("isSafe", room.Health.IsSafe);
        state.Add("falls", room.FallCount);
        state.Add("beaten", room.BeatenCount);
        state.Add("isFinished", room.IsFinished);
        state.Add("dugTiles", room.Digger.DugCount);

        GameState seeds = state.AddGroup("seeds");
        seeds.Add("collected", room.Collectables.SeedCount);
        seeds.Add("all", contents.Seeds.Count);
        seeds.AddList("left", Enumerable.Range(0, contents.Seeds.Count).Where(room.Collectables.IsSeedLeft), (seed, index) =>
        {
            seed.Add("place", contents.Seeds[index]);
            seed.Add("isBuried", !room.Collectables.IsSeedVisible(index));
        });

        AddGoldenEgg(state, room);
        state.AddList("checkpoints", contents.Checkpoints.Index(), (checkpoint, item) =>
        {
            checkpoint.Add("place", item.Item);
            checkpoint.Add("isReached", item.Index == room.CheckpointIndex);
        });

        if (contents.Exit is Vector2 exit)
        {
            state.Add("exit", exit);
        }

        state.AddList("creatures", room.Creatures.All.Where(creature => !creature.IsGone), AddCreature);
        state.AddList("platforms", room.Platforms, (group, platform) =>
        {
            group.Add("upperLeft", platform.Ledge.UpperLeft);
            group.Add("tilesWide", platform.TilesWide);
        });
        state.AddList("events", room.Events.Current, AddEvent);
        state.AddList("recentEvents", room.Events.Recent, AddEvent);
        AddSurroundings(state, room);
    }

    /// <summary>Draws the tiles around her with a character for each, from the top to the bottom.</summary>
    public static IReadOnlyList<string> DrawSurroundings(RoomRun room)
    {
        int middleColumn = (int)MathF.Floor(room.Character.Feet.X);
        int middleRow = (int)MathF.Floor(room.Character.Feet.Y);
        List<string> rows = [];

        for (int row = middleRow + RowsUpAndDown; row >= middleRow - RowsUpAndDown; row--)
        {
            StringBuilder drawing = new();

            for (int column = middleColumn - ColumnsToEachSide; column <= middleColumn + ColumnsToEachSide; column++)
            {
                drawing.Append(column == middleColumn && row == middleRow ? '@' : GetSymbol(room, column, row));
            }

            rows.Add(drawing.ToString());
        }

        return rows;
    }

    private static HeroAction GetAction(RoomRun room)
    {
        return room.Health.IsWithoutControl ? HeroAction.Hurt : room.Digger.Action;
    }

    private static void AddGoldenEgg(GameState state, RoomRun room)
    {
        if (room.Level.Contents.GoldenEgg is Vector2 place)
        {
            GameState egg = state.AddGroup("goldenEgg");
            egg.Add("place", place);
            egg.Add("isCollected", room.Collectables.HasGoldenEgg);
            egg.Add("isBuried", !room.Collectables.HasGoldenEgg && !room.Collectables.IsGoldenEggVisible);
        }
    }

    private static void AddCreature(GameState state, Creature creature)
    {
        state.Add("kind", creature.Kind);
        state.Add("feet", creature.Feet);
        state.Add("facesRight", creature.FacesRight);
        state.Add("action", creature.Action);
    }

    private static void AddEvent(GameState state, RoomEvent roomEvent)
    {
        state.Add("kind", roomEvent.Kind);
        state.Add("place", roomEvent.Place);
        state.Add("step", roomEvent.Step);
    }

    private static void AddSurroundings(GameState state, RoomRun room)
    {
        GameState surroundings = state.AddGroup("surroundings");
        surroundings.Add(
            "legend",
            "@ her feet, # hard ground, % loose earth, / and \\ slopes, = ledge, _ platform, ^ spikes, o seed, O golden egg, "
                + "C checkpoint, E exit, b beetle, f frog, v bee, . air, ~ outside the level");
        surroundings.AddList("rows", DrawSurroundings(room), (group, row) => group.Add("tiles", row));
    }

    private static char GetSymbol(RoomRun room, int column, int row)
    {
        if (column < 0 || column >= room.Map.Columns || row < 0 || row >= room.Map.Rows)
        {
            return '~';
        }

        return room.Map.GetShape(column, row) switch
        {
            TileShape.Empty => GetSymbolInAir(room, column, row),
            TileShape.Solid => room.Level.LooseEarth.Contains(column, row) ? '%' : '#',
            TileShape.Ledge => '=',
            TileShape.SteepUpRight or TileShape.GentleUpRightLow or TileShape.GentleUpRightHigh => '/',
            _ => '\\',
        };
    }

    private static char GetSymbolInAir(RoomRun room, int column, int row)
    {
        LevelContents contents = room.Level.Contents;

        if (room.Creatures.All.FirstOrDefault(creature => creature.IsAlive && !creature.IsGone && IsAt(creature.Feet)) is Creature creature)
        {
            return creature.Kind switch
            {
                CreatureKind.Beetle => 'b',
                CreatureKind.Frog => 'f',
                _ => 'v',
            };
        }

        return contents.Seeds.Index().Any(seed => IsAt(seed.Item) && room.Collectables.IsSeedVisible(seed.Index)) ? 'o'
            : room.Collectables.IsGoldenEggVisible && IsAt(contents.GoldenEgg!.Value) ? 'O'
            : contents.Spikes.Any(IsAt) ? '^'
            : contents.Checkpoints.Any(IsAt) ? 'C'
            : contents.Exit is Vector2 exit && IsAt(exit) ? 'E'
            : room.Platforms.Any(IsPlatformAt) ? '_'
            : '.';

        bool IsAt(Vector2 place)
        {
            return (int)MathF.Floor(place.X) == column && (int)MathF.Floor(place.Y) == row;
        }

        bool IsPlatformAt(MovingPlatform platform)
        {
            Vector2 upperLeft = platform.Ledge.UpperLeft;
            return (int)MathF.Ceiling(upperLeft.Y) - 1 == row && column + 0.5f >= upperLeft.X
                && column + 0.5f < upperLeft.X + platform.TilesWide;
        }
    }
}
