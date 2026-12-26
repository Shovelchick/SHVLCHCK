using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Solids;

namespace Shvlchck.Games.DeepSett.Art.Drawing;

/// <summary>Finds which pixels a solid shape covers, how near it is there, and how the light falls on it.</summary>
/// <param name="grid">The pixels.</param>
/// <param name="slant">How much of what is farther away shows higher up.</param>
/// <param name="lightDirection">Where the light comes from.</param>
internal sealed class SolidPainter(PixelGrid grid, float slant, LightDirection lightDirection)
{
    private const int MostSteps = 90;
    private const float CloseEnough = 0.04f;

    /// <summary>The way of the surface is measured over this many pixels, so that small bumps do not make spots.</summary>
    private const float SurfaceStep = 0.4f;

    private readonly Vector3 light = Vector3.Normalize(new Vector3(lightDirection.X, lightDirection.Y, lightDirection.Z));

    /// <summary>The way from the viewer into the picture. Everything along it is seen at the same pixel.</summary>
    private readonly Vector3 sight = Vector3.Normalize(new Vector3(0f, -slant, -1f));

    /// <summary>Gives where a place is seen in the picture.</summary>
    public Vector2 Project(Vector3 place)
    {
        return new Vector2(place.X, place.Y - (slant * place.Z));
    }

    /// <summary>Draws a shape into a part.</summary>
    /// <param name="part">The part.</param>
    /// <param name="solid">The shape.</param>
    /// <param name="shade">How much darker it is than the light makes it.</param>
    public void Draw(SeenPart part, ISolid solid, float shade)
    {
        float reach = solid.Margin + 1f;
        float nearest = solid.Points.Max(point => point.Z) + reach;
        float farthest = solid.Points.Min(point => point.Z) - reach;
        Vector2[] seen = [.. solid.Points.Select(Project)];
        Vector2 seenReach = new(reach, reach * MathF.Sqrt(1f + (slant * slant)));
        (int left, int bottom) = grid.FindPixel(seen.Aggregate(Vector2.Min) - seenReach);
        (int right, int top) = grid.FindPixel(seen.Aggregate(Vector2.Max) + seenReach);

        for (int y = Math.Max(top, 0); y <= Math.Min(bottom, grid.Height - 1); y++)
        {
            for (int x = Math.Max(left, 0); x <= Math.Min(right, grid.Width - 1); x++)
            {
                if (FindSurface(solid, grid.GetPlace(x, y), nearest, farthest) is Vector3 place)
                {
                    part.Add(x, y, GetInk(solid, place, shade), place.Z);
                }
            }
        }
    }

    /// <summary>Says whether the viewer can see a surface that faces a way.</summary>
    public bool IsTowardViewer(Vector3 way)
    {
        const float NotAlongTheEdge = 0.1f;
        return Vector3.Dot(Vector3.Normalize(way), -sight) > NotAlongTheEdge;
    }

    /// <summary>
    /// Goes from the viewer into the picture until it meets the shape. Each step is as long as the distance to the shape, so it cannot
    /// pass it.
    /// </summary>
    private Vector3? FindSurface(ISolid solid, Vector2 pixel, float nearest, float farthest)
    {
        Vector3 place = new(pixel.X, pixel.Y + (slant * nearest), nearest);

        for (int step = 0; step < MostSteps && place.Z > farthest; step++)
        {
            float distance = solid.GetDistance(place);

            if (distance < CloseEnough)
            {
                // The ground hides what is in it, such as a blade that digs.
                return place.Y < 0f ? null : place;
            }

            place += sight * distance;
        }

        return null;
    }

    private Ink GetInk(ISolid solid, Vector3 place, float shade)
    {
        SurfaceMaterial material = solid.GetMaterial(place);

        if (material.FixedTone is Tone tone)
        {
            return new Ink(material.Name, tone);
        }

        float brightness = Vector3.Dot(FindSurfaceWay(solid, place), light) - shade - material.Shade;
        return new Ink(
            material.Name,
            brightness > lightDirection.LightAbove ? Tone.Light : brightness < lightDirection.DarkBelow ? Tone.Dark : Tone.Middle);
    }

    /// <summary>Finds the way that a surface faces. The distance to it grows fastest there.</summary>
    private static Vector3 FindSurfaceWay(ISolid solid, Vector3 place)
    {
        Vector3 way = new(FindGrowth(Vector3.UnitX), FindGrowth(Vector3.UnitY), FindGrowth(Vector3.UnitZ));
        return way.Length() > 0f ? Vector3.Normalize(way) : Vector3.UnitZ;

        float FindGrowth(Vector3 direction)
        {
            return solid.GetDistance(place + (direction * SurfaceStep)) - solid.GetDistance(place - (direction * SurfaceStep));
        }
    }
}
