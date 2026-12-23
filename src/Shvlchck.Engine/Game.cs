using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>The base for every game. Override both methods, then start the game with <see cref="GameRunner"/>.</summary>
/// <remarks>The engine calls both methods on the thread that called <see cref="GameRunner.Run"/>.</remarks>
public abstract class Game
{
    /// <summary>Moves the game forward by one simulation step. Put all the rules and movement here.</summary>
    /// <remarks>
    /// Runs a fixed number of times per second of game time, however fast the display is. It can run several times, or
    /// not at all, between two pictures. It does not run while the window is minimized.
    /// </remarks>
    /// <param name="time">Which step this is and how long it lasts.</param>
    protected internal abstract void Update(StepTime time);

    /// <summary>Draws one picture. Do not change the state of the game here.</summary>
    /// <param name="frame">The picture to draw on. <see cref="Frame.Blend"/> helps make movement smooth.</param>
    protected internal abstract void Draw(Frame frame);
}
