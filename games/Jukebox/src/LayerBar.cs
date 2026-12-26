using Shvlchck.Music;

namespace Shvlchck.Games.Jukebox;

/// <summary>The bar of one layer. It jumps up with a loud sound and then falls slowly, so that the eye can follow it.</summary>
internal sealed class LayerBar(SongLayer layer, BarsLook look)
{
    /// <summary>How many decibels a sound has less when its samples are a tenth as large.</summary>
    private const float DecibelsPerTenth = 20f;

    public SongLayer Layer { get; } = layer;

    /// <summary>How much of the bar is filled, from 0 to 1.</summary>
    public float Level { get; private set; }

    /// <summary>What it was before the last step, for smooth drawing.</summary>
    public float PreviousLevel { get; private set; }

    /// <param name="loudness">How loud the layer is now, from 0 to 1.</param>
    /// <param name="seconds">How long the step is.</param>
    public void Step(float loudness, float seconds)
    {
        PreviousLevel = Level;
        float fallen = Level - (seconds / look.SecondsToFall);
        Level = MathF.Max(ToLevel(loudness), MathF.Max(fallen, 0f));
    }

    /// <summary>Ears hear loudness in decibels. Without them, most bars would hardly move.</summary>
    private float ToLevel(float loudness)
    {
        float decibels = DecibelsPerTenth * MathF.Log10(loudness);
        return Math.Clamp(1f - (decibels / look.QuietestDecibels), 0f, 1f);
    }
}
