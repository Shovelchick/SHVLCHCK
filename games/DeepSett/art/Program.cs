using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art;
using Shvlchck.Games.DeepSett.Art.Figures;
using Shvlchck.Games.DeepSett.Art.Scenery;

// The text files are in the folder art of the game, and the pictures belong in its data folder.
if (args is not [string gameFolder])
{
    Console.Error.WriteLine("Name the folder of the game, such as games/DeepSett.");
    return 1;
}

try
{
    string dataFolder = Path.Combine(gameFolder, "src", "data");
    Directory.CreateDirectory(Path.Combine(dataFolder, "art"));
    Directory.CreateDirectory(Path.Combine(dataFolder, "animations"));

    using GameData hero = GameData.OpenFolder(Path.Combine(gameFolder, "art", "hero"));

    Save(PersonSheets.Draw(hero).Sheets);

    using GameData figures = GameData.OpenFolder(Path.Combine(gameFolder, "art", "figures"));
    Save(FigureSheets.Draw(figures));

    Directory.CreateDirectory(Path.Combine(dataFolder, "world"));
    using GameData world = GameData.OpenFolder(Path.Combine(gameFolder, "art", "world"));
    WorldArt art = WorldArt.Draw(world);
    art.Grounds.Picture.SavePng(Path.Combine(dataFolder, "art", "grounds.png"));
    art.Things.Picture.SavePng(Path.Combine(dataFolder, "art", "things.png"));
    File.WriteAllText(Path.Combine(dataFolder, "world", "grounds.json"), WorldText.Write(art.Grounds));
    File.WriteAllText(Path.Combine(dataFolder, "world", "things.json"), WorldText.Write(art.Things));

    Console.WriteLine($"Saved the pictures in {dataFolder}");
    return 0;

    void Save(IReadOnlyDictionary<string, MotionSheet> sheets)
    {
        foreach ((string name, MotionSheet sheet) in sheets)
        {
            sheet.Picture.SavePng(Path.Combine(dataFolder, "art", $"{name}.png"));
            File.WriteAllText(Path.Combine(dataFolder, "animations", $"{name}.json"), AnimationText.Write(sheet, name));
        }
    }
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
