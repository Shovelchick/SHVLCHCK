using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Art;

/// <summary>Draws everything that stands beside the courses. Each picture stands on the lower edge of its square.</summary>
internal static class SceneryArt
{
    private const int CellSize = 128;
    private const int Columns = 4;
    private const int Rows = 2;
    private const float OutlineThickness = 3f;

    private static readonly Color DarkLeaves = FromBytes(28, 74, 48);
    private static readonly Color Leaves = FromBytes(74, 156, 82);
    private static readonly Color LightLeaves = FromBytes(128, 196, 104);
    private static readonly Color Needles = FromBytes(52, 128, 92);
    private static readonly Color LightNeedles = FromBytes(86, 164, 114);
    private static readonly Color Bark = FromBytes(128, 84, 54);
    private static readonly Color DarkBark = FromBytes(70, 44, 34);
    private static readonly Color Stone = FromBytes(140, 148, 164);
    private static readonly Color LightStone = FromBytes(188, 196, 206);
    private static readonly Color DarkStone = FromBytes(66, 72, 90);
    private static readonly Color Cap = FromBytes(212, 74, 62);
    private static readonly Color DarkCap = FromBytes(104, 30, 38);
    private static readonly Color Cream = FromBytes(250, 238, 214);
    private static readonly Color Yellow = FromBytes(248, 206, 84);
    private static readonly Color Pink = FromBytes(236, 132, 170);
    private static readonly Color Blue = FromBytes(130, 160, 240);

    public static Image Draw()
    {
        Image image = new(CellSize * Columns, CellSize * Rows);
        Action<Canvas>[] pictures = [DrawTree, DrawPine, DrawBush, DrawRock, DrawFlowers, DrawMushrooms, DrawGrass, DrawStump];

        for (int index = 0; index < pictures.Length; index++)
        {
            pictures[index](new Canvas(image, index % Columns * CellSize, index / Columns * CellSize, CellSize));
        }

        return image;
    }

    private static void DrawTree(Canvas canvas)
    {
        canvas.FillWithOutline(Shapes.Polygon(new(56, 70), new(72, 70), new(76, 125), new(52, 125)), Bark, DarkBark, OutlineThickness);
        Shape crown = Shapes.Together(
            Shapes.Circle(64, 34, 28), Shapes.Circle(38, 56, 24), Shapes.Circle(90, 56, 24), Shapes.Circle(64, 64, 24));
        canvas.FillWithOutline(crown, Leaves, DarkLeaves, OutlineThickness);

        // The light comes from the left, like on the courses.
        Shape light = Shapes.Together(Shapes.Circle(54, 28, 17), Shapes.Circle(32, 52, 13), Shapes.Circle(80, 50, 9));
        canvas.Fill(Shapes.Inside(light, crown), LightLeaves);
    }

    private static void DrawPine(Canvas canvas)
    {
        canvas.FillWithOutline(Shapes.Polygon(new(57, 98), new(71, 98), new(72, 125), new(56, 125)), Bark, DarkBark, OutlineThickness);
        DrawPineLayer(canvas, top: 54f, bottom: 106f, halfWidth: 44f);
        DrawPineLayer(canvas, top: 30f, bottom: 76f, halfWidth: 35f);
        DrawPineLayer(canvas, top: 5f, bottom: 48f, halfWidth: 25f);
    }

    private static void DrawPineLayer(Canvas canvas, float top, float bottom, float halfWidth)
    {
        const float Middle = 64f;
        canvas.FillWithOutline(
            Shapes.Polygon(new(Middle, top), new(Middle + halfWidth, bottom), new(Middle, bottom + 5f), new(Middle - halfWidth, bottom)),
            Needles,
            DarkLeaves,
            OutlineThickness);
        canvas.Fill(
            Shapes.Polygon(new(Middle, top), new(Middle - 4f, bottom + 4f), new(Middle - halfWidth, bottom)), LightNeedles);
    }

    private static void DrawBush(Canvas canvas)
    {
        Shape aboveGround = point => point.Y - 125f;
        Shape bush = Shapes.Inside(
            Shapes.Together(Shapes.Circle(36, 100, 26), Shapes.Circle(66, 86, 32), Shapes.Circle(96, 102, 24)), aboveGround);
        canvas.FillWithOutline(bush, Leaves, DarkLeaves, OutlineThickness);
        canvas.Fill(Shapes.Together(Shapes.Circle(56, 78, 16), Shapes.Circle(29, 94, 11), Shapes.Circle(91, 94, 8)), LightLeaves);

        foreach (Vector2 berry in new Vector2[] { new(74, 98), new(48, 108), new(98, 112), new(66, 116) })
        {
            canvas.Fill(Shapes.Circle(berry.X, berry.Y, 4.5f), Cap);
        }
    }

