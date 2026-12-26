using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett;

/// <summary>Everything that the data files say, read and checked. A development key reads them again while the game runs.</summary>
internal sealed record GameFiles(
    RunRules Rules,
    LevelCameraSettings Camera,
    LookFile Look,
    MenusFile Menus,
    AreaPictures Pictures,
    string AreaFileName,
    string NextAreaFileName,
    Area Area,
    HeroFile Hero,
    HeroAnimations HeroAnimations,
    FigureFiles Figures)
{
    /// <param name="data">The game's data.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    /// <param name="areaFileName">The file of the area to be in, or null for the first one. When it is no longer there, it is the first one too.</param>
    /// <exception cref="ShvlchckException">Thrown when a file has a mistake. The message says where, and how to correct it.</exception>
    public static GameFiles Read(GameData data, int stepsPerSecond, string? areaFileName = null)
    {
        WalkFeel walk = data.Read(WalkFile.FileName, WalkFile.Format);
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        AreaPictures pictures = AreaPictures.Read(data, look);
        IReadOnlyList<string> areaFiles = AreasFile.Read(data).Areas;
        int areaIndex = areaFiles.TakeWhile(file => file != areaFileName).Count() % areaFiles.Count;
        Area area = Area.Load(data, areaFiles[areaIndex], pictures);

        if (!new Walker(area.Map, walk, area.Start, stepsPerSecond).HasRoom)
        {
            throw DataMistake.In(
                WalkFile.FileName,
                $"The box is too large for the place where the hero starts. Make 'box' smaller, or make room around the mark "
                    + $"'{AreaMark.Start}' in {areaFiles[areaIndex]}.");
        }

        CheckAnimationScreen(look.AnimationScreen);
        HeroFile hero = data.Read(HeroFile.FileName, HeroFile.Format);

        return new GameFiles(
            new RunRules(walk, data.Read(FightFile.FileName, FightFile.Format), EnemiesFile.Read(data)),
            data.Read(CameraFile.FileName, CameraFile.Format),
            look,
            data.Read(MenusFile.FileName, MenusFile.Format),
            pictures,
            areaFiles[areaIndex],
            areaFiles[(areaIndex + 1) % areaFiles.Count],
            area,
            hero,
            HeroAnimations.Load(data, hero),
            FigureFiles.Load(data, look, area.Map.Marks.Select(mark => mark.Name).ToHashSet()));
    }

    private static void CheckAnimationScreen(AnimationScreenLook look)
    {
        if (look.SmallPictures.Count != SeenSide.Main.Count)
        {
            throw DataMistake.In(
                LookFile.FileName,
                $"'animationScreen.smallPictures' has {look.SmallPictures.Count} places, but there are {SeenSide.Main.Count} sides: down, right, up and "
                    + "left. Name one place for each.");
        }

        if (look.Slownesses.Count == 0 || look.Slownesses.Any(slowness => slowness < 1))
        {
            throw DataMistake.In(LookFile.FileName, "'animationScreen.slownesses' needs at least one number, and none below 1. 1 is the usual speed.");
        }
    }
}
