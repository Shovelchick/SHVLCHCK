using Shvlchck.Core;
using Shvlchck.Games.Breakout.Files;

namespace Shvlchck.Games.Breakout.Menus;

/// <summary>What went wrong with the player's files. The game goes on anyway.</summary>
internal enum PlayerFileProblem
{
    None,

    /// <summary>A file is damaged. It stays on the disk under another name when a new one is saved.</summary>
    Unreadable,

    NotSaved,
}

/// <summary>The player's settings and high scores, which are still there after a restart.</summary>
internal sealed class PlayerRecords
{
    private readonly PlayerFiles? files;
    private readonly TextWriter warnings;
    private readonly HighScoreTable highScores;
    private SettingsFile savedSettings;

    /// <param name="files">The player's files, or null to forget everything at the end.</param>
    /// <param name="newPlayerSettings">The settings of someone who never changed them.</param>
    /// <param name="mostScores">How many high scores to keep.</param>
    /// <param name="warnings">Gets the details when a file cannot be read or saved.</param>
    public PlayerRecords(PlayerFiles? files, SettingsFile newPlayerSettings, int mostScores, TextWriter warnings)
    {
        this.files = files;
        this.warnings = warnings;
        savedSettings = Read(SettingsFile.FileName, SettingsFile.Format) ?? newPlayerSettings;
        Settings = savedSettings;
        highScores = new HighScoreTable(Read(HighScoresFile.FileName, HighScoresFile.Format)?.Scores ?? [], mostScores);
    }

    /// <summary>The settings. A change counts at once, and <see cref="SaveSettings"/> keeps it.</summary>
    public SettingsFile Settings { get; set; }

    public IReadOnlyList<HighScore> HighScores => highScores.Scores;

    /// <summary>The last thing that went wrong.</summary>
    public PlayerFileProblem Problem { get; private set; }

    /// <summary>Writes the settings to the disk if they changed.</summary>
    public void SaveSettings()
    {
        if (Settings != savedSettings)
        {
            // Also after a failure, so that the game does not try again in every step.
            savedSettings = Settings;
            Write(SettingsFile.FileName, Settings, SettingsFile.Format);
        }
    }

    /// <summary>Adds a game that ended, and saves the list if it is one of the best.</summary>
    /// <returns>Its place, where 0 is the best, or null when it is not in the list.</returns>
    public int? AddScore(int score, int level)
    {
        int? place = highScores.Add(new HighScore { Score = score, Level = level });

        if (place is not null)
        {
            Write(HighScoresFile.FileName, new HighScoresFile { Scores = [.. highScores.Scores] }, HighScoresFile.Format);
        }

        return place;
    }

    private T? Read<T>(string name, DataFormat<T> format)
        where T : class
    {
        try
        {
            return files?.Read(name, format);
        }
        catch (ShvlchckException exception)
        {
            Report(PlayerFileProblem.Unreadable, exception);
            return null;
        }
    }

    private void Write<T>(string name, T contents, DataFormat<T> format)
        where T : class
    {
        try
        {
            files?.Write(name, contents, format);
        }
        catch (ShvlchckException exception)
        {
            Report(PlayerFileProblem.NotSaved, exception);
        }
    }

    private void Report(PlayerFileProblem problem, ShvlchckException exception)
    {
        Problem = problem;
        warnings.WriteLine($"Warning: {exception.Message}");
    }
}
