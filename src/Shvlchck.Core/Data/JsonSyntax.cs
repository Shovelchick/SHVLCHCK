using System.Text;
using System.Text.Json;

namespace Shvlchck.Core.Data;

/// <summary>Checks whether text is JSON at all, and explains the first place where it is not.</summary>
/// <remarks>.NET's reader finds the place. The explanations are ours, because .NET's are written for programmers.</remarks>
internal static class JsonSyntax
{
    private const string ValueAdvice =
        "Values are text in double quotes, numbers, true, false, lists in [ ] or groups in { }.";

    /// <summary>Returns null when the text is JSON.</summary>
    public static SyntaxMistake? FindMistake(ReadOnlySpan<byte> json)
    {
        if (json.IndexOfAnyExcept(" \t\r\n"u8) < 0)
        {
            return new SyntaxMistake(0, "The file is empty. Write its values between { and }.");
        }

        Utf8JsonReader reader = new(json);
        Stack<JsonTokenType> openGroups = new();
        long endOfLastToken = 0;

        try
        {
            while (reader.Read())
            {
                FollowGroups(openGroups, reader.TokenType);
                endOfLastToken = reader.BytesConsumed;
            }

            return null;
        }
        catch (JsonException exception)
        {
            int tokenStart = SkipWhiteSpace(json, (int)reader.BytesConsumed);
            int offset = FindOffset(json, exception);

            if (offset >= json.Length)
            {
                return new SyntaxMistake(
                    json.Length, "The file ends too early. Add the missing closing \", ] or } at the end.");
            }

            bool isFinished = endOfLastToken > 0 && openGroups.Count == 0;
            // The reader takes a name and its colon together, so only a name without a colon can come before the mistake.
            bool isAfterName = SkipWhiteSpace(json, (int)endOfLastToken) < offset;
            return ExplainText(json, tokenStart, offset)
                ?? (isFinished ? ExplainExtra(json, offset) : null)
                ?? ExplainPunctuation(json, offset, isAfterName, openGroups)
                ?? ExplainValue(json, tokenStart, offset);
        }
    }

    private static void FollowGroups(Stack<JsonTokenType> openGroups, JsonTokenType token)
    {
        if (token is JsonTokenType.StartObject or JsonTokenType.StartArray)
        {
            openGroups.Push(token);
        }
        else if (token is JsonTokenType.EndObject or JsonTokenType.EndArray)
        {
            openGroups.Pop();
        }
    }

    private static int FindOffset(ReadOnlySpan<byte> json, JsonException exception)
    {
        int offset = 0;

        for (long line = 0; line < exception.LineNumber; line++)
        {
            offset += json[offset..].IndexOf((byte)'\n') + 1;
        }

        return Math.Min(offset + (int)(exception.BytePositionInLine ?? 0), json.Length);
    }

    /// <summary>Explains mistakes inside double quotes.</summary>
    private static SyntaxMistake? ExplainText(ReadOnlySpan<byte> json, int tokenStart, int offset)
    {
        if (json[tokenStart] != '"' || offset == tokenStart)
        {
            return null;
        }

        return json[offset] switch
        {
            (byte)'\n' or (byte)'\r' => new SyntaxMistake(
                offset, "The text on this line has no closing double quote. Add it. To break a line inside text, write \\n."),
            (byte)'\t' => new SyntaxMistake(offset, "There is a tab inside the text. Write \\t instead."),
            < 0x20 => new SyntaxMistake(offset, "There is an invisible control character inside the text. Remove it."),
            _ => new SyntaxMistake(
                offset, "A backslash in text starts a special character, and this is not one. For a plain backslash, write \\\\."),
        };
    }

    private static SyntaxMistake ExplainExtra(ReadOnlySpan<byte> json, int offset)
    {
        return new SyntaxMistake(
            offset, $"There is {Quote((char)json[offset])} after the end of the data. Remove everything after the last }}.");
    }

