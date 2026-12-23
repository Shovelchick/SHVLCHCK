using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;

namespace Shvlchck.Core.Data;

/// <summary>Writes the JSON schema for a kind of data file. Code editors and the check command use it.</summary>
internal static class SchemaWriter
{
    /// <summary>The keyword of our own that says which kind of file a text names.</summary>
    public const string FileKeyword = "x-dataFile";

    private static readonly JsonWriterOptions WriterOptions = new()
    {
        Indented = true,
        NewLine = "\n",
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    public static string Write(DataFileShape file)
    {
        using MemoryStream stream = new();

        using (Utf8JsonWriter writer = new(stream, WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteString("$schema", "https://json-schema.org/draft/2020-12/schema");
            writer.WriteString("title", file.Name);
            writer.WriteString("description", file.Description);
            WriteGroup(writer, file.Contents, file);
            writer.WriteEndObject();
        }

        return Encoding.UTF8.GetString(stream.ToArray()) + "\n";
    }

    private static void WriteValue(Utf8JsonWriter writer, DataShape shape, string? description)
    {
        writer.WriteStartObject();

        if (description is not null)
        {
            writer.WriteString("description", description);
        }

        switch (shape)
        {
            case TextShape text:
                WriteText(writer, text);
                break;

            case ChoiceShape choice:
                WriteNames(writer, "enum", choice.Names);
                break;

            case NumberShape number:
                WriteNumber(writer, number);
                break;

            case SwitchShape:
                writer.WriteString("type", "boolean");
                break;

            case ListShape list:
                writer.WriteString("type", "array");
                writer.WritePropertyName("items");
                WriteValue(writer, list.Item, description: null);
                break;

            case NamedValuesShape namedValues:
                writer.WriteString("type", "object");
                writer.WritePropertyName("additionalProperties");
                WriteValue(writer, namedValues.Value, description: null);
                break;

            case GroupShape group:
                WriteGroup(writer, group, file: null);
                break;

            default:
                throw new InvalidOperationException($"{shape.GetType().Name} has no schema.");
        }

        writer.WriteEndObject();
    }

    private static void WriteText(Utf8JsonWriter writer, TextShape text)
    {
        writer.WriteString("type", "string");

        if (text.Pattern is not null)
        {
            writer.WriteString("pattern", text.Pattern);
            // Visual Studio Code shows this text when the pattern does not match.
            writer.WriteString("patternErrorMessage", text.PatternMeaning);
        }

        if (text.EditorHint is not null)
        {
            writer.WriteString("format", text.EditorHint);
        }

        if (text.FileExtension is not null)
        {
            writer.WriteString(FileKeyword, text.FileExtension);
        }
    }

    private static void WriteNumber(Utf8JsonWriter writer, NumberShape number)
    {
        writer.WriteString("type", number.IsWhole ? "integer" : "number");

        if (number.Minimum is double minimum)
        {
            writer.WriteNumber("minimum", minimum);
        }

        if (number.Maximum is double maximum)
        {
            writer.WriteNumber("maximum", maximum);
        }
    }

    /// <summary>The file is given for the outermost group, which has two values that every file has.</summary>
    private static void WriteGroup(Utf8JsonWriter writer, GroupShape group, DataFileShape? file)
    {
        writer.WriteString("type", "object");
        writer.WriteStartObject("properties");

        if (file is not null)
        {
            WriteSharedProperties(writer, file.Version);
        }

        foreach (DataProperty property in group.Properties)
        {
            writer.WritePropertyName(property.Name);
            WriteValue(writer, property.Shape, property.Description);
        }

        writer.WriteEndObject();

        IEnumerable<string> sharedNames = file is null ? [] : [DataFileShape.VersionProperty];
        IEnumerable<string> ownNames = group.Properties.Where(property => property.IsRequired).Select(property => property.Name);
        WriteNames(writer, "required", sharedNames.Concat(ownNames));
        writer.WriteBoolean("additionalProperties", false);
    }

    private static void WriteSharedProperties(Utf8JsonWriter writer, int version)
    {
        writer.WriteStartObject(DataFileShape.SchemaProperty);
        writer.WriteString("description", "The path from this file to its schema. The check command and code editors use it.");
        writer.WriteString("type", "string");
        writer.WriteEndObject();

        writer.WriteStartObject(DataFileShape.VersionProperty);
        writer.WriteString("description", "The version of this file format. It changes only when older files stop working.");
        writer.WriteNumber("const", version);
        writer.WriteEndObject();
    }

    private static void WriteNames(Utf8JsonWriter writer, string keyword, IEnumerable<string> names)
    {
        writer.WriteStartArray(keyword);

        foreach (string name in names)
        {
            writer.WriteStringValue(name);
        }

        writer.WriteEndArray();
    }
}
