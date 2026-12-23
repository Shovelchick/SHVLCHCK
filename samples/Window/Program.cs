using Shvlchck.Core;
using Shvlchck.Engine;
using Shvlchck.Samples.Window;

using GameData data = GameData.Open(typeof(ColorCycleGame).Assembly);
GameRunner.Run(new ColorCycleGame(), GameSettings.From(data));
