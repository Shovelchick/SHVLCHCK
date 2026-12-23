using System.Buffers;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Shvlchck.Core;

/// <summary>Lets data files write a <see cref="Color"/> as text, such as "#2b2b2b". Colors use it by themselves.</summary>
/// <remarks>
/// After the # come two hexadecimal digits each for red, green and blue. Two more digits for alpha make the color
/// see-through.
/// </remarks>
public sealed class DataColorConverter : JsonConverter<Color>
{
    internal const string Pattern = "^#([0-9a-fA-F]{6}|[0-9a-fA-F]{8})$";

    internal const string PatternMeaning = "a color such as \"#2b2b2b\", or \"#2b2b2b80\" for one that is half see-through";

    private const float LargestPart = 255f;

    /// <summary>Reads a color.</summary>
    /// <param name="reader">The reader, which is at the text.</param>
    /// <param name="typeToConvert">Always <see cref="Color"/>.</param>
    /// <param name="options">Not used.</param>
    /// <returns>The color.</returns>
    /// <exception cref="JsonException">
    /// Thrown when the text is not a color.
    /// </exception>
    public override Color Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        string? text = reader.TokenType == JsonTokenType.String ? reader.GetString() : null;
        bool isColor = text is { Length: 7 or 9 } && text[0] == '#' && text.AsSpan(1).IndexOfAnyExcept(HexadecimalDigits) < 0;

        if (!isColor)
        {
            throw new JsonException($"The value must be {PatternMeaning}.");
        }

        float alpha = text!.Length == 9 ? ReadPart(text, 7) : 1f;
        return new Color(ReadPart(text, 1), ReadPart(text, 3), ReadPart(text, 5), alpha);
    }

    /// <summary>Writes a color. Each part is rounded to one of 256 steps.</summary>
    /// <param name="writer">Where to write it.</param>
    /// <param name="value">The color.</param>
    /// <param name="options">Not used.</param>
    public override void Write(Utf8JsonWriter writer, Color value, JsonSerializerOptions options)
    {
        ArgumentNullException.ThrowIfNull(writer);
        string solid = $"#{ToByte(value.Red):x2}{ToByte(value.Green):x2}{ToByte(value.Blue):x2}";
        byte alpha = ToByte(value.Alpha);
        writer.WriteStringValue(alpha == byte.MaxValue ? solid : $"{solid}{alpha:x2}");
    }

    private static SearchValues<char> HexadecimalDigits { get; } =
        SearchValues.Create("0123456789abcdefABCDEF");

    private static float ReadPart(string text, int start)
    {
        return byte.Parse(text.AsSpan(start, 2), NumberStyles.AllowHexSpecifier, CultureInfo.InvariantCulture) / LargestPart;
    }

    private static byte ToByte(float part)
    {
        return (byte)MathF.Round(Math.Clamp(part, 0f, 1f) * LargestPart);
    }
}
