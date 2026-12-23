using Shvlchck.Graphics.Fonts;

namespace Shvlchck.Graphics.Tests;

/// <summary>Makes fonts whose sizes are easy to calculate with.</summary>
internal static class TestFonts
{
    public const int PictureWidth = 64;
    public const int PictureHeight = 64;

    /// <summary>A line is 20 pixels high. The letters are 10 wide, "i" is 4 wide and a space is 5 wide.</summary>
    public static Font Create(SpriteSheet? sheet = null)
    {
        Dictionary<string, FontCharacter> characters = [];

        foreach (char letter in "abcdefg")
        {
            characters.Add(letter.ToString(), CreateCharacter(advance: 10f));
        }

        characters.Add("i", CreateCharacter(advance: 4f));
        characters.Add(" ", CreateCharacter(advance: 5f) with { Width = 0, Height = 0 });
        characters.Add("😀", CreateCharacter(advance: 20f));
        return Font.Create("test.json", CreateFile(characters), PictureWidth, PictureHeight, sheet);
    }

    public static FontFile CreateFile(Dictionary<string, FontCharacter> characters)
    {
        return new FontFile { Picture = "test.png", LineHeight = 20, Characters = characters };
    }

    /// <summary>The picture is 8 by 16 pixels, and starts 1 to the right and 2 below the place of the character.</summary>
    public static FontCharacter CreateCharacter(float advance)
    {
        return new FontCharacter { X = 32, Y = 16, Width = 8, Height = 16, Left = 1f, Top = 2f, Advance = advance };
    }
}
