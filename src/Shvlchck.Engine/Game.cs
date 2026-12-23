using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>
/// The base for every game. Override <see cref="Update"/> and <see cref="Draw"/>, then start the game with
/// <see cref="GameRunner"/>.
/// </summary>
/// <remarks>The engine calls every method on the thread that called <see cref="GameRunner"/>.</remarks>
public abstract class Game
{
    /// <summary>Makes the game's textures and meshes, and reads its sounds. The engine calls this once, before everything else.</summary>
    /// <param name="devices">
    /// The graphics card, the sound and the window. Keep what you need of it, and make nothing in <see cref="Draw"/>.
    /// </param>
    protected internal virtual void Load(GameDevices devices)
    {
    }

    /// <summary>Moves the game forward by one simulation step. Put all the rules and movement here.</summary>
    /// <remarks>
    /// Runs a fixed number of times per second of game time, however fast the display is. It can run several times, or
    /// not at all, between two pictures. It does not run while the window is minimized.
    /// </remarks>
    /// <param name="time">Which step this is and how long it lasts.</param>
    /// <param name="input">What the player does during this step, as the actions from the game's <c>input.json</c>.</param>
    protected internal abstract void Update(StepTime time, InputState input);

    /// <summary>Draws one picture. Do not change the state of the game here.</summary>
    /// <param name="frame">The picture to draw on. <see cref="Frame.Blend"/> helps make movement smooth.</param>
    protected internal abstract void Draw(Frame frame);
}
