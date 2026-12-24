using System.Text.Json;

namespace Shvlchck.Core.Data;

/// <summary>Reads the schemas that <see cref="SchemaWriter"/> writes, so that a tool can check a file without its C# type.</summary>
/// <remarks>It refuses schemas that use anything else, because it would otherwise skip a rule without saying so.</remarks>
internal static class SchemaReader
{
    /// <exception cref="FormatException">
    /// Thrown when the schema was not written by <see cref="SchemaWriter"/>.
    /// </exception>
    public static DataFileShape Read(ReadOnlyMemory<byte> schema)
    {
        try
        {
            using JsonDocument document = JsonDocument.Parse(schema);
            return ReadFile(document.RootElement);
        }
        catch (Exception exception) when (exception is JsonException or KeyNotFoundException or InvalidOperationException)
        {
            throw new FormatException(exception.Message, exception);
        }
    }

    private static DataFileShape ReadFile(JsonElement root)
    {
        ThrowIfUnknownKeywords(root, "$schema", "title", "description", "type", "properties", "required", "additionalProperties");
        int version = root.GetProperty("properties")
            .GetProperty(DataFileShape.VersionProperty)
            .GetProperty("const")
            .GetInt32();
        return new DataFileShape(
            root.GetProperty("title").GetString()!, version, root.GetProperty("description").GetString()!, ReadGroup(root));
    }

    private static DataShape ReadValue(JsonElement schema)
    {
        if (schema.TryGetProperty("enum", out JsonElement names))
        {
            ThrowIfUnknownKeywords(schema, "description", "enum");
            return new ChoiceShape(ReadNames(names));
        }

        string? type = schema.GetProperty("type").GetString();

        switch (type)
        {
            case "string":
                ThrowIfUnknownKeywords(
                    schema, "description", "type", "pattern", "patternErrorMessage", "format", SchemaWriter.FileKeyword);
                return new TextShape(
                    FindText(schema, "pattern"),
                    FindText(schema, "patternErrorMessage"),
                    FindText(schema, SchemaWriter.FileKeyword),
                    FindText(schema, "format"));

            case "integer" or "number":
                ThrowIfUnknownKeywords(schema, "description", "type", "minimum", "maximum");
                return new NumberShape(type == "integer", FindNumber(schema, "minimum"), FindNumber(schema, "maximum"));

            case "boolean":
                ThrowIfUnknownKeywords(schema, "description", "type");
                return new SwitchShape();

            case "array":
                ThrowIfUnknownKeywords(schema, "description", "type", "items");
                return new ListShape(ReadValue(schema.GetProperty("items")));

            case "object" when schema.TryGetProperty("properties", out _):
                ThrowIfUnknownKeywords(schema, "description", "type", "properties", "required", "additionalProperties");
                return ReadGroup(schema);

            case "object":
                ThrowIfUnknownKeywords(schema, "description", "type", "additionalProperties");
                return new NamedValuesShape(ReadValue(schema.GetProperty("additionalProperties")));

            default:
                throw new FormatException($"The type '{type}' is not supported.");
        }
    }

    private static GroupShape ReadGroup(JsonElement schema)
    {
        if (schema.GetProperty("additionalProperties").ValueKind != JsonValueKind.False)
        {
            throw new FormatException("'additionalProperties' must be false.");
        }

        IReadOnlyList<string> requiredNames = ReadNames(schema.GetProperty("required"));
        IEnumerable<DataProperty> properties =
            from property in schema.GetProperty("properties").EnumerateObject()
            where property.Name is not (DataFileShape.SchemaProperty or DataFileShape.VersionProperty)
            select new DataProperty(
                property.Name,
                property.Value.GetProperty("description").GetString()!,
                ReadValue(property.Value),
                requiredNames.Contains(property.Name));
        return new GroupShape([.. properties]);
    }

    private static IReadOnlyList<string> ReadNames(JsonElement names)
    {
        return [.. names.EnumerateArray().Select(name => name.GetString()!)];
    }

    private static string? FindText(JsonElement schema, string keyword)
    {
        return schema.TryGetProperty(keyword, out JsonElement text) ? text.GetString() : null;
    }

    private static double? FindNumber(JsonElement schema, string keyword)
    {
        return schema.TryGetProperty(keyword, out JsonElement number) ? number.GetDouble() : null;
    }

    private static void ThrowIfUnknownKeywords(JsonElement schema, params ReadOnlySpan<string> knownKeywords)
    {
        foreach (JsonProperty keyword in schema.EnumerateObject())
        {
            if (!knownKeywords.Contains(keyword.Name))
            {
                throw new FormatException($"The keyword '{keyword.Name}' is not supported.");
            }
        }
    }
}
