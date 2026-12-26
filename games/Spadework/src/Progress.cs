using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;

namespace Shvlchck.Games.Spadework;

/// <summary>Which levels the player has finished, and the best of each, which is still there after a restart.</summary>
/// <remarks>A level is known by the name of its file, so its name on the screen and its place in the order can change.</remarks>
internal sealed class Progress
{
    private readonly SafePlayerFiles files;
    private readonly Dictionary<string, FinishedLevel> levels;

    public Progress(SafePlayerFiles files)
    {
        this.files = files;
        levels = new Dictionary<string, FinishedLevel>(
            files.Read(ProgressFile.FileName, ProgressFile.Format)?.Levels ?? new Dictionary<string, FinishedLevel>(),
            StringComparer.Ordinal);
    }

    /// <summary>Gives the best of a level, or null when it was never finished.</summary>
    /// <param name="levelFileName">The level's file, such as <c>levels/meadow.json</c>.</param>
    public FinishedLevel? Find(string levelFileName)
    {
        return levels.GetValueOrDefault(levelFileName);
    }

    /// <summary>Keeps that a level was finished, with its seeds and golden egg if they are more than before.</summary>
    public void Record(string levelFileName, int seedCount, bool hasGoldenEgg)
    {
        FinishedLevel? before = Find(levelFileName);
        FinishedLevel best = new()
        {
            MostSeeds = Math.Max(seedCount, before?.MostSeeds ?? 0),
            HasGoldenEgg = hasGoldenEgg || (before?.HasGoldenEgg ?? false),
        };

        if (best != before)
        {
            levels[levelFileName] = best;
            files.Write(ProgressFile.FileName, new ProgressFile { Levels = levels }, ProgressFile.Format);
        }
    }
}
