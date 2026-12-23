namespace Shvlchck.Graphics;

/// <summary>A texture with one or more sprites on it, and the scale at which they are drawn.</summary>
public sealed class SpriteSheet
{
    /// <summary>Creates a sheet.</summary>
    /// <param name="texture">The texture with the sprites on it.</param>
    /// <param name="pixelsPerUnit">How many pixels of the texture are as wide as one unit of the world.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when <paramref name="pixelsPerUnit"/> is not an ordinary number above 0.
    /// </exception>
    public SpriteSheet(Texture texture, float pixelsPerUnit)
    {
        ArgumentNullException.ThrowIfNull(texture);
        NumberCheck.ThrowIfNotAboveZero(pixelsPerUnit, nameof(pixelsPerUnit));

        Texture = texture;
        PixelsPerUnit = pixelsPerUnit;
    }

    /// <summary>Gets the texture with the sprites on it.</summary>
    public Texture Texture { get; }

    /// <summary>Gets how many pixels of the texture are as wide as one unit of the world.</summary>
    public float PixelsPerUnit { get; }
}
