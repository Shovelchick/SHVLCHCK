namespace Shvlchck.Core.Tests;

public sealed class ColorTests
{
    private static readonly Color Dark = new(0f, 0.2f, 0.4f, 0f);
    private static readonly Color Light = new(1f, 0.6f, 0.8f, 1f);

    [Fact]
    public void ColorsAreSolidUnlessAlphaIsGiven()
    {
        Assert.Equal(1f, new Color(0.1f, 0.2f, 0.3f).Alpha);
    }

    [Fact]
    public void BlendReturnsTheFirstColorAtZero()
    {
        Assert.Equal(Dark, Color.Blend(Dark, Light, 0f));
    }

    [Fact]
    public void BlendReturnsTheSecondColorAtOne()
    {
        Assert.Equal(Light, Color.Blend(Dark, Light, 1f));
    }

    [Fact]
    public void BlendMixesEveryPartHalfway()
    {
        Color middle = Color.Blend(Dark, Light, 0.5f);

        Assert.Equal(0.5f, middle.Red, tolerance: 0.0001f);
        Assert.Equal(0.4f, middle.Green, tolerance: 0.0001f);
        Assert.Equal(0.6f, middle.Blue, tolerance: 0.0001f);
        Assert.Equal(0.5f, middle.Alpha, tolerance: 0.0001f);
    }
}
