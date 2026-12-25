using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

/// <summary>Jumps on flat ground, and compares them with the heights and times in the data.</summary>
public sealed class JumpTests
{
    private const float Floor = 1f;

    /// <summary>The box moves in whole subpixels, and the rest of a number that is not exact can cost one more.</summary>
    private const float Tolerance = 2f / Subpixels.PerTile;

    private static readonly TileMap Field = MapDrawing.Read([.. Enumerable.Repeat("......", 60), "######"]);

    public static TheoryData<float, float, float, float, int> Jumps()
    {
        return new TheoryData<float, float, float, float, int>
        {
            { 3.25f, 1f, 0.38f, 0.32f, 60 },
            { 3.25f, 1f, 0.38f, 0.32f, 30 },
            { 3.25f, 1f, 0.38f, 0.32f, 120 },
            { 5f, 0.8f, 0.5f, 0.5f, 60 },
            { 1.5f, 1.5f, 0.21f, 0.4f, 60 },
            { 50f, 20f, 1f, 0.7f, 60 },
            { 2f, 0.7f, 0.123f, 0.077f, 60 },
        };
    }

    [Theory]
    [MemberData(nameof(Jumps))]
    public void ALongPressAndATapReachTheHeightsInTheData(float high, float shortest, float toTop, float toFall, int stepsPerSecond)
    {
        CharacterFeel feel = CreateFeel(high, shortest, toTop, toFall);

        // The top is within a step, and the test sees only the end of the step, when the character has fallen a little again.
        float stepSeconds = 1f / stepsPerSecond;
        float lowest = -Tolerance - (high / (toFall * toFall) * stepSeconds * stepSeconds);

        Assert.InRange(MeasureHeight(feel, stepsHeld: int.MaxValue, stepsPerSecond) - high, lowest, Tolerance);
        Assert.InRange(MeasureHeight(feel, stepsHeld: 1, stepsPerSecond) - shortest, lowest, Tolerance);
    }

    [Theory]
    [MemberData(nameof(Jumps))]
    public void TheWayUpAndTheWayDownTakeTheTimesInTheData(float high, float shortest, float toTop, float toFall, int stepsPerSecond)
    {
        Walker walker = new(Field, CreateFeel(high, shortest, toTop, toFall), 3f, Floor, stepsPerSecond);

        int stepsUp = walker.Hold(1, jump: true).HoldUntil(() => walker.Speed.Y <= 0f, jump: true) + 1;
        int stepsDown = walker.HoldUntil(() => walker.IsOnGround, jump: true);

        Assert.InRange(stepsUp, toTop * stepsPerSecond, (toTop * stepsPerSecond) + 1.01f);
        Assert.InRange(stepsUp + stepsDown, (toTop + toFall) * stepsPerSecond, ((toTop + toFall) * stepsPerSecond) + 1.01f);
        Assert.Equal(Floor, walker.Feet.Y);
    }

    [Fact]
    public void HoldingTheButtonLongerJumpsHigher()
    {
        CharacterFeel feel = TestFeel.Normal;
        int stepsToTop = (int)(feel.Jump.SecondsToTop * TestFeel.StepsPerSecond);
        List<float> heights = [.. Enumerable.Range(1, stepsToTop).Select(steps => MeasureHeight(feel, steps, TestFeel.StepsPerSecond))];

        Assert.Equal(heights.Order(), heights);
        Assert.True(heights.Distinct().Count() > stepsToTop / 2, $"The heights are {string.Join(", ", heights)}.");
    }

    [Fact]
    public void ALongFallGetsNoFasterThanTheDataSays()
    {
        Walker walker = new(Field, TestFeel.Normal, 3f, 55f);
        float fastest = TestFeel.Normal.Jump.FastestFallTilesPerSecond;

        walker.HoldUntil(() => walker.Speed.Y <= -fastest);
        float before = walker.Feet.Y;
        walker.Hold(6);

        Assert.Equal(-fastest, walker.Speed.Y);
        Assert.Equal(fastest * 6f / TestFeel.StepsPerSecond, before - walker.Feet.Y, Tolerance);
    }

    [Fact]
    public void TheHeadStopsAtACeiling()
    {
        TileMap map = MapDrawing.Read("######", "......", "......", "......", "######");
        Walker walker = new(map, TestFeel.Normal, 3f, Floor);

        int stepsToCeiling = walker.Hold(1, jump: true).HoldUntil(() => walker.Speed.Y <= 0f, jump: true);

        Assert.InRange(stepsToCeiling, 1, 8);
        Assert.Equal(4f - TestFeel.Normal.Size.TilesHigh, walker.Feet.Y);
        walker.HoldUntil(() => walker.IsOnGround);
        Assert.Equal(Floor, walker.Feet.Y);
    }

