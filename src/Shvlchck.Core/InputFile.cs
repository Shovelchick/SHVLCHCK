namespace Shvlchck.Core;

/// <summary>The contents of <c>input.json</c>, which says how a player controls the game.</summary>
/// <remarks><see cref="GameData.ReadInputFile"/> reads it.</remarks>
public sealed record InputFile
{
    /// <summary>The name of the file in the data folder.</summary>
    public const string FileName = "input.json";

    /// <summary>Gets the format of the file.</summary>
    public static DataFormat<InputFile> Format { get; } = new(
        "input", version: 1, "What a player can do in a game, and the keys and buttons for it.", EngineJson.Default.InputFile);

    /// <summary>Gets the keys, buttons and stick directions for each action.</summary>
    [DataValue(
        "The actions of the game, such as \"move-left\", each with the keys, buttons and stick directions that do it. The game's "
            + "code uses the names of the actions. A control can belong to several actions.")]
    public required IReadOnlyDictionary<string, IReadOnlyList<InputControl>> Actions { get; init; }
}
