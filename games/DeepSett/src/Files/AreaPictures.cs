using Shvlchck.Core;

namespace Shvlchck.Games.DeepSett.Files;

/// <summary>Everything that has a picture and can be in an area, for finding a mark that means nothing.</summary>
/// <param name="Grounds">The grounds and walls of each place.</param>
/// <param name="Things">Houses, trees and so on.</param>
/// <param name="Villagers">The marks of the villagers.</param>
internal sealed record AreaPictures(GroundsFile Grounds, ThingsFile Things, IReadOnlyCollection<string> Villagers)
{
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake.</exception>
    public static AreaPictures Read(GameData data, LookFile look)
    {
        return new AreaPictures(
            data.Read(GroundsFile.FileName, GroundsFile.Format),
            data.Read(ThingsFile.FileName, ThingsFile.Format),
            [.. look.Villagers.Animations.Keys]);
    }
}
