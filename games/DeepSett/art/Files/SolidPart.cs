using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Art.Files;

/// <summary>A solid part that is put together from simple shapes. All places are in pixels: forward, up and to her right.</summary>
internal sealed record SolidPart
{
    [DataValue("The layers. Where they touch, the outer one shows.")]
    public required IReadOnlyList<SolidLayer> Layers { get; init; }

    [DataValue("Single pixels on the surface, such as the eyes. They show only from the sides from which their place can be seen.")]
    public required IReadOnlyList<SurfacePixels> Pixels { get; init; }
}

/// <summary>Shapes of one material.</summary>
internal sealed record SolidLayer
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright all of it is. Left out, that depends on how the light falls on it.")]
    public Tone? Tone { get; init; }

    [DataValue("How much darker it is than the light makes it. Left out, it is 0.", Minimum = -1, Maximum = 1)]
    public float? Shade { get; init; }

    [DataValue("How far shapes that touch flow into each other.", Minimum = 0, Maximum = 20)]
    public float? Blend { get; init; }

    [DataValue("Round shapes, such as the skull.")]
    public IReadOnlyList<Ball>? Balls { get; init; }

    [DataValue("Round shapes that are cut out of the others, such as the hair in front of the face.")]
    public IReadOnlyList<Ball>? Cuts { get; init; }

    [DataValue("Flat shapes, such as the blade of the shovel.")]
    public IReadOnlyList<FlatShape>? Plates { get; init; }

    [DataValue("Round sticks, such as the handle of the shovel.")]
    public IReadOnlyList<Stick>? Sticks { get; init; }
}

/// <summary>A ball that can be longer in one direction.</summary>
internal sealed record Ball
{
    [DataValue("The middle: forward, up and to her right.")]
    public required IReadOnlyList<float> At { get; init; }

    [DataValue("From the middle to the edge: forward, up and to her right.")]
    public required IReadOnlyList<float> Size { get; init; }

    [DataValue("How far its front is turned up, in degrees.")]
    public float? Tilt { get; init; }
}

/// <summary>A flat shape that lies level.</summary>
internal sealed record FlatShape
{
    [DataValue("The corners: forward and to her right.")]
    public required IReadOnlyList<IReadOnlyList<float>> Corners { get; init; }

    [DataValue("How high its underside and its upper side are.")]
    public required IReadOnlyList<float> Height { get; init; }

    [DataValue("How far its long edges are bent up, in pixels for the corner that is farthest to the side.")]
    public float? BentUp { get; init; }
}

/// <summary>A round stick.</summary>
internal sealed record Stick
{
    [DataValue("The corners: forward, up and to her right.")]
    public required IReadOnlyList<IReadOnlyList<float>> Points { get; init; }

    [DataValue("From its middle to its edge.", Minimum = 0.1, Maximum = 20)]
    public required float Thickness { get; init; }
}

/// <summary>Pixels that belong together, at one place of a surface.</summary>
internal sealed record SurfacePixels
{
    [DataValue("The name of the material in colors.json.")]
    public required string Material { get; init; }

    [DataValue("How bright they are.")]
    public required Tone Tone { get; init; }

    [DataValue("The place, a little outside the surface: forward, up and to her right.")]
    public required IReadOnlyList<float> At { get; init; }

    [DataValue("The pixels, counted from that place to the right and up in the picture.")]
    public required IReadOnlyList<IReadOnlyList<float>> Pixels { get; init; }

    [DataValue("Whether they show only with open or only with closed eyes. Left out, they always show.")]
    public EyesState? Eyes { get; init; }
}
