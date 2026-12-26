using Shvlchck.Games.Jukebox.Art;

// The picture belongs in the game's data folder, which is beside the folder of this program.
if (args is not [string folder])
{
    Console.Error.WriteLine("Name the folder for the picture, such as games/Jukebox/src/data/art.");
    return 1;
}

IconArt.Draw().SavePng(Path.Combine(folder, "icon.png"));
Console.WriteLine($"Saved icon.png in {folder}");
return 0;
