using System.Reflection;
using Shvlchck.Core.Data;

namespace Shvlchck.Core;

/// <summary>Reads a game's data files. It works the same for a folder and for a pack.</summary>
/// <remarks>
/// A file's name is its path from the data folder, such as "art/ball.png". Names are lowercase, and must match exactly on
/// every system.<br/>
/// It can be used from several threads at once.
/// </remarks>
public sealed class GameData : IDisposable
{
    /// <summary>The build gives the pack this name. See build/Shvlchck.Game.targets.</summary>
    private const string PackResourceName = "game.pack";

    /// <summary>The build puts the path of the data folder in the program under this name.</summary>
    private const string FolderMetadataName = "DataFolder";

    private readonly IDataSource source;
    private readonly DataFileIndex index;

    private GameData(IDataSource source)
    {
        this.source = source;
        index = new DataFileIndex(source.FileNames);
    }

    /// <summary>Gets the names of all data files, in alphabetical order.</summary>
    public IReadOnlyList<string> FileNames => [.. index.Names.Order(StringComparer.Ordinal)];

    /// <summary>Opens the data of a game: the pack inside an exported game, or the data folder next to its project.</summary>
    /// <param name="program">The game's program, such as <c>typeof(MyGame).Assembly</c>.</param>
    /// <returns>The data. Dispose it when the game ends.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the program has no data, the data folder is gone or the pack is damaged.
    /// </exception>
    public static GameData Open(Assembly program)
    {
        ArgumentNullException.ThrowIfNull(program);

        if (program.GetManifestResourceStream(PackResourceName) is Stream pack)
        {
            return new GameData(new PackSource(pack, "the pack inside the program"));
        }

        string? folder = program.GetCustomAttributes<AssemblyMetadataAttribute>()
            .FirstOrDefault(metadata => metadata.Key == FolderMetadataName)?.Value;
        return folder is null
            ? throw new ShvlchckException(
                DataErrorCodes.DataNotFound,
                $"The program '{program.GetName().Name}' does not say where its data is. Put its project in the games "
                    + "folder, or import build/Shvlchck.Game.props and build/Shvlchck.Game.targets the way the games folder does.")
            : OpenFolder(folder);
    }

    /// <summary>Opens a data folder.</summary>
    /// <param name="folder">The path of the folder. Files that are added to it later are not noticed.</param>
    /// <returns>The data.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the folder does not exist.
    /// </exception>
    public static GameData OpenFolder(string folder)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(folder);
        return new GameData(new FolderSource(folder));
    }

    /// <summary>Opens a pack file, which the pack command makes.</summary>
    /// <param name="path">The path of the file.</param>
    /// <returns>The data. The file stays open until you dispose it.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file does not exist, is damaged or is not a pack.
    /// </exception>
    public static GameData OpenPack(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        string fullPath = Path.GetFullPath(path);

        if (!File.Exists(fullPath))
        {
            throw new ShvlchckException(
                DataErrorCodes.DataNotFound, $"There is no pack file '{fullPath}'. Make it with the pack command, or correct the path.");
        }

        return new GameData(new PackSource(File.OpenRead(fullPath), $"'{fullPath}'"));
    }

    /// <summary>Reads <c>game.json</c>.</summary>
    /// <returns>The main facts about the game.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is missing or has mistakes. The message lists all of them.
    /// </exception>
    public GameFile ReadGameFile()
    {
        return Read(GameFile.FileName, GameFile.Format);
    }

    /// <summary>Reads <c>input.json</c>.</summary>
    /// <returns>The game's actions with their keys and buttons, or null when the game has no such file.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file has mistakes. The message lists all of them.
    /// </exception>
    public InputFile? ReadInputFile()
    {
        return index.Names.Contains(InputFile.FileName) ? Read(InputFile.FileName, InputFile.Format) : null;
    }

    /// <summary>Reads and checks a JSON file.</summary>
    /// <typeparam name="T">The type that holds the file's contents.</typeparam>
    /// <param name="name">The file's path from the data folder, such as "levels/first.json".</param>
    /// <param name="format">What the file must look like.</param>
    /// <returns>The contents.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is missing or has mistakes. The message lists all of them.
    /// </exception>
    public T Read<T>(string name, DataFormat<T> format)
        where T : class
    {
        ArgumentNullException.ThrowIfNull(format);
        return format.Read(ReadBytes(name), source.Describe(name), index, DataErrorCodes.MistakeInFile);
    }

    /// <summary>Reads any file, such as a picture.</summary>
    /// <param name="name">The file's path from the data folder, such as "art/ball.png".</param>
    /// <returns>The whole contents of the file.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when there is no file with exactly this name, or when the pack is damaged.
    /// </exception>
    public byte[] ReadBytes(string name)
    {
        ArgumentNullException.ThrowIfNull(name);

        if (index.FindMistake(name) is MissingFile missing)
        {
            throw new ShvlchckException(missing.Code, missing.Message);
        }

        return source.Read(name);
    }

    /// <summary>Says where a file is, for error messages.</summary>
    internal string Describe(string name)
    {
        return source.Describe(name);
    }

    /// <summary>Closes the pack file, if there is one.</summary>
    public void Dispose()
    {
        source.Dispose();
    }
}
