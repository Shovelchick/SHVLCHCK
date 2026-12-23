using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>A 3D shape that the graphics card can draw. Create it with <see cref="GraphicsDevice.CreateMesh"/>.</summary>
/// <remarks>It stays on the graphics card until the game ends, so create it once and not for every frame.</remarks>
public sealed unsafe class Mesh
{
    internal Mesh(
        GraphicsDevice device, SdlGpuBuffer* vertexBuffer, SdlGpuBuffer* indexBuffer, int indexCount, bool isSeeThrough)
    {
        Device = device;
        VertexBuffer = vertexBuffer;
        IndexBuffer = indexBuffer;
        IndexCount = indexCount;
        IsSeeThrough = isSeeThrough;
    }

    /// <summary>The graphics device that made the mesh, which is the only one that can draw it.</summary>
    internal GraphicsDevice Device { get; }

    internal SdlGpuBuffer* VertexBuffer { get; }

    internal SdlGpuBuffer* IndexBuffer { get; }

    internal int IndexCount { get; }

    /// <summary>True when at least one vertex has a color that is not solid.</summary>
    internal bool IsSeeThrough { get; }
}
