using Shvlchck.Graphics.Sdl3;

namespace Shvlchck.Graphics;

/// <summary>A picture that the graphics card can draw. Create it with <see cref="GraphicsDevice.CreateTexture"/>.</summary>
/// <remarks>
/// It stays on the graphics card until the game ends or <see cref="Dispose"/> frees it, so create it once and not for every
/// frame.
/// </remarks>
public sealed unsafe class Texture : IDisposable
{
    internal Texture(
        GraphicsDevice device, SdlGpuTexture* handle, int width, int height, TextureFilter filter, bool isSeeThrough)
    {
        Device = device;
        Handle = handle;
        Width = width;
        Height = height;
        Filter = filter;
        IsSeeThrough = isSeeThrough;
    }

    /// <summary>Gets the width in pixels.</summary>
    public int Width { get; }

    /// <summary>Gets the height in pixels.</summary>
    public int Height { get; }

    /// <summary>Gets how the texture looks when it is drawn larger, smaller or turned.</summary>
    public TextureFilter Filter { get; }

    /// <summary>The graphics device that made the texture, which is the only one that can draw it.</summary>
    internal GraphicsDevice Device { get; }

    internal SdlGpuTexture* Handle { get; }

    /// <summary>True when at least one pixel is not solid.</summary>
    internal bool IsSeeThrough { get; }

    /// <summary>True after <see cref="Dispose"/>. The texture can then no longer be drawn.</summary>
    internal bool IsFreed { get; private set; }

    /// <summary>Frees the memory that the texture takes on the graphics card. It cannot be drawn after this.</summary>
    /// <remarks>
    /// A game needs this only for what it no longer uses while it goes on, such as the last level's pictures. The engine frees
    /// the rest when the game ends. Freeing a texture twice is allowed.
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
