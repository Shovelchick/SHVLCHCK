using System.Numerics;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Walking;

public sealed class WalkerFacingTests
{
    [Theory]
    [InlineData(0f, -1f, nameof(Facing.Down))]
    [InlineData(0f, 1f, nameof(Facing.Up))]
    [InlineData(-1f, 0f, nameof(Facing.Left))]
    [InlineData(1f, 0f, nameof(Facing.Right))]
    [InlineData(0.05f, 0f, nameof(Facing.Right))]
    [InlineData(-0.4f, 0.6f, nameof(Facing.Up))]
    public void TheWalkerLooksWhereThePlayerSteers(float right, float up, string expected)
    {
        Walker walker = Create();
        walker.Step(new Vector2(right, up));
        Assert.Equal(expected, walker.Facing.ToString());

        walker.Step(Vector2.Zero);
        Assert.Equal(expected, walker.Facing.ToString());
    }

    /// <summary>With two keys, the side stays that belongs to the first one, as long as it is still held.</summary>
    [Fact]
    public void ADiagonalKeepsTheSideThatIsSeen()
    {
        Walker walker = Create();

        walker.Step(new Vector2(1f, 0f));
        walker.Step(new Vector2(1f, 1f));
        Assert.Equal(Facing.Right, walker.Facing);

        walker.Step(new Vector2(0f, 1f));
        walker.Step(new Vector2(1f, 1f));
        Assert.Equal(Facing.Up, walker.Facing);

        walker.Step(new Vector2(1f, -1f));
        Assert.NotEqual(Facing.Up, walker.Facing);
    }

    [Fact]
    public void AStickThatTremblesAroundADiagonalDoesNotFlicker()
    {
        Walker walker = Create();
        walker.Step(new Vector2(1f, 0f));

        for (int step = 0; step < 60; step++)
        {
            walker.Step(step % 2 == 0 ? new Vector2(0.65f, 0.75f) : new Vector2(0.75f, 0.65f));
            Assert.Equal(Facing.Right, walker.Facing);
        }

        walker.Step(new Vector2(0.5f, 0.85f));
        Assert.Equal(Facing.Up, walker.Facing);
    }

    private static Walker Create()
    {
        return new Walker(TestFeel.CreateField(20, 20), TestFeel.Usual, new Vector2(10f, 10f), TestFeel.StepsPerSecond);
    }
}
