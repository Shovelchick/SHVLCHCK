using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Changes colors from sRGB, a scale made for the eye, to a linear scale, on which light can be added up.</summary>
/// <remarks>LitMesh.frag.hlsl does the same with the colors of a surface.</remarks>
internal static class ColorScale
{
    /// <summary>Gives the red, green and blue of a light. The alpha does not count.</summary>
    public static Vector3 ToLinear(Color color)
    {
        return new Vector3(ToLinear(color.Red), ToLinear(color.Green), ToLinear(color.Blue));
    }

    private static float ToLinear(float value)
    {
        return value <= 0.04045f ? MathF.Max(value, 0f) / 12.92f : MathF.Pow((value + 0.055f) / 1.055f, 2.4f);
    }
}
