using Shvlchck.Core;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Files;

/// <summary>A file in <c>animations/</c> with its picture, read and checked together.</summary>
/// <param name="Entry">The contents of the file.</param>
/// <param name="Picture">The picture with all frames.</param>
/// <param name="Animations">The animations.</param>
internal sealed record AnimationsFile(AnimationSheetEntry Entry, Image Picture, AnimationSet Animations)
{
    public static DataFormat<AnimationSheetEntry> Format { get; } = new(
        "animations",
        version: 1,
        "The animations of one picture. The program in the folder art of the game writes this file and the picture.",
        SpadeworkJson.Default.AnimationSheetEntry);

    /// <param name="data">The game's data.</param>
    /// <param name="fileName">The file in the data folder.</param>
    /// <exception cref="ShvlchckException">Thrown when the file or the picture has a mistake.</exception>
    public static AnimationsFile Read(GameData data, string fileName)
    {
        AnimationSheetEntry entry = data.Read(fileName, Format);
        Image picture = Image.Load(data, entry.Picture);

        return AnimationSet.FindMistake(entry, picture.Width, picture.Height) is string mistake
            ? throw DataMistake.In(fileName, mistake)
            : new AnimationsFile(entry, picture, new AnimationSet(entry));
    }
}
