using System.Numerics;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Platforms that carry her. <see cref="RoomPlayer"/> looks after each step whether she is inside the ground.</summary>
public sealed class PlatformTests
{
    private static readonly PlatformEntry ToTheRight = CreateEntry(tilesRight: 4f, tilesUp: 0f);
    private static readonly PlatformEntry Up = CreateEntry(tilesRight: 0f, tilesUp: 4f);

    [Fact]
    public void ItWaitsGoesToTheOtherEndAndComesBack()
    {
        MovingPlatform platform = new(new PlatformRoute(new Vector2(1f, 2f), 3, new Vector2(4f, 1f), 1f, 0.5f), stepsPerSecond: 60);

        Assert.Equal(new Vector2(1f, 2f), GetPlaceAfter(30));
        Assert.Equal(new Vector2(3f, 2.5f), GetPlaceAfter(30));
        Assert.Equal(new Vector2(5f, 3f), GetPlaceAfter(30));
        Assert.Equal(new Vector2(5f, 3f), GetPlaceAfter(30));
        Assert.Equal(new Vector2(1f, 2f), GetPlaceAfter(60));

        Vector2 GetPlaceAfter(int steps)
        {
            for (int step = 0; step < steps; step++)
            {
                platform.Step();
            }

            return platform.Ledge.UpperLeft;
        }
    }

    [Fact]
    public void ItCarriesHerToTheSide()
    {
        RoomPlayer player = RoomPlayer.WithPlatform(
            ToTheRight,
            "..........",
            "..........",
            ".S........",
            ".PP.......",
            "..........");

        for (int step = 0; step < 300; step++)
        {
            player.Hold(1);
            Assert.True(player.Room.Character.IsOnGround);
            Assert.Equal(0.5f, player.Feet.X - player.Room.Platforms[0].Ledge.UpperLeft.X, 0.01f);
            Assert.Equal(0f, player.Room.Character.WalkedDistance);
        }
    }

    [Fact]
    public void ItCarriesHerUpAndDown()
    {
        RoomPlayer player = RoomPlayer.WithPlatform(
            Up,
            "....",
            "....",
            "....",
            "....",
            "....",
            "....",
            ".S..",
            ".PP.",
            "....");

        for (int step = 0; step < 300; step++)
        {
            player.Hold(1);
            Assert.True(player.Room.Character.IsOnGround);
            Assert.Equal(player.Room.Platforms[0].Ledge.UpperLeft.Y, player.Feet.Y);
        }
    }

    /// <summary>The platform goes on under the wall, and she stays in front of it until nothing holds her.</summary>
    [Fact]
    public void AWallHoldsHerBackAndThePlatformGoesOn()
    {
        RoomPlayer player = RoomPlayer.WithPlatform(
            ToTheRight,
            "....#.....",
            "....#.....",
            ".S..#.....",
            "PP........",
            "..........");

        player.HoldUntil(() => player.Room.FallCount == 1);

        Assert.Equal(0, player.Room.BeatenCount);
    }

    /// <summary>A level file may not have such a platform, but the rule must hold without that.</summary>
    [Fact]
    public void ACeilingHoldsHerBackAndThePlatformGoesOn()
    {
        RoomPlayer player = CreateWithRoute(
            new PlatformRoute(new Vector2(0f, 2f), TilesWide: 2, new Vector2(0f, 4f), SecondsOneWay: 1f, SecondsWaiting: 0.5f),
            "......",
            "......",
            "......",
            "......",
            "#.....",
            "......",
            "......",
            "S.....",
            "......",
            "######");

        // It comes out through her feet, and she falls to the ground below.
        player.Hold(100);

        Assert.Equal(1f, player.Feet.Y);
        Assert.True(player.Room.Character.IsOnGround);
    }

