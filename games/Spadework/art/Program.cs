using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art;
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
    PuppetSheet sheet = PuppetSheet.Draw(hero);
    sheet.Picture.SavePng(Path.Combine(pictureFolder, "hero.png"));
    WriteText("animations", "hero.json", AnimationText.Write(sheet));

    using GameData world = GameData.OpenFolder(Path.Combine(gameFolder, "art", "world"));
    WorldArt art = WorldArt.Draw(world);
    art.Tiles.Picture.SavePng(Path.Combine(pictureFolder, "tiles.png"));
    WriteText("tiles", "world.json", TileText.Write(art.Tiles));

    foreach ((string name, Image picture) in art.Backgrounds)
    {
        picture.SavePng(Path.Combine(pictureFolder, $"{name}.png"));
    }

    Console.WriteLine($"Saved the pictures of the hero and the world in {dataFolder}");
    return 0;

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
