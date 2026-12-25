using System.Globalization;
using Shvlchck.Core.Data;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Files;

/// <summary>Finds mistakes that show only when several values are compared, such as a note outside its section.</summary>
/// <remarks>The rules are those of the editor's loader, so every song that the editor opens can be played.</remarks>
internal sealed class SongFileChecker
{
    private const int OtherVersionsOfAStinger = 2;
    private const int HighestPitch = 127;

    /// <summary>How far a key is from C at most, in semitones.</summary>
    private const int HighestTonic = 11;

    /// <summary>The highest place in the scale that a chord can start on.</summary>
    private const int HighestChord = 6;

    private readonly byte[] contents;
    private readonly string displayName;
    private readonly List<DataProblem> problems = [];

    private SongFileChecker(byte[] contents, string displayName)
    {
        this.contents = contents;
        this.displayName = displayName;
    }

    /// <summary>The parts that songs did not always have. They stay silent when a file does not have them.</summary>
    public static IReadOnlyList<SongLayer> RolesThatCanBeMissing { get; } = [SongLayer.Pad, SongLayer.CounterMelody];

    /// <summary>Checks everything but the snapshot.</summary>
    /// <param name="project">What was read from the file.</param>
    /// <param name="contents">The bytes of the file, to find the lines.</param>
    /// <param name="displayName">The name to use in error messages.</param>
    public static IReadOnlyList<DataProblem> Check(SongFileProject project, byte[] contents, string displayName)
    {
        SongFileChecker checker = new(contents, displayName);
        checker.CheckStyle(project);
        checker.CheckStates(project.States ?? []);
        checker.CheckStingers(project.StingerDefinitions);
        checker.CheckScore(project.Song, "project.song");
        return checker.ListProblems();
    }

    /// <summary>Checks a snapshot that is going to be played.</summary>
    public static IReadOnlyList<DataProblem> CheckSnapshot(SongFileSnapshot snapshot, byte[] contents, string displayName)
    {
        const string Path = "project.snapshot";
        SongFileChecker checker = new(contents, displayName);
        checker.CheckIsPositive(snapshot.ArrangerVersion, $"{Path}.arrangerVersion");
        checker.CheckIsPositive(snapshot.TempoScale, $"{Path}.tempoScale");
        checker.CheckIsPositive(snapshot.Cutoff, $"{Path}.cutoff");

        if (snapshot.Song is not null)
        {
            checker.CheckScore(snapshot.Song, $"{Path}.song");
        }

        return checker.ListProblems();
    }

    private IReadOnlyList<DataProblem> ListProblems()
    {
        return [.. problems.OrderBy(problem => problem.Line)];
    }

    private void AddProblem(string path, string message)
    {
        problems.Add(new DataProblem(displayName, ValueFinder.FindLine(contents, path), $"'{path}' {message}"));
    }

    private void CheckIsPositive(double number, string path)
    {
        if (number <= 0)
        {
            AddProblem(path, string.Create(CultureInfo.InvariantCulture, $"is {number}. It must be more than 0."));
        }
    }

    /// <summary>The style's name only matters when something has to be taken from the style.</summary>
    private void CheckStyle(SongFileProject project)
    {
        bool isComplete = project is
        {
            Mix: { Pad: not null, CounterMelody: not null },
            Instruments: { Pad: not null, CounterMelody: not null },
        };

        if (!isComplete && BuiltInStyle.Find(project.Style) is null)
        {
            string names = string.Join(", ", BuiltInStyle.All.Select(style => $"\"{style.Name}\""));
            AddProblem(
                "project.style",
                $"is \"{project.Style}\", and the file has no sound or mixer settings for some parts. It must be one of these "
                    + $"names, so that they can be taken from the style: {names}.");
        }
    }

    private void CheckStates(IReadOnlyList<StateSettings> states)
    {
        const string Path = "project.states";
        HashSet<string> names = [];

        for (int index = 0; index < states.Count; index++)
        {
            CheckState(states[index], $"{Path}[{index}]", names);
        }

        foreach (string missingName in StateSettings.RequiredNames.Where(name => states.Count > 0 && !names.Contains(name)))
        {
            AddProblem(Path, $"has no state named \"{missingName}\". Every song needs it. Add it.");
        }
    }

    private void CheckState(StateSettings state, string path, HashSet<string> namesBefore)
    {
        if (string.IsNullOrWhiteSpace(state.Name))
        {
            AddProblem($"{path}.name", "is empty. Give the state a name.");
        }
        else if (!namesBefore.Add(state.Name))
        {
            AddProblem($"{path}.name", $"is \"{state.Name}\", as in a state before it. Give one of them another name.");
        }

        if (state.Muted.Distinct().Count() < state.Muted.Count)
        {
            AddProblem($"{path}.muted", "names a part more than once. Remove one of them.");
        }

        CheckIsPositive(state.Cutoff, $"{path}.cutoff");
    }

