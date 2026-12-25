using System.Text;
using System.Text.Json.Nodes;
using Shvlchck.Audio;
using Shvlchck.Music.Rendering;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Music.Tests;

/// <summary>
/// The songs and numbers in the References folder, which come from the Soundtrack Editor's own code.
/// tools/Shvlchck.SongReferences made them.
/// </summary>
internal static class ReferenceSongs
{
    /// <summary>A song that leaves out everything that the editor can put in by itself.</summary>
    public const string Sparse = "sparse.json";

    private static readonly string Folder =
        Path.Combine(SavedSchema.FindRepository(), "tests", "Shvlchck.Music.Tests", "References");

    public static byte[] ReadBytes(string name)
    {
        return File.ReadAllBytes(Path.Combine(Folder, name));
    }

    public static string[] ReadLines(string name)
    {
        return File.ReadAllLines(Path.Combine(Folder, name));
    }

    /// <summary>Reads the file of a song, and changes something in its "project" group.</summary>
    /// <returns>The file as the editor saves it, with a line for each value.</returns>
    public static byte[] Change(string name, Action<JsonObject> change)
    {
        JsonNode file = JsonNode.Parse(ReadBytes(name))!;
        change(file["project"]!.AsObject());
        return Encoding.UTF8.GetBytes(file.ToJsonString(new() { WriteIndented = true }));
    }

    public static Song Load(string name)
    {
        return Read(ReadBytes(name));
    }

    public static Song Read(byte[] contents)
    {
        return Song.Read(contents, "song.json", "song.json");
    }

    /// <summary>Renders the intro, the loop and one more second, as the editor did for the references.</summary>
    public static float[] Render(Song song)
    {
        float[] samples = new float[CountSamples(song) * SoundMixer.ChannelCount];
        song.CreateRenderer().Render(samples);
        return samples;
    }

    /// <summary>Counts the samples of each side that the references have.</summary>
    public static int CountSamples(Song song)
    {
        SongRenderer renderer = song.CreateRenderer();
        return (int)(renderer.IntroLength + renderer.LoopLength + SoundMixer.SamplesPerSecond);
    }
}
