using System.Security.Cryptography;
using System.Text.Json;
using Shvlchck.Music.Notes;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Arranging;

/// <summary>
/// Makes the text by which the editor knows whether a saved arrangement still belongs to the notes, mood and remix. It is a
/// checksum of their JSON, so every name, number and place in it must be as the editor writes it.
/// </summary>
internal static class Fingerprint
{
    public static string Create(Score score, Mood mood, Remix remix)
    {
        using MemoryStream stream = new();

        using (Utf8JsonWriter writer = new(stream))
        {
            writer.WriteStartObject();
            writer.WritePropertyName("song");
            WriteScore(writer, score);
            WriteMood(writer, mood);
            writer.WriteString("remix", remix.ToString());
            writer.WriteEndObject();
        }

        return Convert.ToHexString(SHA256.HashData(stream.GetBuffer().AsSpan(0, (int)stream.Length)));
    }

    private static void WriteScore(Utf8JsonWriter writer, Score score)
    {
        writer.WriteStartObject();
        writer.WriteNumber("seed", score.Seed);
        writer.WriteNumber("generatorVersion", score.GeneratorVersion);
        writer.WriteNumber("tonic", score.Tonic);
        writer.WriteString("mode", score.Mode.ToString());
        writer.WriteNumber("bpm", score.BeatsPerMinute);
        WriteSection(writer, "intro", score.Intro);
        WriteSection(writer, "a", score.A);
        WriteSection(writer, "b", score.B);
        WriteSection(writer, "c", score.C);
        WriteSection(writer, "break", score.Break);
        WriteSection(writer, "outro", score.Outro);
        writer.WriteString("genre", score.Genre);
        writer.WriteEndObject();
    }

    private static void WriteSection(Utf8JsonWriter writer, string name, Section section)
    {
        writer.WriteStartObject(name);
        writer.WriteString("name", section.Name);
        writer.WriteNumber("bars", section.Bars);
        writer.WriteStartArray("chords");

        foreach (int chord in section.Chords)
        {
            writer.WriteNumberValue(chord);
        }

        writer.WriteEndArray();
        writer.WriteStartArray("tracks");

        foreach (Track track in section.Tracks)
        {
            WriteTrack(writer, track);
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    private static void WriteTrack(Utf8JsonWriter writer, Track track)
    {
        writer.WriteStartObject();
        writer.WriteString("role", track.Role.ToString());
        writer.WriteStartArray("notes");

        foreach (Note note in track.Notes)
        {
            writer.WriteStartObject();
            writer.WriteNumber("start", note.Start);
            writer.WriteNumber("length", note.Length);
            writer.WriteNumber("pitch", note.Pitch);
            writer.WriteNumber("velocity", note.Velocity);
            writer.WriteEndObject();
        }

        writer.WriteEndArray();
        writer.WriteEndObject();
    }

    private static void WriteMood(Utf8JsonWriter writer, Mood mood)
    {
        writer.WriteStartObject("mood");
        writer.WriteNumber("energy", mood.Energy);
        writer.WriteNumber("tension", mood.Tension);
        writer.WriteNumber("brightness", mood.Brightness);
        writer.WriteEndObject();
    }
}
