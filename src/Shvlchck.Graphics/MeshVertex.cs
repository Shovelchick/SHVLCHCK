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
public readonly record struct MeshVertex(Vector3 Position, Vector2 TextureCoordinates, Color Color);
