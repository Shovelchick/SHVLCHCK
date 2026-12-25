using System.Text.Json.Nodes;
using Shvlchck.Tests.Shared;

namespace Shvlchck.Jukebox.Tests;

/// <summary>Makes the files that the tests drag onto the jukebox, from the song that comes with it.</summary>
internal static class DroppedProject
{
    /// <summary>The song has 80 beats in a minute, so a beat takes three quarters of a second.</summary>
    public const int StepsPerBar = 180;

    /// <summary>The ending as the editor writes it.</summary>
    public const string Ending = ".SHVLCHCK_SNDTRK_project";

    private static readonly string ShippedSong =
        Path.Combine(SavedSchema.FindRepository(), "games/Jukebox/src/data/songs/test1.song");

    public static JsonObject ReadShippedSong()
    {
        return JsonNode.Parse(File.ReadAllBytes(ShippedSong))!.AsObject();
    }

    /// <summary>Writes a copy of the song that has more states.</summary>
    public static void WriteWithStates(string path, params IEnumerable<string> addedStates)
    {
        JsonObject file = ReadShippedSong();
        JsonArray states = file["project"]!["states"]!.AsArray();

        foreach (string name in addedStates)
        {
            JsonNode state = states[0]!.DeepClone();
            state["name"] = name;
            states.Add(state);
        }

        File.WriteAllText(path, file.ToJsonString());
    }
}
