using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Draws a decoration from its shapes.</summary>
internal static class DecorationPicture
{
    /// <param name="art">The shapes.</param>
    /// <param name="shading">The light.</param>
    /// <param name="seed">Another seed gives other leaves.</param>
    public static InkPicture Draw(DecorationArt art, Shading shading, int seed)
    {
        InkPicture picture = new(art.Width, art.Height);

        // A plant stands at the bottom of its picture, and what hangs begins at the top.
        Vector2 origin = new(art.Width / 2f, art.Hangs ? art.InGround : art.Height - art.InGround);

        foreach (DecorationLayer layer in art.Layers)
        {
            Vector2[] points = [.. layer.Points.Select(point => new Vector2(point[0], point[1]))];
            Ink ink = new(layer.Material, layer.Tone ?? Tone.Middle);

            switch (layer.Shape)
            {
                case DecorationShape.Area:
                    Fill(picture, origin, ink, place => Plate.IsInside(points, place));
                    break;

                case DecorationShape.Line:
                    float radius = (layer.Thickness ?? 1f) / 2f;
                    Fill(picture, origin, ink, place => Plate.IsNearLine(points, place, radius));
                    break;

                case DecorationShape.Pixels:
                    foreach (Vector2 point in points)
                    {
                        picture[(int)MathF.Floor(origin.X + point.X), (int)MathF.Floor(origin.Y - point.Y)] = ink;
                    }

                    break;

                default:
                    DrawRound(picture, origin, layer, shading, seed);
                    break;
            }
        }

        if (art.HasLine)
        {
            picture.AddLine();
        }

        return picture;
    }

    private static void Fill(InkPicture picture, Vector2 origin, Ink ink, Func<Vector2, bool> isInside)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (isInside(new Vector2(x + 0.5f - origin.X, origin.Y - y - 0.5f)))
                {
                    picture[x, y] = ink;
                }
            }
        }
    }

    private static void DrawRound(InkPicture picture, Vector2 origin, DecorationLayer layer, Shading shading, int seed)
    {
        for (int index = 0; index < layer.Points.Count; index++)
        {
            Vector2 center = new(origin.X + layer.Points[index][0], origin.Y - layer.Points[index][1]);
            float radius = layer.Points[index][2];

            if (layer.Shape == DecorationShape.Leaves)
            {
                Leaves.Draw(center, radius, layer.Material, shading, seed + index, (x, y, ink) => picture[x, y] = ink);
            }
            else
            {
                DrawBall(picture, center, radius, layer.Material, shading);
            }
        }
    }

    private static void DrawBall(InkPicture picture, Vector2 center, float radius, string material, Shading shading)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                Vector2 normal = new Vector2(x + 0.5f - center.X, center.Y - y - 0.5f) / radius;

                if (normal.Length() <= 1f)
                {
                    picture[x, y] = new Ink(material, shading.GetTone(normal));
                }
            }
        }
    }
}
