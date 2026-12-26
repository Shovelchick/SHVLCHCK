using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Hero;
using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;

namespace Shvlchck.Spadework.Tests.Rules;

public sealed class DiggingTests
{
    [Fact]
    public void TheEarthInFrontOfHerIsGoneWhenTheBladeHits()
    {
        RoomPlayer player = new(
            ".....",
            ".S%..",
            "#####");
        player.Hold(2);

        player.Hold(TestRules.StepsUntilHit, dig: true);
        Assert.Equal(TileShape.Solid, player.Room.Map.GetShape(2, 1));
        Assert.Equal(HeroAction.DigInFront, player.Room.Digger.Action);

        player.Hold(1);
        Assert.Equal(TileShape.Empty, player.Room.Map.GetShape(2, 1));
        Assert.Equal([RoomEventKind.DigStarted, RoomEventKind.LooseEarthDug], player.Events);
        Assert.Equal(new Vector2(2.5f, 1.5f), player.Room.Events.Current[^1].Place);
        Assert.False(player.Room.IsHeld);
    }

    [Fact]
    public void AtHerChestComesBeforeAtHerFeet()
    {
        RoomPlayer player = new(
            "..%..",
            ".S%..",
            "#####");
        player.Hold(2);

        player.HoldUntil(() => player.Room.Digger.DugCount == 1, dig: true);
        Assert.Equal((TileShape.Empty, TileShape.Solid), (player.Room.Map.GetShape(2, 2), player.Room.Map.GetShape(2, 1)));

        // While the button is held, she goes on as long as there is something to dig.
        player.HoldUntil(() => player.Room.Digger.DugCount == 2, dig: true);
        player.Hold(100, dig: true);
        Assert.Equal(2, player.Count(RoomEventKind.DigStarted));
    }

    [Fact]
    public void SheDigsToTheSideThatSheFaces()
    {
        RoomPlayer player = new(
            ".....",
            "%.S%.",
            "#####");
        player.Hold(2).Hold(30, direction: -1f).Hold(30, dig: true);

        Assert.Equal((TileShape.Empty, TileShape.Solid), (player.Room.Map.GetShape(0, 1), player.Room.Map.GetShape(3, 1)));
    }

    [Fact]
    public void WithDownHeldSheDigsBelowAndFallsIntoTheHole()
    {
        RoomPlayer player = new(
            ".....",
            ".....",
            ".S...",
            "%%%%%",
            "%%%%%",
            "#####");
        player.Hold(2);

        player.HoldUntil(() => player.Feet.Y == 1f && player.Room.Character.IsOnGround, down: 1f, dig: true);

        Assert.Equal(2, player.Room.Digger.DugCount);
        Assert.Equal(1.5f, player.Feet.X, 0.01f);
    }

    /// <summary>Where she stands decides what is below her, and she must fall into the hole from everywhere.</summary>
    [Theory]
    [InlineData(-0.45f)]
    [InlineData(-0.3f)]
    [InlineData(-0.1f)]
    [InlineData(0f)]
    [InlineData(0.2f)]
    [InlineData(0.49f)]
    public void SheFallsIntoTheHoleFromEveryPlaceOnTheTile(float fromMiddle)
    {
        RoomPlayer player = new(
            ".......",
            "...S...",
            "%%%%%%%",
            "#######");
        player.Hold(2);
        player.Room.Character.Shift(fromMiddle);

        player.HoldUntil(() => player.Room.Character.Feet.Y == 1f, down: 1f, dig: true);

        Assert.Equal(1, player.Room.Digger.DugCount);
    }

    [Fact]
    public void OnTheEdgeOfAHoleSheDigsTheTileThatHoldsHer()
    {
        RoomPlayer player = new(
            ".....",
            ".S...",
            ".%.%.",
            "#####");
        player.Hold(2);
        player.Room.Character.Shift(0.7f);

        player.Hold(TestRules.StepsUntilHit + 1, down: 1f, dig: true);

        Assert.Equal(TileShape.Empty, player.Room.Map.GetShape(1, 1));
    }

    [Fact]
    public void HardGroundStaysAndSaysThatItWasHit()
    {
        RoomPlayer player = new(
            ".....",
            ".S#..",
            "#####");
        player.Hold(2).Hold(1, dig: true).Hold(30);

        Assert.Equal([RoomEventKind.DigStarted, RoomEventKind.HardGroundHit], player.Events);
        Assert.Equal(TileShape.Solid, player.Room.Map.GetShape(2, 1));

        player.Hold(1, down: 1f, dig: true).Hold(30);
        Assert.Equal(2, player.Count(RoomEventKind.HardGroundHit));
    }

    [Fact]
    public void SheCanBeatTheAirButDoesNotGoOnWithIt()
    {
        RoomPlayer player = new(
            ".....",
            ".S...",
            "#####");
        player.Hold(2).Hold(100, dig: true);

        Assert.Equal([RoomEventKind.DigStarted], player.Events);
    }

    [Fact]
    public void SheStandsUntilTheBladeHitsAndRunsAfterIt()
    {
        RoomPlayer player = new(
            "..........",
            ".S........",
            "##########");
        player.Hold(2).Hold(1, dig: true);
        float start = player.Feet.X;

        player.Hold(TestRules.StepsUntilHit - 1, direction: 1f);
        Assert.Equal(start, player.Feet.X);
        player.Hold(2, direction: 1f);
        Assert.True(player.Feet.X > start);
    }

