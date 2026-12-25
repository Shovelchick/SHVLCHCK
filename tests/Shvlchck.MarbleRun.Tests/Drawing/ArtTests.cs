using Shvlchck.Core;
using Shvlchck.Games.MarbleRun;
using Shvlchck.Games.MarbleRun.Art;
using Shvlchck.Graphics;

namespace Shvlchck.MarbleRun.Tests.Drawing;

/// <summary>The pictures of the game come from code, so a change by hand would be lost the next time.</summary>
public sealed class ArtTests
{
    /// <summary>Another processor can round the edge of a shape a tiny bit differently.</summary>
    private const float SmallDifference = 2.5f / 255f;

    [Fact]
    public void TheSceneryMatchesTheCodeThatDrawsIt()
    {
        AssertMatches(SceneryArt.Draw(), "art/scenery.png");
    }

    [Fact]
    public void TheEffectsMatchTheCodeThatDrawsThem()
    {
        AssertMatches(EffectArt.Draw(), "art/effects.png");
    }

    [Fact]
    public void TheIconMatchesTheCodeThatDrawsIt()
    {
        AssertMatches(IconArt.Draw(), "art/icon.png");
    }

    private static void AssertMatches(Image drawn, string name)
    {
        using GameData data = GameData.Open(typeof(MarbleRunGame).Assembly);
        Image saved = Image.Load(data, name);
        Assert.Equal((drawn.Width, drawn.Height), (saved.Width, saved.Height));

        for (int y = 0; y < drawn.Height; y++)
        {
            for (int x = 0; x < drawn.Width; x++)
            {
                if (!AreSimilar(drawn.GetPixel(x, y), saved.GetPixel(x, y)))
                {
                    Assert.Fail(
                        $"{name} does not match its code at {x}, {y}. Run this from the repository folder:\n"
                            + "dotnet run --project games/MarbleRun/art -- games/MarbleRun/src/data/art");
                }
            }
        }
    }

    private static bool AreSimilar(Color first, Color second)
    {
        // The color of a pixel that is nearly see-through is not seen, so it counts as little as it covers.
        return MathF.Abs(first.Alpha - second.Alpha) <= SmallDifference
            && MathF.Abs((first.Red * first.Alpha) - (second.Red * second.Alpha)) <= SmallDifference
            && MathF.Abs((first.Green * first.Alpha) - (second.Green * second.Alpha)) <= SmallDifference
            && MathF.Abs((first.Blue * first.Alpha) - (second.Blue * second.Alpha)) <= SmallDifference;
    }
}
