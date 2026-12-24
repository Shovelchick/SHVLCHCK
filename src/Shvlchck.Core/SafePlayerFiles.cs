namespace Shvlchck.Core;

/// <summary>What went wrong with a player's files. The game goes on anyway.</summary>
public enum PlayerFileProblem
{
    /// <summary>Nothing went wrong.</summary>
    None,

    /// <summary>
    /// A file is damaged or from another version. The game goes on as if there was none. The file is kept under another name when
    /// a new one is written.
    /// </summary>
    Unreadable,

    /// <summary>A file could not be written, such as when the disk is full. What it should keep is gone after a restart.</summary>
    NotSaved,
}

/// <summary>Reads and writes a player's files in a way that never stops the game.</summary>
/// <remarks>
/// When a file is damaged or the disk is full, <see cref="PlayerFiles"/> throws an error. This writes a warning instead, and
/// remembers the <see cref="Problem"/>, so that the game can tell the player.
/// </remarks>
public sealed class SafePlayerFiles
{
    private readonly PlayerFiles files;
    private readonly TextWriter warnings;

    /// <summary>Wraps a player's files.</summary>
    /// <param name="files">The files, which a game gets in its <c>GameStart</c>.</param>
    /// <param name="warnings">Gets the details when something goes wrong. Without it, the console does.</param>
    public SafePlayerFiles(PlayerFiles files, TextWriter? warnings = null)
    {
        ArgumentNullException.ThrowIfNull(files);
        this.files = files;
        this.warnings = warnings ?? Console.Error;
    }

    /// <summary>Gets the last thing that went wrong.</summary>
    public PlayerFileProblem Problem { get; private set; }

    /// <summary>Reads a file.</summary>
    /// <typeparam name="T">The type that holds the file's contents.</typeparam>
    /// <param name="name">The file's name, such as "settings.json" or "saves/first.json".</param>
    /// <param name="format">What the file must look like.</param>
    /// <returns>The contents, or null when the file does not exist yet or cannot be read.</returns>
    public T? Read<T>(string name, DataFormat<T> format)
        where T : class
    {
        try
        {
            return files.Read(name, format);
        }
        catch (ShvlchckException exception)
        {
            Report(PlayerFileProblem.Unreadable, exception);
            return null;
        }
    }

    /// <summary>Writes a file, and replaces the one that was there.</summary>
    /// <typeparam name="T">The type that holds the file's contents.</typeparam>
    /// <param name="name">The file's name, such as "settings.json" or "saves/first.json".</param>
    /// <param name="contents">What to write.</param>
    /// <param name="format">What the file must look like.</param>
    /// <returns>Whether it was written.</returns>
    public bool Write<T>(string name, T contents, DataFormat<T> format)
        where T : class
    {
        try
        {
            files.Write(name, contents, format);
            return true;
        }
        catch (ShvlchckException exception)
        {
            Report(PlayerFileProblem.NotSaved, exception);
            return false;
        }
    }

    private void Report(PlayerFileProblem problem, ShvlchckException exception)
    {
        Problem = problem;
        warnings.WriteLine($"Warning: {exception.Message}");
    }
}
