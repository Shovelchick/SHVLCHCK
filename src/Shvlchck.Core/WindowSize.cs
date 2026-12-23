namespace Shvlchck.Core;

/// <summary>The size of a window's drawing area.</summary>
public sealed record WindowSize
{
    /// <summary>Gets the width in pixels.</summary>
    [DataValue("The width in pixels.", Minimum = 1, Maximum = 16384)]
    public required int Width { get; init; }

    /// <summary>Gets the height in pixels.</summary>
    [DataValue("The height in pixels.", Minimum = 1, Maximum = 16384)]
    public required int Height { get; init; }
}
