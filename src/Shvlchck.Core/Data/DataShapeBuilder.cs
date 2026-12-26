using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace Shvlchck.Core.Data;

/// <summary>Works out what a data file must look like from the C# type that holds its contents.</summary>
/// <remarks>
/// It uses only what .NET's source generator prepared, so it also works in exported games. Its errors are for the
/// programmer who wrote the type.
/// </remarks>
internal sealed class DataShapeBuilder(JsonSerializerOptions options, DataFileOrigin origin)
{
    private const string SupportedTypes =
        "Use string, bool, int, ulong, float, double, Color, an enum, another record, a list, or a dictionary with string keys.";

    /// <summary>The types that are being described right now, to notice one that contains itself.</summary>
    private readonly Stack<Type> openTypes = [];

    public static GroupShape Build(JsonTypeInfo typeInfo, DataFileOrigin origin)
    {
        return new DataShapeBuilder(typeInfo.Options, origin).BuildGroup(typeInfo);
    }

    private GroupShape BuildGroup(JsonTypeInfo typeInfo)
    {
        if (typeInfo.Kind != JsonTypeInfoKind.Object)
        {
            throw new NotSupportedException($"{typeInfo.Type} cannot be a data type. Use a record with named values.");
        }

        if (openTypes.Contains(typeInfo.Type))
        {
            throw new NotSupportedException($"{typeInfo.Type} contains itself, which data files do not support.");
        }

        openTypes.Push(typeInfo.Type);
        GroupShape group = new([.. typeInfo.Properties.Where(IsUsed).Select(BuildProperty)]);
        openTypes.Pop();
        return group;
    }

    /// <summary>A property with [JsonIgnore] is listed too, but can be neither read nor written.</summary>
    private static bool IsUsed(JsonPropertyInfo property)
    {
        return property.Get is not null || property.Set is not null;
    }

    private DataProperty BuildProperty(JsonPropertyInfo property)
    {
        string fullName = $"{property.DeclaringType.Name}.{property.Name}";

        if (property.Set is null && property.AssociatedParameter is null)
        {
            throw new NotSupportedException($"{fullName} cannot be set. Give it an init accessor, or mark it with [JsonIgnore].");
        }

        if (!char.IsAsciiLetterLower(property.Name[0]))
        {
            throw new NotSupportedException(
                $"{fullName} must start with a lowercase letter in the file. Put "
                    + "[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)] on the JSON context.");
        }

        DataValueAttribute rules = FindRules(property)
            ?? throw new NotSupportedException($"{fullName} needs a [DataValue(\"...\")] attribute that says what it means.");
        Type? underlyingType = Nullable.GetUnderlyingType(property.PropertyType);
        bool canBeAbsent = underlyingType is not null || property.IsGetNullable;
        bool hasDefault = origin.IsOtherProgram && property.AssociatedParameter is { HasDefaultValue: true };
        return new DataProperty(
            property.Name,
            rules.Description,
            BuildValue(underlyingType ?? property.PropertyType, rules, fullName),
            IsRequired: !canBeAbsent && !hasDefault)
        {
            CanBeNull = origin.IsOtherProgram && canBeAbsent,
        };
    }

    private static DataValueAttribute? FindRules(JsonPropertyInfo property)
    {
        ICustomAttributeProvider? attributes = property.AttributeProvider;
        return attributes?.GetCustomAttributes(typeof(DataValueAttribute), inherit: false)
            .OfType<DataValueAttribute>()
            .FirstOrDefault();
    }

    private DataShape BuildValue(Type type, DataValueAttribute rules, string fullName)
    {
        if (type == typeof(string))
        {
            return BuildText(rules, fullName);
        }

        if (type == typeof(Color))
        {
            return TextShape.Color;
        }

        if (type == typeof(bool))
        {
            return new SwitchShape();
        }

        if (type == typeof(int) || type == typeof(float) || type == typeof(double))
        {
            return new NumberShape(type == typeof(int), ToLimit(rules.Minimum), ToLimit(rules.Maximum));
        }

        if (type == typeof(ulong))
        {
            return new NumberShape(IsWhole: true, ToLimit(rules.Minimum) ?? 0, ToLimit(rules.Maximum) ?? ulong.MaxValue);
        }

        JsonTypeInfo typeInfo = options.GetTypeInfo(type);

        if (type.IsEnum)
        {
            return BuildChoice(typeInfo, fullName);
        }

        return typeInfo.Kind switch
        {
            // Types such as Vector2 have fields and no properties. A file could never give them a value.
            JsonTypeInfoKind.Object when typeInfo.Properties.Any(IsUsed) => BuildGroup(typeInfo),
            JsonTypeInfoKind.Enumerable => new ListShape(BuildValue(typeInfo.ElementType!, rules, fullName)),
            JsonTypeInfoKind.Dictionary when typeInfo.KeyType == typeof(string) =>
                new NamedValuesShape(BuildValue(typeInfo.ElementType!, rules, fullName)),
            _ => throw new NotSupportedException($"{fullName} is a {type}, which data files do not support. {SupportedTypes}"),
        };
    }

    private static TextShape BuildText(DataValueAttribute rules, string fullName)
    {
        if (rules.Pattern is null != rules.PatternMeaning is null)
        {
            throw new NotSupportedException($"{fullName} needs both Pattern and PatternMeaning, or neither.");
        }

        return new TextShape(rules.Pattern, rules.PatternMeaning, rules.FileExtension);
    }

    private static ChoiceShape BuildChoice(JsonTypeInfo typeInfo, string fullName)
    {
        List<string> names = [];

        foreach (string name in Enum.GetNames(typeInfo.Type))
        {
            JsonElement written = JsonSerializer.SerializeToElement(Enum.Parse(typeInfo.Type, name), typeInfo);

            if (written.ValueKind != JsonValueKind.String)
            {
                throw new NotSupportedException(
                    $"{fullName} would be written as a number. Put [JsonConverter(typeof(DataEnumConverter<{typeInfo.Type.Name}>))] "
                        + "on the enum.");
            }

            names.Add(written.GetString()!);
        }

        return new ChoiceShape(names);
    }

    private static double? ToLimit(double number)
    {
        return double.IsNaN(number) ? null : number;
    }
}
