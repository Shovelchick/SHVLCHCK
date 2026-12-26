using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Samples.Tests.Guide;

/// <summary>Draws the small chick of the example. Its picture is saved in <c>level-game/art/walker.png</c>.</summary>
internal static class WalkerArt
{
    private static readonly string[] Body =
    [
        "....yyyy....",
        "...yyyyyy...",
        "..yyyyyyyy..",
        "..yyyyykyy..",
        "..yyyyyyyooo",
        "..yyyyyyyoo.",
        ".yyyyyyyyy..",
        "yyywwyyyyy..",
        "yywwwwyyyy..",
        ".yywwyyyyy..",
        "..yyyyyyy...",
    ];

    private static readonly string[] Standing =
    [
        "...o...o....",
        "...o...o....",
        "...oo..oo...",
    ];

    private static readonly string[] LegsApart =
    [
        "...o...o....",
        "..o.....o...",
        "..oo....oo..",
    ];

    private static readonly string[] LegsTogether =
    [
        "....o.o.....",
        "....o..oo...",
        "....oo......",
    ];

    /// <summary>Draws the three frames beside each other.</summary>
    public static Image Draw()
    {
        string[][] legs = [Standing, LegsApart, LegsTogether];
        int width = Body[0].Length;
        Image picture = new(legs.Length * width, Body.Length + Standing.Length);

        for (int frame = 0; frame < legs.Length; frame++)
        {
            string[] rows = [.. Body, .. legs[frame]];

            for (int y = 0; y < rows.Length; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    picture.SetPixel((frame * width) + x, y, GetColor(rows[y][x]));
                }
            }
        }

        return picture;
    }

    private static Color GetColor(char letter)
    {
        return letter switch
        {
            'y' => new Color(1f, 0.85f, 0.3f),
            'w' => new Color(0.95f, 0.7f, 0.2f),
            'o' => new Color(0.95f, 0.5f, 0.15f),
            'k' => new Color(0.15f, 0.1f, 0.1f),
            _ => new Color(0f, 0f, 0f, 0f),
        };
    }
}
