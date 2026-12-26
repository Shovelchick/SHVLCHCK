using System.Numerics;
using Shvlchck.Games.DeepSett.Art.Files;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>The shape of a part from a file. Its numbers are read only once, because every pixel needs them many times.</summary>
internal sealed class PartShape
{
    public PartShape(SolidPart part)
    {
        Layers = [.. part.Layers.Select(layer => new LayerShape(layer))];
        Points = [.. Layers.SelectMany(layer => layer.Points)];
        Margin = Layers.Max(layer => layer.Margin);
        Pixels = part.Pixels;
    }

    public LayerShape[] Layers { get; }

    /// <summary>Gets points around which the shape is.</summary>
    public IReadOnlyList<Vector3> Points { get; }

    /// <summary>Gets how far the shape reaches beyond the points.</summary>
    public float Margin { get; }

    /// <summary>Gets the single pixels on its surface.</summary>
    public IReadOnlyList<SurfacePixels> Pixels { get; }

    /// <summary>Reads the three numbers of a place.</summary>
    public static Vector3 ReadPlace(IReadOnlyList<float> numbers)
    {
        return new Vector3(numbers[0], numbers[1], numbers[2]);
    }
}

/// <summary>Shapes of one material.</summary>
internal sealed class LayerShape
{
    private readonly float blend;
    private readonly ISimpleShape[] shapes;
    private readonly ISimpleShape[] cuts;
    private readonly Vector3 middle;
    private readonly float reach;

    public LayerShape(SolidLayer layer)
    {
        Material = new SurfaceMaterial(layer.Material, layer.Tone, layer.Shade ?? 0f);
        blend = layer.Blend ?? 0f;
        cuts = [.. (layer.Cuts ?? []).Select(ball => new BallShape(ball))];
        shapes =
        [
            .. (layer.Balls ?? []).Select(ball => new BallShape(ball)),
            .. (layer.Sticks ?? []).Select(stick => new StickShape(stick)),
            .. (layer.Plates ?? []).Select(plate => new PlateShape(plate)),
        ];
        Points = [.. shapes.SelectMany(shape => shape.Points)];
        Margin = blend + shapes.Max(shape => shape.Margin);
        middle = (Points.Aggregate(Vector3.Min) + Points.Aggregate(Vector3.Max)) / 2f;
        reach = Points.Max(point => Vector3.Distance(point, middle)) + Margin;
    }

    public SurfaceMaterial Material { get; }

    public IReadOnlyList<Vector3> Points { get; }

    public float Margin { get; }

    /// <summary>Gives the distance to a ball around the whole layer. It is found much faster, and the layer itself is never nearer.</summary>
    public float GetLeastDistance(Vector3 place)
    {
        return Vector3.Distance(place, middle) - reach;
    }

    public float GetDistance(Vector3 place)
    {
        float distance = float.PositiveInfinity;

        foreach (ISimpleShape shape in shapes)
        {
            distance = Join(distance, shape.GetDistance(place));
        }

        foreach (ISimpleShape cut in cuts)
        {
            distance = MathF.Max(distance, -cut.GetDistance(place));
        }

        return distance;
    }

    /// <summary>Joins two shapes. With a blend, the corner between them is filled as with clay.</summary>
    private float Join(float first, float second)
    {
        float nearest = MathF.Min(first, second);

        if (blend <= 0f || float.IsPositiveInfinity(first))
        {
            return nearest;
        }

        // The filling is thickest where both are equally near, and ends where one is nearer by the whole blend.
        float overlap = MathF.Max(blend - MathF.Abs(first - second), 0f) / blend;
        return nearest - (overlap * overlap * blend / 4f);
    }
}
