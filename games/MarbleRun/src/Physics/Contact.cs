using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A push that a surface or another ball gave a ball.</summary>
/// <param name="Place">Where they touched.</param>
/// <param name="Normal">The direction of the push, toward the center of the ball. Its length is 1.</param>
/// <param name="Strength">
/// How much the push changed the speed of the ball in this direction. It is large for a hard hit, and small while the ball only
/// lies or rolls on the surface.
/// </param>
/// <param name="Surface">The surface that pushed, or null for a ball.</param>
/// <param name="MovingSurface">What moves the surface, or null when it is a fixed one or a ball.</param>
/// <param name="OtherBall">The ball that pushed, or null for a surface.</param>
internal readonly record struct Contact(
    Vector3 Place, Vector3 Normal, float Strength, Surface? Surface, MovingSurface? MovingSurface, Ball? OtherBall);
