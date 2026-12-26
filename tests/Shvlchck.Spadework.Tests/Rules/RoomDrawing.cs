using System.Text.Json;
using System.Text.Json.Nodes;
using Shvlchck.Cli.Tests;
using Shvlchck.Core;
using Shvlchck.Games.Spadework;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.TileMaps;

namespace Shvlchck.Spadework.Tests.Rules;

/// <summary>Makes whole levels for tests from drawings, with the same code that reads the files of the game.</summary>
internal static class RoomDrawing
{
    /// <summary>What each character is. The shapes are those of the real levels.</summary>
    private static readonly Dictionary<string, (string Shape, string? Mark)> Legend = new()
    {
        ["."] = ("empty", null),
        ["#"] = ("solid", null),
        ["="] = ("ledge", null),
        ["d"] = ("steepUpRight", null),
        ["b"] = ("steepUpLeft", null),
        ["%"] = ("solid", "loose-earth"),
        ["s"] = ("solid", "buried-seed"),
        ["g"] = ("solid", "buried-golden-egg"),
        ["S"] = ("empty", "start"),
        ["o"] = ("empty", "seed"),
        ["O"] = ("empty", "golden-egg"),
        ["^"] = ("empty", "spikes"),
        ["C"] = ("empty", "checkpoint"),
        ["E"] = ("empty", "exit"),
        ["B"] = ("empty", "beetle"),
        ["F"] = ("empty", "frog"),
        ["V"] = ("empty", "bee"),
    };

    /// <summary>Makes a level. The character 'P' is a platform with this route, when there is one.</summary>
    /// <param name="rows">The rows from the top to the bottom.</param>
    /// <param name="platform">How the platforms move, or null for a level without them.</param>
    /// <param name="rules">The sizes of everything, or null for the usual ones of the tests.</param>
    public static Level Read(IReadOnlyList<string> rows, PlatformEntry? platform = null, RoomRules? rules = null)
    {
        Level? level = TryRead(rows, platform, rules, out IReadOnlyList<MapMistake> mistakes);
        Assert.True(level is not null, string.Join('\n', mistakes));
        return level;
    }

    /// <summary>Makes a level that can have mistakes.</summary>
    public static Level? TryRead(
        IReadOnlyList<string> rows, PlatformEntry? platform, RoomRules? rules, out IReadOnlyList<MapMistake> mistakes)
    {
        byte[] file = JsonSerializer.SerializeToUtf8Bytes(CreateJson(rows, platform));
        LevelFile entry = JsonSerializer.Deserialize(file, SpadeworkJson.Default.LevelFile)!;
        TileMap map = LoadMap(entry, file);
        return new LevelReader(entry, file, map, rules ?? TestRules.All, needsExit: false).Read(out mistakes);
    }

    private static TileMap LoadMap(LevelFile entry, byte[] file)
    {
        const string FileName = "drawing.json";
        using TemporaryFolder folder = new();
        File.WriteAllBytes(folder.PathTo(FileName), file);
        using GameData data = GameData.OpenFolder(folder.FullPath);
        return TileMap.Load(data, FileName, entry.Map, LevelFile.MapPath);
    }

    private static JsonObject CreateJson(IReadOnlyList<string> rows, PlatformEntry? platform)
    {
        JsonObject legend = [];

        foreach ((string character, (string shape, string? mark)) in Legend)
        {
            legend[character] = mark is null ? new JsonObject { ["shape"] = shape } : new JsonObject { ["shape"] = shape, ["mark"] = mark };
        }

        JsonObject level = new()
        {
            ["name"] = "Drawing",
            ["map"] = new JsonObject { ["legend"] = legend, ["rows"] = new JsonArray([.. rows.Select(row => JsonValue.Create(row))]) },
        };

        if (platform is not null)
        {
            legend["P"] = new JsonObject { ["shape"] = "empty", ["mark"] = "platform" };
            level["platforms"] = new JsonObject
            {
                ["platform"] = JsonSerializer.SerializeToNode(platform, SpadeworkJson.Default.PlatformEntry),
            };
        }

        return level;
    }
}
