using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Connects a game to a real window and graphics card. The caller owns and disposes both.</summary>
internal sealed class WindowedGame(Game game, PlatformWindow window, IStepInput input, WindowRenderer renderer, Frame frame)
    : IGameLoopHost
{
    /// <summary>Short enough that a minimized game still answers the system quickly.</summary>
    private static readonly TimeSpan LongestRest = TimeSpan.FromMilliseconds(100);

    public bool IsCloseRequested => window.IsCloseRequested || input.IsFinished;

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
        // A recording can end between two steps of the same frame.
        if (!input.IsFinished)
        {
            game.Update(time, input.Next());
        }
    }

    public void DrawFrame(float blend)
    {
        (int width, int height) = window.GetSizeInPixels();

        // A window without an area is not drawn, but the game may still calculate with the size.
        frame.Begin(blend, new ScreenSize(Math.Max(1, width), Math.Max(1, height)));
        game.Draw(frame);
        renderer.Present(frame);
    }
}
