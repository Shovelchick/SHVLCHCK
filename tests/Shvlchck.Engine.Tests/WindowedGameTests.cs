using Shvlchck.Platform;
using Shvlchck.Platform.Sdl3;
using Shvlchck.Platform.Tests;

namespace Shvlchck.Engine.Tests;

/// <summary>Runs the real SDL3 library against its fake display.</summary>
[Collection(SdlTestControl.CollectionName)]
public sealed class WindowedGameTests
{
    [Fact]
    public unsafe void KeyPressesReachTheGame()
    {
        SdlTestControl.UseDisplayDriver(SdlTestControl.FakeDisplay);
        using PlatformSession platform = new();
        using PlatformWindow window = new("Test", 320, 200);
        RecordingGame game = new();

        // Reading input does not draw, so this needs no graphics card.
        WindowedGame windowedGame = new(game, window, renderer: null!, frame: null!);
        SdlTestControl.SendKeyDown(SdlScancode.Space, SdlPlatform.GetWindowId(window.Handle));

        windowedGame.ReadInput();
        windowedGame.ReadInput();

        Assert.Equal(["key Space"], game.Calls);
    }
}
