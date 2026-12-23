using Shvlchck.Core;
using Shvlchck.Platform;

namespace Shvlchck.Graphics.Tests;

/// <summary>Gives tests the real graphics card, and skips them on a computer without one.</summary>
/// <remarks>SDL is shared by the whole program, so the tests that use this are in one collection and run one by one.</remarks>
[CollectionDefinition(CollectionName)]
public sealed class GraphicsCard : ICollectionFixture<GraphicsCard>, IDisposable
{
    public const string CollectionName = "Graphics card";

    private readonly PlatformSession? platform;
    private readonly GraphicsDevice? device;
    private readonly string reasonToSkip = "";

    public GraphicsCard()
    {
        if (OperatingSystem.IsMacOS())
        {
            reasonToSkip = "macOS allows this only on the thread that started the program, and tests run on others.";
            return;
        }

        // SDL checks every call in debug mode. A mistake then ends the program instead of opening a message box.
        Environment.SetEnvironmentVariable("SDL_ASSERT", "abort");
        platform = new PlatformSession();

        try
        {
            device = new GraphicsDevice(debugMode: true);
        }
        catch (ShvlchckException exception) when (exception.Code == GraphicsErrorCodes.NoSuitableGraphicsCard)
        {
            reasonToSkip = exception.Message;
        }
    }

    internal GraphicsDevice Device
    {
        get
        {
            Assert.SkipWhen(device is null, reasonToSkip);
            return device;
        }
    }

    public void Dispose()
    {
        ((IDisposable?)device)?.Dispose();
        platform?.Dispose();
    }
}
