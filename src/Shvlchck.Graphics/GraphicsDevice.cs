using System.Numerics;
using System.Runtime.InteropServices;
using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;
using Shvlchck.Graphics.Sdl3;
using Shvlchck.Platform.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>The connection to the graphics card. A game gets it when it loads, to make its textures and meshes.</summary>
/// <remarks>
/// Textures and meshes stay on the graphics card until the game ends. The engine then frees them. A game can free one earlier
/// with <see cref="Texture.Dispose"/> or <see cref="Mesh.Dispose"/>.
/// </remarks>
public sealed unsafe class GraphicsDevice : IDisposable
{
    private readonly HashSet<Texture> textures = [];
    private readonly HashSet<Mesh> meshes = [];
    private readonly SdlGpuSampler* smoothSampler;
    private readonly SdlGpuSampler* pixelatedSampler;

    /// <summary>False for a device that only pretends, so that a game can run on a computer without a graphics card.</summary>
    private readonly bool hasCard;

    private bool isDisposed;

    private GraphicsDevice()
    {
        hasCard = false;
    }

    /// <param name="debugMode">Makes SDL check every call. It is slow, so only tests use it.</param>
    internal GraphicsDevice(bool debugMode)
    {
        hasCard = true;
        Handle = SdlGpu.CreateDevice(SdlGpuShaderFormats.Dxil | SdlGpuShaderFormats.Msl, debugMode, driverName: null);

        if (Handle == null)
        {
            throw SdlError.Create(
                "No suitable graphics card was found. The engine needs Direct3D 12 on Windows or Metal on macOS. "
                    + "Updating the graphics driver may help.",
                GraphicsErrorCodes.NoSuitableGraphicsCard);
        }

        smoothSampler = CreateSampler(SdlGpuFilter.Linear);
        pixelatedSampler = CreateSampler(SdlGpuFilter.Nearest);
    }

    /// <summary>The SDL device, or null after the device is disposed. A device that only pretends never has one.</summary>
    internal SdlGpuDevice* Handle { get; private set; }

    /// <summary>How many textures and meshes the game has freed. A frame compares it to notice that one was freed too early.</summary>
    internal int FreedCount { get; private set; }

    /// <summary>Makes a device that needs no graphics card. Its textures and meshes can be put on a frame, but nobody sees them.</summary>
    internal static GraphicsDevice CreateWithoutCard()
    {
        return new GraphicsDevice();
    }

    /// <summary>Copies a picture to the graphics card, so that it can be drawn.</summary>
    /// <param name="image">The picture. Changing it later does not change the texture.</param>
    /// <param name="filter">How the texture looks when it is drawn larger, smaller or turned.</param>
    /// <returns>The texture.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the graphics card cannot take the texture, for example because its memory is full.
    /// </exception>
    public Texture CreateTexture(Image image, TextureFilter filter = TextureFilter.Smooth)
    {
        ArgumentNullException.ThrowIfNull(image);
        ObjectDisposedException.ThrowIf(isDisposed, this);

        if (!hasCard)
        {
            return new Texture(this, null, image.Width, image.Height, filter, IsSeeThrough(image));
        }

        SdlGpuTextureCreateInfo createInfo = new()
        {
            Format = SdlGpuTextureFormat.Rgba8,
            Usage = SdlGpuTextureUsages.Sampler,
            Width = (uint)image.Width,
            Height = (uint)image.Height,
            LayerCountOrDepth = 1,
            LevelCount = 1,
        };

        SdlGpuTexture* handle = SdlGpu.CreateTexture(Handle, in createInfo);
        SdlGpuError.ThrowIfNull(handle, $"Could not make a {image.Width} by {image.Height} texture.");

        // The device owns the texture from here on, so a failure further on does not leak it.
        Texture texture = new(this, handle, image.Width, image.Height, filter, IsSeeThrough(image));
        textures.Add(texture);
        GpuUpload.ToTexture(this, texture, image);
        return texture;
    }

    /// <summary>Copies a shape to the graphics card, so that it can be drawn.</summary>
    /// <param name="data">The shape.</param>
    /// <returns>The mesh.</returns>
    /// <exception cref="ShvlchckException">
    /// Thrown when the graphics card cannot take the mesh, for example because its memory is full.
    /// </exception>
    public Mesh CreateMesh(MeshData data)
    {
        ArgumentNullException.ThrowIfNull(data);
        ObjectDisposedException.ThrowIf(isDisposed, this);

        GpuMeshVertex[] vertices = new GpuMeshVertex[data.Vertices.Length];
        Vector3[] normals = MeshNormals.Find(data);
        bool isSeeThrough = false;

        for (int index = 0; index < vertices.Length; index++)
        {
            vertices[index] = GpuMeshVertex.From(data.Vertices[index], normals[index]);
            isSeeThrough |= vertices[index].Color.Alpha < byte.MaxValue;
        }

        if (!hasCard)
        {
            return new Mesh(this, null, null, data.Indices.Length, isSeeThrough);
        }

        SdlGpuBuffer* vertexBuffer = CreateBuffer(SdlGpuBufferUsages.Vertex, vertices.Length * sizeof(GpuMeshVertex));
        SdlGpuBuffer* indexBuffer = CreateBuffer(SdlGpuBufferUsages.Index, data.Indices.Length * sizeof(int));
        Mesh mesh = new(this, vertexBuffer, indexBuffer, data.Indices.Length, isSeeThrough);
        meshes.Add(mesh);

        GpuUpload.ToBuffer(this, vertexBuffer, MemoryMarshal.AsBytes<GpuMeshVertex>(vertices));
        GpuUpload.ToBuffer(this, indexBuffer, MemoryMarshal.AsBytes(data.Indices));
        return mesh;
    }

