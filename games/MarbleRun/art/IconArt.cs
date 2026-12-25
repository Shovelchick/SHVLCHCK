using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Art;

/// <summary>Draws the icon of the game: the player's marble on its way down to the finish.</summary>
internal static class IconArt
{
    /// <summary>The export command needs exactly this size.</summary>
    private const int Size = 1024;

    private const float Margin = 64f;
    private const float RoundingRadius = 180f;
    private const float MarbleRadius = 250f;
    private const float FinishSquareSize = 76f;

    /// <summary>How quickly one field of the marble's pattern turns into the next. Higher is sharper.</summary>
    private const float PatternSharpness = 70f;

    private static readonly Color Night = FromBytes(27, 36, 54);
    private static readonly Color Ground = FromBytes(92, 124, 168);
    private static readonly Color DarkSquare = FromBytes(52, 70, 102);
    private static readonly Color Cream = FromBytes(251, 238, 221);
    private static readonly Color Red = FromBytes(216, 67, 47);

    // The marble touches the ground here.
    private static readonly Vector2 TouchedPlace = new(512f, 735f);
    private static readonly Vector2 Downhill = Vector2.Normalize(new Vector2(4f, 1f));
    private static readonly Vector2 AwayFromGround = new(Downhill.Y, -Downhill.X);
    private static readonly Vector2 MarbleCenter = TouchedPlace + (AwayFromGround * MarbleRadius);

    /// <summary>To the upper left and toward the viewer. The light comes from the left, like on the courses.</summary>
    private static readonly Vector3 ToLight = Vector3.Normalize(new Vector3(-0.5f, 0.65f, 0.6f));

    /// <summary>Turns the marble so that its pattern looks as if it were rolling.</summary>
    private static readonly Quaternion MarbleRotation = Quaternion.CreateFromYawPitchRoll(0.35f, 0.45f, -0.4f);

    public static Image Draw()
    {
        Image image = new(Size, Size);
        Canvas canvas = new(image, 0, 0, Size);
        Shape background = Shapes.RoundedSquare(Margin, Margin, Size - (2f * Margin), RoundingRadius);
        canvas.Fill(background, Night);
        DrawGround(canvas, background);
        DrawSpeedLines(canvas);
        DrawMarble(canvas);
        return image;
    }

    private static void DrawGround(Canvas canvas, Shape background)
    {
        Shape belowSurface = point => Vector2.Dot(point - TouchedPlace, AwayFromGround);
        canvas.Fill(Shapes.Inside(belowSurface, background), Ground);

        // Two rows of squares in turn, like the floor of the finish.
        for (int column = -8; column <= 8; column++)
        {
            for (int row = 0; row < 2; row++)
            {
                Color color = (column + row) % 2 == 0 ? Cream : DarkSquare;
                canvas.Fill(Shapes.Inside(CreateFinishSquare(column, row), background), color);
            }
        }
    }

    private static Shape CreateFinishSquare(int column, int row)
    {
        Vector2 corner = TouchedPlace + (((Downhill * column) - (AwayFromGround * row)) * FinishSquareSize);
        Vector2 along = Downhill * FinishSquareSize;
        Vector2 down = -AwayFromGround * FinishSquareSize;
        return Shapes.Polygon(corner, corner + along, corner + along + down, corner + down);
    }

    private static void DrawSpeedLines(Canvas canvas)
    {
        foreach ((float height, float start, float end) in new[] { (130f, -390f, -300f), (0f, -440f, -300f), (-110f, -370f, -290f) })
        {
            Vector2 from = MarbleCenter + (AwayFromGround * height) + (Downhill * start);
            Vector2 to = MarbleCenter + (AwayFromGround * height) + (Downhill * end);
            canvas.Fill(Shapes.Line(from.X, from.Y, to.X, to.Y, thickness: 26f), Cream with { Alpha = 0.75f });
        }
    }

    private static void DrawMarble(Canvas canvas)
    {
        Shape outline = Shapes.Circle(MarbleCenter.X, MarbleCenter.Y, MarbleRadius);
        canvas.Fill(outline, Cream);
        canvas.Paint(point => GetCover(outline, point) * GetRedShare(FindDirection(point)), Red);
        canvas.Paint(point => GetCover(outline, point) * GetShade(FindDirection(point)), Night with { Alpha = 0.6f });
        canvas.Paint(point => GetCover(outline, point) * GetShine(FindDirection(point)), Color.White with { Alpha = 0.85f });
    }

    /// <summary>Finds which way the marble's surface faces at a point of the picture. Y goes up and Z to the viewer.</summary>
    private static Vector3 FindDirection(Vector2 point)
    {
        Vector2 place = (point - MarbleCenter) / MarbleRadius;
        float depth = MathF.Sqrt(MathF.Max(1f - place.LengthSquared(), 0f));
        return new Vector3(place.X, -place.Y, depth);
    }

    /// <summary>The marble has six fields around and four from top to bottom, in turn, as in the game.</summary>
    private static float GetRedShare(Vector3 direction)
    {
        Vector3 turned = Vector3.Transform(direction, MarbleRotation);
        float around = MathF.Atan2(turned.X, turned.Z);
        float down = MathF.Acos(Math.Clamp(turned.Y, -1f, 1f));

        // Each sine changes its sign at the edges of the fields, so their product is above 0 in every other field.
        return Math.Clamp(0.5f + (MathF.Sin(3f * around) * MathF.Sin(4f * down) * PatternSharpness), 0f, 1f);
    }

    private static float GetShade(Vector3 direction)
    {
        return Math.Clamp(0.75f - Vector3.Dot(direction, ToLight), 0f, 1f);
    }

    private static float GetShine(Vector3 direction)
    {
        return Math.Clamp((Vector3.Dot(direction, ToLight) - 0.965f) * 60f, 0f, 1f);
    }

    private static float GetCover(Shape shape, Vector2 point)
    {
        return Math.Clamp(0.5f - shape(point), 0f, 1f);
    }

    private static Color FromBytes(int red, int green, int blue)
    {
        return new Color(red / 255f, green / 255f, blue / 255f);
    }
}
