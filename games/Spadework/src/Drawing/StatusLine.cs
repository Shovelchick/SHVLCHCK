using System.Globalization;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The line that says how many hits and seeds she has. It is written again only when something changed.</summary>
/// <param name="look">The words.</param>
internal sealed class StatusLine(TextsLook look)
{
    private (int Hits, int Seeds, bool HasGoldenEgg, bool IsFinished, bool IsLastLevel, LevelContents Contents)? written;
    private string content = "";

    /// <param name="room">The level as it is now.</param>
    /// <param name="isLastLevel">Whether no other level comes after this one.</param>
    public string GetContent(RoomRun room, bool isLastLevel)
    {
        (int, int, bool, bool, bool, LevelContents) current = (
            room.Health.HitsLeft,
            room.Collectables.SeedCount,
            room.Collectables.HasGoldenEgg,
            room.IsFinished,
            isLastLevel,
            room.Level.Contents);

        if (written != current)
        {
            written = current;
            content = Write(room, isLastLevel);
        }

        return content;
    }

    private string Write(RoomRun room, bool isLastLevel)
    {
        string finished = isLastLevel ? look.FinishedLast : look.Finished;
        return (room.IsFinished ? finished : look.Status)
            .Replace("{hits}", Format(room.Health.HitsLeft), StringComparison.Ordinal)
            .Replace("{seeds}", Format(room.Collectables.SeedCount), StringComparison.Ordinal)
            .Replace("{allSeeds}", Format(room.Level.Contents.Seeds.Count), StringComparison.Ordinal)
            .Replace(
                "{goldenEgg}", room.Collectables.HasGoldenEgg ? look.GoldenEggFound : look.GoldenEggMissing, StringComparison.Ordinal);
    }

    private static string Format(int number)
    {
        return number.ToString(CultureInfo.InvariantCulture);
    }
}
