namespace Shvlchck.Graphics;

/// <summary>A rectangle of pixels on a texture, measured from the texture's top left corner.</summary>
/// <param name="X">How many pixels are to the left of the rectangle.</param>
/// <param name="Y">How many pixels are above the rectangle.</param>
/// <param name="Width">The width in pixels, which must be at least 1.</param>
/// <param name="Height">The height in pixels, which must be at least 1.</param>
public readonly record struct PixelRegion(int X, int Y, int Width, int Height)
{
    /// <summary>True when the rectangle has an area and none of it is outside a picture of this size.</summary>
    internal bool IsInside(int pictureWidth, int pictureHeight)
    {
        // Written as subtractions, because adding two very large numbers could overflow.
        return X >= 0
            && Y >= 0
            && Width >= 1
            && Height >= 1
            && Width <= pictureWidth - X
            && Height <= pictureHeight - Y;
    }
}
