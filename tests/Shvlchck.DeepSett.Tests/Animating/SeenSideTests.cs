using System.Numerics;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Walking;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>From which of the 16 sides somebody is seen.</summary>
public sealed class SeenSideTests
{
    [Theory]
    [InlineData("down", 0f, -1f)]
    [InlineData("right", 1f, 0f)]
    [InlineData("up", 0f, 1f)]
    [InlineData("left", -1f, 0f)]
    [InlineData("down-2", 1f, -1f)]
    [InlineData("right-2", 1f, 1f)]
    [InlineData("up-2", -1f, 1f)]
    [InlineData("left-2", -1f, -1f)]
    public void EveryDirectionOfTheKeysHasItsOwnSide(string name, float right, float up)
    {
        SeenSide side = SeenSide.From(new Vector2(right, up), new SeenSide(9));

        Assert.Equal(name, side.Name);
        Assert.True(Vector2.Distance(Vector2.Normalize(new Vector2(right, up)), side.Way) < 0.001f);
    }

    [Fact]
    public void TheFourSidesOfTheWalkerHaveTheSameNames()
    {
        Assert.Equal(["down", "right", "up", "left"], SeenSide.Main.Select(side => side.Name));

        foreach (Facing facing in Enum.GetValues<Facing>())
        {
            Assert.Equal(facing.ToString(), SeenSide.From(facing).Name, ignoreCase: true);
            Assert.Equal(SeenSide.From(facing), SeenSide.From(facing).NearestMain);
        }
    }

    /// <summary>A stick is never quite still. She must not flicker between two sides while it points between them.</summary>
    [Fact]
    public void AStickBetweenTwoSidesDoesNotChangeTheSideAllTheTime()
    {
        SeenSide side = new(4);
        int changes = 0;

        for (int step = 0; step < 100; step++)
        {
            // Half of the way to the next side is 11.25 degrees.
            float degrees = 11.25f + (step % 2 == 0 ? 2f : -2f);
            (float up, float right) = MathF.SinCos(degrees * MathF.PI / 180f);
            SeenSide next = SeenSide.From(new Vector2(right, up), side);
            changes += next == side ? 0 : 1;
            side = next;
        }

        Assert.InRange(changes, 0, 1);
    }

    [Fact]
    public void APlaceOnTheWayAroundBelongsToTheNearestSide()
    {
        Assert.Equal([15, 0, 0, 0, 15, 1], new[] { -1f, -0.4f, 0.4f, 15.6f, 15.4f, 0.9f }.Select(place => SeenSide.At(place).Index));
    }
}
