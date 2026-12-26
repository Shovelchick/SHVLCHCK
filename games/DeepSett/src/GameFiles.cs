using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett;

/// <summary>Everything that the data files say, read and checked. A development key reads them again while the game runs.</summary>
internal sealed record GameFiles(WalkFeel Walk, LevelCameraSettings Camera, LookFile Look, MenusFile Menus, Area Area)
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

        return new GameFiles(
            walk, data.Read(CameraFile.FileName, CameraFile.Format), look, data.Read(MenusFile.FileName, MenusFile.Format), area);
    }
}