    private static void DrawRock(Canvas canvas)
    {
        Shape rock = Shapes.Polygon(new(14, 125), new(20, 88), new(46, 62), new(80, 58), new(106, 84), new(114, 125));
        canvas.FillWithOutline(rock, Stone, DarkStone, OutlineThickness);
        canvas.Fill(Shapes.Polygon(new(20, 88), new(46, 62), new(80, 58), new(62, 84), new(34, 98)), LightStone);
        canvas.Fill(Shapes.Line(62, 84, 72, 110, 3f), DarkStone);
    }

    private static void DrawFlowers(Canvas canvas)
    {
        DrawFlower(canvas, 30f, 78f, Pink);
        DrawFlower(canvas, 98f, 84f, Blue);
        DrawFlower(canvas, 64f, 56f, Cream);
    }

    private static void DrawFlower(Canvas canvas, float x, float y, Color petals)
    {
        canvas.Fill(Shapes.Line(x, y, x, 125f, 6f), DarkLeaves);
        canvas.FillWithOutline(Shapes.Ellipse(x + 10f, 112f, 10f, 5f), Leaves, DarkLeaves, 2f);
        Shape blossom = Shapes.Together(
            Shapes.Circle(x, y - 12f, 9f), Shapes.Circle(x + 11f, y - 3f, 9f), Shapes.Circle(x + 7f, y + 10f, 9f),
            Shapes.Circle(x - 7f, y + 10f, 9f), Shapes.Circle(x - 11f, y - 3f, 9f));
        canvas.FillWithOutline(blossom, petals, DarkStone, 2f);
        canvas.Fill(Shapes.Circle(x, y, 7f), Yellow);
    }

    private static void DrawMushrooms(Canvas canvas)
    {
        DrawMushroom(canvas, 48f, 60f, 1f);
        DrawMushroom(canvas, 98f, 96f, 0.55f);
    }

    private static void DrawMushroom(Canvas canvas, float x, float y, float scale)
    {
        canvas.FillWithOutline(
            Shapes.Polygon(
                new(x - (10f * scale), y), new(x + (10f * scale), y), new(x + (14f * scale), 125f), new(x - (14f * scale), 125f)),
            Cream,
            DarkBark,
            OutlineThickness);
        float lowerEdge = y + (8f * scale);
        Shape cap = Shapes.Inside(Shapes.Ellipse(x, lowerEdge, 38f * scale, 40f * scale), point => point.Y - lowerEdge);
        canvas.FillWithOutline(cap, Cap, DarkCap, OutlineThickness);
        canvas.Fill(Shapes.Circle(x - (14f * scale), y - (6f * scale), 6f * scale), Cream);
        canvas.Fill(Shapes.Circle(x + (6f * scale), y - (18f * scale), 7f * scale), Cream);
        canvas.Fill(Shapes.Circle(x + (20f * scale), y, 5f * scale), Cream);
    }

    private static void DrawGrass(Canvas canvas)
    {
        DrawBlade(canvas, 40f, 14f, 84f, Leaves);
        DrawBlade(canvas, 88f, 114f, 80f, Leaves);
        DrawBlade(canvas, 52f, 40f, 58f, LightLeaves);
        DrawBlade(canvas, 76f, 92f, 62f, Leaves);
        DrawBlade(canvas, 64f, 66f, 46f, LightLeaves);
    }

    private static void DrawBlade(Canvas canvas, float footX, float tipX, float tipY, Color color)
    {
        canvas.FillWithOutline(
            Shapes.Polygon(new(footX - 7f, 125f), new(tipX, tipY), new(footX + 7f, 125f)), color, DarkLeaves, 2f);
    }

    private static void DrawStump(Canvas canvas)
    {
        canvas.FillWithOutline(
            Shapes.Polygon(new(36, 88), new(92, 88), new(94, 112), new(106, 125), new(22, 125), new(34, 112)),
            Bark,
            DarkBark,
            OutlineThickness);
        canvas.FillWithOutline(Shapes.Ellipse(64, 86, 28, 12), Cream, DarkBark, OutlineThickness);
        canvas.Fill(Shapes.Ellipse(64, 86, 18, 7.5f), Bark);
        canvas.Fill(Shapes.Ellipse(64, 86, 14, 5.5f), Cream);
    }

    private static Color FromBytes(int red, int green, int blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}
