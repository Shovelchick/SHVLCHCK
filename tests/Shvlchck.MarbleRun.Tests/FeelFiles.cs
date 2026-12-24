using Shvlchck.Games.MarbleRun.Files;
using Shvlchck.MarbleRun.Tests.Physics;

namespace Shvlchck.MarbleRun.Tests;

/// <summary>Numbers for tests, so that new ones in the real <c>feel.json</c> do not break them.</summary>
internal static class FeelFiles
{
    public static FeelFile Normal { get; } = new()
    {
        Gravity = 20f,
        MarbleRadius = 0.5f,
        Push = 12f,
        PushInAir = 0.25f,
        FastestPushedSpeed = 10f,
        HighestSpeed = 30f,
        SlowestBounce = 1f,
        FallDepth = 5f,
        Ground = Ground.CreateMaterial(rollingResistance: 0.05f),
        Walls = Ground.CreateMaterial(friction: 0.3f, rollingResistance: 0.05f, bounciness: 0.5f),
        Platforms = Ground.CreateMaterial(rollingResistance: 0.05f),
        Bumpers = Ground.CreateMaterial(friction: 0.3f, rollingResistance: 0.05f, bounciness: 0.5f),
        MarbleBounciness = 0.7f,
        MarbleFriction = 0.2f,
    };
}
