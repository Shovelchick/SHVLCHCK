using Shvlchck.Core;
using Shvlchck.Games.Spadework.Art;

// The text files are in the folder art of the game, and the pictures belong in its data folder.
if (args is not [string gameFolder])
{
    Console.Error.WriteLine("Name the folder of the game, such as games/Spadework.");
    return 1;
}

try
{
    using GameData hero = GameData.OpenFolder(Path.Combine(gameFolder, "art", "hero"));
    PuppetSheet sheet = PuppetSheet.Draw(hero);
    string dataFolder = Path.Combine(gameFolder, "src", "data");
    Directory.CreateDirectory(Path.Combine(dataFolder, "art"));
    Directory.CreateDirectory(Path.Combine(dataFolder, "animations"));
    sheet.Picture.SavePng(Path.Combine(dataFolder, "art", "hero.png"));
    File.WriteAllText(Path.Combine(dataFolder, "animations", "hero.json"), AnimationText.Write(sheet));
    Console.WriteLine($"Saved art/hero.png and animations/hero.json in {dataFolder}");
    return 0;
}
catch (ShvlchckException exception)
{
    Console.Error.WriteLine(exception.Message);
    return 1;
}
