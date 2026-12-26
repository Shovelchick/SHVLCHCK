using Shvlchck.Core;
using Shvlchck.Games.DeepSett;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;

namespace Shvlchck.DeepSett.Tests.Animating;

/// <summary>The animations of the real game, which are read only once for all tests.</summary>
internal static class TestFigures
{
    private static readonly HashSet<string> EveryMark =
        ["rat", "boar", "toad", "honeyguide", "baker", "beekeeper", "child", "grandmother", "smith"];

    private static readonly Lazy<(LookFile Look, FigureFiles Files)> Loaded = new(() =>
    {
        using GameData data = GameData.Open(typeof(DeepSettGame).Assembly);
        LookFile look = data.Read(LookFile.FileName, LookFile.Format);
        return (look, FigureFiles.Load(data, look, EveryMark));
    });

    public static LookFile Look => Loaded.Value.Look;

    public static FigureFiles Files => Loaded.Value.Files;
}
