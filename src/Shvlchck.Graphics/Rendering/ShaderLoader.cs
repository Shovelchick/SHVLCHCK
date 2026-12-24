using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Gives the graphics card the converted shaders that are built into this library.</summary>
internal static unsafe class ShaderLoader
{
    /// <param name="device">The device that will use the shader.</param>
    /// <param name="name">The name of the HLSL file without its extension, such as <c>Sprite.vert</c>.</param>
    /// <param name="stage">What the shader is for.</param>
    /// <param name="samplerCount">How many textures the shader reads.</param>
    /// <param name="uniformBufferCount">How many <c>cbuffer</c> blocks the shader has.</param>
    /// <returns>The shader. Release it after making the pipelines that use it.</returns>
    public static SdlGpuShader* Load(
        GraphicsDevice device, string name, SdlGpuShaderStage stage, uint samplerCount, uint uniformBufferCount)
    {
        bool isMetal = SdlGpu.GetShaderFormats(device.Handle).HasFlag(SdlGpuShaderFormats.Msl);
        byte[] shaderCode = ReadConvertedShader(name + (isMetal ? ".msl" : ".dxil"));

        // Metal reserves the name "main", so the converter renames it.
        ReadOnlySpan<byte> entryPoint = isMetal ? "main0\0"u8 : "main\0"u8;

        fixed (byte* code = shaderCode)
        fixed (byte* entryPointText = entryPoint)
        {
            SdlGpuShaderCreateInfo createInfo = new()
            {
                CodeSize = (nuint)shaderCode.Length,
                Code = code,
                EntryPoint = entryPointText,
                Format = isMetal ? SdlGpuShaderFormats.Msl : SdlGpuShaderFormats.Dxil,
                Stage = stage,
                SamplerCount = samplerCount,
                UniformBufferCount = uniformBufferCount,
            };

            SdlGpuShader* shader = SdlGpu.CreateShader(device.Handle, in createInfo);
            SdlGpuError.ThrowIfNull(shader, $"The graphics card did not accept the shader '{name}'.");
            return shader;
        }
    }

    private static byte[] ReadConvertedShader(string fileName)
    {
        // The project file gives the shaders these names.
        using Stream stream = typeof(ShaderLoader).Assembly.GetManifestResourceStream("Shaders/" + fileName)
            ?? throw new InvalidOperationException($"The shader '{fileName}' was not built into the engine.");

        byte[] contents = new byte[stream.Length];
        stream.ReadExactly(contents);
        return contents;
    }
}
