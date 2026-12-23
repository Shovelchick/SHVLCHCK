using System.Numerics;
using Shvlchck.Games.Breakout.Rules;

namespace Shvlchck.Breakout.Tests;

public sealed class SweepTests
{
    private static readonly Box Square = new(-1f, -1f, 1f, 1f);

    [Theory]
    [InlineData(-5f, 0f, 1f, 0f, Bounce.Sideways, -1f)]
    [InlineData(5f, 0f, -1f, 0f, Bounce.Sideways, 1f)]
    [InlineData(0f, -5f, 0f, 1f, Bounce.Upright, -1f)]
    [InlineData(0f, 5f, 0f, -1f, Bounce.Upright, 1f)]
    internal void EverySideStopsAPointThatMovesTowardIt(
        float x, float y, float directionX, float directionY, Bounce bounce, float place)
    {
        Contact? contact = Sweep.Find(new Vector2(x, y), new Vector2(directionX, directionY), Square);

        Assert.Equal(new Contact(4f, bounce, place), contact);
    }

    [Theory]
    [InlineData(-5f, 2f, 1f, 0f)]
    [InlineData(-5f, 0f, -1f, 0f)]
    [InlineData(-5f, 1f, 1f, 0f)]
    [InlineData(-1f, 0f, -1f, 0f)]
    public void APointThatMissesOrLeavesTheBoxMeetsNothing(float x, float y, float directionX, float directionY)
    {
        Assert.Null(Sweep.Find(new Vector2(x, y), new Vector2(directionX, directionY), Square));
    }

    [Fact]
    public void APointThatTouchesASideMeetsItAtOnce()
    {
        Assert.Equal(new Contact(0f, Bounce.Upright, 1f), Sweep.Find(new Vector2(0f, 1f), -Vector2.UnitY, Square));
    }

    [Fact]
    public void APointJustBehindASideStillMeetsIt()
    {
        Assert.Equal(new Contact(0f, Bounce.Upright, 1f), Sweep.Find(new Vector2(0f, 0.999f), -Vector2.UnitY, Square));
    }

    [Fact]
    public void APointJustBehindASideCanLeave()
    {
        Assert.Null(Sweep.Find(new Vector2(0f, 0.999f), Vector2.UnitY, Square));
    }
}
