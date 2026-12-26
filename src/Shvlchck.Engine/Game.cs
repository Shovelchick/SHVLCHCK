using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>
/// The base for every game. Override <see cref="Update"/> and <see cref="Draw"/>, then start the game with
/// <see cref="GameRunner.Run"/>.
/// </summary>
/// <remarks>
/// The engine calls every method on the thread that called <see cref="GameRunner"/>.<br/>
/// Write <c>protected override</c> in front of each method.
/// </remarks>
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
    /// not at all, between two pictures. It does not run while the window is minimized. When the player switches to another
    /// window, <see cref="InputState.WasFocusLost"/> is true in one step, so that the game can pause.
    /// </remarks>
    /// <param name="time">Which step this is and how long it lasts.</param>
    /// <param name="input">What the player does during this step, as the actions from the game's <c>input.json</c>.</param>
    protected internal abstract void Update(StepTime time, InputState input);

    /// <summary>Draws one picture. Do not change the state of the game here.</summary>
    /// <param name="frame">The picture to draw on. <see cref="Frame.Blend"/> helps make movement smooth.</param>
    protected internal abstract void Draw(Frame frame);

    /// <summary>Says what is going on, for someone who cannot see the picture. The run command writes it as JSON.</summary>
    /// <remarks>Do not change the state of the game here. The engine calls this only while the game runs without a window.</remarks>
    /// <param name="state">Add the values to this, such as <c>state.Add("score", score)</c>.</param>
    protected internal virtual void ReportState(GameState state)
    {
    }
}
