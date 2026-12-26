using System.Numerics;
using Shvlchck.Tests.Shared;

namespace Shvlchck.TileMaps.Tests;

/// <summary>
/// Walks small and large boxes through maps that are seen from above, at any angle and speed, and compares each move with how far
/// a second, simpler calculation says that the box can go.
/// </summary>
/// <remarks>
/// A box goes one subpixel up when that is enough to pass something at its side, because this is how it walks up slopes. From above
/// it means that a corner which is hit by a single subpixel does not stop the box. The second calculation does the same.
/// </remarks>
public sealed class FreeWalkTests
{
    private const int MapSize = 24;
    private const int WalksPerSize = 60;
    private const int MovesPerWalk = 120;

    [Theory]
    [InlineData(0.25f, 0.25f)]
    [InlineData(0.625f, 0.375f)]
    [InlineData(1f, 1f)]
    [InlineData(1.5f, 0.75f)]
    [InlineData(2f, 2f)]
    [InlineData(3.25f, 1.5f)]
    public void ABoxGoesExactlyAsFarAsTheRoomInFrontOfIt(float width, float height)
    {
        Random random = new(Seed: 35);

        for (int walk = 0; walk < WalksPerSize; walk++)
        {
            TileMap map = CreateRandomMap(random, solidShare: width > 1f ? 0.04 : 0.2);
            TileBox box = new(map, width, height, FindFreePlace(map, width, height, random));

            for (int move = 0; move < MovesPerWalk; move++)
            {
                Vector2 way = ChooseWay(random);
                Vector2 before = box.BottomCenter;
                Vector2 expected = GoSideways(map, before, width, height, before.X + way.X);

                bool isFreeAtSide = box.MoveSideways(way.X, staysOnGround: false);

                Assert.Equal(expected, box.BottomCenter);
                Assert.Equal(expected.X == before.X + way.X, isFreeAtSide);

                float goalY = expected.Y + way.Y;
                expected.Y += LimitToRoom(map, expected, width, height, way.Y, isSideways: false);
                bool isFreeAhead = way.Y > 0f ? box.MoveUp(way.Y) : box.MoveDown(-way.Y);

                Assert.Equal(expected, box.BottomCenter);
                Assert.Equal(expected.Y == goalY, isFreeAhead);
                Assert.True(box.IsFree);
            }
        }
    }

    /// <summary>The box is exactly as wide as the way, and leans against its walls at every angle.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void ABoxThatFillsAWayDoesNotCatchOnItsWalls(int tilesWide)
    {
        const int Length = 30;
        const float DistancePerStep = 0.125f;
        TileMap alongRow = Close(MapDrawing.Read([.. Enumerable.Repeat(new string('.', Length), tilesWide)]));
        TileMap alongColumn = Close(MapDrawing.Read([.. Enumerable.Repeat(new string('.', tilesWide), Length)]));

        foreach (float lean in new[] { -3f, -0.5f, 0f, 0.01f, 1f, 8f })
        {
            TileBox sideways = new(alongRow, tilesWide, tilesWide, new Vector2(tilesWide / 2f, 0f));
            TileBox upward = new(alongColumn, tilesWide, tilesWide, new Vector2(tilesWide / 2f, 0f));

            for (int step = 1; step <= 100; step++)
            {
                Assert.True(sideways.MoveSideways(DistancePerStep, staysOnGround: false));
                _ = lean > 0f ? sideways.MoveUp(lean) : sideways.MoveDown(-lean);
                upward.MoveSideways(lean, staysOnGround: false);
                Assert.True(upward.MoveUp(DistancePerStep));

                Assert.Equal(new Vector2((tilesWide / 2f) + (step * DistancePerStep), 0f), sideways.BottomCenter);
                Assert.Equal(new Vector2(tilesWide / 2f, step * DistancePerStep), upward.BottomCenter);
            }
        }
    }

    private static TileMap CreateRandomMap(Random random, double solidShare)
    {
        TileShape[,] shapes = new TileShape[MapSize, MapSize];

        for (int column = 0; column < MapSize; column++)
        {
            for (int row = 0; row < MapSize; row++)
            {
                shapes[column, row] = random.NextDouble() < solidShare ? TileShape.Solid : TileShape.Empty;
            }
        }

        return Close(new TileMap(shapes));
    }

    private static TileMap Close(TileMap map)
    {
        map.IsSolidAboveAndBelow = true;
        return map;
    }

    private static Vector2 FindFreePlace(TileMap map, float width, float height, Random random)
    {
        while (true)
        {
            Vector2 place = new(RoundToSubpixels(random.NextSingle() * MapSize), RoundToSubpixels(random.NextSingle() * MapSize));

            if (!Overlaps(map, place, width, height))
            {
                return place;
            }
        }
    }

    /// <summary>Any angle, and from one subpixel to farther than the map is wide.</summary>
    private static Vector2 ChooseWay(Random random)
    {
        float angle = random.NextSingle() * MathF.Tau;
        float distance = MathF.Pow(2f, (random.NextSingle() * 14f) - 9f);
        return new Vector2(RoundToSubpixels(MathF.Cos(angle) * distance), RoundToSubpixels(MathF.Sin(angle) * distance));
    }

    /// <summary>Whole subpixels are exact, so the expected place is too.</summary>
    private static float RoundToSubpixels(float tiles)
    {
        return MathF.Round(tiles * Subpixels.PerTile) / Subpixels.PerTile;
    }

    private static Vector2 GoSideways(TileMap map, Vector2 place, float width, float height, float goalX)
    {
        place.X += LimitToRoom(map, place, width, height, goalX - place.X, isSideways: true);

        if (place.X == goalX)
        {
            return place;
        }

        Vector2 oneSubpixelUp = place + (new Vector2(MathF.Sign(goalX - place.X), 1f) / Subpixels.PerTile);
        return Overlaps(map, oneSubpixelUp, width, height) ? place : GoSideways(map, oneSubpixelUp, width, height, goalX);
    }

    /// <summary>Finds the nearest side of a solid tile in the way. Tiles outside the map are solid.</summary>
    private static float LimitToRoom(TileMap map, Vector2 place, float width, float height, float way, bool isSideways)
    {
        (float left, float right) = (place.X - (width / 2f), place.X + (width / 2f));
        (float bottom, float top) = (place.Y, place.Y + height);
        float limited = way;

        for (int column = -1; column <= map.Columns; column++)
        {
            for (int row = -1; row <= map.Rows; row++)
            {
                bool isBesideTheWay = isSideways ? row >= top || row + 1 <= bottom : column >= right || column + 1 <= left;

                if (map.GetShape(column, row) == TileShape.Empty || isBesideTheWay)
                {
                    continue;
                }

                float roomForward = isSideways ? column - right : row - top;
                float roomBackward = isSideways ? column + 1 - left : row + 1 - bottom;

                if (way > 0f && roomForward >= 0f)
                {
                    limited = MathF.Min(limited, roomForward);
                }
                else if (way < 0f && roomBackward <= 0f)
                {
                    limited = MathF.Max(limited, roomBackward);
                }
            }
        }

        return limited;
    }

    private static bool Overlaps(TileMap map, Vector2 place, float width, float height)
    {
        for (int column = (int)MathF.Floor(place.X - (width / 2f)); column < place.X + (width / 2f); column++)
        {
            for (int row = (int)MathF.Floor(place.Y); row < place.Y + height; row++)
            {
                if (map.GetShape(column, row) != TileShape.Empty)
                {
                    return true;
                }
            }
        }

        return false;
    }
}
