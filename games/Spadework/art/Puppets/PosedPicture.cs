using System.Numerics;

namespace Shvlchck.Games.Spadework.Art.Puppets;

/// <summary>Everything that has to be known to draw one picture.</summary>
/// <param name="Skeleton">Where all joints are.</param>
/// <param name="Hair">The joints of each part of the hair.</param>
/// <param name="HasClosedEyes">Whether the eyes are closed.</param>
/// <param name="IsMirrored">Whether the picture is mirrored.</param>
internal sealed record PosedPicture(
    Skeleton Skeleton, IReadOnlyList<IReadOnlyList<Vector2>> Hair, bool HasClosedEyes, bool IsMirrored);
