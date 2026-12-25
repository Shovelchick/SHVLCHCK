using Shvlchck.Games.Spadework.Platforming;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Spadework.Tests.TileMaps;

namespace Shvlchck.Spadework.Tests.Platforming;

/// <summary>Tries each help at the last moment in which it works, and one step or one subpixel later.</summary>
public sealed class JumpHelpTests
{
    private const float HalfWidth = 0.3125f;
    private const float Subpixel = 1f / Subpixels.PerTile;

    private static readonly TileMap Cliff = MapDrawing.Read([.. Enumerable.Repeat("........", 6), "####....", "####....", "########"]);

    /// <summary>With 0.1 seconds there are 6 steps in which a jump still works.</summary>
    [Theory]
    [InlineData(0.1f, 1, true)]
    [InlineData(0.1f, 6, true)]
    [InlineData(0.1f, 7, false)]
    [InlineData(0f, 1, false)]
    public void AJumpStillWorksShortlyAfterAnEdge(float seconds, int stepsAfterEdge, bool isJumpExpected)
    {
        CharacterFeel feel = WithHelps(TestFeel.WithSpeed(3f), helps => helps with { SecondsToJumpAfterEdge = seconds });
        Walker walker = new(Cliff, feel, 3f, 3f);

        walker.HoldUntil(() => !walker.IsOnGround, direction: 1f);
        walker.Hold(stepsAfterEdge - 1);
        float heightBefore = walker.Feet.Y;
        walker.Hold(1, jump: true);

        Assert.Equal(isJumpExpected, walker.Speed.Y > 0f);

        if (isJumpExpected)
        {
            // It is a whole jump, from where the character is by then.
            walker.HoldUntil(() => walker.Speed.Y <= 0f, jump: true);
            Assert.Equal(heightBefore + feel.Jump.TilesHigh, walker.Feet.Y, 0.02f);
        }
    }

    /// <summary>The time after an edge is for walking off, and not for a second jump.</summary>
    [Fact]
    public void AJumpOffAnEdgeIsNotFollowedByAnother()
    {
        Walker walker = new(Cliff, TestFeel.WithSpeed(3f), 3f, 3f);

        walker.HoldUntil(() => !walker.IsOnGround, direction: 1f);
        walker.Hold(1, jump: true).Hold(1);
        float speed = walker.Speed.Y;
        walker.Hold(1, jump: true);

        Assert.True(walker.Speed.Y < speed);
    }

    /// <summary>With 0.15 seconds the button can go down 9 steps before the first one that begins on the ground.</summary>
    [Theory]
    [InlineData(0.15f, 9, true)]
    [InlineData(0.15f, 1, true)]
    [InlineData(0.15f, 10, false)]
    [InlineData(0f, 1, false)]
    [InlineData(0f, 0, true)]
    public void AJumpPressedShortlyBeforeLandingCounts(float seconds, int stepsBefore, bool isJumpExpected)
    {
        CharacterFeel feel = WithHelps(TestFeel.Normal, helps => helps with { SecondsToJumpBeforeLanding = seconds });
        Walker measured = new(Cliff, feel, 2f, 7f);
        int stepsToGround = measured.HoldUntil(() => measured.IsOnGround);

        Walker walker = new(Cliff, feel, 2f, 7f);
        walker.Hold(stepsToGround - stepsBefore).Hold(1, jump: true).Hold(stepsBefore, jump: true);

        Assert.Equal(isJumpExpected, walker.Speed.Y > 0f);
    }

    /// <summary>Someone who taps before landing wants a low jump, and it does not matter that the button is up again by then.</summary>
    [Fact]
    public void ATapBeforeLandingMakesTheLowestJump()
    {
        Walker measured = new(Cliff, TestFeel.Normal, 2f, 7f);
        int stepsToGround = measured.HoldUntil(() => measured.IsOnGround);

        Walker walker = new(Cliff, TestFeel.Normal, 2f, 7f);
        walker.Hold(stepsToGround - 5).Hold(1, jump: true).Hold(5);
        Assert.True(walker.Speed.Y > 0f);
        walker.HoldUntil(() => walker.Speed.Y <= 0f);

        Assert.Equal(3f + TestFeel.Normal.Jump.ShortestTilesHigh, walker.Feet.Y, 0.02f);
    }

