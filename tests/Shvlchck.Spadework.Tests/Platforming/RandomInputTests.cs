using System.Numerics;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

/// <summary>Presses buttons at random, and checks after each step that the character is not inside the ground.</summary>
/// <remarks>The random numbers begin with a fixed seed, so a mistake can be found again.</remarks>
public sealed class RandomInputTests
{
    private const int StepsPerMap = 2000;

    /// <summary>All kinds of tiles in one room, like the test room of the game.</summary>
    private static readonly TileMap Room = MapDrawing.Read(
        "....................",
        "....................",
        "...............rR###",
        "..===..........#####",
        "...........###......",
        "....................",
        ".....===........d===",
        "...............d#...",
        "...rR#Ll.d#b..d##...",
        "####################");

    [Theory]
    [InlineData(1, 7f)]
    [InlineData(2, 7f)]
    [InlineData(3, 7f)]
    [InlineData(4, 30f)]
    [InlineData(5, 100f)]
    public void TheCharacterIsNeverInsideTheGroundOfTheRoom(int seed, float speed)
    {
        CharacterFeel feel = CreateFastFeel(speed);

        AssertStaysOutOfGround(Room, feel, new Vector2(1.5f, 1f), new Random(seed), steps: 10_000);
    }

    /// <summary>Nobody would draw such maps, and they have every possible neighborhood of tiles.</summary>
    [Theory]
    [InlineData(11, 0.625f, 1.875f)]
    [InlineData(12, 1f, 1f)]
    [InlineData(13, 0.1f, 0.5f)]
    [InlineData(14, 0.9f, 2.3f)]
    public void TheCharacterIsNeverInsideTheGroundOfRandomMaps(int seed, float width, float height)
    {
        Random random = new(seed);
        int playedMaps = 0;

        while (playedMaps < 40)
        {
            TileMap map = CreateRandomMap(random);
            CharacterFeel feel = CreateFastFeel(random.Next(3, 60)) with
            {
                Size = new CharacterSize { TilesWide = width, TilesHigh = height },
            };

            if (FindRoom(map, feel.Size, random) is Vector2 start)
            {
                AssertStaysOutOfGround(map, feel, start, random, StepsPerMap);
                playedMaps++;
            }
        }
    }

    /// <summary>Each button stays as it is for some steps, as with a person.</summary>
    private static void AssertStaysOutOfGround(TileMap map, CharacterFeel feel, Vector2 start, Random random, int steps)
    {
        Walker walker = new(map, feel, start.X, start.Y);
        List<string> lastInputs = [];

        for (int step = 0; step < steps;)
        {
            int count = random.Next(1, 30);
            float direction = random.Next(-2, 3) / 2f;
            bool jump = random.Next(2) == 0;
            float down = random.Next(3) == 0 ? 1f : 0f;
            lastInputs.Add($"{count} steps: direction {direction}, jump {jump}, down {down}");

            for (int held = 0; held < count; held++, step++)
            {
                walker.Hold(1, direction, jump, down);

                if (GroundCheck.IsInsideGround(map, feel.Size.TilesWide, feel.Size.TilesHigh, walker.Feet))
                {
                    Assert.Fail(
                        $"The feet are at {walker.Feet} after step {step}, in:\n{Describe(map)}\nThe last inputs were:\n"
                        + string.Join('\n', lastInputs.TakeLast(3)));
                }
            }

            // Many maps have holes, and the way down has no end.
            if (walker.Feet.Y < -5f)
            {
                walker = new Walker(map, feel, start.X, start.Y);
            }
        }
    }

    private static CharacterFeel CreateFastFeel(float speed)
    {
        return TestFeel.WithSpeed(speed) with
        {
            Jump = TestFeel.Normal.Jump with { FastestFallTilesPerSecond = Math.Max(20f, 2f * speed) },
        };
    }

    private static TileMap CreateRandomMap(Random random)
    {
        const int Columns = 12;
        const int Rows = 9;
        TileShape[] shapes = Enum.GetValues<TileShape>();
        TileShape[,] tiles = new TileShape[Columns, Rows];

        for (int column = 0; column < Columns; column++)
        {
            for (int row = 0; row < Rows; row++)
            {
                // Half of the tiles are empty, so that there is room to move.
                tiles[column, row] = random.Next(2) == 0 ? TileShape.Empty : random.GetItems(shapes, 1)[0];
            }
        }

        return new TileMap(tiles, []);
    }

    private static Vector2? FindRoom(TileMap map, CharacterSize size, Random random)
    {
        for (int attempt = 0; attempt < 50; attempt++)
        {
            Vector2 place = new(random.Next(1, map.Columns) + 0.5f, random.Next(0, map.Rows));

            if (TileBox.Fits(map, size.TilesWide, size.TilesHigh, place))
            {
                return place;
            }
        }

        return null;
    }

    private static string Describe(TileMap map)
    {
        Dictionary<TileShape, char> characters = MapDrawing.Legend.ToDictionary(entry => entry.Value, entry => entry.Key);
        IEnumerable<string> rows = Enumerable.Range(0, map.Rows).Reverse().Select(
            row => string.Concat(Enumerable.Range(0, map.Columns).Select(column => characters[map.GetShape(column, row)])));
        return string.Join('\n', rows);
    }
}
