using System.Text;
using Shvlchck.Core;
using Shvlchck.Graphics.Fonts;

namespace Shvlchck.Graphics;

/// <summary>Pictures of characters, for drawing a <see cref="Text"/>.</summary>
/// <remarks>
/// A font is a JSON file and a PNG picture in the game's data folder. The JSON file says where each character is in the
/// picture. Its schema is <c>schemas/font.schema.json</c>.
/// </remarks>
public sealed class Font
{
    private readonly string name;
    private readonly Dictionary<Rune, FontCharacter> characters;
    private readonly SpriteSheet? sheet;

    private Font(string name, int lineHeight, Dictionary<Rune, FontCharacter> characters, SpriteSheet? sheet)
    {
        this.name = name;
        this.characters = characters;
        this.sheet = sheet;
        LineHeight = lineHeight;
    }

    /// <summary>In pixels of the font's picture.</summary>
    internal int LineHeight { get; }

    /// <summary>The picture with the characters.</summary>
    internal SpriteSheet Sheet => sheet ?? throw new InvalidOperationException(
        $"The font '{name}' was loaded without a graphics card, so it can only measure. Give Font.Load the graphics card.");

    /// <summary>Reads a font from the game's data.</summary>
    /// <param name="data">The game's data.</param>
    /// <param name="name">The name of the font's JSON file, such as "fonts/plain.json".</param>
    /// <param name="graphics">The graphics card, or null for a font that can only measure, such as in a test.</param>
    /// <returns>The font.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when a file is missing or wrong, or a character is not inside the picture.
    /// </exception>
    public static Font Load(GameData data, string name, GraphicsDevice? graphics)
    {
        ArgumentNullException.ThrowIfNull(data);
        FontFile file = data.Read(name, FontFile.Format);
        Image picture = Image.FromPng(data.ReadBytes(file.Picture), file.Picture);
        SpriteSheet? sheet = graphics is null ? null : new SpriteSheet(graphics.CreateTexture(picture), pixelsPerUnit: 1f);
        return Create(name, file, picture.Width, picture.Height, sheet);
    }

    /// <summary>Finds out whether the font has all the characters of a text.</summary>
    /// <param name="content">The text.</param>
    /// <returns>True when the text can be measured and drawn.</returns>
    public bool CanDraw(string content)
    {
        ArgumentNullException.ThrowIfNull(content);

        foreach (Rune character in content.EnumerateRunes())
        {
            if (character.Value != '\n' && !characters.ContainsKey(character))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes a font from the contents of its files.</summary>
    internal static Font Create(string name, FontFile file, int pictureWidth, int pictureHeight, SpriteSheet? sheet)
    {
        Dictionary<Rune, FontCharacter> characters = [];

        foreach ((string text, FontCharacter character) in file.Characters)
        {
            if (!Rune.TryGetRuneAt(text + " ", 0, out Rune rune) || rune.Utf16SequenceLength != text.Length)
            {
                throw CreateMistake(name, $"\"{text}\" is not a single character. Give each character its own entry.");
            }

            if (character.HasPicture && !character.Region.IsInside(pictureWidth, pictureHeight))
            {
                throw CreateMistake(
                    name,
                    $"The character \"{text}\" is not inside the picture '{file.Picture}', which is {pictureWidth} by "
                        + $"{pictureHeight} pixels. Correct its x, y, width or height.");
            }

            characters.Add(rune, character);
        }

        return new Font(name, file.LineHeight, characters, sheet);
    }

    internal FontCharacter GetCharacter(Rune character)
    {
        return characters.TryGetValue(character, out FontCharacter? found) ? found : throw new ShvlchckException(
            GraphicsErrorCodes.MissingCharacter,
            $"The font '{name}' has no character '{character}' (U+{character.Value:X4}). Add it to the font, or use other words. "
                + "For words that the player can choose, ask Font.CanDraw first.");
    }

    private static ShvlchckException CreateMistake(string name, string problem)
    {
        return new ShvlchckException(GraphicsErrorCodes.WrongFont, $"The font '{name}' cannot be used. {problem}");
    }
}
