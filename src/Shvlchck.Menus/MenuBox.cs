using System.Numerics;

namespace Shvlchck.Menus;

/// <summary>A rectangle in a menu, in the unit of <see cref="MenuStyle.DesignWidth"/>. Y points down.</summary>
/// <param name="Left">Where the left side is.</param>
/// <param name="Top">Where the top is.</param>
/// <param name="Width">The width.</param>
/// <param name="Height">The height.</param>
public readonly record struct MenuBox(float Left, float Top, float Width, float Height)
{
    /// <summary>Gets where the right side is.</summary>
    public float Right => Left + Width;

    /// <summary>Gets where the bottom is.</summary>
    public float Bottom => Top + Height;

    /// <summary>Gets the middle.</summary>
    public Vector2 Center => new(Left + (Width / 2f), Top + (Height / 2f));

    internal bool Contains(Vector2 place)
    {
        return place.X >= Left && place.X < Right && place.Y >= Top && place.Y < Bottom;
    }
}
