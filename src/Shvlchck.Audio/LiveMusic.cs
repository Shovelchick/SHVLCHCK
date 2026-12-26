namespace Shvlchck.Audio;

/// <summary>
/// Music that is made while it plays, instead of being read from a WAV file. <see cref="SoundMixer.PlayMusic(LiveMusic, float)"/>
/// plays it.
/// </summary>
/// <remarks>
/// The engine's own libraries make such music. A <c>SongPlayer</c> of <c>Shvlchck.Music</c> plays a song of the Soundtrack
/// Editor.<br/>
/// It remembers its place. When it is stopped and then played again, it goes on from there.
/// </remarks>
public abstract class LiveMusic
{
    /// <param name="name">The name of the file that it comes from. Tests and error messages show it.</param>
    internal LiveMusic(string name)
    {
        Name = name;
    }

    /// <summary>Gets the name of the file that it comes from, such as "songs/castle.song".</summary>
    public string Name { get; }

    /// <summary>Whether some of it was played already.</summary>
    internal bool HasStarted { get; private set; }

    /// <summary>The next left and right samples in turns, from -1 to 1. There is always at least one of each.</summary>
    /// <remarks>
    /// The mixer calls this and <see cref="MoveOn"/> while it holds its lock, on the thread of the sound device, so neither may
    /// make garbage or wait for anything.
    /// </remarks>
    internal abstract ReadOnlySpan<float> NextSamples { get; }

    /// <summary>Says that samples were played, so that they are not given again.</summary>
    /// <param name="samplesPerChannel">How many, at most as many as there are in <see cref="NextSamples"/>.</param>
    internal void MoveOn(int samplesPerChannel)
    {
        HasStarted = true;
        Skip(samplesPerChannel);
    }

    /// <summary>Goes on to the samples after these.</summary>
    private protected abstract void Skip(int samplesPerChannel);
}
