namespace Shvlchck.Games.MarbleRun.Physics;

/// <summary>A place on a surface that a ball touches, or can reach in its next move.</summary>
/// <param name="Place">The place on the surface.</param>
/// <param name="Normal">The direction from there to the center of the ball. Its length is 1.</param>
/// <param name="Gap">How far the ball is from it. Below 0, the ball is a little inside the surface.</param>
/// <param name="Material">What the surface is made of there.</param>
/// <param name="IsOnEdge">Whether the place is on an edge or a corner. If not, it is inside a triangle.</param>
/// <param name="Surface">The surface.</param>
/// <param name="MovingSurface">What moves the surface, or null when it is a fixed one.</param>
internal readonly record struct NearPoint(
    PreciseVector Place,
    PreciseVector Normal,
    double Gap,
    SurfaceMaterial Material,
    bool IsOnEdge,
    Surface Surface,
    MovingSurface? MovingSurface)
{
    public PreciseVector SurfaceVelocity => MovingSurface?.ExactVelocity ?? PreciseVector.Zero;

    /// <summary>
    /// Tells whether another surface already keeps the ball away from this place. That is so for an edge that does not rise above
    /// a triangle under the ball, such as the edge of a platform that stops flush with the ground. Without this, a ball that
    /// rolls from one surface to the other would bump into the seam between them.
    /// </summary>
    /// <param name="other">Another place near the same ball.</param>
    /// <param name="tolerance">How far the edge may rise above the triangle.</param>
    /// <param name="seconds">How long the ball moves.</param>
    public bool IsCoveredBy(in NearPoint other, double tolerance, double seconds)
    {
        bool isSameSurface = ReferenceEquals(Surface, other.Surface) && ReferenceEquals(MovingSurface, other.MovingSurface);

        if (!IsOnEdge || other.IsOnEdge || isSameSurface)
        {
            return false;
        }

        double height = PreciseVector.Dot(Place - other.Place, other.Normal);
        double rise = PreciseVector.Dot(SurfaceVelocity - other.SurfaceVelocity, other.Normal) * seconds;
        return height + Math.Max(rise, 0.0) <= tolerance;
    }
}
