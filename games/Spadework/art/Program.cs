using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art;
using Shvlchck.Games.Spadework.Art.Figures;
using Shvlchck.Games.Spadework.Art.Scenery;
using Shvlchck.Graphics;

// The text files are in the folder art of the game, and the pictures belong in its data folder.
if (args is not [string gameFolder])
{
    Console.Error.WriteLine("Name the folder of the game, such as games/Spadework.");
    return 1;
}

try
{
    string dataFolder = Path.Combine(gameFolder, "src", "data");
    string pictureFolder = Path.Combine(dataFolder, "art");
    Directory.CreateDirectory(pictureFolder);

    using GameData hero = GameData.OpenFolder(Path.Combine(gameFolder, "art", "hero"));
    SaveSheet("hero", PuppetSheet.Draw(hero).Sheet);

    using GameData pieces = GameData.OpenFolder(Path.Combine(gameFolder, "art", "pieces"));

    foreach (FigureSheet figure in FigureSheet.DrawAll(pieces))
    {
        SaveSheet(figure.Name, figure.Sheet);
    }

    using GameData world = GameData.OpenFolder(Path.Combine(gameFolder, "art", "world"));
    WorldArt art = WorldArt.Draw(world);
    art.Tiles.Picture.SavePng(Path.Combine(pictureFolder, "tiles.png"));
    WriteText("tiles", "world.json", TileText.Write(art.Tiles));

    foreach ((string name, Image picture) in art.Backgrounds)
    {
        picture.SavePng(Path.Combine(pictureFolder, $"{name}.png"));
    }

    IconArt.Draw().SavePng(Path.Combine(pictureFolder, "icon.png"));
    Console.WriteLine($"Saved the pictures of the hero, the pieces, the world and the icon in {dataFolder}");
    return 0;

    void SaveSheet(string name, MotionSheet sheet)
    {
        sheet.Picture.SavePng(Path.Combine(pictureFolder, $"{name}.png"));
        WriteText("animations", $"{name}.json", AnimationText.Write(sheet, name));
    }

    void WriteText(string folder, string fileName, string text)
    {
        Directory.CreateDirectory(Path.Combine(dataFolder, folder));
        File.WriteAllText(Path.Combine(dataFolder, folder, fileName), text);
    }
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
