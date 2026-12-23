using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Games.Breakout;

using GameData data = GameData.Open(typeof(BreakoutGame).Assembly);
GameSettings settings = GameSettings.From(data);

switch (args)
{
    case []:
        GameRunner.Run(new BreakoutGame(data, PlayerFiles.ForGame(data.ReadGameFile())), settings);
        return 0;

    // Recordings always start like a new player, or they would not be the same game when they are played.
    case ["--record", string path]:
        GameRunner.Record(new BreakoutGame(data, playerFiles: null), settings, path);
        return 0;

    case ["--play", string path]:
        GameRunner.PlayBack(new BreakoutGame(data, playerFiles: null), settings, InputRecording.Load(path));
        return 0;

    default:
        Console.Error.WriteLine("Start Breakout without options to play, or with --record <file> or --play <file>.");
        return 1;
}
