using System.Globalization;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Text.Unicode;

namespace Shvlchck.Core.Data;

/// <summary>Compares a JSON file with the shape it must have, and lists every mistake.</summary>
/// <remarks>
/// Games and the check command both use this, so they can never disagree. When the text is not JSON at all, only the first
/// mistake is listed, because everything after it would be a guess.
/// </remarks>
internal sealed class DataFileChecker
{
    /// <summary>Large enough for any hand-written file, and small enough to stop a damaged one from using up the memory.</summary>
    public const int LargestFile = 16 * 1024 * 1024;

    private const int LongestShownText = 40;

    private static readonly TimeSpan LongestPatternTime = TimeSpan.FromSeconds(1);

    private readonly string displayName;
    private readonly DataFileShape file;
    private readonly GroupShape contents;
    private readonly DataFileIndex? otherFiles;
    private readonly List<DataProblem> problems = [];

    private DataFileChecker(string displayName, DataFileShape file, DataFileIndex? otherFiles)
    {
        this.displayName = displayName;
        this.file = file;
        contents = new GroupShape([CreateVersionProperty(file), .. file.Contents.Properties]);
        this.otherFiles = otherFiles;
    }

    /// <summary>Checks one file.</summary>
    /// <param name="contents">The bytes of the file.</param>
    /// <param name="displayName">The name to use in error messages.</param>
    /// <param name="file">What the file must look like.</param>
    /// <param name="otherFiles">The files that this one can name, or null when it cannot name any.</param>
    /// <returns>The mistakes, in the order of their lines. Empty when the file is good.</returns>
    public static IReadOnlyList<DataProblem> Check(
        ReadOnlySpan<byte> contents, string displayName, DataFileShape file, DataFileIndex? otherFiles)
    {
        if (FindTextProblem(contents, displayName) is DataProblem textProblem)
        {
            return [textProblem];
        }

        DataFileChecker checker = new(displayName, file, otherFiles);
        checker.CheckFile(SkipByteOrderMark(contents));
        return [.. checker.problems.OrderBy(problem => problem.Line)];
    }

    /// <summary>Finds what makes a file unreadable as JSON, whatever it should contain.</summary>
    public static DataProblem? FindTextProblem(ReadOnlySpan<byte> contents, string displayName)
    {
        if (contents.Length > LargestFile)
        {
            return new DataProblem(
                displayName, null, $"The file is larger than {LargestFile / (1024 * 1024)} MB. Split it into smaller files.");
        }

        if (!Utf8.IsValid(contents))
        {
            return new DataProblem(
                displayName, null, "The file is not saved as UTF-8 text. In a text editor, save it again with the encoding UTF-8.");
        }

        ReadOnlySpan<byte> json = SkipByteOrderMark(contents);
        return JsonSyntax.FindMistake(json) is SyntaxMistake mistake
            ? new DataProblem(displayName, LineFinder.Find(json, mistake.Offset), mistake.Message)
            : null;
    }

    /// <summary>Some editors on Windows start a file with three invisible bytes, which JSON does not allow.</summary>
    public static ReadOnlySpan<byte> SkipByteOrderMark(ReadOnlySpan<byte> contents)
    {
        ReadOnlySpan<byte> byteOrderMark = Encoding.UTF8.Preamble;
        return contents.StartsWith(byteOrderMark) ? contents[byteOrderMark.Length..] : contents;
    }

    private void CheckFile(ReadOnlySpan<byte> json)
    {
        Utf8JsonReader reader = new(json);
        reader.Read();

        if (reader.TokenType != JsonTokenType.StartObject)
        {
            AddProblem(ref reader, json, "The whole file must be a group of values. Put { at the start and } at the end.");
        }
        else if (CheckVersion(json))
        {
            CheckGroup(ref reader, json, contents, path: "");
        }
    }

    /// <summary>Checks the format's version first. In a file of another version, every other mistake could be wrong.</summary>
    private bool CheckVersion(ReadOnlySpan<byte> json)
    {
        Utf8JsonReader reader = new(json);
        reader.Read();

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            bool isVersion = reader.ValueTextEquals(file.Origin.VersionProperty);
            reader.Read();

            if (!isVersion)
            {
                reader.Skip();
                continue;
            }

            if (reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int version) && version == file.Version)
            {
                return true;
            }

