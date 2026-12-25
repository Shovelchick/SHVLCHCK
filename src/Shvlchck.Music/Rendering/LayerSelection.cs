using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Rendering;

/// <summary>Knows which layers are heard, and chooses them for a state of the game.</summary>
/// <param name="thresholds">The intensity from which each layer is heard.</param>
internal sealed class LayerSelection(LayerThresholds thresholds)
{
    /// <summary>A song that is in no state plays everything.</summary>
    private readonly bool[] isHeard = [.. SongLayers.All.Select(_ => true)];

    public bool IsHeard(SongLayer layer)
    {
        return isHeard[(int)layer];
    }

    /// <summary>Chooses the layers of a state.</summary>
    /// <param name="state">The state.</param>
    /// <param name="isFirst">
    /// Whether the song starts in this state. Otherwise a layer that is heard stays a little longer, so that it does not come and
    /// go all the time when the intensity is close to its threshold.
    /// </param>
    public void Choose(StateSettings state, bool isFirst)
    {
        for (int index = 0; index < isHeard.Length; index++)
        {
            SongLayer layer = (SongLayer)index;
            float threshold = thresholds.Get(layer) - (isHeard[index] && !isFirst ? thresholds.Hysteresis : 0f);
            isHeard[index] = !state.Muted.Contains(layer) && state.Intensity >= threshold;
        }
    }
}
