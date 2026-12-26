using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Draws round clumps of leaves with an uneven edge.</summary>
internal static class Leaves
{
    /// <summary>How many pixels wide and high a leaf is.</summary>
    private const int LeafSize = 2;

    /// <summary>How far the edge goes in and out, in pixels.</summary>
    private const float EdgeUnevenness = 3f;

    /// <summary>How much single leaves are brighter or darker than the clump.</summary>
    private const float LeafContrast = 0.5f;

    /// <summary>Draws one clump.</summary>
    /// <param name="center">Its middle in the picture, with Y going down.</param>
    /// <param name="radius">Its size in pixels.</param>
    /// <param name="material">What it is made of.</param>
    /// <param name="shading">The light.</param>
    /// <param name="seed">Another seed gives other leaves.</param>
    /// <param name="setPixel">Puts a pixel into the picture. It gets places outside the picture too.</param>
    public static void Draw(
        Vector2 center, float radius, string material, Shading shading, int seed, Action<int, int, Ink> setPixel)
    {
        int reach = (int)MathF.Ceiling(radius + EdgeUnevenness);

        for (int y = (int)center.Y - reach; y <= (int)center.Y + reach; y++)
        {
            for (int x = (int)center.X - reach; x <= (int)center.X + reach; x++)
            {
                Vector2 fromCenter = new(x + 0.5f - center.X, center.Y - y - 0.5f);
                float leaf = Noise.Get((x - (int)center.X + reach) / LeafSize, (y - (int)center.Y + reach) / LeafSize, seed) - 0.5f;

                if (fromCenter.Length() <= radius + (leaf * EdgeUnevenness))
                {
                    Vector2 normal = Vector2.Clamp(fromCenter / radius, -Vector2.One, Vector2.One);
                    setPixel(x, y, new Ink(material, shading.GetTone(normal, leaf * LeafContrast)));
                }
            }
        }
    }
}
