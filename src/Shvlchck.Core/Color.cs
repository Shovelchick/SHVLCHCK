using System.Text.Json.Serialization;

namespace Shvlchck.Core;

/// <summary>A color made of red, green, blue and alpha, each from 0 to 1.</summary>
/// <remarks>
/// The values are sRGB, the same scale that image editors and web colors use.<br/>
/// An alpha of 0 is fully see-through and an alpha of 1 is solid.<br/>
/// Data files write a color as text, such as "#2b2b2b".
/// </remarks>
/// <param name="Red">The amount of red, from 0 to 1.</param>
/// <param name="Green">The amount of green, from 0 to 1.</param>
/// <param name="Blue">The amount of blue, from 0 to 1.</param>
/// <param name="Alpha">How solid the color is, from 0 to 1. Colors are solid unless you say otherwise.</param>
[JsonConverter(typeof(DataColorConverter))]
public readonly record struct Color(float Red, float Green, float Blue, float Alpha = 1f)
{
    /// <summary>Gets solid black.</summary>
    public static Color Black => new(0f, 0f, 0f);

    /// <summary>Gets solid white.</summary>
    public static Color White => new(1f, 1f, 1f);

    /// <summary>Mixes two colors.</summary>
    /// <param name="from">The result when <paramref name="amount"/> is 0.</param>
    /// <param name="to">The result when <paramref name="amount"/> is 1.</param>
    /// <param name="amount">How far to go from the first color to the second, from 0 to 1.</param>
    /// <returns>The mixed color.</returns>
    public static Color Blend(Color from, Color to, float amount)
    {
        return new Color(
            float.Lerp(from.Red, to.Red, amount),
            float.Lerp(from.Green, to.Green, amount),
            float.Lerp(from.Blue, to.Blue, amount),
            float.Lerp(from.Alpha, to.Alpha, amount));
    }
}
