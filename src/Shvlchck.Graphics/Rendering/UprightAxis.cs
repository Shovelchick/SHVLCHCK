using System.Numerics;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Finds how a sprite must stand so that it is upright and faces the viewer, or the light.</summary>
internal static class UprightAxis
{
    /// <summary>Below this, the view is so close to straight up or down that it has no useful horizontal direction.</summary>
    private const float SmallestLength = 0.0001f;

    /// <summary>Gives the horizontal direction to the right of someone who looks along the view.</summary>
    public static Vector3 FindRight(Vector3 view)
    {
        Vector3 right = Vector3.Cross(view, Vector3.UnitY);
        float length = right.Length();
        return length < SmallestLength ? Vector3.UnitX : right / length;
    }
}
