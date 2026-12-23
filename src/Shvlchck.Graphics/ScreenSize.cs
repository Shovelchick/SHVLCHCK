namespace Shvlchck.Graphics;

/// <summary>The size of the picture that a game draws.</summary>
/// <param name="Width">The width in pixels.</param>
/// <param name="Height">The height in pixels.</param>
public readonly record struct ScreenSize(int Width, int Height)
{
    /// <summary>Gets how many times wider than high the picture is.</summary>
    public float AspectRatio => (float)Width / Height;
}
