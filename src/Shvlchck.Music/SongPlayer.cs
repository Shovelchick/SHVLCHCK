using Shvlchck.Audio;
using Shvlchck.Core;
using Shvlchck.Music.Rendering;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music;

/// <summary>
/// Plays a song while it makes the sound, changes it to fit the game, and tells where the song is. Give it to
/// <see cref="SoundMixer.PlayMusic(LiveMusic, float)"/>.
/// </summary>
/// <remarks>
/// It plays the intro once, and then the sections A, B, A and C again and again, until <see cref="End"/> or <see cref="GoTo"/> is
/// called. A change waits for the next beat or bar, so that it fits to the music. A new change of the same kind takes the place of
/// one that still waits. When the music is stopped, it keeps its place, and nothing that waits happens before it plays
/// again.<br/>
/// Everything is counted in the sound that was made, and not with a clock, so it always fits to what is heard. In a window it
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
    /// Held only to change or copy a few values, because the game uses them while the sound device makes the next samples. It
    /// guards everything that is not only used to make samples.
    /// </summary>
    private readonly Lock statusAccess = new();

    private readonly SongRenderer renderer;
    private readonly StingerRenderer stingers;
    private readonly LayerSelection layers;
    private readonly LoudnessMeter meter = new();
    private readonly float[] slice = new float[LongestSlice * SoundMixer.ChannelCount];
    private readonly float[] slicePeaks = new float[SongLayers.All.Count];

    /// <summary>What is left of the slice, in samples of both sides together.</summary>
    private int nextInSlice;
    private int endOfSlice;

    /// <summary>How many samples of each side the current block has already.</summary>
    private int placeInBlock;

    /// <summary>What is heard now.</summary>
    private SongPosition position;
    private bool hasEnded;
    private StateSettings? state;
    private SongStinger? stinger;

    /// <summary>What waits for the next beat or bar.</summary>
    private SongSection? nextSection;
    private StateSettings? nextState;
    private SongStinger? nextStinger;
    private int nextStingerVersion;

    /// <summary>Prepares a song to be played from its beginning.</summary>
    /// <remarks>This takes a moment and some memory, so do it while the game loads.</remarks>
    /// <param name="song">The song. Several players can play the same one.</param>
    /// <param name="state">
    /// The state of the game to start in, which is one of <see cref="Song.StateNames"/>. Without one, all layers are heard until
    /// <see cref="SetState"/> is called.
    /// </param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the song has no such state. The message lists all of them.
    /// </exception>
    public SongPlayer(Song song, string? state = null)
        : base(GetName(song))
    {
        Song = song;
        renderer = song.CreateRenderer();
        renderer.BeatStarted = StartWhatWaits;
        stingers = song.CreateStingerRenderer(LongestSlice);
        layers = song.CreateLayerSelection();

        if (state is not null)
        {
            EnterState(song.FindState(state), isFirst: true);
        }

        RenderSlice();
    }

    /// <summary>Gets the song that it plays.</summary>
    public Song Song { get; }

    /// <summary>Gets the section, bar and beat that play now. After the end it stays at the last beat of the outro.</summary>
    public SongPosition Position => Read(ref position);

    /// <summary>Gets whether the song has ended after its outro. Its echo and stingers can still be heard.</summary>
    /// <remarks>To play it again, call <see cref="GoTo"/> with <see cref="SongSection.Intro"/>, or create another player.</remarks>
    public bool HasEnded => Read(ref hasEnded);

    /// <summary>Gets the name of the state that is heard now, or null when it was never set.</summary>
    public string? State => Read(ref state)?.Name;

    /// <summary>Gets the name of the state that waits for the next bar, or null.</summary>
    public string? NextState => Read(ref nextState)?.Name;

    /// <summary>
    /// Gets the section that waits for the next bar, or null. It is only about <see cref="GoTo"/> and <see cref="End"/>, and not
    /// about the sections that follow by themselves.
    /// </summary>
    public SongSection? NextSection => Read(ref nextSection);

    /// <summary>Gets the stinger that plays now, or null. Its echo can be heard for longer.</summary>
    public SongStinger? Stinger => Read(ref stinger);

    /// <summary>Gets the stinger that waits for the next beat, or null.</summary>
    public SongStinger? NextStinger => Read(ref nextStinger);

    internal override ReadOnlySpan<float> NextSamples => slice.AsSpan(nextInSlice..endOfSlice);

    /// <summary>
    /// Changes which layers are heard and how muffled the song is, to fit to what happens in the game. It happens at the start of
    /// the next bar. Layers fade in and out in a quarter of a second, and their tunes go on while they are silent.
    /// </summary>
    /// <remarks>
    /// What each state sounds like is set in the Soundtrack Editor. A game can call this in every step. Asking for the state that is
    /// heard already changes nothing, and takes back another one that still waits.
    /// </remarks>
    /// <param name="stateName">The name of the state, which is one of <see cref="Song.StateNames"/>.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the song has no such state. The message lists all of them.
    /// </exception>
    public void SetState(string stateName)
    {
        ArgumentNullException.ThrowIfNull(stateName);
        StateSettings requested = Song.FindState(stateName);

        lock (statusAccess)
        {
            nextState = requested == state ? null : requested;
        }
    }

    /// <summary>
    /// Goes to the start of a section, such as <see cref="SongSection.Break"/>. It happens at the start of the next bar. After the
    /// end it happens at once and plays the song again from there.
    /// </summary>
    /// <remarks>
    /// After the intro and the break the song goes on with section A, and after the outro it ends. The other sections go on as they
    /// always do. A stinger that plays goes on.
    /// </remarks>
    /// <param name="section">The section.</param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when there is no such section.
    /// </exception>
    public void GoTo(SongSection section)
    {
        if (section is < SongSection.Intro or > SongSection.Break)
        {
            throw new ArgumentOutOfRangeException(nameof(section), section, "There is no such section.");
        }

        lock (statusAccess)
        {
            nextSection = section;
        }
    }

    /// <summary>
    /// Plays the outro at the start of the next bar, and then ends the song. <see cref="HasEnded"/> tells when. When the song has
    /// ended already, it stays so.
    /// </summary>
    public void End()
    {
        lock (statusAccess)
        {
            nextSection = hasEnded ? null : SongSection.Outro;
        }
    }

    /// <summary>
    /// Plays a short tune over the song, for example when the player finds something. It starts with the next beat, in the key and
    /// with the chord that the song plays then. The song is quieter until it is over. After the end of the song it starts at once.
    /// </summary>
    /// <remarks>
    /// Most stingers have three versions, and none is heard twice in a row. A stinger that still plays fades out when the next one
    /// starts.
    /// </remarks>
    /// <param name="stinger">The stinger.</param>
    /// <param name="random">
    /// The random numbers of the game, which choose the version. Every call takes one number, or none when the stinger has only one
    /// version, so the numbers after it are the same in every run.
    /// </param>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when there is no such stinger.
    /// </exception>
    public void PlayStinger(SongStinger stinger, RandomNumbers random)
    {
        ArgumentNullException.ThrowIfNull(random);

        if (stinger is < SongStinger.Victory or > SongStinger.Reinforcements)
        {
            throw new ArgumentOutOfRangeException(nameof(stinger), stinger, "There is no such stinger.");
        }

        lock (statusAccess)
        {
            PlayStinger(stinger, stingers.ChooseVersion(stinger, random));
        }
    }

    /// <summary>Plays a certain version of a stinger with the next beat.</summary>
    /// <param name="stinger">The stinger.</param>
    /// <param name="version">The version, from 0.</param>
    internal void PlayStinger(SongStinger stinger, int version)
    {
        lock (statusAccess)
        {
            nextStinger = stinger;
            nextStingerVersion = version;
        }
    }

    /// <summary>Gets how loud a layer is now, for example to draw a bar for it.</summary>
    /// <remarks>
    /// It is the loudest sample of the last two or three hundredths of a second, with the layer's volume in the song, but without
    /// echo and reverb. It gets silent when the state leaves the layer out. The volume of the mixer and stingers do not change it.
    /// </remarks>
    /// <param name="layer">The layer.</param>
    /// <returns>The loudness from 0 for silent to 1. Most layers stay far below 1.</returns>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when there is no such layer.
    /// </exception>
    public float GetLoudness(SongLayer layer)
    {
        if (!layer.Exists())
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

    private T Read<T>(ref T value)
    {
        lock (statusAccess)
        {
            return value;
        }
    }

    /// <summary>Makes the next samples. A slice never contains the start of a beat in its middle, so all of it has one position.</summary>
    private void RenderSlice()
    {
        PrepareSlice();
        int length = Math.Min(
            Math.Min(BlockLength - placeInBlock, LongestSlice),
            renderer.CountSamplesToNextBeat());

        nextInSlice = 0;
        endOfSlice = length * SoundMixer.ChannelCount;
        Span<float> samples = slice.AsSpan(0, endOfSlice);
        renderer.Render(samples, slicePeaks);
        stingers.AddTo(samples);
        MeasureSlice();
        placeInBlock = (placeInBlock + length) % BlockLength;
    }

    /// <summary>Starts everything that begins with the next sample. The game sees all of it at the same moment.</summary>
    private void PrepareSlice()
    {
        lock (statusAccess)
        {
            renderer.PlayWhatIsDue();

            if (renderer.HasEnded)
            {
                // There are no more beats to wait for.
                StartWhatWaits();
            }

            UpdateStatus();
        }
    }

    private void MeasureSlice()
    {
        lock (statusAccess)
        {
            // Rounding can let a beat begin a sample early, which is then in the slice already.
            UpdateStatus();

            if (placeInBlock == 0)
            {
                meter.StartBlock();
            }

            meter.Add(slicePeaks);
        }
    }

    private void UpdateStatus()
    {
        position = renderer.Position;
        hasEnded = renderer.HasEnded;
        stinger = stingers.Current;
    }

    /// <summary>Called at the start of each beat. The order is the editor's: a stinger gets the chord of the new section.</summary>
    private void StartWhatWaits()
    {
        lock (statusAccess)
        {
            if (renderer.HasEnded || renderer.Position.Beat == 1)
            {
                StartNextSection();
                EnterNextState();
            }

            StartNextStinger();
        }
    }

    private void StartNextSection()
    {
        if (nextSection is SongSection section)
        {
            nextSection = null;
            renderer.GoTo(section);
        }
    }

    private void EnterNextState()
    {
        if (nextState is not null)
        {
            EnterState(nextState, isFirst: false);
            nextState = null;
        }
    }

    private void StartNextStinger()
    {
        if (nextStinger is SongStinger waiting)
        {
            nextStinger = null;
            stingers.Play(waiting, nextStingerVersion, renderer.Chord);
        }
    }

    private void EnterState(StateSettings newState, bool isFirst)
    {
        state = newState;
        layers.Choose(newState, isFirst);

        // A foreach over this list would make garbage.
        for (int index = 0; index < SongLayers.All.Count; index++)
        {
            SongLayer layer = SongLayers.All[index];
            renderer.SetLayer(layer, layers.IsHeard(layer), atOnce: isFirst);
        }

        renderer.SetCutoff(newState.Cutoff, atOnce: isFirst);
    }
}
