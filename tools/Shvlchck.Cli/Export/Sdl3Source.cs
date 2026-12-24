using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Export;

/// <summary>The official source code of the SDL3 version that the engine uses.</summary>
/// <param name="Url">Where to download the source, as a zip file.</param>
/// <param name="Sha256">The expected checksum of the zip file, as lowercase hexadecimal.</param>
/// <param name="FolderName">The one folder inside the zip file.</param>
internal sealed record Sdl3Source(Uri Url, string Sha256, string FolderName)
{
    // The checksum is the one GitHub lists for the file on the release page.
    public static Sdl3Source Pinned { get; } = new(
        Url: new Uri(
            $"https://github.com/libsdl-org/SDL/releases/download/release-{SdlVersion.Text}/SDL3-{SdlVersion.Text}.zip"),
        Sha256: "a1835e60125cce9a84ebc6f8cc45895b548d6d4303ff6a35567440b21d3d0fe8",
        FolderName: $"SDL3-{SdlVersion.Text}");
}
