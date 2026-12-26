using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Art;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Jukebox.Art;

/// <summary>Draws the icon of the jukebox: an old jukebox with a round top, and the bars of a song in its window.</summary>
internal static class IconArt
{
    /// <summary>The export command needs exactly this size.</summary>
    private const int Size = 1024;

    private const float Margin = 64f;
    private const float RoundingRadius = 180f;
    private const float Middle = Size / 2f;

    // The jukebox is a half circle on top of a rectangle.
    private const float ArchCenter = 460f;
    private const float Bottom = 850f;
    private const float BodyRadius = 300f;
    private const float WindowRadius = 215f;
    private const float WindowBottom = 610f;

    private const float BarWidth = 52f;
    private const float BarSpacing = 78f;
    private const float BarBottom = 580f;

    private static readonly Color Night = FromBytes(20, 22, 31);
    private static readonly Color Body = FromBytes(181, 62, 52);
    private static readonly Color Light = FromBytes(255, 210, 87);
    private static readonly Color Cream = FromBytes(242, 239, 230);

    private static readonly (float Height, Color Color)[] Bars =
    [
        (150f, FromBytes(255, 122, 107)),
        (250f, FromBytes(255, 210, 87)),
        (310f, FromBytes(122, 214, 138)),
        (215f, FromBytes(102, 184, 255)),
        (120f, FromBytes(190, 143, 255)),
    ];

    public static Image Draw()
    {
        Image image = new(Size, Size);
        Canvas canvas = new(image, 0, 0, Size);
        canvas.Fill(Shapes.RoundedSquare(Margin, Margin, Size - (2f * Margin), RoundingRadius), Night);
        DrawBody(canvas);
        DrawWindow(canvas);
        DrawGrille(canvas);
        return image;
    }

    /// <summary>A tube of light goes around the whole jukebox.</summary>
    private static void DrawBody(Canvas canvas)
    {
        canvas.Fill(Arch(BodyRadius, Bottom), Light);
        canvas.Fill(Arch(BodyRadius - 28f, Bottom - 28f), Body);
    }

    private static void DrawWindow(Canvas canvas)
    {
        canvas.Fill(Arch(WindowRadius + 16f, WindowBottom + 16f), Cream);
        canvas.Fill(Arch(WindowRadius, WindowBottom), Night);

        for (int index = 0; index < Bars.Length; index++)
        {
            float left = Middle + ((index - ((Bars.Length - 1) / 2f)) * BarSpacing) - (BarWidth / 2f);
            canvas.Fill(Rectangle(left, BarBottom - Bars[index].Height, left + BarWidth, BarBottom), Bars[index].Color);
        }
    }

    /// <summary>The sound comes out below the window.</summary>
    private static void DrawGrille(Canvas canvas)
    {
        for (int row = 0; row < 3; row++)
        {
            float y = 685f + (row * 50f);
            canvas.Fill(Shapes.Line(Middle - 185f, y, Middle + 185f, y, thickness: 22f), Cream);
        }
    }

    private static Shape Arch(float radius, float bottom)
    {
        Shape rounded = Shapes.Together(
            Shapes.Circle(Middle, ArchCenter, radius),
            Rectangle(Middle - radius, ArchCenter, Middle + radius, bottom));

        // The lower half of the circle can be longer than the rectangle.
        return Shapes.Inside(rounded, point => point.Y - bottom);
    }

    private static Shape Rectangle(float left, float top, float right, float bottom)
    {
        return Shapes.Polygon(new Vector2(left, top), new Vector2(right, top), new Vector2(right, bottom), new Vector2(left, bottom));
    }

    private static Color FromBytes(byte red, byte green, byte blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}
