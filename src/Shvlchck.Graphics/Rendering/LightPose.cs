using System.Numerics;

namespace Shvlchck.Graphics.Rendering;

/// <summary>What a light was like when the game gave it to the frame.</summary>
internal readonly struct LightPose
{
    public LightPose(Light light)
    {
        Direction = light.Direction;
        DirectLight = ColorScale.ToLinear(light.Color) * light.Strength;
        AmbientLight = ColorScale.ToLinear(light.AmbientColor) * light.AmbientStrength;
        HasShadows = light.HasShadows;
        ShadowDistance = light.ShadowDistance;
    }

    /// <summary>The way that the light travels, with a length of 1.</summary>
    public Vector3 Direction { get; }

    /// <summary>The red, green and blue of the light with a direction, on a linear scale.</summary>
    public Vector3 DirectLight { get; }

    /// <summary>The red, green and blue of the light from everywhere, on a linear scale.</summary>
    public Vector3 AmbientLight { get; }

    public bool HasShadows { get; }

    /// <summary>The distance that the game chose, or null.</summary>
    public float? ShadowDistance { get; }
}
