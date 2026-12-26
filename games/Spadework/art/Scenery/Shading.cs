using System.Numerics;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Finds how bright a round surface is.</summary>
internal sealed class Shading(LightDirection light)
{
    private readonly Vector3 direction = Vector3.Normalize(new Vector3(light.X, light.Y, light.Z));

    /// <summary>Gets whether the light comes from the right side.</summary>
    public bool IsFromRight => light.X > 0f;

    /// <param name="normal">Which way the surface faces in the picture, up to a length of 1. Y goes up.</param>
    /// <param name="change">Makes the surface a little brighter, or darker below 0.</param>
    public Tone GetTone(Vector2 normal, float change = 0f)
    {
        float towardViewer = MathF.Sqrt(MathF.Max(1f - normal.LengthSquared(), 0f));
        float brightness = Vector3.Dot(new Vector3(normal, towardViewer), direction) + change;
        return brightness > light.LightAbove ? Tone.Light : brightness < light.DarkBelow ? Tone.Dark : Tone.Middle;
    }
}
