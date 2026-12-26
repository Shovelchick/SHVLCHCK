using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Drawing;

/// <summary>Draws the layers of a flat part. Its corners are moved first, and only then it becomes pixels.</summary>
internal static class Plate
{
    /// <param name="part">What to draw on.</param>
    /// <param name="grid">The pixels.</param>
    /// <param name="layers">The layers.</param>
    /// <param name="move">Gives the place in the picture for a point of the layers.</param>
    /// <param name="hasClosedEyes">Whether the layers for closed eyes show.</param>
    public static void Draw(
        PartPicture part, PixelGrid grid, IEnumerable<PlateLayer> layers, Func<Vector2, Vector2> move, bool hasClosedEyes = false)
    {
        EyesState hiddenState = hasClosedEyes ? EyesState.Open : EyesState.Closed;

        foreach (PlateLayer layer in layers.Where(layer => layer.Eyes != hiddenState))
        {
            Ink ink = new(layer.Material, layer.Tone);
            Vector2[] points = [.. layer.Points.Select(point => new Vector2(point[0], point[1]))];

            switch (layer.Shape)
            {
                case LayerShape.Area:
                    Vector2[] corners = [.. points.Select(move)];
                    part.Fill(corners, 0f, place => IsInside(corners, place) ? ink : null);
                    break;

                case LayerShape.Line:
                    Vector2[] line = [.. points.Select(move)];
                    float radius = layer.Thickness!.Value / 2f;
                    part.Fill(line, radius, place => IsNearLine(line, place, radius) ? ink : null);
                    break;

                default:
                    DrawPixels(part, grid, points, move, ink);
                    break;
            }
        }
    }

    /// <summary>The first pixel moves with the part, and the others stay beside it. Turned one by one, they could fall together.</summary>
    private static void DrawPixels(PartPicture part, PixelGrid grid, Vector2[] points, Func<Vector2, Vector2> move, Ink ink)
    {
        (int x, int y) = grid.FindPixel(move(points[0]));

        foreach (Vector2 point in points)
        {
            part.SetPixel(x + (int)MathF.Round(point.X - points[0].X), y - (int)MathF.Round(point.Y - points[0].Y), ink);
        }
    }

    private static bool IsInside(Vector2[] corners, Vector2 place)
    {
        bool isInside = false;

        for (int index = 0; index < corners.Length; index++)
        {
            Vector2 from = corners[index];
            Vector2 to = corners[(index + 1) % corners.Length];

            // A line to the left of a place inside crosses the sides an odd number of times.
            if ((from.Y > place.Y) != (to.Y > place.Y)
                && place.X < from.X + ((to.X - from.X) * (place.Y - from.Y) / (to.Y - from.Y)))
            {
                isInside = !isInside;
            }
        }

        return isInside;
    }

    private static bool IsNearLine(Vector2[] line, Vector2 place, float radius)
    {
        for (int index = 0; index + 1 < line.Length; index++)
        {
            Vector2 way = line[index + 1] - line[index];
            float share = Math.Clamp(Vector2.Dot(place - line[index], way) / way.LengthSquared(), 0f, 1f);

            if (Vector2.Distance(place, line[index] + (way * share)) <= radius)
            {
                return true;
            }
        }

        return false;
    }
}
