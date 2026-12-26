using Shvlchck.Core;
using Shvlchck.Core.Data;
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
        StateNames = [.. project.States.Select(state => state.Name)];
    }

    /// <summary>
    /// Gets the names of the game states that the song knows, such as "exploration" and "combat". Every song has at least
    /// "exploration", "combat", "low health", "safe", "stealth", "chase", "boss" and "paused". <see cref="SongPlayer.SetState"/>
    /// takes them.
    /// </summary>
    public IReadOnlyList<string> StateNames { get; }

    /// <summary>Gets the name of the song's file, as it was given to <see cref="Load(GameData, string)"/>, or that of a dropped file.</summary>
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

    /// <summary>Reads a project file of the Soundtrack Editor that the player dragged onto the window.</summary>
    /// <remarks>
    /// Its name can have any ending. The file is read anew each time, so a change that was saved in the editor is heard when the
    /// player drags it onto the window again.<br/>
    /// Reading takes a moment, in which the game does not go on. The music does.
    /// </remarks>
    /// <param name="file">The file, from <see cref="InputState.DroppedFiles"/>.</param>
    /// <returns>The song.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file cannot be played. Catch it and tell the player, because anything can be dragged onto a window. The
    /// <see cref="ShvlchckException.Code"/> says why: SHV4004 when it cannot be read, SHV7004 when it is no project of the editor,
    /// SHV7005 and SHV7006 when it is from an older or newer version of the editor, and SHV7001 when it is damaged.
    /// </exception>
    public static Song Load(DroppedFile file)
    {
        ArgumentNullException.ThrowIfNull(file);
        byte[] contents = file.ReadBytes();
        SongFileKind.ThrowIfNotCurrent(contents, file.Path);
        return Read(contents, file.Name, file.Path);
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

    /// <summary>Prepares to play the song's stingers.</summary>
    /// <param name="longestRender">The most samples of each channel that are made at once.</param>
    internal StingerRenderer CreateStingerRenderer(int longestRender)
    {
        return new StingerRenderer(project, arrangement, longestRender);
    }

    /// <summary>Prepares to choose the layers for the states.</summary>
    internal LayerSelection CreateLayerSelection()
    {
        return new LayerSelection(project.Layers);
    }

    /// <summary>Finds a state by its name.</summary>
    /// <exception cref="ShvlchckException">Thrown when the song has no such state. The message lists all of them.</exception>
    internal StateSettings FindState(string stateName)
    {
        // A game may ask for the same state in every step, so this makes no garbage.
        for (int index = 0; index < project.States.Count; index++)
        {
            if (project.States[index].Name == stateName)
            {
                return project.States[index];
            }
        }

        throw new ShvlchckException(MusicErrorCodes.UnknownState, DescribeUnknownState(stateName));
    }

    private string DescribeUnknownState(string stateName)
    {
        string advice = CloseName.Find(stateName, StateNames) is string closeName
            ? $"Did you mean '{closeName}'?"
            : "Use one of its states, or add this one in the Soundtrack Editor.";
        string names = string.Join(", ", StateNames.Select(name => $"'{name}'"));
        return $"The song {Name} has no state named '{stateName}'. {advice} It has these: {names}.";
    }
}
