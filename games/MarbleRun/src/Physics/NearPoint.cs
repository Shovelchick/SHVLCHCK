namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A place on a surface that a ball touches, or can reach in its next move.</summary>
/// <param name="Place">The place on the surface.</param>
/// <param name="Normal">The direction from there to the center of the ball. Its length is 1.</param>
/// <param name="Gap">How far the ball is from it. Below 0, the ball is a little inside the surface.</param>
/// <param name="Material">What the surface is made of there.</param>
internal readonly record struct NearPoint(PreciseVector Place, PreciseVector Normal, double Gap, SurfaceMaterial Material);
