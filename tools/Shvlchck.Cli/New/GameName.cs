using System.Text.RegularExpressions;

namespace Shvlchck.Cli.New;

/// <summary>The name of a new game, in each of the ways it is written.</summary>
internal sealed partial class GameName
{
    /// <summary>The class of the game SpaceRocks is SpaceRocksGame.</summary>
    private const string ClassEnding = "Game";

    /// <summary>A game's namespace ends with its name, which would hide the thing with the same name from the game's code.</summary>
    private static readonly string[] TakenNames =
    [
        "Array", "Audio", "Camera", "Color", "Console", "Convert", "Core", "Engine", "Enum", "Environment", "Exception", "File",
        "Font", "Frame", "Func", "Action", "Game", "Graphics", "Image", "Math", "Mesh", "Object", "Path", "Platform", "Random",
        "Rules", "Shvlchck", "Sound", "Sprite", "String", "System", "Task", "Text", "Texture", "Type",
    ];

    /// <exception cref="NewGameException">The name cannot be used.</exception>
    public GameName(string name)
    {
        if (!AllowedNames().IsMatch(name))
        {
            throw new NewGameException(
                $"'{name}' cannot be the name of a game. Start with an uppercase letter, and use only the letters A to Z and "
                    + "digits, such as SpaceRocks. The title that players see can be changed later.");
        }

        if (name.Length > ClassEnding.Length && name.EndsWith(ClassEnding, StringComparison.Ordinal))
        {
            throw new NewGameException(
                $"Leave out '{ClassEnding}' at the end of '{name}', because the engine adds it to the name of the game's class: "
                    + $"{name[..^ClassEnding.Length]}.");
        }

        if (TakenNames.Contains(name))
        {
            throw new NewGameException($"'{name}' is already the name of something in C# or in the engine. Add a word, such as {name}Quest.");
        }

        Code = name;
        Title = WordStarts().Replace(name, " ");
        Id = Title.Replace(' ', '-').ToLowerInvariant();
    }

    /// <summary>The name in the code and of the folders, such as SpaceRocks.</summary>
    public string Code { get; }

    /// <summary>The name that players see, such as Space Rocks.</summary>
    public string Title { get; }

    /// <summary>The name in game.json, such as space-rocks.</summary>
    public string Id { get; }

    [GeneratedRegex("^[A-Z][A-Za-z0-9]*\\z")]
    private static partial Regex AllowedNames();

    /// <summary>The places before an uppercase letter that follows a lowercase letter or a digit.</summary>
    [GeneratedRegex("(?<=[a-z0-9])(?=[A-Z])")]
    private static partial Regex WordStarts();
}
