using Shvlchck.Engine;
using Shvlchck.Games.Pong;

return GameRunner.Run(args, start => new PongGame(start));
