using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Connects a game to a real window and graphics card. The caller owns and disposes both.</summary>
internal sealed class WindowedGame(Game game, PlatformWindow window, WindowRenderer renderer) : IGameLoopHost
{
    /// <summary>Short enough that a minimized game still answers the system quickly.</summary>
    private static readonly TimeSpan LongestRest = TimeSpan.FromMilliseconds(100);

    private readonly Frame frame = new();

    public bool IsCloseRequested => window.IsCloseRequested;

    public bool IsMinimized => window.IsMinimized;

    public void ReadInput()
    {
        window.ProcessEvents();
    }

    public void WaitWhileMinimized()
    {
        PlatformWindow.WaitForEvent(LongestRest);
    }

    public void RunStep(StepTime time)
    {
        game.Update(time);
    }

    public void DrawFrame(float blend)
    {
        frame.Begin(blend);
        game.Draw(frame);
        renderer.Present(frame);
    }
}
