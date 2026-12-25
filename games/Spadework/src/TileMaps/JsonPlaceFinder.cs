using System.Text;
using System.Text.Json;

namespace Shvlchck.Games.Spadework.TileMaps;

/// <summary>Finds the line and column of something in a JSON file, for mistakes that are noticed after the file was read.</summary>
/// <remarks>The file must be known to be right as JSON, and to have what is looked for.</remarks>
internal static class JsonPlaceFinder
{
    /// <summary>A character that is written as a backslash and four digits, such as <c>\u0041</c>.</summary>
    private const int LengthOfCodeEscape = 6;

    private const int LengthOfShortEscape = 2;

    /// <summary>Finds a character of a text in a list.</summary>
    /// <param name="file">The contents of the file.</param>
    /// <param name="listPath">The names that lead to the list, with dots between them, such as <c>map.rows</c>.</param>
    /// <param name="item">Which text of the list, counted from 0.</param>
    /// <param name="character">Which character of the text, counted from 0. The one after the last is its closing quote.</param>
    public static FilePlace FindCharacter(ReadOnlySpan<byte> file, string listPath, int item, int character)
    {
        ReadOnlySpan<byte> json = SkipByteOrderMark(file);
        Utf8JsonReader reader = MoveToValue(json, listPath);

        for (int index = 0; index <= item; index++)
        {
            reader.Read();
        }

        string writtenText = Encoding.UTF8.GetString(reader.ValueSpan);
        FilePlace openingQuote = GetPlace(json, (int)reader.TokenStartIndex);
        return openingQuote with { Column = openingQuote.Column + 1 + GetWrittenLength(writtenText, character) };
    }

    /// <summary>Finds a value in a group.</summary>
    /// <param name="file">The contents of the file.</param>
    /// <param name="groupPath">The names that lead to the group, with dots between them, such as <c>map.legend</c>.</param>
    /// <param name="name">The name of the value.</param>
    /// <returns>The place of the name's first character.</returns>
    public static FilePlace FindName(ReadOnlySpan<byte> file, string groupPath, string name)
    {
        ReadOnlySpan<byte> json = SkipByteOrderMark(file);
        Utf8JsonReader reader = MoveToValue(json, groupPath);
        MoveToName(ref reader, name);
        FilePlace openingQuote = GetPlace(json, (int)reader.TokenStartIndex);
        return openingQuote with { Column = openingQuote.Column + 1 };
    }

    /// <summary>Finds the beginning of a value.</summary>
    /// <param name="file">The contents of the file.</param>
    /// <param name="path">The names that lead to the value, with dots between them, such as <c>map.rows</c>.</param>
    public static FilePlace FindValue(ReadOnlySpan<byte> file, string path)
    {
        ReadOnlySpan<byte> json = SkipByteOrderMark(file);
        return GetPlace(json, (int)MoveToValue(json, path).TokenStartIndex);
    }

    private static Utf8JsonReader MoveToValue(ReadOnlySpan<byte> json, string path)
    {
        Utf8JsonReader reader = new(json);
        reader.Read();

        foreach (string name in path.Split('.'))
        {
            MoveToName(ref reader, name);
            reader.Read();
        }

        return reader;
    }

    private static void MoveToName(ref Utf8JsonReader reader, string name)
    {
        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            if (reader.ValueTextEquals(name))
            {
                return;
            }

            reader.Skip();
        }

        throw new ArgumentException($"The file has nothing that is named '{name}' there.", nameof(name));
    }

    /// <summary>Counts how much room the first characters of a text take in the file, where some are written as an escape.</summary>
    private static int GetWrittenLength(string writtenText, int characters)
    {
        int length = 0;

        for (int count = 0; count < characters; count++)
        {
            length += writtenText[length] != '\\' ? 1 : writtenText[length + 1] == 'u' ? LengthOfCodeEscape : LengthOfShortEscape;
        }

        return length;
    }

    private static FilePlace GetPlace(ReadOnlySpan<byte> json, int offset)
    {
        ReadOnlySpan<byte> before = json[..offset];
        int lineStart = before.LastIndexOf((byte)'\n') + 1;
        return new FilePlace(before.Count((byte)'\n') + 1, Encoding.UTF8.GetCharCount(before[lineStart..]) + 1);
    }

    /// <summary>Some editors put these three invisible bytes at the beginning of a file.</summary>
    private static ReadOnlySpan<byte> SkipByteOrderMark(ReadOnlySpan<byte> file)
    {
        return file.StartsWith(Encoding.UTF8.Preamble) ? file[Encoding.UTF8.Preamble.Length..] : file;
    }
}
