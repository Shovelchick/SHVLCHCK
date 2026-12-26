using Shvlchck.Core;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>One layer behind the level with its picture.</summary>
/// <param name="Look">How it moves.</param>
/// <param name="Picture">The picture.</param>
internal sealed record BackgroundPicture(BackgroundLayerLook Look, Image Picture)
{
    /// <exception cref="ShvlchckException">Thrown when the picture is missing or damaged.</exception>
    public static BackgroundPicture Read(GameData data, BackgroundLayerLook look)
    {
        return new BackgroundPicture(look, Image.Load(data, look.Picture));
    }
}
