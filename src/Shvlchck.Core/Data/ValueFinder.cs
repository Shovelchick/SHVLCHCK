using System.Globalization;
using System.Text.Json;

namespace Shvlchck.Core.Data;

/// <summary>Finds the line of a value from its path, for mistakes that are noticed after the whole file was read.</summary>
internal static class ValueFinder
{
    /// <param name="contents">The bytes of a file that is known to be JSON.</param>
    /// <param name="path">Where the value is, such as "bricks[3].hits".</param>
    /// <returns>The line, starting at 1. When the value is missing, it is the line of the group that should have it.</returns>
    public static int FindLine(ReadOnlySpan<byte> contents, string path)
    {
        ReadOnlySpan<byte> json = DataFileChecker.SkipByteOrderMark(contents);
        Utf8JsonReader reader = new(json);
        reader.Read();
        long start = reader.TokenStartIndex;

        foreach (string step in path.Replace("[", ".[", StringComparison.Ordinal).Split('.'))
        {
            bool isFound = step.StartsWith('[')
                ? MoveToItem(ref reader, int.Parse(step.AsSpan(1..^1), CultureInfo.InvariantCulture))
                : MoveToNamedValue(ref reader, step);

            if (!isFound)
            {
                break;
            }

            start = reader.TokenStartIndex;
        }

        return LineFinder.Find(json, start);
    }

    private static bool MoveToNamedValue(ref Utf8JsonReader reader, string name)
    {
        if (reader.TokenType != JsonTokenType.StartObject)
        {
            return false;
        }

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            bool isWanted = reader.ValueTextEquals(name);
            reader.Read();

            if (isWanted)
            {
                return true;
            }

            reader.Skip();
        }

        return false;
    }

    private static bool MoveToItem(ref Utf8JsonReader reader, int index)
    {
        if (reader.TokenType != JsonTokenType.StartArray)
        {
            return false;
        }

        while (reader.Read() && reader.TokenType != JsonTokenType.EndArray)
        {
            if (index == 0)
            {
                return true;
            }

            index--;
            reader.Skip();
        }

        return false;
    }
}
