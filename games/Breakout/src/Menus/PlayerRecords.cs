using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;
using Shvlchck.Menus;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>The player's settings and high scores, which are still there after a restart.</summary>
internal sealed class PlayerRecords
{
    private readonly SafePlayerFiles files;
    private readonly HighScoreTable highScores;

    /// <param name="files">Where the settings and high scores are.</param>
    /// <param name="newPlayerSettings">The settings of someone who never changed them.</param>
    /// <param name="mostScores">How many high scores to keep.</param>
    public PlayerRecords(SafePlayerFiles files, PlayerSettings newPlayerSettings, int mostScores)
    {
        this.files = files;
        Settings = new SettingsKeeper(files, newPlayerSettings);
        highScores = new HighScoreTable(files.Read(HighScoresFile.FileName, HighScoresFile.Format)?.Scores ?? [], mostScores);
    }

    public SettingsKeeper Settings { get; }

    public IReadOnlyList<HighScore> HighScores => highScores.Scores;

    /// <summary>The last thing that went wrong.</summary>
    public PlayerFileProblem Problem => files.Problem;

    /// <summary>Adds a game that ended, and saves the list if it is one of the best.</summary>
    /// <returns>Its place, where 0 is the best, or null when it is not in the list.</returns>
    public int? AddScore(int score, int level)
    {
        int? place = highScores.Add(new HighScore { Score = score, Level = level });

        if (place is not null)
        {
            files.Write(HighScoresFile.FileName, new HighScoresFile { Scores = [.. highScores.Scores] }, HighScoresFile.Format);
        }

        return place;
    }
}
