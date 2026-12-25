using SHVLCHCK.Soundtrack.Audio;
using SHVLCHCK.Soundtrack.Core;
using SHVLCHCK.Soundtrack.Runtime;

namespace Shvlchck.SongReferences;

/// <summary>Checks that the editor plays the songs exactly as it exports them.</summary>
/// <remarks>
/// The editor's player renders other lengths at once than its export. While both give the same samples, one set of
/// checksums is enough to compare the engine with both.
/// </remarks>
internal static class PlayerReferences
{
    /// <summary>What the editor's SoundtrackOutput asks for at once.</summary>
    private const int BlockLength = 512;

    private const int ChannelCount = 2;

    /// <exception cref="InvalidOperationException">The editor plays a song differently than it exports it.</exception>
    public static void Check(string folder)
    {
        foreach (string name in ReferenceSongs.All.Keys)
        {
            string path = Path.Combine(folder, name);
            float[] exported = SampleReferences.Render(path);

            if (!Play(path, exported.Length).AsSpan().SequenceEqual(exported))
            {
                throw new InvalidOperationException(
                    $"The editor plays {name} differently than it exports it, so the engine needs checksums of both.");
            }
        }
    }

    /// <summary>Plays a song as the editor sends it to the speakers.</summary>
    private static float[] Play(string path, int valueCount)
    {
        Project project = ProjectFile.Load(path);
        Arrangement arrangement = project.Arrange();
        SoundtrackPlayer player = new(GameState.Boss);
        player.SetOctave(project.Octave);
        player.Play(
            arrangement.Song,
            bpm: project.Tempo * arrangement.TempoScale,
            sound: Sound.From(project, bank: null, arrangement.Cutoff));

        float[] samples = new float[valueCount];
        float[] block = new float[BlockLength * ChannelCount];

        for (int start = 0; start < samples.Length; start += block.Length)
        {
            player.Render(block);
            block.AsSpan(0, Math.Min(block.Length, samples.Length - start)).CopyTo(samples.AsSpan(start));
        }

        return samples;
    }
}
