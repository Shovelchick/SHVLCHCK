using Shvlchck.Core;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Files;
using Shvlchck.Music.Rendering;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music;

/// <summary>
/// A song that was made with the Soundtrack Editor. It sounds exactly as it does there. A <see cref="SongPlayer"/> plays it.
/// </summary>
/// <remarks>
/// To add one to a game, copy its project file into the data folder, and give it a name such as "songs/castle.song". Nothing in
/// the file needs to be changed. A data file that names a song has <c>FileExtension = ".song"</c> in the
/// <see cref="DataValueAttribute"/> of that value.
/// </remarks>
public sealed class Song
{
    /// <summary>The ending of song files in a game's data.</summary>
    internal const string FileExtension = ".song";

    /// <summary>The ending that the Soundtrack Editor gives its project files, in lowercase.</summary>
    internal const string EditorFileExtension = ".shvlchck_sndtrk_project";

    private readonly SongProject project;
    private readonly Arrangement arrangement;

    private Song(string name, SongProject project, Arrangement arrangement)
    {
        Name = name;
        this.project = project;
        this.arrangement = arrangement;
    }

    /// <summary>Gets the name of the song's file, as it was given to <see cref="Load"/>.</summary>
    public string Name { get; }

    /// <summary>Reads a project file of the Soundtrack Editor from the game's data.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="name">The file's path from the data folder, such as "songs/castle.song".</param>
    /// <returns>The song.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is missing, was saved by another version of the editor, has mistakes or has another ending than
    /// ".song". The message lists all mistakes.
    /// </exception>
    public static Song Load(GameData data, string name)
    {
        ArgumentNullException.ThrowIfNull(data);
        ArgumentNullException.ThrowIfNull(name);

        if (!name.EndsWith(FileExtension, StringComparison.Ordinal))
        {
            // The check command finds the mistakes in songs only by this ending.
            throw new ShvlchckException(
                MusicErrorCodes.WrongEnding,
                $"'{name}' is not the name of a song. Its file must end in {FileExtension}, such as songs/castle{FileExtension}. "
                    + "Rename the file, and then correct its name where the game uses it.");
        }

        return Read(data.ReadBytes(name), name, data.Describe(name));
    }

    /// <summary>Reads the contents of a project file.</summary>
    /// <param name="contents">The bytes of the file.</param>
    /// <param name="name">The name of the song.</param>
    /// <param name="displayName">The name to use in error messages.</param>
    internal static Song Read(byte[] contents, string name, string displayName)
    {
        (SongProject project, Arrangement arrangement) = SongFileReader.Read(contents, displayName);
        return new Song(name, project, arrangement);
    }

    /// <summary>Prepares to turn the song into samples, from its start.</summary>
    internal SongRenderer CreateRenderer()
    {
        return new SongRenderer(project, arrangement);
    }
}
