using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Art;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art;

/// <summary>Draws the icon of the game: a shovel in the ground, just beside a golden egg.</summary>
/// <remarks>It has smooth edges and few parts, because pixel art of the hero is too small to see in a list of files.</remarks>
internal static class IconArt
{
    /// <summary>The export command needs exactly this size.</summary>
    private const int Size = 1024;

    private const float Margin = 64f;
    private const float RoundingRadius = 180f;
    private const float GroundTop = 560f;
    private const float GrassThickness = 54f;
    private const float OutlineThickness = 14f;

    /// <summary>How far the shovel leans to the right, in degrees.</summary>
    private const float ShovelLean = 24f;

    /// <summary>The place where the handle goes into the blade.</summary>
    private static readonly Vector2 ShovelNeck = new(430f, 555f);

    private static readonly Vector2 EggCenter = new(700f, 765f);

    private static readonly Color Night = FromBytes(20, 22, 31);
    private static readonly Color Outline = FromBytes(28, 20, 22);
    private static readonly Color Grass = FromBytes(104, 176, 78);
    private static readonly Color Earth = FromBytes(124, 82, 54);
    private static readonly Color Pebble = FromBytes(156, 110, 76);
    private static readonly Color Wood = FromBytes(196, 134, 78);
    private static readonly Color Steel = FromBytes(176, 196, 216);
    private static readonly Color BrightSteel = FromBytes(226, 236, 244);
    private static readonly Color Gold = FromBytes(240, 176, 40);
    private static readonly Color BrightGold = FromBytes(255, 226, 128);

    public static Image Draw()
    {
        Image image = new(Size, Size);
        Canvas canvas = new(image, 0, 0, Size);
        Shape square = Shapes.RoundedSquare(Margin, Margin, Size - (2f * Margin), RoundingRadius);
        canvas.Fill(square, Night);
        DrawGround(canvas, square);
        DrawEgg(canvas);
        DrawShovel(canvas);
        return image;
    }

    private static void DrawGround(Canvas canvas, Shape square)
    {
        canvas.Fill(Shapes.Inside(square, point => GroundTop - point.Y), Grass);
        canvas.Fill(Shapes.Inside(square, point => GroundTop + GrassThickness - point.Y), Earth);
        canvas.Fill(Shapes.Ellipse(190f, 720f, 42f, 30f), Pebble);
        canvas.Fill(Shapes.Ellipse(855f, 665f, 34f, 24f), Pebble);
        canvas.Fill(Shapes.Ellipse(555f, 890f, 46f, 28f), Pebble);
    }

    private static void DrawEgg(Canvas canvas)
    {
        canvas.FillWithOutline(Egg(EggCenter, radius: 92f), Gold, Outline, OutlineThickness);
        canvas.Fill(Egg(EggCenter + new Vector2(-26f, -34f), radius: 34f), BrightGold);
    }

    private static void DrawShovel(Canvas canvas)
    {
        Vector2 gripMiddle = PlaceOnShovel(0f, -385f);
        Vector2 gripLeft = PlaceOnShovel(-75f, -385f);
        Vector2 gripRight = PlaceOnShovel(75f, -385f);
        Shape handle = Shapes.Together(
            Shapes.Line(gripMiddle.X, gripMiddle.Y, ShovelNeck.X, ShovelNeck.Y, thickness: 46f),
            Shapes.Line(gripLeft.X, gripLeft.Y, gripRight.X, gripRight.Y, thickness: 54f));
        canvas.FillWithOutline(handle, Wood, Outline, OutlineThickness);

        Shape blade = Shapes.Polygon(
            PlaceOnShovel(-105f, 10f),
            PlaceOnShovel(105f, 10f),
            PlaceOnShovel(112f, 190f),
            PlaceOnShovel(70f, 275f),
            PlaceOnShovel(0f, 330f),
            PlaceOnShovel(-70f, 275f),
            PlaceOnShovel(-112f, 190f));

        // The corners of the blade are round.
        canvas.FillWithOutline(point => blade(point) - 16f, Steel, Outline, OutlineThickness);

        Vector2 shineTop = PlaceOnShovel(-58f, 55f);
        Vector2 shineBottom = PlaceOnShovel(-58f, 190f);
        canvas.Fill(Shapes.Line(shineTop.X, shineTop.Y, shineBottom.X, shineBottom.Y, thickness: 38f), BrightSteel);
    }

    /// <summary>Finds a place on the leaning shovel. X goes across it, and Y from the neck toward the tip.</summary>
    private static Vector2 PlaceOnShovel(float across, float along)
    {
        return ShovelNeck + Vector2.Transform(new Vector2(across, along), Matrix3x2.CreateRotation(float.DegreesToRadians(ShovelLean)));
    }

    /// <summary>An egg is a circle whose upper half is stretched.</summary>
    private static Shape Egg(Vector2 center, float radius)
    {
        return point =>
        {
            Vector2 way = point - center;
            return new Vector2(way.X, way.Y < 0f ? way.Y / 1.35f : way.Y).Length() - radius;
        };
    }

    private static Color FromBytes(byte red, byte green, byte blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}
