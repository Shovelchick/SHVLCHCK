using Shvlchck.Audio;
using Shvlchck.Music.Rendering;

namespace Shvlchck.Music;

/// <summary>
/// Plays a song while it makes the sound, and tells where the song is. Give it to
/// <see cref="SoundMixer.PlayMusic(LiveMusic, float)"/>.
/// </summary>
/// <remarks>
/// It plays the intro once, and then the sections A, B, A and C again and again. When the music is stopped, it keeps its place. To
/// start from the beginning, create another player.<br/>
/// The place is counted in the sound that was made, and not with a clock, so it always fits to what is heard. In a window it
/// follows the speakers. So use it for what the player sees, and never for the rules of a game, because two runs with the same
/// input would not be exactly the same. Without a window it moves on by the length of each step.
/// </remarks>
public sealed class SongPlayer : LiveMusic
{
    /// <summary>
    /// How the editor asks for its samples, which this follows exactly: it fills blocks of 512, in slices of at most 256 that
    /// also end at each beat.
    /// </summary>
    private const int BlockLength = 512;

    private const int LongestSlice = 256;

    /// <summary>
    /// Held only to change or copy a few numbers, because the game asks for them while the sound device makes the next samples.
    /// </summary>
    private readonly Lock statusAccess = new();

    private readonly SongRenderer renderer;
    private readonly LoudnessMeter meter = new();
    private readonly float[] slice = new float[LongestSlice * SoundMixer.ChannelCount];
    private readonly float[] slicePeaks = new float[SongLayers.All.Count];

    /// <summary>What is left of the slice, in samples of both sides together.</summary>
    private int nextInSlice;
    private int endOfSlice;

    /// <summary>How many samples of each side the current block has already.</summary>
    private int placeInBlock;

    private SongPosition position;

    /// <summary>Prepares a song to be played from its beginning.</summary>
    /// <remarks>This takes a moment and some memory, so do it while the game loads.</remarks>
    /// <param name="song">The song. Several players can play the same one.</param>
    public SongPlayer(Song song)
        : base(GetName(song))
    {
        Song = song;
        renderer = song.CreateRenderer();
        RenderSlice();
    }

    /// <summary>Gets the song that it plays.</summary>
    public Song Song { get; }

    /// <summary>Gets the section, bar and beat that play now.</summary>
    public SongPosition Position
    {
        get
        {
            lock (statusAccess)
            {
                return position;
            }
        }
    }

    internal override ReadOnlySpan<float> NextSamples => slice.AsSpan(nextInSlice..endOfSlice);

    /// <summary>Gets how loud a layer is now, for example to draw a bar for it.</summary>
    /// <remarks>
    /// It is the loudest sample of the last two or three hundredths of a second, with the layer's volume in the song, but without
    /// echo and reverb. The volume of the mixer does not change it.
    /// </remarks>
    /// <param name="layer">The layer.</param>
    /// <returns>The loudness from 0 for silent to 1. Most layers stay far below 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when there is no such layer.
    /// </exception>
    public float GetLoudness(SongLayer layer)
    {
        if (!Enum.IsDefined(layer))
        {
            throw new ArgumentOutOfRangeException(nameof(layer), layer, "There is no such layer.");
        }

        lock (statusAccess)
        {
            return meter.GetLoudness(layer);
        }
    }

    private protected override void Skip(int samplesPerChannel)
    {
        nextInSlice += samplesPerChannel * SoundMixer.ChannelCount;

        if (nextInSlice == endOfSlice)
        {
            RenderSlice();
        }
    }

    private static string GetName(Song song)
    {
        ArgumentNullException.ThrowIfNull(song);
        return song.Name;
    }

    /// <summary>Makes the next samples. A slice never contains the start of a beat in its middle, so all of it has one position.</summary>
    private void RenderSlice()
    {
        renderer.PlayWhatIsDue();
        int length = Math.Min(
            Math.Min(BlockLength - placeInBlock, LongestSlice),
            renderer.CountSamplesToNextBeat());

        nextInSlice = 0;
        endOfSlice = length * SoundMixer.ChannelCount;
        renderer.Render(slice.AsSpan(0, endOfSlice), slicePeaks);
        UpdateStatus();
        placeInBlock = (placeInBlock + length) % BlockLength;
    }

    private void UpdateStatus()
    {
        lock (statusAccess)
        {
            position = renderer.Position;

            if (placeInBlock == 0)
            {
                meter.StartBlock();
            }

            meter.Add(slicePeaks);
        }
    }
}
