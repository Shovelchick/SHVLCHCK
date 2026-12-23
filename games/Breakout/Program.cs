using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;

using GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
GameSettings settings = GameSettings.From(data);

switch (args)
{
    case []:
        GameRunner.Run(new BreakoutGame(data), settings);
        return 0;

    case ["--record", string path]:
        GameRunner.Record(new BreakoutGame(data), settings, path);
        return 0;

    case ["--play", string path]:
        GameRunner.PlayBack(new BreakoutGame(data), settings, InputRecording.Load(path));
        return 0;

    default:
        Console.Error.WriteLine("Start Breakout without options to play, or with --record <file> or --play <file>.");
        return 1;
}
