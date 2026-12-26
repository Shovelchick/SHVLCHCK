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
    Area Area,
    HeroFile Hero,
    HeroAnimations HeroAnimations)
{
    /// <summary>The only area until step 39 connects several.</summary>
    public const string AreaFileName = "areas/test-area.json";

    /// <exception cref="ShvlchckException">Thrown when a file has a mistake. The message says where, and how to correct it.</exception>
    public static GameFiles Read(GameData data, int stepsPerSecond)
    {
        WalkFeel walk = data.Read(WalkFile.FileName, WalkFile.Format);
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        Area area = Area.Load(data, AreaFileName, [.. look.Grounds.Keys, .. look.Things.Keys]);

        if (!new Walker(area.Map, walk, area.Start, stepsPerSecond).HasRoom)
        {
            throw DataMistake.In(
                WalkFile.FileName,
                $"The box is too large for the place where the hero starts. Make 'box' smaller, or make room around the mark "
                    + $"'{AreaMark.Start}' in {AreaFileName}.");
        }

        CheckAnimationScreen(look.AnimationScreen);
        HeroFile hero = data.Read(HeroFile.FileName, HeroFile.Format);

        return new GameFiles(
            new RunRules(walk, data.Read(FightFile.FileName, FightFile.Format), EnemiesFile.Read(data)),
            data.Read(CameraFile.FileName, CameraFile.Format),
            look,
            data.Read(MenusFile.FileName, MenusFile.Format),
            area,
            hero,
            HeroAnimations.Load(data, hero));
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
