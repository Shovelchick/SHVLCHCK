using System.Runtime.InteropServices;
using Shvlchck.Core;

namespace Shvlchck.Platform.Sdl3;

/// <summary>Turns SDL's last error into an exception.</summary>
internal static unsafe class SdlError
{
    /// <summary>Call this right after an SDL function fails, on the same thread, because SDL keeps one error per thread.</summary>
    public static ShvlchckException Create(string failedAction, string code = PlatformErrorCodes.Sdl3CallFailed)
    {
        string? details = Marshal.PtrToStringUTF8((nint)SdlPlatform.GetError());
        string reason = string.IsNullOrEmpty(details) ? "SDL3 gave no reason." : $"SDL3 says: {details}";
        return new ShvlchckException(code, $"{failedAction} {reason}");
    }
}