    /// <summary>The block is above the columns from 3 to 5, and the character stands under one of its ends.</summary>
    /// <param name="nudge">The nudge in the data.</param>
    /// <param name="overlap">How far the head is under the block.</param>
    /// <param name="passes">Whether the character gets past the block.</param>
    [Theory]
    [InlineData(0.25f, Subpixel, true)]
    [InlineData(0.25f, 0.25f, true)]
    [InlineData(0.25f, 0.25f + Subpixel, false)]
    [InlineData(0f, Subpixel, false)]
    public void AHeadThatOnlyJustHitsACornerSlipsPastIt(float nudge, float overlap, bool passes)
    {
        TileMap map = MapDrawing.Read([.. Enumerable.Repeat("........", 4), "...##...", "........", "........", "........", "########"]);
        CharacterFeel feel = WithHelps(TestFeel.Normal, helps => helps with { CornerNudgeTiles = nudge });
        float left = 3f + overlap - HalfWidth;
        float right = 5f - overlap + HalfWidth;

        foreach ((float start, float beside) in new[] { (left, 3f - HalfWidth), (right, 5f + HalfWidth) })
        {
            Walker walker = new(map, feel, start, 1f);
            float highest = Jump(walker);

            Assert.Equal(passes ? beside : start, walker.Feet.X);
            Assert.Equal(passes ? 1f + feel.Jump.TilesHigh : 4f - feel.Size.TilesHigh, highest, 0.02f);
        }
    }

    /// <summary>Slipping back would only push the character under the block again.</summary>
    [Fact]
    public void ACharacterThatRunsSlipsOnlyForward()
    {
        TileMap map = MapDrawing.Read([.. Enumerable.Repeat("........", 4), "...##...", "........", "........", "........", "########"]);
        CharacterFeel feel = WithHelps(TestFeel.WithSpeed(0.5f), helps => helps with { CornerNudgeTiles = 0.25f });

        Walker towardBlock = new(map, feel, 3.1f - HalfWidth, 1f);
        Assert.Equal(4f - feel.Size.TilesHigh, Jump(towardBlock, direction: 1f), 0.02f);

        Walker awayFromBlock = new(map, feel, 4.8f + HalfWidth, 1f);
        Assert.Equal(1f + feel.Jump.TilesHigh, Jump(awayFromBlock, direction: 1f), 0.02f);
    }

    /// <summary>Nothing may push the character into a wall that is right beside the corner.</summary>
    [Fact]
    public void ThereIsNoSlipWithoutRoom()
    {
        TileMap map = MapDrawing.Read("....", "....", "#...", "#.#.", "#.#.", "#.#.", "####");
        CharacterFeel feel = TestFeel.Normal with { Size = new CharacterSize { TilesWide = 0.9f, TilesHigh = 1f } };
        Walker walker = new(map, feel, 1.5f, 1f);

        walker.Hold(1, jump: true).HoldUntil(() => walker.IsOnGround, jump: true);

        Assert.Equal((1.5f, 1f), (walker.Feet.X, walker.Feet.Y));
    }

    private static float Jump(Walker walker, float direction = 0f)
    {
        float highest = walker.Feet.Y;
        walker.Hold(1, direction, jump: true);

        while (walker.Speed.Y > 0f)
        {
            highest = Math.Max(highest, walker.Feet.Y);
            walker.Hold(1, direction, jump: true);
        }

        return Math.Max(highest, walker.Feet.Y);
    }

    private static CharacterFeel WithHelps(CharacterFeel feel, Func<JumpHelps, JumpHelps> change)
    {
        return feel with { Helps = change(feel.Helps) };
    }
}
