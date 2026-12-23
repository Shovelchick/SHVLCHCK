using System.Globalization;
using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Samples.ManySprites;

const int DefaultSpriteCount = 20_000;
int spriteCount = DefaultSpriteCount;

if (args.Length > 0 && (!int.TryParse(args[0], CultureInfo.InvariantCulture, out spriteCount) || spriteCount < 1))
{
    Console.Error.WriteLine("Give the number of sprites as a whole number above 0, such as 50000.");
    return 1;
}

using GameData data = GameData.Open(typeof(ManySpritesGame).Assembly);
GameSettings settings = GameSettings.From(data);
settings = settings with { Title = $"{settings.Title} - {spriteCount} sprites" };
GameRunner.Run(new ManySpritesGame(spriteCount), settings);
return 0;
