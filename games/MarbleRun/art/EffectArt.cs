using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.MarbleRun.Art;

/// <summary>Draws the small pictures of dust and sparks. They are white, and the game gives them their colors.</summary>
internal static class EffectArt
{
    private const int CellSize = 64;
    private const float Middle = CellSize / 2f;

    public static Image Draw()
    {
        Image image = new(CellSize * 3, CellSize);

        // A puff that gets thinner toward its edge.
        new Canvas(image, 0, 0, CellSize).Paint(
            point =>
            {
                float share = Math.Clamp(1f - (Vector2.Distance(point, new Vector2(Middle)) / (Middle - 2f)), 0f, 1f);
                return share * (2f - share);
            },
            Color.White);

        // A spark with four points.
        new Canvas(image, CellSize, 0, CellSize).Fill(CreateStar(points: 4, outer: 29f, inner: 8f), Color.White);

        // A star with five points.
        new Canvas(image, CellSize * 2, 0, CellSize).Fill(CreateStar(points: 5, outer: 29f, inner: 13f), Color.White);
        return image;
    }

    private static Shape CreateStar(int points, float outer, float inner)
    {
        return Shapes.Polygon([
            .. Enumerable.Range(0, points * 2).Select(index =>
            {
                (float sine, float cosine) = MathF.SinCos(MathF.PI * index / points);
                return new Vector2(Middle, Middle) + (new Vector2(sine, -cosine) * (index % 2 == 0 ? outer : inner));
            }),
        ]);
    }
}
