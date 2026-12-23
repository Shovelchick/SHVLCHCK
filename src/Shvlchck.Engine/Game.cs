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
    /// <summary>Makes the game's textures and meshes. The engine calls this once, before everything else.</summary>
    /// <param name="graphics">The graphics card. Keep what you make with it, and make nothing in <see cref="Draw"/>.</param>
    protected internal virtual void Load(GraphicsDevice graphics)
    {
    }

    /// <summary>Handles a key that the player just pressed. The next <see cref="Update"/> comes after it.</summary>
    /// <remarks>
    /// Holding a key down counts as one press.<br/>
    /// This is a simple stand-in. Input with named actions and gamepads will replace it.
    /// </remarks>
    /// <param name="key">The key.</param>
    protected internal virtual void KeyPressed(Key key)
    {
    }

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
