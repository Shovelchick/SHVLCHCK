using System.Text;

namespace Shvlchck.Graphics.Fonts;

/// <summary>One line of a text.</summary>
/// <param name="Start">The place of its first character in the text.</param>
/// <param name="Length">How long it is in the text, without the line break or space after it.</param>
/// <param name="Width">How wide it is, in pixels of the font's picture.</param>
internal readonly record struct TextLine(int Start, int Length, float Width);

/// <summary>Splits a text into lines, for use with <c>foreach</c>. It makes no garbage.</summary>
internal struct TextLines
{
    /// <summary>A text must fit in exactly the width that measuring it gave, although the numbers are rounded.</summary>
    private const float RoundingRoom = 1.00001f;

    private readonly Font font;
    private readonly string content;
    private readonly float widest;

    /// <summary>Where the next line starts, or null after the last line.</summary>
    private int? next = 0;

    /// <param name="font">The font that knows the widths of the characters.</param>
    /// <param name="content">The text.</param>
    /// <param name="wrapWidth">How wide a line can be, in pixels of the font's picture.</param>
    public TextLines(Font font, string content, float wrapWidth)
    {
        this.font = font;
        this.content = content;
        widest = wrapWidth * RoundingRoom;
    }

    public TextLine Current { get; private set; }

    public readonly TextLines GetEnumerator()
    {
        return this;
    }

    public bool MoveNext()
    {
        if (next is not int start)
        {
            return false;
        }

        (Current, next) = FindLine(start);
        return true;
    }

    private readonly (TextLine Line, int? Next) FindLine(int start)
    {
        float width = 0f;

        // The latest place where the line can end between two words.
        TextLine? wholeWords = null;
        int nextWord = start;

        int index = start;

        foreach (Rune character in content.AsSpan(start).EnumerateRunes())
        {
            int afterCharacter = index + character.Utf16SequenceLength;

            if (character.Value == '\n')
            {
                return (new TextLine(start, index - start, width), afterCharacter);
            }

            if (character.Value == ' ')
            {
                if (index > nextWord)
                {
                    wholeWords = new TextLine(start, index - start, width);
                }

                nextWord = afterCharacter;
            }

            float widthAfter = width + font.GetCharacter(character).Advance;

            // Every line gets at least one character, or the text would never end. Spaces may stick out.
            if (widthAfter > widest && character.Value != ' ' && index > start)
            {
                return wholeWords is TextLine line
                    ? (line, nextWord)
                    : (new TextLine(start, index - start, width), index);
            }

            width = widthAfter;
            index = afterCharacter;
        }

        return (new TextLine(start, index - start, width), null);
    }
}
