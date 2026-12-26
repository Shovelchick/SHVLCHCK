using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>The contents of <c>areas.json</c>: which areas there are.</summary>
internal sealed record AreasFile
{
    public const string FileName = "areas.json";

    public static DataFormat<AreasFile> Format { get; } = new(
        "areas", version: 1, "The areas of the game.", DeepSettJson.Default.AreasFile);

    [DataValue("The files of the areas. The game begins in the first one, and a development key goes to the next one.", FileExtension = ".json")]
    public required IReadOnlyList<string> Areas { get; init; }

    /// <summary>Reads the file and checks it.</summary>
    /// <exception cref="ShvlchckException">Thrown when the file has a mistake.</exception>
    public static AreasFile Read(GameData data)
    {
        AreasFile file = data.Read(FileName, Format);
        return file.Areas.Count > 0 ? file : throw DataMistake.In(FileName, "'areas' is empty. Name at least one file from the folder areas.");
    }
}
