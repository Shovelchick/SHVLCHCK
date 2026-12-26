using Shvlchck.Animation;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Drawing;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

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
/// <param name="LevelFileNames">The file of each level, in the same order as <paramref name="Levels"/>.</param>
/// <param name="Menus">The texts and lines of the menus.</param>
/// <param name="Sounds">What is heard, and how loud.</param>
/// <param name="Music">The song, and how it follows the game.</param>
/// <param name="Effects">The dust, earth and sparks.</param>
internal sealed record RoomFiles(
    RoomRules Rules,
    LevelCameraSettings Camera,
    HeroFile Hero,
    LookFile Look,
    TilePicturesFile Tiles,
    AnimationSheet Pieces,
    CreaturesFile Creatures,
    IReadOnlyList<BackgroundLayer> Background,
    IReadOnlyList<Level> Levels,
    int PlayerLevelCount,
    IReadOnlyList<string> LevelFileNames,
    MenusFile Menus,
    SoundsFile Sounds,
    MusicFile Music,
    EffectsFile Effects)
{
    public IReadOnlyList<LevelSummary> GetLevelSummaries()
    {
        return [.. Levels.Select((level, index) => new LevelSummary(LevelFileNames[index], level.Name, level.Contents.Seeds.Count))];
    }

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
        IReadOnlyList<string> levelFileNames = levelList.GetFileNames(withTestLevels);

        return new RoomFiles(
            rules,
            CameraFile.Read(data),
            HeroFile.Read(data),
            look,
            tiles,
            AnimationSheet.Load(data, look.Pieces, PieceAnimation.All),
            creatures,
            [.. look.Background.Select(layer => new BackgroundLayer(Image.Load(data, layer.Picture), layer.Speed))],
            [.. levelFileNames.Select(fileName => Level.Read(data, fileName, rules))],
            levelList.Levels.Count,
            levelFileNames,
            MenusFile.Read(data),
            data.Read(SoundsFile.FileName, SoundsFile.Format),
            data.Read(MusicFile.FileName, MusicFile.Format),
            data.Read(EffectsFile.FileName, EffectsFile.Format));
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
