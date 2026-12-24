using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>One corner of the triangles in a mesh.</summary>
/// <param name="Position">Where the corner is, compared with the center of the mesh.</param>
/// <param name="TextureCoordinates">
/// The point of the texture that belongs here. (0, 0) is the texture's top left and (1, 1) is its bottom right. The
/// texture repeats outside that range.
/// </param>
/// <param name="Color">The color that the texture is multiplied by. White changes nothing.</param>
public readonly record struct MeshVertex(Vector3 Position, Vector2 TextureCoordinates, Color Color)
{
    /// <summary>Gets which way the surface faces here, or null to work it out from the triangles. Only a light uses it.</summary>
    /// <remarks>
    /// Without it, triangles that share a vertex look like one round surface there. Give each side of a shape its own vertices
    /// for a sharp edge between them. The length makes no difference.
    /// </remarks>
    public Vector3? Normal { get; init; }
}
