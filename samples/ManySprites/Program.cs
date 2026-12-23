using System.Globalization;
using Shvlchck.Engine;
using Shvlchck.Samples.ManySprites;

const int DefaultSpriteCount = 20_000;

if (args is not [string first, .. string[] otherArguments] || !int.TryParse(first, CultureInfo.InvariantCulture, out int spriteCount))
{
    return GameRunner.Run(args, start => new ManySpritesGame(start, DefaultSpriteCount));
}

if (spriteCount < 1)
{
    Console.Error.WriteLine("Give the number of sprites as a whole number above 0, such as 50000.");
    return 2;
}

return GameRunner.Run(otherArguments, start => new ManySpritesGame(start, spriteCount));