    /// <summary>Otherwise someone who holds the button for a high jump would hop again and again.</summary>
    [Fact]
    public void HoldingTheButtonJumpsOnlyOnce()
    {
        Walker walker = new(Field, TestFeel.Normal, 3f, Floor);

        walker.Hold(1, jump: true).HoldUntil(() => walker.IsOnGround, jump: true);
        walker.Hold(60, jump: true);

        Assert.Equal((true, Floor), (walker.IsOnGround, walker.Feet.Y));
    }

    [Fact]
    public void ThereIsNoSecondJumpInTheAir()
    {
        Walker once = new(Field, TestFeel.Normal, 3f, Floor);
        Walker twice = new(Field, TestFeel.Normal, 3f, Floor);

        once.Hold(5, jump: true).Hold(10);
        twice.Hold(5, jump: true).Hold(5).Hold(5, jump: true);

        Assert.Equal(once.Feet, twice.Feet);
    }

    /// <summary>The highest numbers that the schema allows make a very fast jump and a very fast fall.</summary>
    [Fact]
    public void TheFastestJumpAndFallGoThroughNothing()
    {
        CharacterFeel feel = TestFeel.Normal with
        {
            Jump = TestFeel.Normal.Jump with
            {
                TilesHigh = 50f,
                ShortestTilesHigh = 49f,
                SecondsToTop = 0.05f,
                SecondsToFall = 0.05f,
                FastestFallTilesPerSecond = 200f,
            },
        };
        TileMap map = MapDrawing.Read(["#..", .. Enumerable.Repeat("...", 40), "=..", .. Enumerable.Repeat("...", 5), "###", "..."]);
        Walker underCeiling = new(map, feel, 0.5f, 2f);
        Walker inTheOpen = new(map, feel, 2.5f, 2f);

        // It passes the ledge on the way up, stops at the ceiling, and lands on the ledge.
        underCeiling.Hold(1, jump: true).HoldUntil(() => underCeiling.Speed.Y <= 0f, jump: true);
        Assert.Equal(48f - feel.Size.TilesHigh, underCeiling.Feet.Y);
        underCeiling.HoldUntil(() => underCeiling.IsOnGround);
        Assert.Equal(8f, underCeiling.Feet.Y);

        inTheOpen.Hold(1, jump: true).HoldUntil(() => inTheOpen.IsOnGround);
        Assert.Equal(2f, inTheOpen.Feet.Y);
    }

    [Theory]
    [InlineData(0.01f, 1f, "'secondsToTop' is 0.01, but it must be longer than one step")]
    [InlineData(0.4f, 3.5f, "'shortestTilesHigh' is 3.5, which is more than 'tilesHigh' with 3.25")]
    [InlineData(0.4f, 0.2f, "'shortestTilesHigh' is 0.2, but a jump rises 0.27 tiles in its first step already")]
    public void NumbersThatDoNotFitTogetherAreExplained(float secondsToTop, float shortest, string expected)
    {
        CharacterFeel feel = CreateFeel(3.25f, shortest, secondsToTop, secondsToFall: 0.3f);

        Assert.Contains(expected, PlatformerCharacter.FindMistake(feel, TestFeel.StepsPerSecond));
    }

    private static CharacterFeel CreateFeel(float high, float shortest, float secondsToTop, float secondsToFall)
    {
        JumpFeel jump = TestFeel.Normal.Jump with
        {
            TilesHigh = high,
            ShortestTilesHigh = shortest,
            SecondsToTop = secondsToTop,
            SecondsToFall = secondsToFall,
            FastestFallTilesPerSecond = 200f,
        };
        return TestFeel.Normal with { Jump = jump };
    }

    private static float MeasureHeight(CharacterFeel feel, int stepsHeld, int stepsPerSecond)
    {
        Walker walker = new(Field, feel, 3f, Floor, stepsPerSecond);
        float highest = Floor;
        int step = 0;

        do
        {
            walker.Hold(1, jump: step < stepsHeld);
            highest = Math.Max(highest, walker.Feet.Y);
            step++;
        }
        while (!walker.IsOnGround);

        return highest - Floor;
    }
}
