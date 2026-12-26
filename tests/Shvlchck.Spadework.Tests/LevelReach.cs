using System.Numerics;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests;

/// <summary>
/// Finds everywhere that she can get to in a level. From each place where she can stand, it tries many ways to walk, jump, drop and
/// dig with the real code, and goes on from wherever she lands. A way through spikes does not count, and creatures are left out. A
/// platform counts as standing at both ends of its way, and takes her from one end to the other.
/// </summary>
internal sealed class LevelReach
{
    /// <summary>Places that are nearer to each other than this to the side count as one.</summary>
    private const float SamePlace = 0.25f;

    /// <summary>A digging swing is over after this many steps.</summary>
    private const int StepsForASwing = 30;

    private const int MostStepsToLand = 300;

    private readonly Level level;
    private readonly RoomRules rules;
    private readonly int stepsPerSecond;
    private readonly List<Vector2> places = [];
    private readonly Dictionary<(int X, int Y), int> placesByKey = [];
    private readonly List<HashSet<int>> ways = [];
    private readonly HashSet<int> waysOut = [];
    private readonly Queue<int> waiting = new();
    private readonly HashSet<int> isWaiting = [];

    /// <param name="level">The level.</param>
    /// <param name="rules">How everything works.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="map">The map as it is, or null for the map of the level.</param>
    public LevelReach(Level level, RoomRules rules, int stepsPerSecond, TileMap? map = null)
    {
        this.level = level;
        this.rules = rules;
        this.stepsPerSecond = stepsPerSecond;
        Map = PaintPlatforms(map ?? level.Map);
    }

    /// <summary>Gets the map that is explored, with the earth that has been dug.</summary>
    public TileMap Map { get; }

    /// <summary>Gets the places in the list of seeds that she can get to.</summary>
    public HashSet<int> Seeds { get; } = [];

    public bool ReachesGoldenEgg { get; private set; }

    public bool ReachesExit { get; private set; }

    /// <summary>Gets every place where she can stand.</summary>
    public IReadOnlyList<Vector2> Places => places;

    /// <summary>Explores from a place.</summary>
    /// <param name="from">Where her feet are at first.</param>
    /// <param name="digs">Whether she digs wherever she can.</param>
    /// <param name="isFarEnough">Stops the search at a place for which this is true.</param>
    /// <returns>Whether the search was stopped that way.</returns>
    public bool Explore(Vector2 from, bool digs, Func<Vector2, bool>? isFarEnough = null)
    {
        Add(from);

        while (waiting.Count > 0)
        {
            int place = waiting.Dequeue();
            isWaiting.Remove(place);

            if (isFarEnough?.Invoke(places[place]) == true)
            {
                return true;
            }

            TryEveryMove(place);
            UsePlatforms(place);

            if (digs)
            {
                Dig(place);
            }
        }

        return false;
    }

    /// <summary>
    /// Finds the places from which she can never get to the exit again, and cannot fall out of the level either, which would bring her
    /// back to a checkpoint. It is only right after a search without digging.
    /// </summary>
    public IReadOnlyList<Vector2> FindTraps()
    {
        List<List<int>> waysBack = [.. places.Select(_ => new List<int>())];

        for (int from = 0; from < ways.Count; from++)
        {
            foreach (int to in ways[from])
            {
                waysBack[to].Add(from);
            }
        }

        HashSet<int> free = [.. waysOut];
        Queue<int> next = new(free);

        while (next.Count > 0)
        {
            foreach (int from in waysBack[next.Dequeue()].Where(free.Add))
            {
                next.Enqueue(from);
            }
        }

        return [.. places.Where((_, index) => !free.Contains(index))];
    }

    private int Add(Vector2 feet)
    {
        (int, int) key = ((int)MathF.Round(feet.X / SamePlace), (int)MathF.Round(feet.Y * 16f));

        if (!placesByKey.TryGetValue(key, out int place))
        {
            place = places.Count;
            places.Add(feet);
            ways.Add([]);
            placesByKey.Add(key, place);
            Wait(place);
        }

        return place;
    }

    private void Wait(int place)
    {
        if (isWaiting.Add(place))
        {
            waiting.Enqueue(place);
        }
    }

