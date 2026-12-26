using Shvlchck.Games.MarbleRun.Art;

// The pictures belong in the game's data folder, which is beside the folder of this program.
if (args is not [string folder])
{
    Console.Error.WriteLine("Name the folder for the pictures, such as games/MarbleRun/src/data/art.");
    return 1;
}

SceneryArt.Draw().SavePng(Path.Combine(folder, "scenery.png"));
EffectArt.Draw().SavePng(Path.Combine(folder, "effects.png"));
IconArt.Draw().SavePng(Path.Combine(folder, "icon.png"));
Console.WriteLine($"Saved scenery.png, effects.png and icon.png in {folder}");
return 0;
