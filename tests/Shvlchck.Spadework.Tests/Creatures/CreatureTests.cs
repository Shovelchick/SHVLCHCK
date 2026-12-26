using System.Numerics;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Spadework.Tests.Rules;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests.Creatures;

public sealed class CreatureTests
{
    [Fact]
    public void ABeetleTurnsAroundAtWallsAndEdges()
    {
        RoomPlayer player = new(
            "S........",
            "#........",
            ".#...B...",
            ".######..");
        Creature beetle = player.Room.Creatures.All[0];
        List<float> places = [];

        for (int step = 0; step < 1200; step++)
        {
            player.Hold(1);
            places.Add(beetle.Feet.X);
            Assert.Equal(1f, beetle.Feet.Y);
        }

        // At the left is a wall, and at the right the ground ends.
        Assert.Equal(2.4f, places.Min(), 0.05f);
        Assert.InRange(places.Max(), 6.5f, 7f);
        Assert.True(places.Count(place => place == places.Min()) > 10, "It should turn around for a moment.");
    }

    [Fact]
    public void ABeetleWalksOverSlopes()
    {
        RoomPlayer player = new(
            "S.........",
            "#.........",
            "...d#b.B..",
            "##########");
        Creature beetle = player.Room.Creatures.All[0];
        float highest = 0f;

        for (int step = 0; step < 400; step++)
        {
            player.Hold(1);
            highest = Math.Max(highest, beetle.Feet.Y);
        }

        Assert.Equal(2f, highest);
    }

    [Fact]
    public void AFrogHopsAndNeverIntoAPit()
    {
        RoomPlayer player = new(
            "S...........",
            "#...........",
            "............",
            "............",
            "......F.....",
            "..########..");
        Creature frog = player.Room.Creatures.All[0];
        HashSet<CreatureAction> actions = [];
        float highest = 0f;
        float farthest = 0f;

        for (int step = 0; step < 3000; step++)
        {
            player.Hold(1);
            actions.Add(frog.Action);
            highest = Math.Max(highest, frog.Feet.Y);
            farthest = Math.Max(farthest, Math.Abs(frog.Feet.X - 6.5f));
            Assert.True(frog.Feet.Y >= 1f, $"It fell into the pit at {frog.Feet}.");
        }

        Assert.Equal(1f + TestRules.Creatures.Frog.HopTilesHigh, highest, 0.15f);
        Assert.True(farthest >= 1.9f);
        Assert.Equal(
            [CreatureAction.Turn, CreatureAction.Sit, CreatureAction.Crouch, CreatureAction.Rise, CreatureAction.Fall, CreatureAction.Land],
            actions.Order());
    }

    [Fact]
    public void AFrogWithoutRoomHopsOnTheSpot()
    {
        RoomPlayer player = new(
            "S......",
            "#......",
            "..#.#..",
            "..#F#..",
            "..###..");
        Creature frog = player.Room.Creatures.All[0];

        for (int step = 0; step < 600; step++)
        {
            player.Hold(1);
            Assert.InRange(frog.Feet.X, 3.3f, 3.7f);
        }

        Assert.NotEqual(CreatureAction.Sit, frog.Action);
    }

    [Fact]
    public void ABeeStaysNearItsPlaceAndLooksWhereItFlies()
    {
        RoomPlayer player = new(
            "...........",
            "...........",
            ".....V.....",
            "...........",
            "...........",
            "S..........",
            "###########");
        Creature bee = player.Room.Creatures.All[0];
        BeeRules rules = TestRules.Creatures.Bee;
        int stepsLookingWrong = 0;
        float farthest = 0f;

        for (int step = 0; step < 1000; step++)
        {
            player.Hold(1);
            Vector2 away = bee.Feet - new Vector2(5.5f, 4f);
            farthest = Math.Max(farthest, Math.Abs(away.X));
            Assert.InRange(away.Y, -rules.TilesUpAndDown - 0.01f, rules.TilesUpAndDown + 0.01f);
            stepsLookingWrong += Math.Abs(bee.WalkedDistance) > 0.01f && bee.WalkedDistance > 0f != bee.FacesRight ? 1 : 0;
        }

        Assert.Equal(rules.TilesToEachSide, farthest, 0.02f);
        Assert.Equal(0, stepsLookingWrong);
    }

    [Theory]
    [InlineData('B')]
    [InlineData('F')]
    public void TouchingACreatureHurts(char creature)
    {
        RoomPlayer player = new(
            "..........",
            "..........",
            "..........",
            $".S..{creature}.....",
            "##########");

        player.HoldUntil(() => player.Count(RoomEventKind.Hurt) == 1, direction: 1f);

        Assert.Equal((2, 0), (player.Room.Health.HitsLeft, player.Room.Creatures.SquashedCount));
    }

    [Theory]
    [InlineData(false, 1f)]
    [InlineData(true, 3f)]
    public void JumpingOnACreatureRemovesItAndBouncesHer(bool holdsJump, float expectedHeight)
    {
        RoomPlayer player = new(
            ".....",
            ".....",
            ".....",
            ".S...",
            ".....",
            ".....",
            ".....",
            "#B#..",
            "###..");
        Creature beetle = player.Room.Creatures.All[0];

        player.HoldUntil(() => player.Count(RoomEventKind.CreatureStomped) == 1, jump: holdsJump);
        float start = player.Feet.Y;
        float highest = start;
        player.HoldUntil(
            () =>
            {
                highest = Math.Max(highest, player.Feet.Y);
                return player.Room.Character.IsOnGround;
            },
            jump: holdsJump);

        Assert.Equal(expectedHeight, highest - start, 0.15f);
        Assert.False(beetle.IsAlive);
        Assert.Equal((3, 1), (player.Room.Health.HitsLeft, player.Room.Creatures.SquashedCount));

        player.Hold(40);
        Assert.True(beetle.IsGone);
    }

    [Fact]
    public void SheCanJumpOnACreatureWhileNothingHurtsHer()
    {
        RoomPlayer player = new(
            ".....",
            ".S...",
            ".....",
            ".....",
            "#B#..",
            "###..");
        player.Room.Health.TakeHit();
        player.Room.Health.Restore();

        player.HoldUntil(() => player.Room.Creatures.SquashedCount == 1);

        Assert.True(player.Room.Health.IsSafe);
    }

    [Fact]
    public void ACreatureFallsWhenTheEarthBelowItIsGone()
    {
        RoomPlayer player = new(
            ".......",
            ".S.#B#.",
            "####%#.",
            "...#.#.",
            "...###.");
        Creature beetle = player.Room.Creatures.All[0];
        player.Hold(2);

        player.Room.Map.SetShape(4, 3, TileShape.Empty);
        player.Room.Map.SetShape(4, 2, TileShape.Empty);
        player.Hold(60);

        Assert.Equal(1f, beetle.Feet.Y);
    }
}