    private void TryEveryMove(int from)
    {
        float[] sides = [-1f, 1f];

        foreach (float side in sides)
        {
            foreach (int steps in (int[])[3, 6, 12])
            {
                Try(from, new Move(Direction: side, DirectionSteps: steps));
            }

            foreach (int jumpSteps in (int[])[2, 40])
            {
                foreach (int start in (int[])[0, 14, 22])
                {
                    foreach (int steps in (int[])[8, 16, 30, 70])
                    {
                        Try(from, new Move(Direction: side, DirectionStart: start, DirectionSteps: steps, JumpSteps: jumpSteps));
                    }
                }
            }

            foreach (int run in (int[])[8, 14])
            {
                Try(from, new Move(Direction: side, DirectionSteps: 80, JumpStart: run, JumpSteps: 40));
            }

            Try(from, new Move(Direction: side, DirectionSteps: 30, JumpSteps: 2, Down: 1f));
        }

        Try(from, new Move(JumpSteps: 40));
        Try(from, new Move(JumpSteps: 2, Down: 1f));
    }

    private void Try(int from, Move move)
    {
        PlatformerCharacter character = CreateCharacter(places[from]);
        int moveSteps = Math.Max(move.DirectionStart + move.DirectionSteps, move.JumpStart + move.JumpSteps);

        for (int step = 0; step < moveSteps + MostStepsToLand; step++)
        {
            bool isDirectionHeld = step >= move.DirectionStart && step < move.DirectionStart + move.DirectionSteps;
            bool isJumpHeld = step >= move.JumpStart && step < move.JumpStart + move.JumpSteps;
            character.Step(new CharacterInput(
                isDirectionHeld ? move.Direction : 0f,
                IsJumpPressed: move.JumpSteps > 0 && step == move.JumpStart,
                IsJumpHeld: isJumpHeld,
                Down: step <= move.JumpStart ? move.Down : 0f));

            TouchArea hero = TouchArea.At(character.Feet, rules.Feel.Size.TilesWide, rules.Feel.Size.TilesHigh);

            if (IsHurt(hero))
            {
                return;
            }

            Collect(hero);

            if (IsAtExit(character, hero))
            {
                ReachesExit = true;
                waysOut.Add(from);
                return;
            }

            if (character.Feet.Y < -rules.Feel.Size.TilesHigh)
            {
                waysOut.Add(from);
                return;
            }

            if (step >= moveSteps && character.IsOnGround && character.Speed.X == 0f)
            {
                ways[from].Add(Add(character.Feet));
                return;
            }
        }
    }

    private bool IsHurt(TouchArea hero)
    {
        IReadOnlyList<Vector2> spikes = level.Contents.Spikes;

        for (int index = 0; index < spikes.Count; index++)
        {
            if (hero.Overlaps(TouchArea.At(spikes[index], rules.Play.Touching.Spikes)))
            {
                return true;
            }
        }

        return false;
    }

    private bool IsAtExit(PlatformerCharacter character, TouchArea hero)
    {
        return level.Contents.Exit is Vector2 exit && character.IsOnGround
            && hero.Overlaps(TouchArea.At(exit, rules.Play.Touching.Exit));
    }

    private void Collect(TouchArea hero)
    {
        IReadOnlyList<Vector2> seeds = level.Contents.Seeds;

        for (int index = 0; index < seeds.Count; index++)
        {
            if (!Seeds.Contains(index) && hero.Overlaps(TouchArea.At(seeds[index], rules.Play.Touching.Seed)) && IsUncovered(seeds[index]))
            {
                Seeds.Add(index);
            }
        }

        if (level.Contents.GoldenEgg is Vector2 egg && hero.Overlaps(TouchArea.At(egg, rules.Play.Touching.GoldenEgg)) && IsUncovered(egg))
        {
            ReachesGoldenEgg = true;
        }
    }

    /// <summary>Buried things are covered until their earth is dug. A platform that is painted here does not cover anything.</summary>
    private bool IsUncovered(Vector2 place)
    {
        return Map.GetShape((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y)) != TileShape.Solid;
    }

