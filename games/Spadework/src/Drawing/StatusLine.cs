using System.Globalization;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The line that says how many hits and seeds she has. It is written again only when something changed.</summary>
/// <param name="look">The words.</param>
internal sealed class StatusLine(TextsLook look)
{
    private (int Hits, int Seeds, bool HasGoldenEgg, LevelContents Contents)? written;
    private string content = "";

    /// <param name="room">The level as it is now.</param>
    public string GetContent(RoomRun room)
    {
        (int, int, bool, LevelContents) current = (
            room.Health.HitsLeft, room.Collectables.SeedCount, room.Collectables.HasGoldenEgg, room.Level.Contents);

        if (written != current)
        {
            written = current;
            content = Write(room);
        }

        return content;
    }

    private string Write(RoomRun room)
    {
        return look.Status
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