    [Fact]
    public void OneThatComesUpFromBelowTakesHerAlong()
    {
        RoomPlayer player = CreateWithRoute(
            new PlatformRoute(new Vector2(1f, 2f), TilesWide: 2, new Vector2(0f, 4f), SecondsOneWay: 1f, SecondsWaiting: 0.5f),
            "......",
            "......",
            "......",
            "......",
            "......",
            ".S....",
            ".==...",
            "......",
            "......");

        player.Hold(100);

        Assert.Equal(6f, player.Feet.Y);
    }

    [Fact]
    public void OneThatComesDownOnHerHeadPassesHer()
    {
        RoomPlayer player = RoomPlayer.WithPlatform(
            CreateEntry(tilesRight: 0f, tilesUp: -3f),
            "......",
            ".PP...",
            "......",
            "......",
            ".S....",
            "######");

        player.Hold(100);

        Assert.Equal((1f, 3), (player.Feet.Y, player.Room.Health.HitsLeft));
    }

    [Fact]
    public void SheCanJumpOffAndDropThroughIt()
    {
        string[] rows =
        [
            ".....",
            ".....",
            ".....",
            ".S...",
            ".PP..",
            ".....",
            "#####",
        ];
        RoomPlayer jumper = RoomPlayer.WithPlatform(Up with { TilesUp = 1f }, rows);
        jumper.Hold(40).Hold(5, jump: true);
        Assert.True(jumper.Feet.Y > jumper.Room.Platforms[0].Ledge.UpperLeft.Y);
        Assert.Contains(RoomEventKind.Jumped, jumper.Events);

        RoomPlayer dropper = RoomPlayer.WithPlatform(Up with { TilesUp = -1f }, rows);
        dropper.Hold(35).Hold(40, down: 1f, jump: true);
        Assert.Equal(1f, dropper.Feet.Y);
    }

    /// <summary>Platforms go through everything here, which no level may have, and she digs, runs and jumps at random.</summary>
    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void NeitherPlatformsNorDiggingEverLeaveHerInsideTheGround(int seed)
    {
        Random random = new(seed);

        for (int map = 0; map < 25; map++)
        {
            RoomPlayer player = new(CreateRandomLevel(random));

            for (int change = 0; change < 60; change++)
            {
                player.Hold(
                    random.Next(1, 25),
                    direction: random.Next(-1, 2),
                    jump: random.Next(3) == 0,
                    down: random.Next(3) == 0 ? 1f : 0f,
                    dig: random.Next(2) == 0);
            }
        }
    }

    private static Level CreateRandomLevel(Random random)
    {
        const string Tiles = "......###%%%%==db";
        const int Columns = 14;
        string[] rows =
        [
            .. Enumerable.Range(0, 9).Select(_ => new string(random.GetItems<char>(Tiles, Columns))),
        ];

        // She needs room to begin with.
        rows[3] = $"...{rows[3][3..]}";
        rows[4] = $".S.{rows[4][3..]}";
        rows[5] = $"%%%{rows[5][3..]}";
        Level level = RoomDrawing.Read(rows);

        PlatformRoute[] routes =
        [
            .. Enumerable.Range(0, 5).Select(_ => new PlatformRoute(
                new Vector2(random.Next(0, Columns - 3), random.Next(1, 9)),
                random.Next(1, 4),
                new Vector2(random.Next(-6, 7), random.Next(-6, 7)),
                SecondsOneWay: 0.3f + random.NextSingle(),
                SecondsWaiting: random.NextSingle() / 2f)),
        ];
        return level with { Contents = level.Contents with { Platforms = routes } };
    }

    /// <summary>Makes a level whose platform goes where no level file lets one go.</summary>
    private static RoomPlayer CreateWithRoute(PlatformRoute route, params string[] rows)
    {
        Level level = RoomDrawing.Read(rows);
        return new RoomPlayer(level with { Contents = level.Contents with { Platforms = [route] } });
    }

    private static PlatformEntry CreateEntry(float tilesRight, float tilesUp)
    {
        return new PlatformEntry { TilesRight = tilesRight, TilesUp = tilesUp, SecondsOneWay = 1f, SecondsWaiting = 0.5f };
    }
}
