using Shvlchck.Core;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>The contents of <c>levels.json</c>: which levels there are.</summary>
internal sealed record LevelListFile
{
    public const string FileName = "levels.json";

    public static DataFormat<LevelListFile> Format { get; } = new(
        "levels", version: 1, "The levels of the game, in their order.", SpadeworkJson.Default.LevelListFile);

    /// <summary>Reads the list. There is at least one level for players.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static LevelListFile Read(GameData data)
    {
        LevelListFile list = data.Read(FileName, Format);
        return list.Levels.Count > 0 ? list : throw DataMistake.In(FileName, "'levels' needs at least one level.");
    }

    [DataValue(
        "The files of the levels that players have, in their order. The game starts with the first one, and after each one comes the next.",
        FileExtension = ".json")]
    public required IReadOnlyList<string> Levels { get; init; }

    [DataValue(
        "The files of levels for trying things out. Only the key that goes to the next level reaches them, so the players of an exported "
            + "game never get to them. Leave it out when there are none.",
        FileExtension = ".json")]
    public IReadOnlyList<string>? TestLevels { get; init; }

    /// <summary>Gives the files of the levels that can be reached, those of the players first.</summary>
    /// <param name="withTestLevels">Whether the levels for trying things out count too.</param>
    public IReadOnlyList<string> GetFileNames(bool withTestLevels)
    {
        return withTestLevels && TestLevels is not null ? [.. Levels, .. TestLevels] : Levels;
    }
}