    /// <summary>The engine calls this when the game ends. It is hidden from games, which must not call it.</summary>
    void IDisposable.Dispose()
    {
        isDisposed = true;

        if (Handle == null)
        {
            return;
        }

        foreach (Texture texture in textures)
        {
            SdlGpu.ReleaseTexture(Handle, texture.Handle);
        }

        foreach (Mesh mesh in meshes)
        {
            ReleaseBuffers(mesh);
        }

        SdlGpu.ReleaseSampler(Handle, smoothSampler);
        SdlGpu.ReleaseSampler(Handle, pixelatedSampler);
        SdlGpu.DestroyDevice(Handle);
        Handle = null;
    }

    /// <summary>Frees a texture before the game ends. SDL waits until the graphics card has finished with it.</summary>
    internal void Free(Texture texture)
    {
        FreedCount++;

        // Nothing is left to do when the device ended first, or when it only pretends.
        if (textures.Remove(texture) && Handle != null)
        {
            SdlGpu.ReleaseTexture(Handle, texture.Handle);
        }
    }

    /// <summary>Frees a mesh before the game ends. SDL waits until the graphics card has finished with it.</summary>
    internal void Free(Mesh mesh)
    {
        FreedCount++;

        if (meshes.Remove(mesh) && Handle != null)
        {
            ReleaseBuffers(mesh);
        }
    }

    internal SdlGpuBuffer* CreateBuffer(SdlGpuBufferUsages usage, int size)
    {
        SdlGpuBufferCreateInfo createInfo = new() { Usage = usage, Size = (uint)size };
        SdlGpuBuffer* buffer = SdlGpu.CreateBuffer(Handle, in createInfo);
        SdlGpuError.ThrowIfNull(buffer, $"Could not get {size} bytes of memory on the graphics card.");
        return buffer;
    }

    internal SdlGpuTransferBuffer* CreateTransferBuffer(SdlGpuTransferBufferUsage usage, int size)
    {
        SdlGpuTransferBufferCreateInfo createInfo = new() { Usage = usage, Size = (uint)size };
        SdlGpuTransferBuffer* buffer = SdlGpu.CreateTransferBuffer(Handle, in createInfo);
        SdlGpuError.ThrowIfNull(buffer, $"Could not get {size} bytes of memory to exchange with the graphics card.");
        return buffer;
    }

    internal SdlGpuCommandBuffer* StartCommands()
    {
        SdlGpuCommandBuffer* commandBuffer = SdlGpu.AcquireCommandBuffer(Handle);
        SdlGpuError.ThrowIfNull(commandBuffer, "Could not start giving commands to the graphics card.");
        return commandBuffer;
    }

    internal SdlGpuSampler* GetSampler(TextureFilter filter)
    {
        return filter == TextureFilter.Pixelated ? pixelatedSampler : smoothSampler;
    }

    private static bool IsSeeThrough(Image image)
    {
        ReadOnlySpan<byte> pixels = image.Pixels;

        for (int alphaIndex = Image.BytesPerPixel - 1; alphaIndex < pixels.Length; alphaIndex += Image.BytesPerPixel)
        {
            if (pixels[alphaIndex] < byte.MaxValue)
            {
                return true;
            }
        }

        return false;
    }

    private void ReleaseBuffers(Mesh mesh)
    {
        SdlGpu.ReleaseBuffer(Handle, mesh.VertexBuffer);
        SdlGpu.ReleaseBuffer(Handle, mesh.IndexBuffer);
    }

    private SdlGpuSampler* CreateSampler(SdlGpuFilter filter)
    {
        // Meshes may repeat a texture. Sprites never look outside their region, so it makes no difference to them.
        SdlGpuSamplerCreateInfo createInfo = new()
        {
            MinifyFilter = filter,
            MagnifyFilter = filter,
            MipmapMode = filter,
            AddressModeU = SdlGpuSamplerAddressMode.Repeat,
            AddressModeV = SdlGpuSamplerAddressMode.Repeat,
            AddressModeW = SdlGpuSamplerAddressMode.Repeat,
        };

        SdlGpuSampler* sampler = SdlGpu.CreateSampler(Handle, in createInfo);
        SdlGpuError.ThrowIfNull(sampler, "Could not prepare the graphics card for textures.");
        return sampler;
    }
}
