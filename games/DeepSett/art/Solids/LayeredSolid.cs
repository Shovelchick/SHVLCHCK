using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Puppets;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>A part that is put together from balls, sticks and plates, such as the head or the shovel.</summary>
/// <param name="shape">The part.</param>
/// <param name="axes">Where it is and which way it faces.</param>
internal sealed class LayeredSolid(PartShape shape, Axes axes) : ISolid
{
    public IReadOnlyList<Vector3> Points { get; } = [.. shape.Points.Select(axes.GetPlace)];

    public float Margin => shape.Margin;

    public float GetDistance(Vector3 place)
    {
        Vector3 local = axes.Find(place);
        float distance = float.PositiveInfinity;

        foreach (LayerShape layer in shape.Layers)
        {
            if (layer.GetLeastDistance(local) < distance)
            {
                distance = MathF.Min(distance, layer.GetDistance(local));
            }
        }

        return distance;
    }

    public SurfaceMaterial GetMaterial(Vector3 place)
    {
        Vector3 local = axes.Find(place);
        return shape.Layers.MinBy(layer => layer.GetDistance(local))!.Material;
    }
}
