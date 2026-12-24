using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Cli.Shaders;

/// <summary>One zip file that the shader converter is made from.</summary>
/// <param name="Name">The project's name.</param>
/// <param name="Version">The release, or the commit of a project that has no releases.</param>
/// <param name="Url">Where to download the zip file.</param>
/// <param name="Sha256">The expected checksum of the zip file, as lowercase hexadecimal.</param>
internal sealed record ShaderConverterPart(string Name, string Version, Uri Url, string Sha256);

/// <summary>Everything that SDL_shadercross, the official shader converter for SDL3, is made from.</summary>
/// <remarks>
/// SDL_shadercross has no releases, so this names one commit. The versions of the other parts are the ones that commit
/// asks for. When you change a version, run the shaders command and look at the samples again.
/// </remarks>
internal sealed record ShaderConverterSource(
    ShaderConverterPart ShaderCross,
    ShaderConverterPart SpirvCross,
    ShaderConverterPart DirectXShaderCompiler,
    ShaderConverterPart Sdl3)
{
    private const string ShaderCrossCommit = "45ffcfb83004651755c816c196666d0d7456ee63";
    private const string SpirvCrossCommit = "f11ba9f0b21ba8fc15153d50a2a1ae31ab1cf8f7";

    // GitHub lists checksums for the files of releases, and these are the same. It lists none for the source of a commit,
    // so those two were calculated from our own download.
    public static ShaderConverterSource Pinned { get; } = new(
        ShaderCross: new ShaderConverterPart(
            "SDL_shadercross",
            ShaderCrossCommit,
            new Uri($"https://github.com/libsdl-org/SDL_shadercross/archive/{ShaderCrossCommit}.zip"),
            "fcf7b7985c9583f631e5acd5b1f9b05704a8697eca45df17d3f5c5898d8a9aee"),
        SpirvCross: new ShaderConverterPart(
            "SPIRV-Cross",
            SpirvCrossCommit,
            new Uri($"https://github.com/KhronosGroup/SPIRV-Cross/archive/{SpirvCrossCommit}.zip"),
            "a60bc3c8166d5c48f667af9a9f35ba9a332f2a33a115ed82ceee6a7398de45cf"),
        DirectXShaderCompiler: new ShaderConverterPart(
            "DirectXShaderCompiler",
            "v1.9.2602",
            new Uri("https://github.com/microsoft/DirectXShaderCompiler/releases/download/v1.9.2602/dxc_2026_02_20.zip"),
            "a1e89031421cf3c1fca6627766ab3020ca4f962ac7e2caa7fab2b33a8436151e"),
        Sdl3: new ShaderConverterPart(
            "SDL3 development files",
            SdlVersion.Text,
            new Uri(
                "https://github.com/libsdl-org/SDL/releases/download/"
                    + $"release-{SdlVersion.Text}/SDL3-devel-{SdlVersion.Text}-VC.zip"),
            "8e2abf2c6a0d91593b1cc9af6da5368f916da7fc8defae1bb1921247ba30954b"));

    public IReadOnlyList<ShaderConverterPart> Parts => [ShaderCross, SpirvCross, DirectXShaderCompiler, Sdl3];

    /// <summary>Names every part and its version, one on each line.</summary>
    public string Describe()
    {
        return string.Join('\n', Parts.Select(part => $"{part.Name} {part.Version}"));
    }
}
