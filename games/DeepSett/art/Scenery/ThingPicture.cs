using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Scenery;

/// <summary>Draws a thing from its shapes.</summary>
internal sealed class ThingPicture
{
    /// <summary>The material of every shadow on the ground.</summary>
    public const string ShadowMaterial = "shadow";

    private readonly ThingArt art;
    private readonly Shading shading;
    private readonly int seed;
    private readonly InkPicture picture;

    private ThingPicture(ThingArt art, Shading shading, int seed)
    {
        this.art = art;
        this.shading = shading;
        this.seed = seed;
        picture = new InkPicture(art.Width, art.Height);
    }

    /// <summary>Gets the pixel of the middle of the lower edge of its ground. It is the first one to the right of it and above it.</summary>
    private (int X, int Y) Origin => (art.Width / 2, art.Height - art.Below - 1);

    /// <param name="art">The shapes.</param>
    /// <param name="shading">The light.</param>
    /// <param name="seed">Another seed gives other leaves.</param>
    public static InkPicture Draw(ThingArt art, Shading shading, int seed)
    {
        ThingPicture thing = new(art, shading, seed);

        for (int index = 0; index < art.Layers.Count; index++)
        {
            thing.DrawLayer(art.Layers[index], index, side: 1);

            if (art.Layers[index].IsMirrored == true)
            {
                thing.DrawLayer(art.Layers[index], index, side: -1);
            }
        }

        if (art.HasLine)
        {
            thing.picture.AddLine();
        }

        thing.DrawShadow();
        return thing.picture;
    }

    private void DrawLayer(ThingLayer layer, int index, int side)
    {
        Vector2[] points = [.. layer.Points.Select(point => new Vector2(point[0] * side, point[1]))];

        switch (layer.Shape)
        {
            case ThingShape.Area:
                DrawArea(layer, points, index);
                break;

            case ThingShape.Line:
                float radius = (layer.Thickness ?? 1f) / 2f;
                Fill(place => Plate.IsNearLine(points, place, radius) ? new Ink(layer.Material, layer.Tone ?? Tone.Middle) : null);
                break;

            case ThingShape.Balls:
                foreach (IReadOnlyList<float> ball in layer.Points)
                {
                    DrawBall(layer, new Vector2(ball[0] * side, ball[1]), new Vector2(ball[2], ball[3]));
                }

                break;

            case ThingShape.Leaves:
                for (int clump = 0; clump < points.Length; clump++)
                {
                    Vector2 center = new(Origin.X + points[clump].X, Origin.Y + 1 - points[clump].Y);
                    Leaves.Draw(center, layer.Points[clump][2], layer.Material, shading, seed + clump, (x, y, ink) => picture[x, y] = ink);
                }

                break;

            default:
                DrawLetters(layer, side);
                break;
        }
    }

    private void DrawArea(ThingLayer layer, Vector2[] corners, int index)
    {
        PieceShading? pieces = layer.Pattern is PatternArt pattern ? new PieceShading(pattern, shading, seed + index) : null;

        Fill(place =>
        {
            if (!Plate.IsInside(corners, place))
            {
                return null;
            }

            Tone tone = layer.Tone ?? pieces?.GetTone((int)MathF.Floor(place.X), (int)MathF.Floor(place.Y)) ?? Tone.Middle;
            Ink ink = new(layer.Material, tone);
            return layer.IsRound == true ? Bend(ink, FindShareOfWidth(corners, place)) : ink;
        });
    }

    /// <summary>Gives the place between the left side of an area, -1, and its right side, 1, in the same row.</summary>
    private static float FindShareOfWidth(Vector2[] corners, Vector2 place)
    {
        float left = float.PositiveInfinity;
        float right = float.NegativeInfinity;

        for (int index = 0; index < corners.Length; index++)
        {
            Vector2 from = corners[index];
            Vector2 to = corners[(index + 1) % corners.Length];

            if (from.Y <= place.Y != to.Y <= place.Y)
            {
                float x = float.Lerp(from.X, to.X, (place.Y - from.Y) / (to.Y - from.Y));
                (left, right) = (MathF.Min(left, x), MathF.Max(right, x));
            }
        }

        return right > left ? (((place.X - left) / (right - left)) * 2f) - 1f : 0f;
    }

    private static Ink Bend(Ink ink, float shareOfWidth)
    {
        const float ShadowFrom = 0.35f;
        const float LightFrom = -0.75f;
        const float LightTo = -0.25f;

        if (shareOfWidth > ShadowFrom)
        {
            return ink.Darken();
        }

        return shareOfWidth is > LightFrom and < LightTo && ink.Tone == Tone.Middle ? ink with { Tone = Tone.Light } : ink;
    }

    private void DrawBall(ThingLayer layer, Vector2 center, Vector2 radius)
    {
        Fill(place =>
        {
            Vector2 normal = (place - center) / radius;
            return normal.Length() <= 1f ? new Ink(layer.Material, layer.Tone ?? shading.GetTone(normal)) : null;
        });
    }

    private void DrawLetters(ThingLayer layer, int side)
    {
        (int left, int top) = ((int)layer.Points[0][0], (int)layer.Points[0][1]);

        for (int row = 0; row < layer.Rows!.Count; row++)
        {
            for (int column = 0; column < layer.Rows[row].Length; column++)
            {
                if (StampSpreader.ReadInk(layer.Rows[row][column], layer.Material, otherMaterial: null) is Ink ink)
                {
                    int x = side > 0 ? left + column : -left - column - 1;
                    picture[Origin.X + x, Origin.Y + 1 - top + row] = ink;
                }
            }
        }
    }

    /// <summary>The shadow is half see-through, so it lies only where nothing else is.</summary>
    private void DrawShadow()
    {
        if (art.Shadow is not IReadOnlyList<float> shadow)
        {
            return;
        }

        Vector2 center = new(shadow[0], shadow[1]);
        Vector2 radius = new(shadow[2], shadow[3]);

        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                if (picture[x, y] is null && ((GetPlace(x, y) - center) / radius).Length() <= 1f)
                {
                    picture[x, y] = new Ink(ShadowMaterial, Tone.Middle);
                }
            }
        }
    }

    private void Fill(Func<Vector2, Ink?> findInk)
    {
        for (int y = 0; y < picture.Height; y++)
        {
            for (int x = 0; x < picture.Width; x++)
            {
                picture[x, y] = findInk(GetPlace(x, y)) ?? picture[x, y];
            }
        }
    }

    /// <summary>Gives the place of the middle of a pixel, counted from the middle of the lower edge of the ground.</summary>
    private Vector2 GetPlace(int x, int y)
    {
        return new Vector2(x + 0.5f - Origin.X, Origin.Y - y + 0.5f);
    }
}
