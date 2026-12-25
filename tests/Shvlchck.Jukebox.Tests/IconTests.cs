using Shvlchck.Core;
using Shvlchck.Games.Jukebox;
using Shvlchck.Games.Jukebox.Art;
using Shvlchck.Graphics;

namespace Shvlchck.Jukebox.Tests;

/// <summary>The icon comes from code, so a change by hand would be lost the next time.</summary>
public sealed class IconTests
{
    /// <summary>Another processor can round the edge of a shape a tiny bit differently.</summary>
    private const float SmallDifference = 2.5f / 255f;

    [Fact]
    public void TheIconMatchesTheCodeThatDrawsIt()
    {
        using GameData data = GameData.Open(typeof(JukeboxGame).Assembly);
        Image drawn = IconArt.Draw();
        Image saved = Image.Load(data, "art/icon.png");
        Assert.Equal((drawn.Width, drawn.Height), (saved.Width, saved.Height));

        for (int y = 0; y < drawn.Height; y++)
        {
            for (int x = 0; x < drawn.Width; x++)
            {
                if (!AreSimilar(drawn.GetPixel(x, y), saved.GetPixel(x, y)))
                {
                    Assert.Fail(
                        $"The icon does not match its code at {x}, {y}. Run this from the repository folder:\n"
                            + "dotnet run --project games/Jukebox/art -- games/Jukebox/src/data/art");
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
