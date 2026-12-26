using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Puppets;

/// <summary>Everything that has to be known to draw one picture. X is to the right, Y up, and Z toward the viewer.</summary>
/// <param name="Skeleton">Where all joints are.</param>
/// <param name="Hair">The joints of each part of the hair.</param>
/// <param name="Shovels">Where the shovel was in the last few pictures, and at the end where it is now.</param>
/// <param name="HasClosedEyes">Whether the eyes are closed.</param>
internal sealed record PosedPicture(
    Skeleton Skeleton, IReadOnlyList<IReadOnlyList<Vector3>> Hair, IReadOnlyList<Axes> Shovels, bool HasClosedEyes);
