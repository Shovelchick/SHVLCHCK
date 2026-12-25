using Shvlchck.Core;
using Shvlchck.Graphics;
using Shvlchck.Platform;

namespace Shvlchck.Engine;

/// <summary>Connects a game to a real window, graphics card and speakers. The caller owns and disposes them.</summary>
/// <param name="game">The game, which is loaded already.</param>
/// <param name="window">The window on the desktop.</param>
/// <param name="gameWindow">What the game itself sees of the window.</param>
/// <param name="input">What the player does.</param>
/// <param name="renderer">Draws into the window.</param>
/// <param name="frame">The picture that the game draws on.</param>
/// <param name="soundDevice">The speakers, or null when the computer has none.</param>
/// <param name="silentSpeakers">What lets the music go on when there are no speakers, or null when there are.</param>
internal sealed class WindowedGame(
    Game game,
    PlatformWindow window,
    GameWindow gameWindow,
    IStepInput input,
    WindowRenderer renderer,
    Frame frame,
    SoundDevice? soundDevice,
    SilentSpeakers? silentSpeakers)
    : IGameLoopHost
{
    /// <summary>Short enough that a minimized game still answers the system quickly.</summary>
    private static readonly TimeSpan LongestRest = TimeSpan.FromMilliseconds(100);

    public bool IsCloseRequested => window.IsCloseRequested || IsGameOver;

    public bool IsMinimized => window.IsMinimized;

    private bool IsGameOver => gameWindow.IsCloseRequested || input.IsFinished;

    public void ReadInput()
    {
        window.ProcessEvents();
    }

    public void WaitWhileMinimized()
    {
        soundDevice?.Pause();
        PlatformWindow.WaitForEvent(LongestRest);
    }

    public void RunStep(StepTime time)
    {
        // The game can end between two steps of the same frame.
        if (!IsGameOver)
        {
            silentSpeakers?.PlayStep();
            game.Update(time, input.Next());
        }
    }

    public void DrawFrame(float blend)
    {
        soundDevice?.Play();
        (int width, int height) = window.GetSizeInPixels();

        // A window without an area is not drawn, but the game may still calculate with the size.
        frame.Begin(blend, new ScreenSize(Math.Max(1, width), Math.Max(1, height)));
        game.Draw(frame);
        frame.ThrowIfSomethingWasFreed();
        renderer.Present(frame);
    }
}
