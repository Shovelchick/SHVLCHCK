using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Platforming;

namespace Shvlchck.Games.Spadework;

/// <summary>Everything that the data files say, read and checked at the same time so that it fits together.</summary>
/// <param name="Feel">How moving feels.</param>
/// <param name="Look">How everything looks.</param>
/// <param name="Level">The room.</param>
internal sealed record RoomFiles(CharacterFeel Feel, LookFile Look, Level Level)
{
    private const string LevelFileName = "levels/test-room.json";

    /// <exception cref="ShvlchckException">Thrown when a file has mistakes.</exception>
    public static RoomFiles Read(GameData data, int stepsPerSecond)
    {
        CharacterFeel feel = FeelFile.Read(data, stepsPerSecond);
        return new RoomFiles(feel, data.Read(LookFile.FileName, LookFile.Format), Level.Read(data, LevelFileName, feel.Size));
    }
}
