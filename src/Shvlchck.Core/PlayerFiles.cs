using Shvlchck.Core.Data;

namespace Shvlchck.Core;

/// <summary>Keeps a player's settings, high scores and saves in the player's own folder.</summary>
/// <remarks>
/// The folder is in <c>%APPDATA%</c> on Windows and in <c>~/Library/Application Support</c> on macOS, in folders named after
/// the publisher and the game's id. It is made when the first file is written.<br/>
/// The names follow the same rules as those of data files.
/// </remarks>
public sealed class PlayerFiles
{
    private const string UnfinishedExtension = ".unfinished";
    private const string UnreadableExtension = ".unreadable";

    /// <summary>The files by name when they are only in memory, or null when they are on the disk.</summary>
    private readonly Dictionary<string, byte[]>? memory;

    private PlayerFiles(string folder)
    {
        Folder = Path.GetFullPath(folder);
    }

    private PlayerFiles()
    {
        Folder = "";
        memory = new Dictionary<string, byte[]>(StringComparer.Ordinal);
    }

    /// <summary>The full path of the folder. It is empty when the files are only in memory.</summary>
    internal string Folder { get; }

    /// <summary>Finds the folder for a game. A game gets the result in its <c>GameStart</c>.</summary>
    /// <param name="game">The game, which <see cref="GameData.ReadGameFile"/> gives.</param>
    /// <returns>The player's files for that game.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the system does not say where the player's folder is.
    /// </exception>
    internal static PlayerFiles ForGame(GameFile game)
    {
        ArgumentNullException.ThrowIfNull(game);
        string systemFolder = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

        if (systemFolder.Length == 0)
        {
            throw new ShvlchckException(
                DataErrorCodes.PlayerFileFailed,
                "The system does not say where programs keep a player's files. Start the game from a normal user account.");
        }

        return InFolder(Path.Combine(systemFolder, game.Publisher, game.Id));
    }

    /// <summary>Starts without files, and forgets new ones at the end. This is what most tests need.</summary>
    /// <remarks>
    /// Two games in the same test can share them, to find out whether the second one still knows what the first one kept.
    /// </remarks>
    /// <returns>Files that are only in memory.</returns>
    public static PlayerFiles InMemory()
    {
        return new PlayerFiles();
    }

    /// <summary>Uses a folder of your choice. This is for tests of damaged files. Others can use <see cref="InMemory"/>.</summary>
    /// <param name="folder">The path of the folder, which does not have to exist yet.</param>
    /// <returns>The files in that folder.</returns>
    public static PlayerFiles InFolder(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        return new PlayerFiles(folder);
    }

    /// <summary>Reads a file.</summary>
    /// <typeparam name="T">The type that holds the file's contents.</typeparam>
    /// <param name="name">The file's name, such as "settings.json" or "saves/first.json".</param>
    /// <param name="format">What the file must look like.</param>
    /// <returns>The contents, or null when the file does not exist yet.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is damaged, was made by another version of the game or cannot be opened.
    /// </exception>
    public T? Read<T>(string name, DataFormat<T> format)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(format);
        string path = GetPath(name);

        if (memory is not null)
        {
            return memory.TryGetValue(name, out byte[]? contents)
                ? format.Read(contents, name, otherFiles: null, DataErrorCodes.PlayerFileFailed)
                : null;
        }

        try
        {
            return File.Exists(path)
                ? format.Read(File.ReadAllBytes(path), path, otherFiles: null, DataErrorCodes.PlayerFileFailed)
                : null;
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                DataErrorCodes.PlayerFileFailed,
                $"Could not read '{path}'. {exception.Message} Close other programs that use it, then try again.",
                exception);
        }
    }

    /// <summary>Writes a file, and replaces the one that was there.</summary>
    /// <remarks>
    /// If the game or the computer stops in the middle, the old file is still there and complete.<br/>
    /// If the old file cannot be read, it is kept next to the new one, with ".unreadable" after its name.
    /// </remarks>
    /// <typeparam name="T">The type that holds the file's contents.</typeparam>
    /// <param name="name">The file's name, such as "settings.json" or "saves/first.json".</param>
    /// <param name="contents">What to write.</param>
    /// <param name="format">What the file must look like.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the contents break a rule of the format, or when the file cannot be written.
    /// </exception>
    public void Write<T>(string name, T contents, DataFormat<T> format)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(contents);
        ArgumentNullException.ThrowIfNull(format);
        string path = GetPath(name);
        byte[] bytes = format.Write(contents);

        // Refuses contents that could not be read back, before anything on the disk changes.
        format.Read(bytes, $"The new contents of {name}", otherFiles: null, DataErrorCodes.PlayerFileFailed);

        if (memory is not null)
        {
            memory[name] = bytes;
            return;
        }

        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            KeepUnreadableFile(path, format);
            ReplaceFile(path, bytes);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            throw new ShvlchckException(
                DataErrorCodes.PlayerFileFailed,
                $"Could not write '{path}'. {exception.Message} Check that the disk is not full and that no other program uses the "
                    + "file, then try again.",
                exception);
        }
    }

    /// <summary>Writes next to the old file first. Taking the old file's place is one step that cannot stop halfway.</summary>
    private static void ReplaceFile(string path, byte[] contents)
    {
        string unfinishedPath = path + UnfinishedExtension;

        using (FileStream file = new(unfinishedPath, FileMode.Create, FileAccess.Write, FileShare.None))
        {
            file.Write(contents);
            // Without this, the system could rename the file before its contents are on the disk.
            file.Flush(flushToDisk: true);
        }

        File.Move(unfinishedPath, path, overwrite: true);
    }

    /// <summary>Moves a file aside when it is damaged or from another version, because it may be the player's only save.</summary>
    private static void KeepUnreadableFile<T>(string path, DataFormat<T> format)
        where T : class
    {
        if (!File.Exists(path)
            || DataFileChecker.Check(File.ReadAllBytes(path), path, format.Shape, otherFiles: null).Count == 0)
        {
            return;
        }

        string keptPath = path + UnreadableExtension;

        for (int number = 2; File.Exists(keptPath); number++)
        {
            keptPath = $"{path}{UnreadableExtension}-{number}";
        }

        File.Move(path, keptPath);
    }

    private string GetPath(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        return DataNames.FindMistake(name) is string mistake
            ? throw new ShvlchckException(DataErrorCodes.NameNotAllowed, mistake)
            : Path.Combine(Folder, name.Replace('/', Path.DirectorySeparatorChar));
    }
}
