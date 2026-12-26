using Shvlchck.Core;

namespace Shvlchck.PixelArt;

/// <summary>The size of every picture.</summary>
internal sealed record FrameSize
{
    [DataValue("The width.", Minimum = 8, Maximum = 512)]
    public required int Width { get; init; }

    [DataValue("The height.", Minimum = 8, Maximum = 512)]
    public required int Height { get; init; }

    [DataValue("How far the middle between the feet is from the left.", Minimum = 0, Maximum = 512)]
    public required int FeetX { get; init; }

    [DataValue("How far the ground is from the top.", Minimum = 0, Maximum = 512)]
    public required int FeetY { get; init; }
}
