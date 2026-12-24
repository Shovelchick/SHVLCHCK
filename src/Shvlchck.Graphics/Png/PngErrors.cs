using Shvlchck.Core;

namespace Shvlchck.Graphics.Png;

/// <summary>Makes the errors for one PNG file, so that each of them names the file.</summary>
internal readonly record struct PngErrors(string FileName)
{
    public ShvlchckException Create(string problem, Exception? innerException = null)
    {
        return new ShvlchckException(
            GraphicsErrorCodes.UnreadablePng,
            $"Could not read the picture '{FileName}'. {problem} Save it again as a PNG file from an image editor.",
            innerException);
    }
}
