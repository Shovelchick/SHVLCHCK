using Shvlchck.Core;

namespace Shvlchck.Games.SpaceRocks;

/// <summary>The player's best score, which is still there after a restart.</summary>
internal sealed class BestScore
{
    private readonly PlayerFiles files;

    public BestScore(PlayerFiles files)
    {
        this.files = files;

        try
        {
            Points = files.Read(BestScoreFile.FileName, BestScoreFile.Format)?.Points ?? 0;
        }
        catch (ShvlchckException exception)
        {
            // A damaged file must not keep the player from playing.
            Console.Error.WriteLine($"Warning: {exception.Message}");
        }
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

        try
        {
            files.Write(BestScoreFile.FileName, new BestScoreFile { Points = points }, BestScoreFile.Format);
        }
        catch (ShvlchckException exception)
        {
            Console.Error.WriteLine($"Warning: {exception.Message}");
        }
    }
}