            AddProblem(ref reader, json, DescribeWrongVersion(ref reader));
            return false;
        }

        // The group check reports that it is missing.
        return true;
    }

    private string DescribeWrongVersion(ref Utf8JsonReader reader)
    {
        string advice = reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int version)
            ? version > file.Version
                ? file.Origin.AdviceForNewer
                : file.Origin.AdviceForOlder
            : $"Write {file.Version}.";
        return $"'{file.Origin.VersionProperty}' is {Describe(ref reader)}. It must be {file.Version}. {advice}";
    }

    private void CheckValue(ref Utf8JsonReader reader, ReadOnlySpan<byte> json, DataShape shape, string path)
    {
        switch (shape)
        {
            case GroupShape group when reader.TokenType == JsonTokenType.StartObject:
                CheckGroup(ref reader, json, group, path);
                break;

            case NamedValuesShape namedValues when reader.TokenType == JsonTokenType.StartObject:
                CheckNamedValues(ref reader, json, namedValues, path);
                break;

            case ListShape list when reader.TokenType == JsonTokenType.StartArray:
                CheckList(ref reader, json, list, path);
                break;

            default:
                if (FindMissingFile(ref reader, shape) is string missing)
                {
                    AddProblem(ref reader, json, $"'{path}' does not name a data file. {missing}");
                }
                else if (FindMistakeInValue(ref reader, shape) is string advice)
                {
                    AddProblem(ref reader, json, $"'{path}' is {Describe(ref reader)}. It must be {shape.Expected}. {advice}");
                }

                reader.Skip();
                break;
        }
    }

    private void CheckGroup(ref Utf8JsonReader reader, ReadOnlySpan<byte> json, GroupShape group, string path)
    {
        long start = reader.TokenStartIndex;
        Dictionary<string, long> startsByName = [];
        List<string> unknownNames = [];

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            string name = reader.GetString()!;
            CheckRepeated(ref reader, json, startsByName, path);
            DataProperty? property = FindProperty(group, name, path);
            reader.Read();

            if (property is null)
            {
                unknownNames.Add(name);
                reader.Skip();
            }
            else if (reader.TokenType != JsonTokenType.Null || !property.CanBeNull)
            {
                CheckValue(ref reader, json, property.Shape, Join(path, name));
            }
        }

        List<DataProperty> absentProperties = [.. group.Properties.Where(property => !startsByName.ContainsKey(property.Name))];
        ReportUnknown(json, unknownNames, startsByName, absentProperties, path);
        ReportMissing(json, absentProperties, path, start);
    }

    private DataProperty? FindProperty(GroupShape group, string name, string path)
    {
        if (path.Length == 0 && name == DataFileShape.SchemaProperty && !file.Origin.IsOtherProgram)
        {
            TextShape schemaPath = new($"(^|/){Regex.Escape(file.SchemaFileName)}$", $"the path to {file.SchemaFileName}");
            return new DataProperty(name, "", schemaPath, IsRequired: false);
        }

        return group.Properties.FirstOrDefault(property => property.Name == name);
    }

    private static DataProperty CreateVersionProperty(DataFileShape file)
    {
        NumberShape onlyVersion = new(IsWhole: true, file.Version, file.Version);
        return new DataProperty(file.Origin.VersionProperty, "", onlyVersion, IsRequired: true);
    }

    /// <summary>Reports names that do not exist, and takes the names that were probably meant off the absent ones.</summary>
    private void ReportUnknown(
        ReadOnlySpan<byte> json,
        List<string> unknownNames,
        Dictionary<string, long> startsByName,
        List<DataProperty> absentProperties,
        string path)
    {
        string place = path.Length == 0 ? "" : $" in '{path}'";

        foreach (string name in unknownNames.Distinct())
        {
            string? closeName = CloseName.Find(name, absentProperties.Select(property => property.Name));
            absentProperties.RemoveAll(property => property.Name == closeName);
            string advice = closeName is null ? "Remove it, or check its spelling." : $"Did you mean \"{closeName}\"?";
            AddProblem(json, startsByName[name], $"There is no value named \"{name}\"{place}. {advice}");
        }
    }

    private void ReportMissing(ReadOnlySpan<byte> json, List<DataProperty> absentProperties, string path, long start)
    {
        string advice = path.Length == 0 ? "Add it to the file." : "Add it to the group that starts on this line.";

        foreach (DataProperty property in absentProperties.Where(property => property.IsRequired))
        {
            string expected = property.Name == file.Origin.VersionProperty ? $"{file.Version}" : property.Shape.Expected;
            AddProblem(json, start, $"'{Join(path, property.Name)}' is missing. It must be {expected}. {advice}");
        }
    }

    private void CheckRepeated(
        ref Utf8JsonReader reader, ReadOnlySpan<byte> json, Dictionary<string, long> startsByName, string path)
    {
        string name = reader.GetString()!;

        if (!startsByName.TryAdd(name, reader.TokenStartIndex))
        {
            int firstLine = LineFinder.Find(json, startsByName[name]);
            AddProblem(ref reader, json, $"'{Join(path, name)}' is already on line {firstLine}. Remove one of them.");
        }
    }

    private void CheckNamedValues(ref Utf8JsonReader reader, ReadOnlySpan<byte> json, NamedValuesShape namedValues, string path)
    {
        Dictionary<string, long> startsByName = [];

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            string name = reader.GetString()!;
            CheckRepeated(ref reader, json, startsByName, path);
            reader.Read();
            CheckValue(ref reader, json, namedValues.Value, Join(path, name));
        }
    }

    private void CheckList(ref Utf8JsonReader reader, ReadOnlySpan<byte> json, ListShape list, string path)
    {
        for (int index = 0; reader.Read() && reader.TokenType != JsonTokenType.EndArray; index++)
        {
            CheckValue(ref reader, json, list.Item, $"{path}[{index}]");
        }
    }

    /// <summary>Returns why the data file that a text names cannot be found, or null when nothing is wrong with it.</summary>
    private string? FindMissingFile(ref Utf8JsonReader reader, DataShape shape)
    {
        bool isFileName = shape is TextShape { FileExtension: string extension }
            && reader.TokenType == JsonTokenType.String
            && reader.GetString()!.EndsWith(extension, StringComparison.Ordinal);
        return isFileName ? otherFiles?.FindMistake(reader.GetString()!)?.Message : null;
    }

    /// <summary>Returns null when a single value is good, or how to fix it.</summary>
    private static string? FindMistakeInValue(ref Utf8JsonReader reader, DataShape shape)
    {
        if (reader.TokenType == JsonTokenType.Null)
        {
            return "Give it a value. If the value may be left out, remove its name too.";
        }

        return shape switch
        {
            TextShape text => FindMistakeInText(ref reader, text),
            ChoiceShape choice => FindMistakeInChoice(ref reader, choice),
            NumberShape number => FindMistakeInNumber(ref reader, number),
            SwitchShape => reader.TokenType is JsonTokenType.True or JsonTokenType.False ? null : "Write true or false, without quotes.",
            ListShape => "Put [ before the values and ] after them.",
            _ => "Put { before the values and } after them.",
        };
    }

    private static string? FindMistakeInText(ref Utf8JsonReader reader, TextShape shape)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            return "Put the text in double quotes.";
        }

        string text = reader.GetString()!;

        if (shape.Pattern is not null && !IsWholeMatch(text, shape.Pattern))
        {
            return "Change it to fit.";
        }

        return shape.FileExtension is null || text.EndsWith(shape.FileExtension, StringComparison.Ordinal)
            ? null
            : $"Name a file that ends in {shape.FileExtension}.";
    }

    private static bool IsWholeMatch(string text, string pattern)
    {
        // In .NET, a $ also matches before a line break at the very end, which schemas do not allow.
        return !text.EndsWith('\n') && Regex.IsMatch(text, pattern, RegexOptions.CultureInvariant, LongestPatternTime);
    }

    private static string? FindMistakeInChoice(ref Utf8JsonReader reader, ChoiceShape shape)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            return "Write one of the names in double quotes.";
        }

        string name = reader.GetString()!;

        if (shape.Names.Contains(name))
        {
            return null;
        }

        return CloseName.Find(name, shape.Names) is string closeName ? $"Did you mean \"{closeName}\"?" : "Use one of those names.";
    }

    private static string? FindMistakeInNumber(ref Utf8JsonReader reader, NumberShape shape)
    {
        if (reader.TokenType == JsonTokenType.String)
        {
            bool isQuotedNumber = double.TryParse(reader.GetString(), CultureInfo.InvariantCulture, out _);
            return isQuotedNumber ? "Remove the quotes around the number." : "Write a number, without quotes.";
        }

        if (reader.TokenType != JsonTokenType.Number)
        {
            return "Write a number, without quotes.";
        }

        double number = reader.TryGetDouble(out double value) ? value : double.PositiveInfinity;

        if (number < shape.SmallestAllowed || number > shape.LargestAllowed)
        {
            bool isTooSmall = number < shape.SmallestAllowed;
            double limit = isTooSmall ? shape.SmallestAllowed : shape.LargestAllowed;
            return string.Create(CultureInfo.InvariantCulture, $"Use {limit} or {(isTooSmall ? "more" : "less")}.");
        }

        // 5.0 is refused too, because .NET cannot read it as a whole number.
        return shape.IsWhole && !IsWhole(ref reader, shape) ? "Write it without a decimal point or exponent." : null;
    }

    private static bool IsWhole(ref Utf8JsonReader reader, NumberShape shape)
    {
        return shape.Maximum > int.MaxValue ? reader.TryGetUInt64(out _) : reader.TryGetInt32(out _);
    }

    /// <summary>Shows what is in the file, shortened when it is long.</summary>
    private static string Describe(ref Utf8JsonReader reader)
    {
        return reader.TokenType switch
        {
            JsonTokenType.String => $"\"{Shorten(reader.GetString()!)}\"",
            JsonTokenType.StartObject => "a group in { }",
            JsonTokenType.StartArray => "a list in [ ]",
            _ => Shorten(Encoding.UTF8.GetString(reader.ValueSpan)),
        };
    }

    private static string Shorten(string text)
    {
        return text.Length <= LongestShownText ? text : text[..LongestShownText] + "...";
    }

    private void AddProblem(ref Utf8JsonReader reader, ReadOnlySpan<byte> json, string message)
    {
        AddProblem(json, reader.TokenStartIndex, message);
    }

    private void AddProblem(ReadOnlySpan<byte> json, long offset, string message)
    {
        problems.Add(new DataProblem(displayName, LineFinder.Find(json, offset), message));
    }

    private static string Join(string path, string name)
    {
        return path.Length == 0 ? name : $"{path}.{name}";
    }
}
