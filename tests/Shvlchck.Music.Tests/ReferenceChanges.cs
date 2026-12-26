using System.Globalization;
using Shvlchck.Audio;

namespace Shvlchck.Music.Tests;

/// <summary>What the editor's player was asked to do while it played a song for the references.</summary>
internal static class ReferenceChanges
{
    /// <summary>The editor's player takes requests only before each block of so many samples.</summary>
    private const int BlockLength = 512;

    /// <summary>Plays a song through the mixer, and asks for the same changes at the same moments.</summary>
    /// <param name="name">The name of the song without its ending.</param>
    public static float[] Play(string name)
    {
        Change[] changes = [.. ReferenceSongs.ReadLines($"{name}.changes.txt").Select(Parse)];
        SongPlayer player = new(ReferenceSongs.Load($"{name}.json"), changes[0].Name);
        SoundMixer mixer = new();
        mixer.PlayMusic(player);
        float[] samples = new float[changes[^1].Block * BlockLength * SoundMixer.ChannelCount];
        int position = 0;

        foreach (Change change in changes[1..])
        {
            // The player makes the next samples as soon as the ones before them are used up, so it must be told just before that.
            int moment = ((change.Block * BlockLength) - 1) * SoundMixer.ChannelCount;
            mixer.Mix(samples.AsSpan(position..moment));
            position = moment;
            change.ApplyTo(player);
        }

        mixer.Mix(samples.AsSpan(position));
        return samples;
    }

    private static Change Parse(string line)
    {
        string[] values = line.Split('\t');
        return new Change(
            int.Parse(values[0], CultureInfo.InvariantCulture),
            values[1],
            values[2],
            int.Parse(values[3], CultureInfo.InvariantCulture));
    }

    private sealed record Change(int Block, string Kind, string Name, int Version)
    {
        public void ApplyTo(SongPlayer player)
        {
            switch (Kind)
            {
                case "State":
                    player.SetState(Name);
                    break;
                case "Section" when Name == nameof(SongSection.Outro):
                    player.End();
                    break;
                case "Section":
                    player.GoTo(Enum.Parse<SongSection>(Name));
                    break;
                case "Stinger":
                    player.PlayStinger(Enum.Parse<SongStinger>(Name), Version);
                    break;
                case "Stop":
                    break;
                default:
                    throw new InvalidOperationException($"The references have an unknown change: {Kind}.");
            }
        }
    }
}
