using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Art;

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

    foreach ((string name, MotionSheet sheet) in PersonSheets.Draw(hero).Sheets)
    {
        sheet.Picture.SavePng(Path.Combine(dataFolder, "art", $"{name}.png"));
        File.WriteAllText(Path.Combine(dataFolder, "animations", $"{name}.json"), AnimationText.Write(sheet, name));
    }

    Console.WriteLine($"Saved the pictures of the hero in {dataFolder}");
    return 0;
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
