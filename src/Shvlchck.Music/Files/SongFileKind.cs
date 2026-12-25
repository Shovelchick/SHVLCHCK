using System.Text.Json;
using Shvlchck.Core;
using Shvlchck.Core.Data;

namespace Shvlchck.Music.Files;

/// <summary>
/// Finds out whether a file is a project of the Soundtrack Editor at all, and of a version that the engine knows. Players can drag
/// anything onto a window, so a list of mistakes would not help them.
/// </summary>
internal static class SongFileKind
{
    private enum Kind
    {
        Current,
        Older,
        Newer,
        Other,
    }

    /// <param name="contents">The bytes of the file.</param>
    /// <param name="path">The path of the file.</param>
    /// <exception cref="ShvlchckException">
    /// Thrown when the file is something else or of another version. Each of the three cases has its own code.
    /// </exception>
    public static void ThrowIfNotCurrent(byte[] contents, string path)
    {
        switch (Find(contents, path))
        {
            case Kind.Other:
                throw new ShvlchckException(
                    MusicErrorCodes.NotASong,
                    $"'{path}' is not a project of the Soundtrack Editor. Use a file that the editor saved, whose name ends in "
                        + $"{Song.EditorFileExtension}.");

            case Kind.Older:
                throw new ShvlchckException(MusicErrorCodes.OlderSong, $"'{path}' cannot be played. {SongFile.AdviceForOlder}");

            case Kind.Newer:
                throw new ShvlchckException(
                    MusicErrorCodes.NewerSong, $"'{path}' cannot be played. {SongFile.Format.Origin.AdviceForNewer}");
        }
    }

    private static Kind Find(byte[] contents, string path)
    {
        // The oldest projects were zip files, and so are many files of other programs.
        if (contents.AsSpan().StartsWith("PK"u8))
        {
            return path.EndsWith(Song.EditorFileExtension, StringComparison.OrdinalIgnoreCase) ? Kind.Older : Kind.Other;
        }

        try
        {
            return FindInJson(DataFileChecker.SkipByteOrderMark(contents));
        }
        catch (JsonException)
        {
            return Kind.Other;
        }
    }

    /// <summary>Reads only as far as the version, so that a project with a damaged end still counts as a project.</summary>
    private static Kind FindInJson(ReadOnlySpan<byte> json)
    {
        Utf8JsonReader reader = new(json);

        if (!reader.Read() || reader.TokenType != JsonTokenType.StartObject)
        {
            return Kind.Other;
        }

        while (reader.Read() && reader.TokenType == JsonTokenType.PropertyName)
        {
            bool isVersion = reader.ValueTextEquals(SongFile.Format.Origin.VersionProperty);
            reader.Read();

            if (isVersion)
            {
                return reader.TokenType == JsonTokenType.Number && reader.TryGetInt32(out int version)
                    ? Compare(version)
                    : Kind.Other;
            }

            reader.Skip();
        }

        return Kind.Other;
    }

    private static Kind Compare(int version)
    {
        return version switch
        {
            < SongFile.Version => Kind.Older,
            > SongFile.Version => Kind.Newer,
            _ => Kind.Current,
        };
    }
}
