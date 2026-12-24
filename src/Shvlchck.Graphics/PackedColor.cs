using System.Runtime.InteropServices;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>A color in four bytes, the way pictures and the graphics card keep it.</summary>
[StructLayout(LayoutKind.Sequential)]
internal readonly record struct PackedColor(byte Red, byte Green, byte Blue, byte Alpha)
{
    private const float LargestByte = 255f;

    /// <summary>Rounds each part to the nearest of 256 steps. Values outside 0 to 1 become the nearest limit.</summary>
    public static PackedColor From(Color color)
    {
        return new PackedColor(ToByte(color.Red), ToByte(color.Green), ToByte(color.Blue), ToByte(color.Alpha));
    }

    public static PackedColor FromBytes(ReadOnlySpan<byte> bytes)
    {
        return new PackedColor(bytes[0], bytes[1], bytes[2], bytes[3]);
    }

    public Color ToColor()
    {
        return new Color(Red / LargestByte, Green / LargestByte, Blue / LargestByte, Alpha / LargestByte);
    }

    public void CopyTo(Span<byte> bytes)
    {
        bytes[0] = Red;
        bytes[1] = Green;
        bytes[2] = Blue;
        bytes[3] = Alpha;
    }

    /// <summary>Scales the color by its alpha, which is what the shaders and the blending expect.</summary>
    public PackedColor Premultiply()
    {
        return new PackedColor(ScaleByAlpha(Red), ScaleByAlpha(Green), ScaleByAlpha(Blue), Alpha);
    }

    /// <summary>Undoes <see cref="Premultiply"/>, as far as the rounding allows.</summary>
    public PackedColor Unpremultiply()
    {
        return Alpha == 0 ? default : new PackedColor(DivideByAlpha(Red), DivideByAlpha(Green), DivideByAlpha(Blue), Alpha);
    }

    private static byte ToByte(float value)
    {
        // A value that is not a number ends up as 0.
        return (byte)((Math.Clamp(value, 0f, 1f) * LargestByte) + 0.5f);
    }

    private byte ScaleByAlpha(byte value)
    {
        return (byte)(((value * Alpha) + 127) / 255);
    }

    private byte DivideByAlpha(byte value)
    {
        return (byte)Math.Min(255, ((value * 255) + (Alpha / 2)) / Alpha);
    }
}
