using System.Globalization;
using Shvlchck.Engine;
using Shvlchck.Samples.ManySprites;

const int DefaultSpriteCount = 20_000;
int spriteCount = DefaultSpriteCount;

if (args.Length > 0 && (!int.TryParse(args[0], CultureInfo.InvariantCulture, out spriteCount) || spriteCount < 1))
{
    Console.Error.WriteLine("Give the number of sprites as a whole number above 0, such as 50000.");
    return 1;
}

GameSettings settings = new() { Title = $"SHVLCHCK ManySprites sample - {spriteCount} sprites" };
GameRunner.Run(new ManySpritesGame(spriteCount), settings);
return 0;
