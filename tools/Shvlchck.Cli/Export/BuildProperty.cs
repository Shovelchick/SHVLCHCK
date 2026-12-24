using System.Text;

namespace Shvlchck.Cli.Export;

/// <summary>Gives values to the build on the command line.</summary>
internal static class BuildProperty
{
    private const string HarmlessPunctuation = " .-_";

    /// <summary>Writes an argument that sets a property to exactly this text.</summary>
    /// <remarks>Without this, a comma or semicolon in a title would start another property, and a $ could stand for one.</remarks>
    public static string Set(string name, string value)
    {
        StringBuilder argument = new($"-p:{name}=");

        foreach (char character in value)
        {
            bool isSpecial = char.IsAscii(character)
                && !char.IsAsciiLetterOrDigit(character)
                && !HarmlessPunctuation.Contains(character);

            if (isSpecial)
            {
                argument.Append('%').Append(((int)character).ToString("X2"));
            }
            else
            {
                argument.Append(character);
            }
        }

        return argument.ToString();
    }
}
