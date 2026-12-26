using System.Globalization;
using System.Text;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Jukebox;

/// <summary>Changes names that come from the player, so that the font can draw them. Drawing any other character is an error.</summary>
/// <param name="font">The font. It needs no graphics card.</param>
internal sealed class DrawableText(Font font)
{
    private const string Ellipsis = "...";
    private const char Replacement = '?';

    /// <summary>Leaves out accents, and puts a question mark in the place of any other character that the font does not have.</summary>
    /// <param name="name">The name, such as that of a file or a state.</param>
    /// <param name="fallback">What to show when the font has no character of the name.</param>
    /// <param name="longest">The most characters to show. A longer name ends in three dots.</param>
    public string Convert(string name, string fallback, int longest)
    {
        StringBuilder converted = new();
        bool hasOwnCharacter = false;

        foreach (Rune character in name.EnumerateRunes())
        {
            string? drawable = FindDrawable(character);
            hasOwnCharacter |= !string.IsNullOrWhiteSpace(drawable);
            converted.Append(drawable ?? Replacement.ToString());
        }

        return hasOwnCharacter ? Shorten(converted.ToString().Trim(), longest) : fallback;
    }

    /// <summary>Gives the character as the font can draw it, or null when it cannot.</summary>
    private string? FindDrawable(Rune character)
    {
        // A line break would move the rest of the name out of its place.
        if (Rune.IsWhiteSpace(character))
        {
            return " ";
        }

        string text = character.ToString();
        return font.CanDraw(text) ? text : FindWithoutAccent(text);
    }

    /// <summary>Many letters with an accent are a plain letter and a mark that follows it.</summary>
    private string? FindWithoutAccent(string text)
    {
        string letters = string.Concat(text.Normalize(NormalizationForm.FormD).EnumerateRunes().Where(part => !IsMark(part)));
        return letters.Length > 0 && font.CanDraw(letters) ? letters : null;
    }

    private static bool IsMark(Rune character)
    {
        return Rune.GetUnicodeCategory(character) == UnicodeCategory.NonSpacingMark;
    }

    private static string Shorten(string text, int longest)
    {
        return text.Length <= longest ? text : text[..Math.Max(0, longest - Ellipsis.Length)].TrimEnd() + Ellipsis;
    }
}