    [Fact]
    public void AJumpEndsTheSwing()
    {
        RoomPlayer player = new(
            ".....",
            ".....",
            ".....",
            ".....",
            ".S%..",
            "#####");
        player.Hold(2).Hold(5, dig: true).Hold(60, jump: true);

        Assert.Equal(0, player.Room.Digger.DugCount);
        Assert.Equal([RoomEventKind.DigStarted, RoomEventKind.Jumped, RoomEventKind.Landed], player.Events);
    }

    [Fact]
    public void SheCannotDigInTheAir()
    {
        RoomPlayer player = new(
            ".....",
            ".....",
            ".....",
            ".....",
            ".S%..",
            "#####");
        player.Hold(2).Hold(10, jump: true).Hold(1, jump: true, dig: true).Hold(80);

        Assert.Equal(0, player.Count(RoomEventKind.DigStarted));
    }

    [Fact]
    public void ANewRunHasAllTheEarthAgain()
    {
        Level level = RoomDrawing.Read([".....", ".S%..", "#####"]);
        new RoomPlayer(level).Hold(2).Hold(30, dig: true);

        Assert.Equal(TileShape.Solid, new RoomPlayer(level).Room.Map.GetShape(2, 1));
    }

    /// <summary>
    /// She is put next to every loose tile of the real levels and on top of it, and digs. <see cref="RoomPlayer"/> looks after each
    /// step whether she is inside a block.
    /// </summary>
    [Fact]
    public void EveryLooseTileOfTheRealLevelsCanBeDug()
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        RoomRules rules = TestData.ReadRules(data);

        foreach (string fileName in LevelListFile.Read(data).GetFileNames(withTestLevels: true))
        {
            Level level = Level.Read(data, fileName, rules);
            HashSet<(int Column, int Row)> left = [.. FindLooseEarth(level)];
            TileMap map = level.Map.Copy();
            int before;

            // Digging makes room for getting at the next tiles.
            do
            {
                before = left.Count;

                foreach ((int column, int row) in left.ToList())
                {
                    if (CanDig(level, map, rules, column, row))
                    {
                        map.Clear(column, row);
                        left.Remove((column, row));
                    }
                }
            }
            while (left.Count < before);

            Assert.True(left.Count == 0, $"{fileName}: nobody can dig {string.Join(", ", left)}.");
        }
    }

    /// <summary>The picture of the blow and the rule are in two files, and must fit together.</summary>
    [Theory]
    [InlineData(HeroAnimation.DigInFront)]
    [InlineData(HeroAnimation.DigBelow)]
    public void TheEarthBreaksWhenTheBladeHitsItInThePicture(string animationName)
    {
        using GameData data = GameData.Open(typeof(SpadeworkGame).Assembly);
        int stepsPerSecond = data.ReadGameFile().StepsPerSecond;
        DiggingRules digging = RulesFile.Read(data).Digging;
        SpriteAnimation animation = HeroFile.Read(data).Sheet.Animations[animationName];

        float seconds = animationName == HeroAnimation.DigInFront ? digging.SecondsUntilHitInFront : digging.SecondsUntilHitBelow;

        Assert.Equal(
            MathF.Round(animation.FindFrame(HeroMoment.Dig)!.Value * stepsPerSecond / animation.FramesPerSecond!.Value),
            MathF.Round(seconds * stepsPerSecond));
    }

    private static IEnumerable<(int Column, int Row)> FindLooseEarth(Level level)
    {
        return Enumerable.Range(0, level.Map.Columns)
            .SelectMany(column => Enumerable.Range(0, level.Map.Rows).Select(row => (column, row)))
            .Where(tile => level.LooseEarth.Contains(tile.column, tile.row));
    }

    /// <summary>Tries it from the left, from the right and from above.</summary>
    private static bool CanDig(Level level, TileMap map, RoomRules rules, int column, int row)
    {
        CharacterSize size = rules.Feel.Size;

        // From the side, the tile can be at her feet or at her chest.
        (Vector2 Place, float Direction, float Down)[] attempts =
        [
            (new Vector2(column - 0.35f, row), 1f, 0f),
            (new Vector2(column - 0.35f, row - 1), 1f, 0f),
            (new Vector2(column + 1.35f, row), -1f, 0f),
            (new Vector2(column + 1.35f, row - 1), -1f, 0f),
            (new Vector2(column + 0.5f, row + 1), 0f, 1f),
        ];

        return attempts
            .Where(attempt => TileBox.Fits(map, size.TilesWide, size.TilesHigh, attempt.Place))
            .Any(attempt => Dig(attempt.Place, attempt.Direction, attempt.Down));

        bool Dig(Vector2 place, float direction, float down)
        {
            Level here = level with { Map = map, Start = place, Contents = new LevelContents() };
            RoomPlayer player = new(here, rules);
            player.Hold(1, direction);

            for (int swing = 0; swing < 3 && player.Room.Map.GetShape(column, row) == TileShape.Solid; swing++)
            {
                player.Hold(1, down: down, dig: true).Hold(30, down: down);
            }

            return player.Room.Map.GetShape(column, row) == TileShape.Empty;
        }
    }
}
