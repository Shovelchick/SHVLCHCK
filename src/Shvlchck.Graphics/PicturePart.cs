using System.Text.Json.Serialization;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>A rectangle in a picture, for data files. Use it as the type of a property, and draw it with <see cref="Pixels"/>.</summary>
public sealed record PicturePart
{
    /// <summary>Gets how many pixels are to the left of the rectangle.</summary>
    [DataValue("How many pixels it is from the left side of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int X { get; init; }

    /// <summary>Gets how many pixels are above the rectangle.</summary>
    [DataValue("How many pixels it is from the top of the picture.", Minimum = 0, Maximum = Image.MaximumSize)]
    public required int Y { get; init; }

    /// <summary>Gets the width in pixels.</summary>
    [DataValue("The width in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Width { get; init; }

    /// <summary>Gets the height in pixels.</summary>
    [DataValue("The height in pixels.", Minimum = 1, Maximum = Image.MaximumSize)]
    public required int Height { get; init; }

    /// <summary>Gets the rectangle in the form that <see cref="Sprite.Region"/> takes.</summary>
    [JsonIgnore]
    public PixelRegion Pixels => new(X, Y, Width, Height);
}
