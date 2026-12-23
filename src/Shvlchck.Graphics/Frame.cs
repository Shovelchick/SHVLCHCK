using Shvlchck.Core;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics;

/// <summary>One picture that a game draws. The engine shows it when the game's draw method returns.</summary>
/// <remarks>
/// The engine reuses this object, so do not keep it after the draw method returns.<br/>
/// A nearer thing covers a farther one, whatever the order in which they are drawn. Sprites with the same Z cover the
/// ones that were drawn before them. See-through things show what is behind them.
/// </remarks>
public sealed class Frame
{
    private static readonly Camera DefaultCamera = new();

    private readonly GraphicsDevice? device;

    /// <param name="device">The only device whose textures and meshes can be drawn. Tests without one use null.</param>
    internal Frame(GraphicsDevice? device)
    {
        this.device = device;
    }

    /// <summary>Gets how far this picture is between the last two simulation steps, from 0 to 1.</summary>
    /// <remarks>
    /// Draw a moving thing at <c>previous + ((current - previous) * Blend)</c>, where the two values are from before and
    /// after the last step. Movement then looks smooth on every display.
    /// </remarks>
    public float Blend { get; private set; }

    /// <summary>Gets the size of this picture. It changes when the player resizes the window.</summary>
    public ScreenSize ScreenSize { get; private set; }

    /// <summary>The color behind everything else.</summary>
    internal Color BackgroundColor { get; private set; }

    internal CameraPose CameraPose { get; private set; }

    internal DrawList DrawList { get; } = new();

    /// <summary>Sets the color behind everything else. A frame that is never cleared is black.</summary>
    /// <remarks>It does not remove what was already drawn on this frame.</remarks>
    /// <param name="color">The color of the background.</param>
    public void Clear(Color color)
    {
        BackgroundColor = color;
    }

    /// <summary>Chooses what this picture shows. Without this call it is a new <see cref="Camera"/>.</summary>
    /// <remarks>
    /// One camera counts for the whole picture, also for what was drawn before this call. If a game calls this again, the
    /// last camera counts. Changing the camera afterwards has no effect on this picture.
    /// </remarks>
    /// <param name="camera">The camera to look through.</param>
    public void UseCamera(Camera camera)
    {
        ArgumentNullException.ThrowIfNull(camera);
        CameraPose = new CameraPose(camera);
    }

    /// <summary>Draws a sprite.</summary>
    /// <param name="sprite">The sprite to draw.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the sprite has no sheet, its region is not on the sheet, or one of its numbers is not finite.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the texture belongs to another run of the game.
    /// </exception>
    public void Draw(in Sprite sprite)
    {
        SpriteInstance instance = SpriteInstance.Create(sprite);
        ThrowIfFromAnotherDevice(sprite.Sheet.Texture.Device);
        DrawList.Add(instance, sprite.Sheet.Texture, sprite.Layer);
    }

    /// <summary>Draws a mesh.</summary>
    /// <param name="mesh">The mesh to draw, with its texture and place in the world.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the mesh or texture is missing, a scale is below 0, or one of the numbers is not finite.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the mesh or texture belongs to another run of the game.
    /// </exception>
    public void Draw(in MeshInstance mesh)
    {
        CheckMesh(mesh);
        ThrowIfFromAnotherDevice(mesh.Mesh.Device);
        ThrowIfFromAnotherDevice(mesh.Texture.Device);
        DrawList.Add(mesh);
    }

    /// <summary>Makes the frame ready for a new picture.</summary>
    internal void Begin(float blend, ScreenSize screenSize)
    {
        Blend = blend;
        ScreenSize = screenSize;
        BackgroundColor = Color.Black;
        CameraPose = new CameraPose(DefaultCamera);
        DrawList.Clear();
    }

    private static void CheckMesh(in MeshInstance mesh)
    {
        if (mesh.Mesh is null || mesh.Texture is null)
        {
            throw new ArgumentException(
                "The mesh instance has no mesh or no texture. Create it with new MeshInstance(mesh, texture).", nameof(mesh));
        }

        NumberCheck.ThrowIfNotFinite(mesh.Position, nameof(mesh.Position));
        NumberCheck.ThrowIfNotFinite(mesh.Scale, nameof(mesh.Scale));
        NumberCheck.ThrowIfNotRotation(mesh.Rotation, nameof(mesh.Rotation));

        if (mesh.Scale.X < 0f || mesh.Scale.Y < 0f || mesh.Scale.Z < 0f)
        {
            throw new ArgumentException(
                $"The scale is {mesh.Scale}, but no part of it can be below 0, because that turns a mesh inside out.",
                nameof(mesh));
        }
    }

    private void ThrowIfFromAnotherDevice(GraphicsDevice owner)
    {
        if (owner != device)
        {
            throw new InvalidOperationException(
                "This texture or mesh was made with another GraphicsDevice. Make textures and meshes in the game's Load "
                    + "method, which runs again each time the game starts.");
        }
    }
}
