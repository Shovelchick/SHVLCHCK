using Shvlchck.Core;
using Shvlchck.Core.Data;
using Shvlchck.Music.Arranging;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Files;

/// <summary>Reads a project of the Soundtrack Editor.</summary>
internal static class SongFileReader
{
    private const int HighestPitch = 127;

    /// <param name="contents">The bytes of the file.</param>
    /// <param name="displayName">The name to use in error messages.</param>
    /// <returns>The project, and the notes as the editor plays them.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is of another version or has mistakes. The message lists all of them.
    /// </exception>
    public static (SongProject Project, Arrangement Arrangement) Read(byte[] contents, string displayName)
    {
        // The oldest projects were zip files, which start with these letters.
        if (contents.AsSpan().StartsWith("PK"u8))
        {
            throw CreateError([new DataProblem(displayName, null, SongFile.AdviceForOlder)]);
        }

        SongFileProject file = SongFile.Format.Read(contents, displayName, otherFiles: null, MusicErrorCodes.MistakeInSong).Project;
        ThrowIfAny(SongFileChecker.Check(file, contents, displayName));

        SongProject project = SongFileCompleter.Complete(file);
        Arrangement arrangement = FindSavedArrangement(file.Snapshot, project, contents, displayName)
            ?? Arranger.Arrange(project.Score, project.Mood, project.Remix);
        ThrowIfOutOfRange(arrangement.Score, displayName);
        return (project, arrangement);
    }

    /// <summary>
    /// The editor saves what it played, so that a song keeps its sound when the code that arranges it changes. Returns null when
    /// there is nothing saved, or when the song was changed afterwards.
    /// </summary>
    private static Arrangement? FindSavedArrangement(
        SongFileSnapshot? snapshot, SongProject project, byte[] contents, string displayName)
    {
        if (snapshot is null || snapshot.Fingerprint != Fingerprint.Create(project.Score, project.Mood, project.Remix))
        {
            return null;
        }

        ThrowIfAny(SongFileChecker.CheckSnapshot(snapshot, contents, displayName));
        Score score = snapshot.Song is null ? project.Score : SongFileCompleter.Complete(snapshot.Song);
        return new Arrangement(score, snapshot.TempoScale, snapshot.Cutoff);
    }

    /// <summary>A mood or a remix can move the melody by an octave, which is too far for a very high or low one.</summary>
    private static void ThrowIfOutOfRange(Score score, string displayName)
    {
        IEnumerable<Note> notes = Enum.GetValues<SectionKind>()
            .SelectMany(kind => score[kind].Tracks)
            .SelectMany(track => track.Notes);

        if (notes.Any(note => note.Pitch is < 0 or > HighestPitch))
        {
            throw CreateError(
            [
                new DataProblem(
                    displayName,
                    null,
                    $"With 'project.mood' and 'project.remix', some notes get a pitch below 0 or above {HighestPitch}. "
                        + "Change the mood or the remix, or move the melody in the Soundtrack Editor."),
            ]);
        }
    }

    private static void ThrowIfAny(IReadOnlyList<DataProblem> problems)
    {
        if (problems.Count > 0)
        {
            throw CreateError(problems);
        }
    }

    private static ShvlchckException CreateError(IEnumerable<DataProblem> problems)
    {
        return new ShvlchckException(MusicErrorCodes.MistakeInSong, string.Join(Environment.NewLine, problems));
    }
}
