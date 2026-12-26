using Shvlchck.Games.DeepSett.Art.Solids;

namespace Shvlchck.DeepSett.Tests.Art;

/// <summary>How thick a part of the hero is at each place along it.</summary>
public sealed class ThicknessProfileTests
{
    [Fact]
    public void BetweenTwoRowsItIsBetweenTheirThicknesses()
    {
        ThicknessProfile profile = ThicknessProfile.FromTable([[0f, 2f, 4f, 6f], [1f, 4f, 8f, 2f], [3f, 0f, 0f, 0f]]);

        Assert.Equal(new Thickness(Front: 2f, Behind: 4f, Side: 6f), profile.Get(-1f));
        Assert.Equal(new Thickness(Front: 3f, Behind: 6f, Side: 4f), profile.Get(0.5f));
        Assert.Equal(new Thickness(Front: 2f, Behind: 4f, Side: 1f), profile.Get(2f));
        Assert.Equal(new Thickness(Front: 0f, Behind: 0f, Side: 0f), profile.Get(9f));
        Assert.Equal(8f, profile.Most);
    }

    [Fact]
    public void AThicknessAtEachJointCountsInEveryDirection()
    {
        ThicknessProfile profile = ThicknessProfile.FromJoints([4f, 2f]);

        Assert.Equal(new Thickness(Front: 3f, Behind: 3f, Side: 3f), profile.Get(0.5f));
    }
}
