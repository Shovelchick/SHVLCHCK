using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>Walks over every way in which pieces of ground can follow each other, in both directions.</summary>
public sealed class WalkingOverJoinsTests
{
    private const float Height = 1.875f;
    private const float Subpixel = 1f / Subpixels.PerTile;

    /// <summary>Flat ground at both ends, so that the box can stand there.</summary>
    private const int FlatColumns = 2;
    private const int FlatColumnsForWideBoxes = 4;

    /// <summary>Room for the pieces to go up and down.</summary>
    private const int MiddleRow = 6;
    private const int Rows = 14;

    /// <summary>
    /// The pieces of which all ground is made. For each column of a piece there is its tile, and how high its ground is at the
    /// left and the right, counted from where the piece begins.
    /// </summary>
    private static readonly Dictionary<string, (char Tile, float Left, float Right)[]> Pieces = new()
    {
        ["flat"] = [('#', 0f, 0f)],
        ["ledge"] = [('=', 0f, 0f)],
        ["steep up"] = [('d', 0f, 1f)],
        ["steep down"] = [('b', 0f, -1f)],
        ["gentle up"] = [('r', 0f, 0.5f), ('R', 0.5f, 1f)],
        ["gentle down"] = [('L', 0f, -0.5f), ('l', -0.5f, -1f)],
    };

    public static TheoryData<string, string, bool> AllJoins()
    {
        TheoryData<string, string, bool> joins = [];

        foreach (string first in Pieces.Keys)
        {
            foreach (string second in Pieces.Keys)
            {
                joins.Add(first, second, true);
                joins.Add(first, second, false);
            }
        }

        return joins;
    }

    /// <summary>
    /// With a third piece after each pair, the box is also on two joins at once. The middle of its lower side must be exactly on
    /// the line of the ground at every subpixel, which is a walk without any bump.
    /// </summary>
    /// <param name="first">The first piece.</param>
    /// <param name="second">The one after it.</param>
    /// <param name="isFilled">Whether everything below the pieces is solid, or empty.</param>
    [Theory]
    [MemberData(nameof(AllJoins))]
    public void TheBoxFollowsTheLineOfTheGround(string first, string second, bool isFilled)
    {
        foreach (string third in Pieces.Keys)
        {
            Ground ground = new([first, second, third], isFilled, FlatColumns);

            foreach (float width in new[] { 2f * Subpixel, 0.625f, 1f })
            {
                AssertWalkIsSmooth(ground, width, direction: 1);
                AssertWalkIsSmooth(ground, width, direction: -1);
            }
        }
    }

    /// <summary>A wide box rests on the highest ground below it, so its corners go into nothing and it catches on nothing.</summary>
    /// <param name="first">The first piece.</param>
    /// <param name="second">The one after it.</param>
    /// <param name="isFilled">Whether everything below the pieces is solid, or empty.</param>
    [Theory]
    [MemberData(nameof(AllJoins))]
    public void AWideBoxRestsOnTheHighestGroundBelowIt(string first, string second, bool isFilled)
    {
        foreach (string third in Pieces.Keys)
        {
            Ground ground = new([first, second, third], isFilled, FlatColumnsForWideBoxes);

            foreach (float width in new[] { 1f + (2f * Subpixel), 1.625f, 2.75f })
            {
                AssertWalkIsSmooth(ground, width, direction: 1);
                AssertWalkIsSmooth(ground, width, direction: -1);
            }
        }
    }

    private static void AssertWalkIsSmooth(Ground ground, float width, int direction)
    {
        // The part of the lower side that the ground holds: only the middle, or all of it.
        float halfHeldWidth = width > 1f ? width / 2f : 0f;
        float wayFromEdge = ground.FlatColumns / 2f;
        float start = direction > 0 ? wayFromEdge : ground.Columns - wayFromEdge;
        float end = ground.Columns - start;
        TileBox box = new(ground.Map, width, Height, new Vector2(start, ground.GetHeight(start)));

        while (box.BottomCenter.X != end)
        {
            float expectedX = box.BottomCenter.X + (direction * Subpixel);

            bool isStopped = !box.MoveSideways(direction * Subpixel, staysOnGround: true);

            // The box stands on whole subpixels, so on a gentle slope it can be half of one above the line.
            float aboveGround = box.BottomCenter.Y - ground.GetHighest(expectedX - halfHeldWidth, expectedX + halfHeldWidth);
            bool isOnLine = aboveGround is >= 0f and < Subpixel;

            if (isStopped || !box.IsOnGround || box.BottomCenter.X != expectedX || !isOnLine)
            {
                Assert.Fail($"The walk is not smooth at {box.BottomCenter}, {aboveGround} above the line of {ground}.");
            }
        }
    }

    /// <summary>Pieces of ground one after the other, between two flat ones.</summary>
    private sealed class Ground
    {
        private readonly string names;
        private readonly List<(float Left, float Right)> heights = [];

        public Ground(string[] pieces, bool isFilled, int flatColumns)
        {
            FlatColumns = flatColumns;
            names = $"{string.Join(", ", pieces)}, {(isFilled ? "with" : "without")} ground below";
            List<char> tiles = [];
            float height = MiddleRow;

            foreach (string piece in Enumerable.Repeat("flat", flatColumns).Concat(pieces).Concat(Enumerable.Repeat("flat", flatColumns)))
            {
                foreach ((char tile, float left, float right) in Pieces[piece])
                {
                    tiles.Add(tile);
                    heights.Add((height + left, height + right));
                }

                height = heights[^1].Right;
            }

            Map = MapDrawing.Read([.. Enumerable.Range(0, Rows).Select(index => DrawRow(tiles, Rows - 1 - index, isFilled))]);
        }

        public TileMap Map { get; }

        public int Columns => heights.Count;

        /// <summary>Gets how many flat columns there are at each end.</summary>
        public int FlatColumns { get; }

        public float GetHeight(float x)
        {
            int column = Math.Min((int)x, Columns - 1);
            return float.Lerp(heights[column].Left, heights[column].Right, x - column);
        }

        /// <summary>The ground is straight within each column, so its highest place is at an end or between two columns.</summary>
        public float GetHighest(float left, float right)
        {
            float highest = MathF.Max(GetHeight(left), GetHeight(right));

            for (int column = (int)MathF.Ceiling(left); column <= right; column++)
            {
                highest = MathF.Max(highest, GetHeight(column));
            }

            return highest;
        }

        public override string ToString()
        {
            return names;
        }

        private string DrawRow(List<char> tiles, int row, bool isFilled)
        {
            return string.Concat(tiles.Select((tile, column) =>
            {
                // The tile whose upper side is the ground, or the one that has the slope in it.
                int groundRow = (int)MathF.Ceiling(Math.Max(heights[column].Left, heights[column].Right)) - 1;
                return row == groundRow ? tile : isFilled && row < groundRow ? '#' : '.';
            }));
        }
    }
}
