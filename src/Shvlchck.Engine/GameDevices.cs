using Shvlchck.Audio;
using Shvlchck.Graphics;

namespace Shvlchck.Engine;

/// <summary>What a game can use to be seen and heard. It gets this in <see cref="Game.Load"/>.</summary>
public sealed class GameDevices
{
    internal GameDevices(GraphicsDevice graphics, SoundMixer mixer, GameWindow window)
    {
        Graphics = graphics;
        Mixer = mixer;
        Window = window;
    }

    /// <summary>Gets the graphics card. Make textures and meshes with it while the game loads.</summary>
    public GraphicsDevice Graphics { get; }

    /// <summary>Gets what plays sounds. On a computer without a sound device it works the same, but nothing is heard.</summary>
    public SoundMixer Mixer { get; }

    /// <summary>Gets the window that shows the game.</summary>
    public GameWindow Window { get; }
}
