using System.Text.Json;
using Shvlchck.Music.Settings;

namespace Shvlchck.Music.Files;

/// <summary>A style of the Soundtrack Editor. Songs that lack a part's sound or mixer settings get them from their style.</summary>
internal sealed record BuiltInStyle(
    string Name,
    DrumKit DrumKit,
    SynthVoice Bass,
    SynthVoice Harmony,
    SynthVoice Melody,
    SynthVoice Pad,
    SynthVoice CounterMelody,
    SongFileMixer Mix,
    bool Sampled = false)
{
    private const string ResourcePrefix = "Styles.";

    private static readonly Lazy<IReadOnlyList<BuiltInStyle>> Styles = new(ReadAll);

    public static IReadOnlyList<BuiltInStyle> All => Styles.Value;

    /// <summary>Returns null when the editor has no style with this name.</summary>
    public static BuiltInStyle? Find(string name)
    {
        return All.FirstOrDefault(style => style.Name == name);
    }

    private static IReadOnlyList<BuiltInStyle> ReadAll()
    {
        return
        [
            .. typeof(BuiltInStyle).Assembly.GetManifestResourceNames()
                .Where(name => name.StartsWith(ResourcePrefix, StringComparison.Ordinal))
                .Order(StringComparer.Ordinal)
                .Select(Read),
        ];
    }

    private static BuiltInStyle Read(string resourceName)
    {
        using Stream stream = typeof(BuiltInStyle).Assembly.GetManifestResourceStream(resourceName)!;
        return JsonSerializer.Deserialize(stream, SongFileJson.Default.BuiltInStyle)!;
    }
}
