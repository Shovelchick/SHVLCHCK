using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.PixelArt;

/// <summary>A flat part, which is made of layers.</summary>
internal sealed record PlatePart
{
    [DataValue("The layers. A later one covers the ones before it.")]
    public required IReadOnlyList<PlateLayer> Layers { get; init; }
}

/// <summary>One shape with one color.</summary>
internal sealed record PlateLayer
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright it is.")]
    public required Tone Tone { get; init; }

    [DataValue("What the points are.")]
    public required LayerShape Shape { get; init; }

    [DataValue("The points, each as [X, Y].")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("How thick a line is. Only a line needs it.", Minimum = 0.1, Maximum = 100)]
    public float? Thickness { get; init; }

    [DataValue("Whether it shows only with open or only with closed eyes. Left out, it always shows.")]
    public EyesState? Eyes { get; init; }
}

/// <summary>What the points of a layer mean.</summary>
[JsonConverter(typeof(DataEnumConverter<LayerShape>))]
internal enum LayerShape
{
    /// <summary>The corners of an area.</summary>
    Area,

    /// <summary>The corners of a thick line.</summary>
    Line,

    /// <summary>Single pixels, which keep their places next to each other when the part turns.</summary>
    Pixels,
}

/// <summary>Whether the eyes are open.</summary>
[JsonConverter(typeof(DataEnumConverter<EyesState>))]
internal enum EyesState
{
    Open,
    Closed,
}
