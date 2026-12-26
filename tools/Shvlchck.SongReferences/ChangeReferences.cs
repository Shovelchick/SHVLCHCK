using System.Globalization;
using SHVLCHCK.Soundtrack.Audio;
using SHVLCHCK.Soundtrack.Core;
using SHVLCHCK.Soundtrack.Runtime;

namespace Shvlchck.SongReferences;

/// <summary>
/// Changes the songs while the editor's player plays them, and writes what was changed when, with a checksum for each quarter
/// of a second.
/// </summary>
/// <remarks>
/// The tests of Shvlchck.Music read the changes from the file, and make the same ones at the same moments. Each line has the
/// block of 512 samples before which something happens, what it is, a name, and the version of a stinger.
/// </remarks>
internal static class ChangeReferences
{
    private const string FirstState = "exploration";

    /// <summary>A song in which every stinger is played. The editor's own stingers have three versions each.</summary>
    private const string StingerSongName = "stingers.json";

    /// <summary>What is asked for, in beats after the start. Most of it is not on a beat, so that it has to wait.</summary>
    private static readonly IReadOnlyList<Change> Changes =
    [
        new(1.5, ChangeKind.State, "combat"),
        new(5.3, ChangeKind.Stinger, "LevelUp", Version: 0),
        new(6.2, ChangeKind.State, "low health"),

        // The stinger before it is still heard.
        new(7.4, ChangeKind.Stinger, "Victory", Version: 1),

        // Only the second one is heard, because both wait for the same bar.
        new(9.5, ChangeKind.State, "safe"),
        new(10.5, ChangeKind.State, "stealth"),
        new(13.1, ChangeKind.Section, "Break"),
        new(14.2, ChangeKind.Stinger, "GameOver", Version: 2),
        new(17.5, ChangeKind.State, "chase"),

        // All three begin with the same bar, so the stinger gets the chord of the new section.
        new(23.4, ChangeKind.Section, "C"),
        new(23.4, ChangeKind.State, "paused"),
        new(23.4, ChangeKind.Stinger, "Danger", Version: 0),
        new(29.5, ChangeKind.State, "boss"),
        new(33.5, ChangeKind.Section, "Outro"),

        // The outro has only one bar, so this waits for its end and lets the song go on.
        new(37.5, ChangeKind.Section, "B"),
        new(42.5, ChangeKind.Section, "Outro"),

        // The song has ended before the last two, so nothing waits any more.
        new(45.5, ChangeKind.Stinger, "Checkpoint", Version: 0),
        new(50.5, ChangeKind.State, "exploration"),
        new(51.5, ChangeKind.Stinger, "ItemGet", Version: 1),
        new(58, ChangeKind.Stop),
    ];

    private enum ChangeKind
    {
        Start,
        State,
        Section,
        Stinger,
        Stop,
    }

    public static void Write(string folder)
    {
        foreach (string name in ReferenceSongs.All.Keys)
        {
            string path = Path.Combine(folder, name);
            Project project = ProjectFile.Load(path);
            Write(path, [.. Changes.Select(change => ChooseVersion(change, project))]);
        }

        string stingerSongPath = Path.Combine(folder, StingerSongName);
        ReferenceSongs.Save(ReferenceSongs.CreateWithStingers(), stingerSongPath);
        Write(stingerSongPath, [.. ListStateChanges(), .. ListStingers(ProjectFile.Load(stingerSongPath))]);
    }

    /// <summary>Some of the songs have only one version of each stinger, which is played instead of the others.</summary>
    private static Change ChooseVersion(Change change, Project project)
    {
        return change.Kind == ChangeKind.Stinger
            ? change with
            {
                Version = change.Version % Stingers.VersionsOf(Enum.Parse<StingerKind>(change.Name), project.StingerDefinitions),
            }
            : change;
    }

    /// <summary>
    /// In the state "quieter" the drums stay when they are heard already, but do not join. So they are missing the first time.
    /// </summary>
    private static IEnumerable<Change> ListStateChanges()
    {
        return
        [
            new(2, ChangeKind.State, "quieter"),
            new(7, ChangeKind.State, "combat"),
            new(11, ChangeKind.State, "quieter"),
            new(15, ChangeKind.State, "boss"),
        ];
    }

    /// <summary>Lists every version of every stinger. Each one starts a beat later in the bar than the one before it.</summary>
    private static IEnumerable<Change> ListStingers(Project project)
    {
        const int BeatsPerBar = 4;
        double beat = 20.5;

        foreach (StingerKind kind in Enum.GetValues<StingerKind>())
        {
            for (int version = 0; version < Stingers.Versions; version++)
            {
                yield return new Change(beat, ChangeKind.Stinger, kind.ToString(), version);
                beat += (Stingers.Bars(kind, project.StingerDefinitions, version) * BeatsPerBar) + 1;
            }
        }

        yield return new Change(beat, ChangeKind.Stop);
    }

    private static void Write(string songPath, IReadOnlyList<Change> changes)
    {
        Project project = ProjectFile.Load(songPath);
        double blocksPerBeat = 60 / (project.Tempo * project.Arrange().TempoScale) * SongRenderer.SampleRate / PlayerReferences.BlockLength;
        ILookup<int, Change> changesByBlock = changes.ToLookup(change => (int)Math.Ceiling(change.Beat * blocksPerBeat));
        int blockCount = changesByBlock.Max(group => group.Key);

        float[] samples = PlayerReferences.Play(
            project,
            GameState.FromProject(project, FirstState),
            blockCount,
            (player, block) => Apply(changesByBlock[block], player, project));

        IEnumerable<string> lines =
            from block in changesByBlock
            from change in block
            select change.Describe(block.Key);
        string start = new Change(0, ChangeKind.Start, FirstState).Describe(block: 0);
        File.WriteAllText(
            Path.ChangeExtension(songPath, ".changes.txt"), string.Concat(lines.Prepend(start).Select(line => line + "\n")));
        File.WriteAllText(Path.ChangeExtension(songPath, ".changes.samples.txt"), SampleReferences.Summarize(RemoveNegativeZeros(samples)));
    }

    /// <summary>
    /// Lowering an echo that is almost gone can give -0. The engine's mixer adds the music to 0, which makes it 0. Both are
    /// silent, but their bits differ.
    /// </summary>
    private static float[] RemoveNegativeZeros(float[] samples)
    {
        return [.. samples.Select(sample => sample == 0f ? 0f : sample)];
    }

    /// <summary>The engine lets sections wait for the next bar, and not for the next four bars as the editor's buttons do.</summary>
    private static void Apply(IEnumerable<Change> changes, SoundtrackPlayer player, Project project)
    {
        foreach (Change change in changes)
        {
            switch (change.Kind)
            {
                case ChangeKind.State:
                    player.SetState(GameState.FromProject(project, change.Name));
                    break;
                case ChangeKind.Section:
                    player.GoTo(Enum.Parse<SectionKind>(change.Name), Quantize.Bar);
                    break;
                case ChangeKind.Stinger:
                    player.Stinger(Enum.Parse<StingerKind>(change.Name), Quantize.Beat, change.Version);
                    break;
                default:
                    throw new InvalidOperationException($"{change.Kind} is not a change of the player.");
            }
        }
    }

    private sealed record Change(double Beat, ChangeKind Kind, string Name = "", int Version = 0)
    {
        public string Describe(int block)
        {
            return string.Create(CultureInfo.InvariantCulture, $"{block}\t{Kind}\t{Name}\t{Version}");
        }
    }
}
