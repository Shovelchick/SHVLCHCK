namespace Shvlchck.Music.Rendering;

/// <summary>Remembers the loudest sample of each layer in the last moments of a song.</summary>
/// <remarks>
/// It looks back over three blocks, so that a game that asks sixty times a second misses no short drum. Adding makes no garbage.
/// </remarks>
internal sealed class LoudnessMeter
{
    private const int BlockCount = 3;

    /// <summary>The loudest sample of each layer, for the block that is being filled and the two before it.</summary>
    private readonly float[,] peaks = new float[BlockCount, SongLayers.All.Count];

    private int currentBlock;

    /// <summary>Begins a block, and forgets the oldest one.</summary>
    public void StartBlock()
    {
        currentBlock = (currentBlock + 1) % BlockCount;

        for (int layer = 0; layer < peaks.GetLength(1); layer++)
        {
            peaks[currentBlock, layer] = 0f;
        }
    }

    /// <summary>Adds the next part of the block.</summary>
    /// <param name="layerPeaks">The size of the loudest sample of each layer.</param>
    public void Add(ReadOnlySpan<float> layerPeaks)
    {
        for (int layer = 0; layer < layerPeaks.Length; layer++)
        {
            peaks[currentBlock, layer] = MathF.Max(peaks[currentBlock, layer], layerPeaks[layer]);
        }
    }

    /// <summary>Gets the loudest sample of a layer, from 0 for silent to 1.</summary>
    public float GetLoudness(SongLayer layer)
    {
        float loudest = 0f;

        for (int block = 0; block < BlockCount; block++)
        {
            loudest = MathF.Max(loudest, peaks[block, (int)layer]);
        }

        // One layer alone can be louder than the speakers allow. Only the whole song is kept below that.
        return MathF.Min(loudest, 1f);
    }
}
