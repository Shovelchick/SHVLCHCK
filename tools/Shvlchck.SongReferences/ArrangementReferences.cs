using System.Globalization;
using System.Reflection;
using System.Text;
using SHVLCHCK.Soundtrack.Core;

namespace Shvlchck.SongReferences;

/// <summary>Writes what the editor makes of the songs with many moods and remixes.</summary>
internal static class ArrangementReferences
{
    private const int FingerprintLength = 16;

    private static readonly (Mood Mood, Remix Remix)[] Cases =
    [
        (default, Remix.None),
        (default, Remix.Simple),
        (default, Remix.Complex),
        (default, Remix.Slower),
        (default, Remix.Sadder),
        (default, Remix.Faster),
        (default, Remix.Happier),
        (default, Remix.HalfTime),
        (default, Remix.Swing),
        (default, Remix.Muffled),
        (default, Remix.Simple | Remix.Complex | Remix.Slower | Remix.Faster | Remix.Sadder | Remix.Happier),
        (default, Remix.Complex | Remix.Sadder | Remix.Swing | Remix.Muffled),
        (default, Remix.Simple | Remix.Happier | Remix.HalfTime | Remix.Slower),
        (new Mood(Energy: 1, Tension: 1, Brightness: 1), Remix.None),
        (new Mood(Energy: -1, Tension: -1, Brightness: -1), Remix.None),
        (new Mood(Energy: 0.35f), Remix.Swing),
        (new Mood(Energy: -0.35f), Remix.None),
        (new Mood(Energy: -0.7f, Tension: 0.4f), Remix.Complex),
        (new Mood(Tension: 0.3f), Remix.None),
        (new Mood(Tension: -0.4f, Brightness: 0.5f), Remix.None),
        (new Mood(Brightness: -0.5f), Remix.Happier),
        (new Mood(Brightness: -0.3f), Remix.None),
    ];

    /// <summary>The editor keeps this for itself, but the tests need it for songs that it would not save one for.</summary>
    private static readonly MethodInfo CreateFingerprint =
        typeof(Project).GetMethod("Fingerprint", BindingFlags.Instance | BindingFlags.NonPublic)!;

    public static void Write(string folder)
    {
        StringBuilder lines = new();

        foreach (string name in ReferenceSongs.All.Keys)
        {
            Project project = ProjectFile.Load(Path.Combine(folder, name));

            foreach ((Mood mood, Remix remix) in Cases)
            {
                lines.Append(Describe(name, project with { Mood = mood, Remix = remix })).Append('\n');
            }
        }

        File.WriteAllText(Path.Combine(folder, "arrangements.txt"), lines.ToString());
    }

    private static string Describe(string name, Project project)
    {
        Arrangement arrangement = Arranger.Arrange(project.Song, project.Mood, project.Remix);
        IEnumerable<object> values =
        [
            name,
            project.Mood.Energy,
            project.Mood.Tension,
            project.Mood.Brightness,
            project.Remix,
            GetFingerprint(project),
            arrangement.TempoScale,
            arrangement.Cutoff,
            GetFingerprint(project with { Song = arrangement.Song }),
        ];
        return string.Join('\t', values.Select(value => Convert.ToString(value, CultureInfo.InvariantCulture)));
    }

    private static string GetFingerprint(Project project)
    {
        return ((string)CreateFingerprint.Invoke(project, null)!)[..FingerprintLength];
    }
}
