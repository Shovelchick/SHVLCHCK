using Shvlchck.Core;
using Shvlchck.Games.MarbleRun.Physics;

namespace Shvlchck.Games.MarbleRun.Files;

/// <summary>The contents of <c>feel.json</c>: everything that changes how it feels to roll the marble.</summary>
internal sealed record FeelFile
{
    public const string FileName = "feel.json";

    public static DataFormat<FeelFile> Format { get; } = new(
        "feel", version: 2, "Everything that changes how it feels to roll the marble.", MarbleRunJson.Default.FeelFile);

    [DataValue(
        "How strongly everything falls, in units per second and second. More makes the marble heavier: it jumps less far and "
            + "gets faster on slopes.",
        Minimum = 0.1,
        Maximum = 1000)]
    public required float Gravity { get; init; }

    [DataValue("The radius of the marble.", Minimum = 0.1, Maximum = 10)]
    public required float MarbleRadius { get; init; }

    [DataValue("How strongly the player pushes the marble. Compare it with the gravity.", Minimum = 0, Maximum = 1000)]
    public required float Push { get; init; }

    [DataValue(
        "The part of the push that is left while the marble is in the air. 0 gives no control there, and 1 as much as on the ground.",
        Minimum = 0,
        Maximum = 1)]
    public required float PushInAir { get; init; }

    [DataValue(
        "The push gets weaker the faster the marble already rolls in its direction, and is gone at this speed. Pushing against "
            + "the movement is stronger, so the player can brake. Slopes can still make the marble faster.",
        Minimum = 0.1,
        Maximum = 1000)]
    public required float FastestPushedSpeed { get; init; }

    [DataValue("The marble never gets faster than this, in units per second, whatever happens.", Minimum = 0.1, Maximum = 1000)]
    public required float HighestSpeed { get; init; }

    [DataValue(
        "The slowest hit, in units per second, that makes the marble bounce. More keeps it calmer on the ground.",
        Minimum = 0,
        Maximum = 1000)]
    public required float SlowestBounce { get; init; }

    [DataValue("How far below the lowest ground the marble falls before it returns to the start.", Minimum = 0, Maximum = 1000)]
    public required float FallDepth { get; init; }

    [DataValue("What the ground is made of.")]
    public required SurfaceMaterial Ground { get; init; }

    [DataValue("What the walls are made of.")]
    public required SurfaceMaterial Walls { get; init; }

    [DataValue(
        "What the moving platforms are made of. The friction also decides how quickly a platform can start and stop before a "
            + "marble slides on it.")]
    public required SurfaceMaterial Platforms { get; init; }

    [DataValue("What the bumpers are made of. How strongly each one pushes is in its course.")]
    public required SurfaceMaterial Bumpers { get; init; }

    [DataValue(
        "How much of their speed two marbles keep when they hit each other. 0 does not bounce, and with 1 nothing is lost.",
        Minimum = 0,
        Maximum = 1)]
    public required float MarbleBounciness { get; init; }

    [DataValue(
        "How well marbles grip each other. More makes a marble that is hit spin and climb more. With 0 they are perfectly smooth.",
        Minimum = 0,
        Maximum = 10)]
    public required float MarbleFriction { get; init; }
}
