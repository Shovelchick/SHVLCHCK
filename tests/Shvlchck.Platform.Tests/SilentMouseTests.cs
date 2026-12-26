using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Platform.Tests;

/// <summary>
/// Checks that SDL does not ask every keyboard and mouse for its name. One that never answers kept a closed game running for up to
/// 20 seconds.
/// </summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class SilentMouseTests
{
    /// <summary>SDL_EVENT_KEYBOARD_ADDED. SDL sends it after it has asked a keyboard for its name.</summary>
    private const SdlEventType KeyboardAdded = (SdlEventType)0x305;

    /// <summary>SDL_EVENT_MOUSE_ADDED. SDL sends it after it has asked a mouse for its name.</summary>
    private const SdlEventType MouseAdded = (SdlEventType)0x404;

    /// <summary>It opens no window. On a computer without a keyboard and a mouse, it has nothing to find.</summary>
    [Fact]
    public void ASessionDoesNotAskKeyboardsAndMiceForTheirNames()
    {
        Assert.SkipUnless(OperatingSystem.IsWindows(), "SDL asks for the names only on Windows.");
        SdlTestControl.UseDisplayDriver(SdlTestControl.WindowsDisplay);

        // Stopping SDL waits until it has asked them all, so no event can come later.
        List<SdlEventType> eventTypes = SdlTestControl.CollectEventTypes(() => new PlatformSession().Dispose());

        Assert.DoesNotContain(KeyboardAdded, eventTypes);
        Assert.DoesNotContain(MouseAdded, eventTypes);
    }
}
