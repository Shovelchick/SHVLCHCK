using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>A 3D shape that the graphics card can draw. Create it with <see cref="GraphicsDevice.CreateMesh"/>.</summary>
/// <remarks>
/// It stays on the graphics card until the game ends or <see cref="Dispose"/> frees it, so create it once and not for every
/// frame.
/// </remarks>
public sealed unsafe class Mesh : IDisposable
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

    /// <summary>True after <see cref="Dispose"/>. The mesh can then no longer be drawn.</summary>
    internal bool IsFreed { get; private set; }

    /// <summary>Frees the memory that the mesh takes on the graphics card. It cannot be drawn after this.</summary>
    /// <remarks>
    /// A game needs this only for what it no longer uses while it goes on, such as the last level's ground. The engine frees the
    /// rest when the game ends. Freeing a mesh twice is allowed.
    /// </remarks>
    public void Dispose()
    {
        if (!IsFreed)
        {
            IsFreed = true;
            Device.Free(this);
        }
    }
}
