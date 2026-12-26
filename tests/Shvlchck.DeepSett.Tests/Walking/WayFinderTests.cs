using System.Numerics;
using Shvlchck.DeepSett.Tests.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Tests.Shared;
using Shvlchck.TileMaps;

namespace Shvlchck.DeepSett.Tests.Walking;

/// <summary>Finding the way around walls.</summary>
public sealed class WayFinderTests
{
    private static readonly BoxSize SmallBox = new() { TilesWide = 0.6f, TilesHigh = 0.4f };

    [Fact]
    public void InTheOpenTheWayIsStraight()
    {
        WayFinder way = new(TestFeel.CreateField(20, 20), SmallBox);
        way.LeadTo(new Vector2(15.3f, 12.1f));

        Assert.Equal(way.GoalFeet, way.FindNextFeet(new Vector2(2.2f, 3.7f)));
        Assert.Equal(new Vector2(15.3f, 11.9f), way.GoalFeet, new CloseEnough());
    }

    [Fact]
    public void TheWayLeadsThroughTheOnlyGap()
    {
        TileMap map = TestFeel.ReadMap(
            ".........",
            ".#######.",
            ".#.....#.",
            ".#.###.#.",
            ".#.#.#.#.",
            ".#...#...",
            ".#######.",
            ".........");
        WayFinder way = new(map, SmallBox);

        // The inside of the spiral is reached only from the right.
        way.LeadTo(new Vector2(4.5f, 3.5f));

        Assert.Equal(14, way.CountTilesLeft(way.GetFeetInTile((7, 2))));
        Assert.True(GoesThere(map, way, TestFeel.Usual with { Box = SmallBox }, way.GetFeetInTile((0, 0))));
    }

    [Fact]
    public void WithoutAWayThereIsNoNextPlace()
    {
        WayFinder way = new(TestFeel.ReadMap("..#..", "..#..", "..#.."), SmallBox);

        way.LeadTo(new Vector2(4.5f, 1.5f));

        Assert.Null(way.FindNextFeet(new Vector2(0.5f, 1.2f)));
        Assert.Equal(WayFinder.NoWay, way.CountTilesLeft(new Vector2(0.5f, 1.2f)));
    }

    /// <summary>
    /// On random maps, somebody gets to the goal from everywhere from where a simple search says that it
    /// can be reached, and from nowhere else. Somebody who is slow to turn must not swing to and fro in front of a gap forever.
    /// </summary>
    [Theory]
    [InlineData(0.6f, 0.4f, 0.1f)]
    [InlineData(0.95f, 0.6f, 0.25f)]
    [InlineData(WayFinder.LargestBox, WayFinder.LargestBox, 0.15f)]
    [InlineData(WayFinder.LargestBox, WayFinder.LargestBox, 0f)]
    public void EverybodyGetsToEveryPlaceThatCanBeReached(float width, float height, float secondsToChangeSpeed)
    {
        BoxSize box = new() { TilesWide = width, TilesHigh = height };
        WalkFeel feel = TestFeel.Usual with
        {
            Box = box,
            SecondsToFullSpeed = secondsToChangeSpeed,
            SecondsToStop = secondsToChangeSpeed,
            SecondsToTurn = secondsToChangeSpeed,
        };
        Random random = new(Seed: 11);
        int reached = 0;

        for (int round = 0; round < 60; round++)
        {
            TileMap map = RandomArena.Draw(random, wallShare: 0.35f).Map;
            WayFinder way = new(map, box);
            (int Column, int Row)[] free = [.. ListFreeTiles(map)];
            (int Column, int Row) goal = free[random.Next(free.Length)];
            way.LeadTo(new Vector2(goal.Column + (0.3f + (random.NextSingle() * 0.4f)), goal.Row + (0.3f + (random.NextSingle() * 0.4f))));
            HashSet<(int Column, int Row)> reachable = FindReachable(map, goal);

            foreach ((int Column, int Row) tile in random.GetItems(free, 6))
            {
                Vector2 start = way.GetFeetInTile(tile);
                bool canBeReached = reachable.Contains(tile);
                Assert.Equal(canBeReached, way.FindNextFeet(start) is not null);
                Assert.Equal(canBeReached, GoesThere(map, way, feel, start));
                reached += canBeReached ? 1 : 0;
            }
        }

        Assert.InRange(reached, 60, 350);
    }

    [Fact]
    public void FindingTheWayMakesNoGarbage()
    {
        WayFinder way = new(RandomArena.Draw(new Random(Seed: 5), wallShare: 0.3f).Map, SmallBox);
        Search();
        long before = GC.GetAllocatedBytesForCurrentThread();

        Search();

        Assert.Equal(0, GC.GetAllocatedBytesForCurrentThread() - before);

        void Search()
        {
            for (int column = 0; column < 14; column++)
            {
                way.LeadTo(new Vector2(column + 0.5f, 5.5f));
                _ = way.FindNextFeet(new Vector2(3.5f, 2.5f));
            }
        }
    }

    /// <summary>Walks to the goal, one place after the other, and checks that it never gets into a wall.</summary>
    private static bool GoesThere(TileMap map, WayFinder way, WalkFeel feel, Vector2 start)
    {
        const int MostSteps = 1500;
        const float SmallDistance = 0.05f;
        Walker walker = new(map, feel, start, TestFeel.StepsPerSecond);

        for (int step = 0; step < MostSteps; step++)
        {
            if (Vector2.Distance(walker.Feet, way.GoalFeet) < SmallDistance)
            {
                return true;
            }

            if (way.FindNextFeet(walker.Feet) is not Vector2 next)
            {
                return false;
            }

            walker.StepTo(next);
            Assert.False(
                GroundCheck.IsInsideGround(map, feel.Box.TilesWide, feel.Box.TilesHigh, walker.Feet), $"It is in a wall at {walker.Feet}.");
        }

        Assert.Fail($"It is stuck at {walker.Feet} on the way from {start} to {way.GoalFeet}.");
        return false;
    }

    private static IEnumerable<(int Column, int Row)> ListFreeTiles(TileMap map)
    {
        return Enumerable.Range(0, map.Columns)
            .SelectMany(column => Enumerable.Range(0, map.Rows).Select(row => (column, row)))
            .Where(tile => map.GetShape(tile.column, tile.row) == TileShape.Empty);
    }

    /// <summary>Spreads out from a tile until nothing new is found, which is slow and simple.</summary>
    private static HashSet<(int Column, int Row)> FindReachable(TileMap map, (int Column, int Row) start)
    {
        HashSet<(int Column, int Row)> reachable = [start];
        int before;

        do
        {
            before = reachable.Count;
            reachable.UnionWith([.. ListFreeTiles(map).Where(tile => reachable.Any(other =>
                Math.Abs(other.Column - tile.Column) + Math.Abs(other.Row - tile.Row) == 1))]);
        }
        while (reachable.Count > before);

        return reachable;
    }

    private sealed class CloseEnough : IEqualityComparer<Vector2>
    {
        public bool Equals(Vector2 first, Vector2 second)
        {
            return Vector2.Distance(first, second) < 0.01f;
        }

        public int GetHashCode(Vector2 vector)
        {
            return 0;
        }
    }
}
