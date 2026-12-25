using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using SHVLCHCK.Soundtrack.Audio;
using SHVLCHCK.Soundtrack.Core;
using SHVLCHCK.Soundtrack.Export;
using SHVLCHCK.Soundtrack.Runtime;

namespace Shvlchck.SongReferences;

/// <summary>Writes the songs, and a checksum for each quarter of a second of what the editor plays.</summary>
/// <remarks>The tests of Shvlchck.Music calculate the same numbers in SampleSummary.cs. Change both together.</remarks>
internal static class SampleReferences
{
    private const int ChannelCount = 2;
    private const int ValuesPerLine = SongRenderer.SampleRate / 4 * ChannelCount;

    public static void Write(string folder)
    {
        foreach ((string name, Project song) in ReferenceSongs.All)
        {
            string path = Path.Combine(folder, name);
            ReferenceSongs.Save(song, path);
            File.WriteAllText(Path.ChangeExtension(path, ".samples.txt"), Summarize(Render(path)));
        }

        WriteSparse(folder);
    }

    /// <summary>
    /// The sparse song is saved with one style. The tests change it, because what the editor puts in depends on it.
    /// </summary>
    private static void WriteSparse(string folder)
    {
        const string SavedStyle = "Chiptune";
        string completePath = Path.Combine(folder, "chiptune.json");
        string sparsePath = Path.Combine(folder, ReferenceSongs.SparseFileName);
        StringBuilder lines = new();

        foreach (string style in Catalog.Styles.Select(style => style.Name))
        {
            ReferenceSongs.WriteWithoutSpaces(sparsePath, ReferenceSongs.MakeSparse(completePath, style));
            lines.Append(style).Append('\t').Append(SummarizePart(Render(sparsePath))).Append('\n');
        }

        File.WriteAllText(Path.ChangeExtension(sparsePath, ".samples.txt"), lines.ToString());
        ReferenceSongs.WriteWithoutSpaces(sparsePath, ReferenceSongs.MakeSparse(completePath, SavedStyle));
    }

    /// <summary>Renders the intro, the loop and one more second, to see that the loop starts again correctly.</summary>
    public static float[] Render(string path)
    {
        Project project = ProjectFile.Load(path);
        Arrangement arrangement = project.Arrange();
        (float[] samples, int introLength) = WavExporter.Render(
            arrangement.Song,
            GameState.Boss,
            project.Tempo * arrangement.TempoScale,
            project.Octave,
            Sound.From(project, bank: null, arrangement.Cutoff));
        int loopLength = ((samples.Length / ChannelCount) - introLength) / 2;
        return samples[..((introLength + loopLength + SongRenderer.SampleRate) * ChannelCount)];
    }

    /// <summary>Makes a line for each quarter of a second.</summary>
    public static string Summarize(float[] samples)
    {
        return string.Concat(samples.Chunk(ValuesPerLine).Select(part => SummarizePart(part) + "\n"));
    }

    private static string SummarizePart(float[] samples)
    {
        string checksum = Convert.ToHexString(SHA256.HashData(MemoryMarshal.AsBytes(samples.AsSpan())))[..16];
        double loudness = Math.Sqrt(samples.Sum(sample => (double)sample * sample) / samples.Length);
        return string.Create(CultureInfo.InvariantCulture, $"{checksum}\t{loudness:F6}");
    }
}
