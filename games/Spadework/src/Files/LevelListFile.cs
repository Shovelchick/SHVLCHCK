using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>levels.json</c>: which levels there are.</summary>
internal sealed record LevelListFile
{
    public const string FileName = "levels.json";

    public static DataFormat<LevelListFile> Format { get; } = new(
        "levels", version: 1, "The levels of the game, in their order.", SpadeworkJson.Default.LevelListFile);

    /// <summary>Reads the names of the files of all levels. There is at least one.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static IReadOnlyList<string> Read(GameData data)
    {
        IReadOnlyList<string> levels = data.Read(FileName, Format).Levels;
        return levels.Count > 0 ? levels : throw DataMistake.In(FileName, "'levels' needs at least one level.");
    }

    [DataValue("The files of the levels. The game starts with the first one.", FileExtension = ".json")]
    public required IReadOnlyList<string> Levels { get; init; }
}
