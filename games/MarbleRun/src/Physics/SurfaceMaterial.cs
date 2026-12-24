using Shvlchck.Core;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>How a surface feels to a ball. It can be a part of a game's data files.</summary>
internal sealed record SurfaceMaterial
{
    [DataValue(
        "How well a ball grips the surface. A ball that lands or is pushed without rolling slides until this has made it roll. "
            + "0 is perfect ice, and 0.5 to 1 is normal.",
        Minimum = 0,
        Maximum = 10)]
    public required float Friction { get; init; }

    [DataValue(
        "What slows a rolling ball down. It is also the steepest slope on which a ball stays where it is: 0.05 is one that rises "
            + "5 units over a distance of 100. With 0 a ball rolls forever.",
        Minimum = 0,
        Maximum = 1)]
    public required float RollingResistance { get; init; }

    [DataValue(
        "How much of its speed a ball keeps when it bounces off. 0 does not bounce, and 1 bounces back as fast as it came.",
        Minimum = 0,
        Maximum = 1)]
    public required float Bounciness { get; init; }
}
