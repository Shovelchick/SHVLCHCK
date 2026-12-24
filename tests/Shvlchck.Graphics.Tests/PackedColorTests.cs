using Shvlchck.Core;

namespace Shvlchck.Graphics.Tests;

public sealed class PackedColorTests
{
    [Fact]
    public void PartsAreRoundedAndLimited()
    {
        PackedColor packed = PackedColor.From(new Color(-1f, 2f, 0.5f, float.NaN));

        Assert.Equal(new PackedColor(0, 255, 128, 0), packed);
    }

    [Fact]
    public void EveryByteSurvivesTheTripThroughAColor()
    {
        for (int value = 0; value <= byte.MaxValue; value++)
        {
            PackedColor packed = new((byte)value, 0, 255, (byte)(255 - value));

            Assert.Equal(packed, PackedColor.From(packed.ToColor()));
        }
    }

    [Fact]
    public void PremultiplyingScalesTheColorButNotTheAlpha()
    {
        Assert.Equal(new PackedColor(128, 64, 0, 128), new PackedColor(255, 128, 0, 128).Premultiply());
        Assert.Equal(new PackedColor(9, 8, 7, 255), new PackedColor(9, 8, 7, 255).Premultiply());
        Assert.Equal(new PackedColor(0, 0, 0, 0), new PackedColor(9, 8, 7, 0).Premultiply());
    }

    [Fact]
    public void UnpremultiplyingGivesTheColorBack()
    {
        Assert.Equal(new PackedColor(255, 128, 0, 128), new PackedColor(128, 64, 0, 128).Unpremultiply());
        Assert.Equal(new PackedColor(9, 8, 7, 255), new PackedColor(9, 8, 7, 255).Unpremultiply());
        Assert.Equal(default, new PackedColor(0, 0, 0, 0).Unpremultiply());
    }
}
