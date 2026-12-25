using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;
using Shvlchck.Core.Data;

namespace Shvlchck.Core;

/// <summary>One kind of JSON file, such as a level, and the C# type that holds its contents.</summary>
/// <remarks>
/// Every value in the type is needed, unless it can be null. Then it can be left out, and is null.<br/>
/// The files also have a <c>formatVersion</c>, which is not part of the type.
/// </remarks>
/// <typeparam name="T">A record whose properties all have a <see cref="DataValueAttribute"/>.</typeparam>
public sealed class DataFormat<T>
    where T : class
{
    private readonly JsonTypeInfo<T> typeInfo;
    private readonly Lazy<DataFileShape> shape;

    /// <summary>Describes a kind of file.</summary>
    /// <param name="name">A short name in lowercase, such as "level". The schema's file name starts with it.</param>
    /// <param name="version">
    /// The formatVersion that the files must have. Raise it when older files stop working or change their meaning.
    /// </param>
    /// <param name="description">What the files are for.</param>
    /// <param name="typeInfo">
    /// The code that .NET generates for the type, such as <c>LevelJson.Default.Level</c>. It comes from a class of yours that
    /// inherits <see cref="System.Text.Json.Serialization.JsonSerializerContext"/>.
    /// </param>
    public DataFormat(string name, int version, string description, JsonTypeInfo<T> typeInfo)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentOutOfRangeException.ThrowIfLessThan(version, 1);
        ArgumentException.ThrowIfNullOrWhiteSpace(description);
        ArgumentNullException.ThrowIfNull(typeInfo);

        this.typeInfo = typeInfo;
        shape = new Lazy<DataFileShape>(() => new DataFileShape(name, version, description, DataShapeBuilder.Build(typeInfo, Origin))
        {
            Origin = Origin,
        });
        SchemaFileName = name + DataFileShape.SchemaFileExtension;
    }

    /// <summary>Gets the name of the schema's file, such as <c>level.schema.json</c>.</summary>
    public string SchemaFileName { get; }

    /// <summary>Gets which program makes the files. Files of other programs are only read, so they have no schema.</summary>
    internal DataFileOrigin Origin { get; init; } = DataFileOrigin.Engine;

    internal DataFileShape Shape => shape.Value;

    /// <summary>Makes the JSON schema, which describes the files to code editors and to the check command.</summary>
    /// <remarks>Save it in the repository, and let a test compare the saved file with this.</remarks>
    /// <returns>The text of the schema.</returns>
    /// <exception cref="NotSupportedException">
    /// Thrown when the type has a property that data files do not support, or one without a <see cref="DataValueAttribute"/>.
    /// </exception>
    public string CreateSchema()
    {
        return SchemaWriter.Write(Shape);
    }

    /// <summary>Reads a file, or throws an error that lists everything that is wrong with it.</summary>
    internal T Read(ReadOnlySpan<byte> contents, string displayName, DataFileIndex? otherFiles, string errorCode)
    {
        IReadOnlyList<DataProblem> problems = DataFileChecker.Check(contents, displayName, Shape, otherFiles);

        if (problems.Count > 0)
        {
            throw new ShvlchckException(errorCode, string.Join(Environment.NewLine, problems));
        }

        return JsonSerializer.Deserialize(DataFileChecker.SkipByteOrderMark(contents), typeInfo)
            ?? throw new InvalidOperationException("A checked file is never empty.");
    }

    /// <summary>Writes the contents of a file, with its formatVersion.</summary>
    internal byte[] Write(T value)
    {
        JsonObject values = JsonSerializer.SerializeToNode(value, typeInfo)!.AsObject();
        using MemoryStream stream = new();

        using (Utf8JsonWriter writer = new(stream, ReadableJson.WriterOptions))
        {
            writer.WriteStartObject();
            writer.WriteNumber(DataFileShape.VersionProperty, Shape.Version);
            WriteValues(writer, values);
            writer.WriteEndObject();
        }

        return stream.ToArray();
    }

    private static void WriteValues(Utf8JsonWriter writer, JsonObject values)
    {
        // A value that is null is left out, because that is how a file says it.
        foreach ((string name, JsonNode? value) in values.Where(pair => pair.Value is not null))
        {
            writer.WritePropertyName(name);
            WriteValue(writer, value!);
        }
    }

    private static void WriteValue(Utf8JsonWriter writer, JsonNode value)
    {
        switch (value)
        {
            case JsonObject group:
                writer.WriteStartObject();
                WriteValues(writer, group);
                writer.WriteEndObject();
                break;

            case JsonArray list:
                writer.WriteStartArray();

                foreach (JsonNode? item in list)
                {
                    WriteValue(writer, item ?? throw new ArgumentException("A list in a data file cannot contain null."));
                }

                writer.WriteEndArray();
                break;

            default:
                value.WriteTo(writer);
                break;
        }
    }
}
