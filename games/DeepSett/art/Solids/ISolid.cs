using System.Numerics;

namespace Shvlchck.Games.DeepSett.Art.Solids;

/// <summary>A solid shape at its place in the picture. X is to the right, Y up, and Z toward the viewer.</summary>
internal interface ISolid
{
    /// <summary>Gets points around which the shape is. It is not looked for far away from all of them.</summary>
    IReadOnlyList<Vector3> Points { get; }

    /// <summary>Gets how far the shape reaches beyond the points.</summary>
    float Margin { get; }

    /// <summary>Says how far a place is outside the shape. The real distance can be larger, but not smaller. Inside it is below 0.</summary>
    float GetDistance(Vector3 place);

    /// <summary>Says what the surface at a place is made of.</summary>
    SurfaceMaterial GetMaterial(Vector3 place);
}

/// <summary>What a surface is made of.</summary>
/// <param name="Name">The name of the material.</param>
/// <param name="FixedTone">How bright it is, or null when that depends on the light.</param>
/// <param name="Shade">How much darker it is than the light makes it.</param>
internal readonly record struct SurfaceMaterial(string Name, Tone? FixedTone = null, float Shade = 0f);
