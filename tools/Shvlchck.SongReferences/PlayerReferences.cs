using SHVLCHCK.Soundtrack.Audio;
using SHVLCHCK.Soundtrack.Core;
using SHVLCHCK.Soundtrack.Runtime;

namespace Shvlchck.SongReferences;

/// <summary>Plays songs with the editor's player, and checks that this gives the same as exporting them.</summary>
/// <remarks>
/// The editor's player renders other lengths at once than its export. While both give the same samples, one set of
/// checksums is enough to compare the engine with both.
/// </remarks>
internal static class PlayerReferences
{
    /// <summary>What the editor's SoundtrackOutput asks for at once.</summary>
    public const int BlockLength = 512;

    private const int ChannelCount = 2;

    /// <exception cref="InvalidOperationException">The editor plays a song differently than it exports it.</exception>
    public static void Check(string folder)
    {
        foreach (string name in ReferenceSongs.All.Keys)
        {
            string path = Path.Combine(folder, name);
            float[] exported = SampleReferences.Render(path);
            int blockCount = (int)Math.Ceiling(exported.Length / (double)(BlockLength * ChannelCount));
            float[] played = Play(ProjectFile.Load(path), GameState.Boss, blockCount, changeBefore: (_, _) => { });

            if (!played.AsSpan(0, exported.Length).SequenceEqual(exported))
            {
                throw new InvalidOperationException(
                    $"The editor plays {name} differently than it exports it, so the engine needs checksums of both.");
            }
        }
    }

    /// <summary>Plays a song as the editor sends it to the speakers.</summary>
    /// <param name="project">The song.</param>
    /// <param name="state">The state to start in.</param>
    /// <param name="blockCount">How many blocks of 512 samples to play.</param>
    /// <param name="changeBefore">Called with the player and the number of each block before it is made.</param>
    public static float[] Play(Project project, GameState state, int blockCount, Action<SoundtrackPlayer, int> changeBefore)
    {
        Arrangement arrangement = project.Arrange();
        SoundtrackPlayer player = new(state);
        player.SetOctave(project.Octave);
        player.Play(
            arrangement.Song,
            bpm: project.Tempo * arrangement.TempoScale,
            sound: Sound.From(project, bank: null, arrangement.Cutoff));

        float[] samples = new float[blockCount * BlockLength * ChannelCount];

        for (int block = 0; block < blockCount; block++)
        {
            changeBefore(player, block);
            player.Render(samples.AsSpan(block * BlockLength * ChannelCount, BlockLength * ChannelCount));
        }

        return samples;
    }
}
