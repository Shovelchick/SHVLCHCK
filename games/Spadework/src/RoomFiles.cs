using Shvlchck.Core;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Scrolling;

namespace Shvlchck.Games.Spadework;

/// <summary>Everything that the data files say, read and checked at the same time so that it fits together.</summary>
/// <param name="Rules">How everything in a level works.</param>
/// <param name="Camera">How the view follows the hero.</param>
/// <param name="Hero">The hero, and when which of her animations shows.</param>
/// <param name="Look">How everything looks.</param>
/// <param name="Tiles">The pictures of the tiles and decorations.</param>
/// <param name="Pieces">The pictures of everything else that is not alive.</param>
/// <param name="Creatures">The creatures and their pictures.</param>
/// <param name="Background">The pictures behind the level, from the farthest one to the nearest.</param>
/// <param name="Levels">All levels that can be reached. The first one starts the game.</param>
/// <param name="PlayerLevelCount">How many of them, from the first one on, players go through. The others are for trying things out.</param>
internal sealed record RoomFiles(
    RoomRules Rules,
    ScrollingCameraSettings Camera,
    HeroFile Hero,
    LookFile Look,
    TilePicturesFile Tiles,
    AnimationsFile Pieces,
    CreaturesFile Creatures,
    IReadOnlyList<BackgroundPicture> Background,
    IReadOnlyList<Level> Levels,
    int PlayerLevelCount)
{
    /// <param name="data">The game's data.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="withTestLevels">Whether the levels for trying things out are read too.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has mistakes.</exception>
    public static RoomFiles Read(GameData data, int stepsPerSecond, bool withTestLevels)
    {
        LevelListFile levelList = LevelListFile.Read(data);
        CreaturesFile creatures = CreaturesFile.Read(data);
        RoomRules rules = new(FeelFile.Read(data, stepsPerSecond), RulesFile.Read(data), creatures.Rules);
        LookFile look = LookFile.Read(data);
        TilePicturesFile tiles = TilePicturesFile.Read(data, look.Tiles);
        CheckDecorations(look, tiles);

        return new RoomFiles(
            rules,
            CameraFile.Read(data),
            HeroFile.Read(data),
            look,
            tiles,
            AnimationsFile.Read(data, look.Pieces, PieceAnimation.All),
            creatures,
            [.. look.Background.Select(layer => BackgroundPicture.Read(data, layer))],
            [.. levelList.GetFileNames(withTestLevels).Select(fileName => Level.Read(data, fileName, rules))],
            levelList.Levels.Count);
    }

    private static void CheckDecorations(LookFile look, TilePicturesFile tiles)
    {
        string? unknown = look.Decorations.Kinds
            .Select(kind => kind.Name)
            .FirstOrDefault(name => !tiles.Entry.Decorations.ContainsKey(name));

        if (unknown is not null)
        {
            string known = string.Join(", ", tiles.Entry.Decorations.Keys);
            throw DataMistake.In(LookFile.FileName, $"There is no decoration '{unknown}'. {look.Tiles} has {known}.");
        }
    }
}
