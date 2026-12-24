namespace Shvlchck.Audio;

/// <summary>
/// A number that moves to a new value in small steps, one for each sample. Games change a sound once in each of their own steps,
/// and a sudden jump there would be heard as a click or as a crackle.
/// </summary>
internal struct GlidingValue
{
    /// <summary>A sixtieth of a second, so that changes in every step of most games join without a gap.</summary>
    public const int SamplesPerChange = SoundMixer.SamplesPerSecond / 60;

    private float wanted;
    private float changePerSample;

    public GlidingValue(float value)
    {
        Current = value;
        wanted = value;
    }

    public float Current { get; private set; }

    public void GlideTo(float value)
    {
        wanted = value;
        changePerSample = MathF.Abs(value - Current) / SamplesPerChange;
    }

    public void MoveOn()
    {
        Current += Math.Clamp(wanted - Current, -changePerSample, changePerSample);
    }
}
