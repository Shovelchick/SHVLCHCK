using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>A mesh at one place in the world. Draw it with <see cref="Frame.Draw(in MeshInstance)"/>.</summary>
/// <param name="Mesh">The shape.</param>
/// <param name="Texture">The picture on the shape.</param>
public readonly record struct MeshInstance(Mesh Mesh, Texture Texture)
{
    /// <summary>Gets where the center of the mesh is. X points right, Y points up and Z points toward the viewer.</summary>
    public Vector3 Position { get; init; }

    /// <summary>Gets how the mesh is turned.</summary>
    public Quaternion Rotation { get; init; } = Quaternion.Identity;

    /// <summary>Gets how much larger the mesh is in each of its own directions. No part can be below 0.</summary>
    public Vector3 Scale { get; init; } = Vector3.One;

    /// <summary>Gets the color that the mesh is multiplied by. White changes nothing, and a lower alpha fades it.</summary>
    public Color Tint { get; init; } = Color.White;

    /// <summary>Gets whether a light changes the mesh. Without <see cref="Frame.UseLight"/> it makes no difference.</summary>
    /// <remarks>
    /// Turn it off for a sky, or for something that glows. The mesh then has its own colors, throws no shadow and shows none.
    /// </remarks>
    public bool IsLit { get; init; } = true;

    /// <summary>Gets the draw layer. A higher layer always covers a lower one, whatever their positions are.</summary>
    public int Layer { get; init; }
}
