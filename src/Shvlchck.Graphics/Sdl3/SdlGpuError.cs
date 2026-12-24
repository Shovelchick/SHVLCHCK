using Shvlchck.Core;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Graphics.Sdl3;

/// <summary>Turns SDL's last error into a drawing error.</summary>
internal static unsafe class SdlGpuError
{
    /// <summary>Call this right after an SDL function fails, because the next call can replace SDL's error.</summary>
    public static ShvlchckException Create(string failedAction)
    {
        return SdlError.Create(failedAction, GraphicsErrorCodes.DrawingFailed);
    }

    /// <summary>Throws when SDL returned nothing instead of a new object.</summary>
    public static void ThrowIfNull(void* created, string failedAction)
    {
        if (created == null)
        {
            throw Create(failedAction);
        }
    }
}
