using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>Decides whether the edges of 3D shapes are smoothed, which a game can wish for and a graphics card must be able to do.</summary>
/// <param name="isWanted">Whether the game wants smooth edges.</param>
/// <param name="warnings">Where to say that the graphics card cannot do it. The game goes on without smooth edges.</param>
internal sealed class EdgeSmoothing(bool isWanted, TextWriter warnings)
{
    /// <summary>For games that do not want smooth edges.</summary>
    public static EdgeSmoothing Off { get; } = new(isWanted: false, TextWriter.Null);

    /// <summary>Says whether the graphics card can keep four samples for each pixel of a format. Tests replace it.</summary>
    public Func<GraphicsDevice, SdlGpuTextureFormat, bool> CanKeepFourSamples { get; init; } = AskGraphicsCard;

    /// <summary>Chooses how many samples to keep for each pixel. Ask once for each renderer, because it can write a warning.</summary>
    /// <param name="device">The device to draw with.</param>
    /// <param name="targetFormat">The kind of pixels in the pictures that will be drawn on.</param>
    public SdlGpuSampleCount ChooseSampleCount(GraphicsDevice device, SdlGpuTextureFormat targetFormat)
    {
        if (!isWanted)
        {
            return SdlGpuSampleCount.One;
        }

        if (CanKeepFourSamples(device, targetFormat) && CanKeepFourSamples(device, Canvas.DepthFormat))
        {
            return SdlGpuSampleCount.Four;
        }

        warnings.WriteLine(
            $"Warning: the edges of 3D shapes are not smooth. {GraphicsErrorCodes.NoSmoothEdges}: The graphics card cannot keep "
                + "four samples for each pixel. The game goes on without them. Updating the graphics driver may help.");
        return SdlGpuSampleCount.One;
    }

    private static unsafe bool AskGraphicsCard(GraphicsDevice device, SdlGpuTextureFormat format)
    {
        return SdlGpu.TextureSupportsSampleCount(device.Handle, format, SdlGpuSampleCount.Four);
    }
}
