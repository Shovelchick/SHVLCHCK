using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics.Rendering;

/// <summary>What makes one of the engine's pipelines different from the others.</summary>
/// <param name="VertexShader">The name of the HLSL file that places things, without its extension.</param>
/// <param name="FragmentShader">The name of the HLSL file that colors things, without its extension.</param>
internal readonly record struct PipelineSettings(string VertexShader, string FragmentShader)
{
    /// <summary>How many <c>cbuffer</c> blocks the vertex shader has.</summary>
    public uint VertexUniformBufferCount { get; init; }

    /// <summary>How many <c>cbuffer</c> blocks the fragment shader has.</summary>
    public uint FragmentUniformBufferCount { get; init; }

    /// <summary>How many textures the fragment shader reads.</summary>
    public uint SamplerCount { get; init; }

    /// <summary>The kind of pixels in the picture, or null to draw only depth.</summary>
    public SdlGpuTextureFormat? ColorFormat { get; init; }

    public SdlGpuTextureFormat DepthFormat { get; init; }

    /// <summary>How many samples the picture and its depth keep for each pixel.</summary>
    public SdlGpuSampleCount SampleCount { get; init; }

    /// <summary>True for things that are mixed with what is behind them, and that hide nothing.</summary>
    public bool IsSeeThrough { get; init; }

    /// <summary>True to leave out the triangles that are seen from behind.</summary>
    public bool HidesBacks { get; init; }

    /// <summary>
    /// True to keep what is nearer or farther than the picture reaches, at the nearest or farthest depth. False cuts it off.
    /// </summary>
    public bool KeepsWhatIsOutOfReach { get; init; }
}
