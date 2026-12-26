using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;

namespace Shvlchck.Spadework.Tests;

/// <summary>The files that are next to the tests.</summary>
internal static class TestData
{
    /// <summary>Gets the folder with the recorded tour.</summary>
    public static string Recordings { get; } = Path.Combine(AppContext.BaseDirectory, "Recordings");

    /// <summary>
    /// Gets the data that the tour was recorded with. It has its own room and numbers, so tuning the game does not break the
    /// tests that use it.
    /// </summary>
    public static string Folder { get; } = Path.Combine(Recordings, "data");

    /// <summary>Gets the files that the saved pictures were made with, so that a new look of the real game does not change them.</summary>
    public static string PictureFiles { get; } = Path.Combine(AppContext.BaseDirectory, "Pictures", "data");

    /// <summary>Reads how everything works, from the files of the real game or from copies.</summary>
    public static RoomRules ReadRules(GameData data)
    {
        return new RoomRules(
            FeelFile.Read(data, data.ReadGameFile().StepsPerSecond), RulesFile.Read(data), CreaturesFile.Read(data).Rules);
    }
}
