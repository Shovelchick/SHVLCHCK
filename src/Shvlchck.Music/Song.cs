using Shvlchck.Core;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Files;
using Shvlchck.Music.Rendering;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music;

/// <summary>A song that was made with the Soundtrack Editor. It sounds exactly as it does there.</summary>
public sealed class Song
{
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
    /// <param name="name">The file's path from the data folder, such as "music/castle.json".</param>
    /// <returns>The song.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is missing, was saved by another version of the editor or has mistakes. The message lists all of them.
    /// </exception>
    public static Song Load(GameData data, string name)
    {
        ArgumentNullException.ThrowIfNull(data);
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
