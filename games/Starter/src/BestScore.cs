using Shvlchck.Core;

namespace Shvlchck.Games.Starter;

/// <summary>The player's best score, which is still there after a restart.</summary>
internal sealed class BestScore
{
    private readonly SafePlayerFiles files;

    public BestScore(PlayerFiles files)
    {
        // A damaged file or a full disk must not keep the player from playing.
        this.files = new SafePlayerFiles(files);
        Points = this.files.Read(BestScoreFile.FileName, BestScoreFile.Format)?.Points ?? 0;
    }

    public int Points { get; private set; }

    /// <summary>Keeps the score if it is the best one.</summary>
    public void Offer(int points)
    {
        if (points <= Points)
        {
            return;
        }

        Points = points;
        files.Write(BestScoreFile.FileName, new BestScoreFile { Points = points }, BestScoreFile.Format);
    }
}