    private void CheckStingers(IReadOnlyDictionary<string, SongFileStinger>? stingers)
    {
        const string Path = "project.stingerDefinitions";
        string[] names = Enum.GetNames<StingerKind>();

        List<string> missingNames = [.. names.Where(name => stingers is null || !stingers.ContainsKey(name))];

        if (missingNames.Count > 0)
        {
            AddProblem(
                Path,
                $"has no stinger with these names: {string.Join(", ", missingNames)}. Every song needs them. Open the file in the "
                    + "Soundtrack Editor and save it, which adds them.");
        }

        foreach ((string name, SongFileStinger stinger) in stingers ?? new Dictionary<string, SongFileStinger>())
        {
            if (names.Contains(name))
            {
                CheckStinger(stinger, $"{Path}.{name}");
            }
            else
            {
                AddProblem(Path, $"has a stinger named \"{name}\", which does not exist. Remove it, or check its spelling.");
            }
        }
    }

    private void CheckStinger(SongFileStinger stinger, string path)
    {
        CheckStingerVersion(new StingerVersion(stinger.Bars, stinger.Notes, stinger.Drums), path);

        for (int index = 0; index < stinger.Alternates.Count; index++)
        {
            CheckStingerVersion(stinger.Alternates[index], $"{path}.alternates[{index}]");
        }

        if (stinger.Alternates.Count is not (0 or OtherVersionsOfAStinger))
        {
            AddProblem(
                $"{path}.alternates",
                $"has the wrong number of versions, which is {stinger.Alternates.Count}. It must have none or {OtherVersionsOfAStinger}.");
        }
    }

    private void CheckStingerVersion(StingerVersion version, string path)
    {
        int stepCount = version.Bars * MusicTime.StepsPerBar;

        for (int index = 0; index < version.Notes.Count; index++)
        {
            CheckStingerNote(version.Notes[index], stepCount, $"{path}.notes[{index}]");
        }

        for (int index = 0; index < version.Drums.Count; index++)
        {
            CheckStartsInTime(version.Drums[index].Step, stepCount, $"{path}.drums[{index}].step");
        }
    }

    private void CheckStingerNote(StingerNote note, int stepCount, string path)
    {
        if (note.Role is not (SongLayer.Bass or SongLayer.Harmony or SongLayer.Melody))
        {
            AddProblem($"{path}.role", $"is \"{note.Role}\". It must be \"Bass\", \"Harmony\" or \"Melody\".");
        }

        CheckStartsInTime(note.Step, stepCount, $"{path}.step");

        if (note.Step < stepCount && note.Length > stepCount - note.Step)
        {
            AddProblem(
                $"{path}.length",
                $"is {note.Length}, but the stinger ends {stepCount - note.Step} steps after the start of the note. Make it shorter.");
        }

        if (!StaysInRange(note))
        {
            AddProblem(
                path,
                $"gets a pitch below 0 or above {HighestPitch} in some keys and chords. Move 'root' and 'degree' closer to the middle.");
        }
    }

    private static bool StaysInRange(StingerNote note)
    {
        int highestDegree = note.Degree + (note.FollowsChord ? HighestChord : 0);
        return Enum.GetValues<Mode>().All(mode =>
            Scales.GetPitch(note.Root, mode, note.Degree) >= 0
                && Scales.GetPitch(note.Root + HighestTonic, mode, highestDegree) <= HighestPitch);
    }

    private void CheckStartsInTime(int start, int end, string path)
    {
        if (start >= end)
        {
            AddProblem(path, $"is {start}. It must be less than {end}, which is where the notes end. Make it smaller.");
        }
    }

    private void CheckScore(SongFileScore song, string path)
    {
        CheckSection(song.Intro, $"{path}.intro");
        CheckSection(song.A, $"{path}.a");
        CheckSection(song.B, $"{path}.b");
        CheckSection(song.C, $"{path}.c");
        CheckSection(song.Break, $"{path}.break");
        CheckSection(song.Outro, $"{path}.outro");
    }

    /// <summary>A section that the file does not have is made from one that is checked.</summary>
    private void CheckSection(Section? section, string path)
    {
        if (section is null)
        {
            return;
        }

        if (section.Chords.Count != section.Bars)
        {
            AddProblem(
                $"{path}.chords", $"has {section.Chords.Count} chords, but 'bars' is {section.Bars}. There must be one chord for each bar.");
        }

        CheckRoles(section.Tracks, $"{path}.tracks");

        for (int index = 0; index < section.Tracks.Count; index++)
        {
            CheckNotes(section.Tracks[index].Notes, section.LengthInTicks, $"{path}.tracks[{index}].notes");
        }
    }

    private void CheckRoles(IReadOnlyList<Track> tracks, string path)
    {
        foreach (SongLayer role in SongLayers.All)
        {
            int count = tracks.Count(track => track.Role == role);

            if (count > 1)
            {
                AddProblem(path, $"has the part \"{role}\" {count} times. Remove all but one.");
            }
            else if (count == 0 && !RolesThatCanBeMissing.Contains(role))
            {
                AddProblem(path, $"has no part \"{role}\". Add it, with an empty list of notes if it is silent.");
            }
        }
    }

    private void CheckNotes(IReadOnlyList<Note> notes, int sectionLength, string path)
    {
        for (int index = 0; index < notes.Count; index++)
        {
            CheckStartsInTime(notes[index].Start, sectionLength, $"{path}[{index}].start");
        }
    }
}
