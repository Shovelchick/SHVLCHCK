using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>
/// A flat picture in the world, which always faces the positive Z direction. Draw it with
/// <see cref="Frame.Draw(in Sprite)"/>.
/// </summary>
/// <param name="Sheet">The sheet that the picture comes from.</param>
public readonly record struct Sprite(SpriteSheet Sheet)
{
    /// <summary>Gets the part of the sheet to draw, or null for the whole sheet.</summary>
    public PixelRegion? Region { get; init; }

    /// <summary>Gets where the center of the sprite is. X points right, Y points up and Z points toward the viewer.</summary>
    public Vector3 Position { get; init; }

    /// <summary>Gets the width and height in world units, or null to use the pixels and the sheet's scale.</summary>
    /// <remarks>A negative width mirrors the picture left to right, and a negative height top to bottom.</remarks>
    public Vector2? Size { get; init; }

    /// <summary>Gets how far the sprite is turned counterclockwise, in radians.</summary>
    public float Rotation { get; init; }

    /// <summary>Gets the color that the picture is multiplied by. White changes nothing, and a lower alpha fades it.</summary>
    public Color Tint { get; init; } = Color.White;

    /// <summary>Gets the draw layer. A higher layer always covers a lower one, whatever their positions are.</summary>
    public int Layer { get; init; }
}
