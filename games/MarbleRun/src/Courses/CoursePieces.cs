using System.Numerics;

namespace Shvlchck.Games.MarbleRun.Courses;

/// <summary>A post that pushes marbles away.</summary>
/// <param name="Faces">Its triangles, where they are in the world.</param>
/// <param name="Kick">The speed with which it pushes, in units per second.</param>
internal sealed record Bumper(IReadOnlyList<CourseFace> Faces, float Kick);

/// <summary>A piece of ground that moves.</summary>
/// <param name="Faces">Its triangles. The middle of its top is at the middle of the world.</param>
/// <param name="Path">Where the middle of its top is at each time.</param>
internal sealed record MovingPlatform(IReadOnlyList<CourseFace> Faces, PlatformPath Path);

/// <summary>A marble that nobody steers.</summary>
/// <param name="Place">Where its center is in the beginning.</param>
/// <param name="Radius">Its radius.</param>
internal sealed record LooseMarble(Vector3 Place, float Radius);

/// <summary>A picture that stands on the course. Marbles roll through it.</summary>
/// <param name="Kind">Its name in the look file.</param>
/// <param name="Place">The place on the ground where it stands.</param>
internal sealed record Scenery(string Kind, Vector3 Place);
