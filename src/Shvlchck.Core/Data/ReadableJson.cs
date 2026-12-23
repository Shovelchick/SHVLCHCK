using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace Shvlchck.Core.Data;

/// <summary>How the engine writes JSON: with indents, the same line ends on every system and no needless escape codes.</summary>
internal static class ReadableJson
{
    public static JsonWriterOptions WriterOptions { get; } = new()
    {
        Indented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Write(JsonObject values)
    {
        using MemoryStream stream = new();

        using (Utf8JsonWriter writer = new(stream, WriterOptions))
        {
            values.WriteTo(writer);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }
}