    private void UsePlatforms(int from)
    {
        Vector2 feet = places[from];

        foreach (PlatformRoute route in level.Contents.Platforms)
        {
            Vector2[] ends = [route.UpperLeft, route.UpperLeft + route.Way];

            for (int end = 0; end < ends.Length; end++)
            {
                if (feet.Y == ends[end].Y && feet.X > ends[end].X && feet.X < ends[end].X + route.TilesWide)
                {
                    Vector2 there = ends[1 - end] + new Vector2(feet.X - ends[end].X, 0f);
                    CollectOnTheWay(feet, there);
                    ways[from].Add(Add(there));
                }
            }
        }
    }

    /// <summary>On a platform she goes past things in the air.</summary>
    private void CollectOnTheWay(Vector2 from, Vector2 to)
    {
        const float LooksPerTile = 4f;
        int looks = (int)MathF.Ceiling(Vector2.Distance(from, to) * LooksPerTile);

        for (int look = 0; look <= looks; look++)
        {
            Vector2 feet = Vector2.Lerp(from, to, (float)look / looks);
            Collect(TouchArea.At(feet, rules.Feel.Size.TilesWide, rules.Feel.Size.TilesHigh));
        }
    }

    private void Dig(int place)
    {
        DigWith(places[place], direction: 1f, down: 0f);
        DigWith(places[place], direction: -1f, down: 0f);
        DigWith(places[place], direction: 0f, down: 1f);
    }

    private void DigWith(Vector2 feet, float direction, float down)
    {
        if (!HasLooseEarthNear(feet))
        {
            return;
        }

        PlatformerCharacter character = CreateCharacter(feet);

        if (direction != 0f)
        {
            // The smallest push turns her.
            character.Step(new CharacterInput(direction * 0.01f, IsJumpPressed: false, IsJumpHeld: false, Down: 0f));
        }

        Digger digger = new(Map, level.LooseEarth, rules.Play.Digging, rules.Feel.Size, new RoomEvents(), stepsPerSecond);
        CharacterInput standing = new(0f, IsJumpPressed: false, IsJumpHeld: false, down);
        digger.Step(character, new HeroInput(standing, IsDigPressed: true, IsDigHeld: false));

        for (int step = 0; step < StepsForASwing && digger.DugCount == 0; step++)
        {
            digger.Step(character, new HeroInput(standing, IsDigPressed: false, IsDigHeld: false));
        }

        if (digger.DugCount > 0)
        {
            // What can be done from the places nearby is different now.
            for (int index = 0; index < places.Count; index++)
            {
                if (Math.Abs(places[index].X - feet.X) <= 8f)
                {
                    Wait(index);
                }
            }
        }
    }

    private bool HasLooseEarthNear(Vector2 feet)
    {
        for (int column = (int)feet.X - 1; column <= (int)feet.X + 1; column++)
        {
            for (int row = (int)MathF.Floor(feet.Y) - 1; row <= (int)MathF.Floor(feet.Y) + 2; row++)
            {
                if (level.LooseEarth.Contains(column, row) && Map.GetShape(column, row) == TileShape.Solid)
                {
                    return true;
                }
            }
        }

        return false;
    }

    private PlatformerCharacter CreateCharacter(Vector2 feet)
    {
        return new PlatformerCharacter(Map, rules.Feel, feet, stepsPerSecond);
    }

    private TileMap PaintPlatforms(TileMap map)
    {
        TileShape[,] shapes = new TileShape[map.Columns, map.Rows];

        for (int column = 0; column < map.Columns; column++)
        {
            for (int row = 0; row < map.Rows; row++)
            {
                shapes[column, row] = map.GetShape(column, row);
            }
        }

        foreach (PlatformRoute route in level.Contents.Platforms)
        {
            foreach (Vector2 upperLeft in (Vector2[])[route.UpperLeft, route.UpperLeft + route.Way])
            {
                for (int column = (int)upperLeft.X; column < (int)upperLeft.X + route.TilesWide; column++)
                {
                    shapes[column, (int)upperLeft.Y - 1] = TileShape.Ledge;
                }
            }
        }

        return new TileMap(shapes, map.Marks);
    }

    /// <summary>Some buttons held for some steps. After them she is left alone until she stands still.</summary>
    private readonly record struct Move(
        float Direction = 0f, int DirectionStart = 0, int DirectionSteps = 0, int JumpStart = 0, int JumpSteps = 0, float Down = 0f);
}