    private static SyntaxMistake? ExplainPunctuation(
        ReadOnlySpan<byte> json, int offset, bool isAfterName, Stack<JsonTokenType> openGroups)
    {
        char found = (char)json[offset];
        int previousOffset = json[..offset].LastIndexOfAnyExcept(" \t\r\n"u8);
        char previous = previousOffset < 0 ? '\0' : (char)json[previousOffset];
        bool isGroup = openGroups.TryPeek(out JsonTokenType openGroup) && openGroup == JsonTokenType.StartObject;

        if (found == '/')
        {
            return new SyntaxMistake(offset, "Comments are not allowed in data files. Remove it.");
        }

        if (found == '\'')
        {
            return new SyntaxMistake(offset, "Single quotes are not allowed. Use double quotes (\") instead.");
        }

        if (previous == ',' && (found is '}' or ']'))
        {
            return new SyntaxMistake(previousOffset, $"There is a comma before the closing {found}. Remove the comma.");
        }

        if (previous == ':' && (found is '}' or ','))
        {
            return new SyntaxMistake(previousOffset, $"There is no value after the colon. {ValueAdvice}");
        }

        if (previous == ',' && found == ',')
        {
            return new SyntaxMistake(offset, "There are two commas in a row. Remove one.");
        }

        if (isAfterName && previous == '"')
        {
            return new SyntaxMistake(previousOffset, "There is no colon after the name. Write it between the name and its value.");
        }

        if (isGroup && (previous is '{' or ','))
        {
            return new SyntaxMistake(
                offset, $"Expected a name in double quotes, but found {Quote(found)}. Names look like this: \"title\".");
        }

        if (found is '}' or ']' && previous is not ('.' or '-' or 'e' or 'E' or '+'))
        {
            string expected = isGroup ? "}" : "]";
            return new SyntaxMistake(offset, $"Found {Quote(found)}, but the open group must be closed with {expected} first.");
        }

        bool isAfterValue = previous is '"' or '}' or ']' || previousOffset + 1 < offset;
        return isAfterValue && previous is not (':' or ',' or '[' or '{' or '\0')
            ? ExplainMissingComma(json, offset, previousOffset)
            : null;
    }

    private static SyntaxMistake? ExplainMissingComma(ReadOnlySpan<byte> json, int offset, int previousOffset)
    {
        // A space right after a word means that the word itself is wrong, not that a comma is missing.
        return json[offset] is (byte)' ' or (byte)'\t' or (byte)'\r' or (byte)'\n'
            ? null
            : new SyntaxMistake(previousOffset, "There is no comma after this value, but another one follows. Add a comma.");
    }

    private static SyntaxMistake ExplainValue(ReadOnlySpan<byte> json, int tokenStart, int offset)
    {
        string word = ReadWord(json[tokenStart..]);

        if (word.Length == 0)
        {
            string problem = json[tokenStart] is (byte)'{' or (byte)'['
                ? "The groups and lists are nested too deeply. Use fewer levels."
                : $"Found {Quote((char)json[tokenStart])} where a value should be. {ValueAdvice}";
            return new SyntaxMistake(tokenStart, problem);
        }

        if (word.ToLowerInvariant() is "true" or "false" or "null")
        {
            return new SyntaxMistake(tokenStart, $"Found {word}. Write {word.ToLowerInvariant()}, in lowercase.");
        }

        if (char.IsAsciiDigit(word[0]) || word[0] is '+' or '-' or '.')
        {
            return new SyntaxMistake(offset, $"{word} is not written as a number should be. Numbers look like 5, -3 or 0.25.");
        }

        return new SyntaxMistake(tokenStart, $"Found {word} without quotes. {ValueAdvice}");
    }

    /// <summary>Reads up to the next space or punctuation mark.</summary>
    private static string ReadWord(ReadOnlySpan<byte> json)
    {
        const int LongestWord = 40;
        int length = json.IndexOfAny(" \t\r\n,:[]{}\"/"u8);
        ReadOnlySpan<byte> word = length < 0 ? json : json[..length];
        return Encoding.UTF8.GetString(word[..Math.Min(word.Length, LongestWord)]);
    }

    private static int SkipWhiteSpace(ReadOnlySpan<byte> json, int start)
    {
        int length = json[start..].IndexOfAnyExcept(" \t\r\n"u8);
        return length < 0 ? json.Length : start + length;
    }

    private static string Quote(char found)
    {
        return char.IsAscii(found) && !char.IsControl(found) ? $"'{found}'" : "an unexpected character";
    }
}

/// <summary>A place where a file stops being JSON.</summary>
/// <param name="Offset">How many bytes come before it.</param>
/// <param name="Message">What is wrong and how to fix it.</param>
internal sealed record SyntaxMistake(int Offset, string Message);
