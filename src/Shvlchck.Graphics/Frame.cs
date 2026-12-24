using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Graphics.Fonts;
using Shvlchck.Graphics.Rendering;

namespace Shvlchck.Graphics;

/// <summary>One picture that a game draws. The engine shows it when the game's draw method returns.</summary>
/// <remarks>
/// The engine reuses this object, so do not keep it after the draw method returns.<br/>
/// A nearer thing covers a farther one, whatever the order in which they are drawn. Sprites with the same Z cover the
/// ones that were drawn before them. See-through things show what is behind them.<br/>
/// What is drawn on the screen covers the whole world.
/// </remarks>
public sealed class Frame
{
    private static readonly Camera DefaultCamera = new();

    private readonly GraphicsDevice? device;
    private readonly Camera screenCamera = new() { View = CameraView.Flat };
    private int freedCountAtStart;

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

    /// <summary>The light on the meshes of the world, or null when every mesh has its own colors.</summary>
    internal LightPose? LightPose { get; private set; }

    internal DrawList DrawList { get; } = new();

    /// <summary>What is drawn on top of the world. Here Y points up from the top of the screen, as in the world.</summary>
    internal DrawList ScreenDrawList { get; } = new();

    /// <summary>Shows the screen's pixels as units of a flat world, with the top left corner of the screen at 0.</summary>
    internal CameraPose ScreenPose { get; private set; }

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
        CameraPose = new CameraPose(camera, ScreenSize.AspectRatio);
    }

    /// <summary>Chooses the light on this picture's meshes. Without this call every mesh has its own colors.</summary>
    /// <remarks>
    /// One light counts for the whole picture and all its layers, also for what was drawn before this call. If a game calls this
    /// again, the last light counts. Changing the light afterwards has no effect on this picture.<br/>
    /// It changes no sprites, no texts and nothing on the screen. <see cref="MeshInstance.IsLit"/> takes a mesh out.
    /// </remarks>
    /// <param name="light">The light.</param>
    public void UseLight(Light light)
    {
        ArgumentNullException.ThrowIfNull(light);
        LightPose = new LightPose(light);
    }

    /// <summary>Draws a sprite.</summary>
    /// <param name="sprite">The sprite to draw.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the sprite has no sheet, its region is not on the sheet, or one of its numbers is not finite.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Thrown when the texture was freed.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the texture belongs to another run of the game.
    /// </exception>
    public void Draw(in Sprite sprite)
    {
        SpriteInstance instance = SpriteInstance.Create(sprite);
        ThrowIfUnusable(sprite.Sheet.Texture);
        DrawList.Add(instance, sprite.Sheet.Texture, sprite.Layer);
    }

    /// <summary>Draws a mesh.</summary>
    /// <param name="mesh">The mesh to draw, with its texture and place in the world.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the mesh or texture is missing, a scale is below 0, or one of the numbers is not finite.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Thrown when the mesh or texture was freed.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the mesh or texture belongs to another run of the game.
    /// </exception>
    public void Draw(in MeshInstance mesh)
    {
        CheckMesh(mesh);
        ThrowIfUnusable(mesh.Mesh);
        ThrowIfUnusable(mesh.Texture);
        DrawList.Add(mesh);
    }

    /// <summary>Draws a text in the world. It always faces the positive Z direction, like a sprite.</summary>
    /// <param name="text">The text to draw.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the font or content is missing, or one of the numbers is not possible.
    /// </exception>
    /// <exception cref="ShvlchckException">
    /// Thrown when the font does not have one of the characters.
    /// </exception>
    public void Draw(in Text text)
    {
        TextDrawer.Draw(this, text, isOnScreen: false);
    }

    /// <summary>Draws a sprite on top of the world, at a place on the screen that no camera changes.</summary>
    /// <remarks>
    /// Positions and sizes are in pixels, from the top left corner of the screen, with Y pointing down.
    /// <see cref="Core.InputState.MousePosition"/> and <see cref="Camera.WorldToScreen"/> use the same places. Work with
    /// <see cref="ScreenSize"/>, because every player's screen is different.<br/>
    /// Layers and Z decide what covers what on the screen, but nothing of the world ever covers it.
    /// </remarks>
    /// <param name="sprite">The sprite to draw.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the sprite has no sheet, its region is not on the sheet, or one of its numbers is not finite.
    /// </exception>
    /// <exception cref="ObjectDisposedException">
    /// Thrown when the texture was freed.
    /// </exception>
    /// <exception cref="InvalidOperationException">
    /// Thrown when the texture belongs to another run of the game.
    /// </exception>
    public void DrawOnScreen(in Sprite sprite)
    {
        SpriteInstance instance = SpriteInstance.Create(sprite);
        ThrowIfUnusable(sprite.Sheet.Texture);
        instance.Size = sprite.Size ?? instance.Size * sprite.Sheet.PixelsPerUnit;
        instance.Center.Y = -instance.Center.Y;
        ScreenDrawList.Add(instance, sprite.Sheet.Texture, sprite.Layer);
    }

    /// <summary>Draws a text on top of the world, at a place on the screen that no camera changes.</summary>
    /// <remarks>Positions and sizes are in pixels, like those of <see cref="DrawOnScreen(in Sprite)"/>.</remarks>
    /// <param name="text">The text to draw.</param>
    /// <exception cref="ArgumentException">
    /// Thrown when the font or content is missing, or one of the numbers is not possible.
    /// </exception>
    /// <exception cref="ShvlchckException">
    /// Thrown when the font does not have one of the characters.
    /// </exception>
    public void DrawOnScreen(in Text text)
    {
        TextDrawer.Draw(this, text, isOnScreen: true);
    }

    /// <summary>Makes the frame ready for a new picture.</summary>
    internal void Begin(float blend, ScreenSize screenSize)
    {
        Blend = blend;
        ScreenSize = screenSize;
        BackgroundColor = Color.Black;
        CameraPose = new CameraPose(DefaultCamera, screenSize.AspectRatio);
        LightPose = null;
        ScreenPose = CreateScreenPose(screenSize);
        DrawList.Clear();
        ScreenDrawList.Clear();
        freedCountAtStart = device?.FreedCount ?? 0;
    }

    /// <summary>Notices a texture or mesh that was drawn on this picture and then freed. The engine asks after the game has drawn.</summary>
    /// <exception cref="ObjectDisposedException">
    /// Thrown when something on this picture no longer exists.
    /// </exception>
    internal void ThrowIfSomethingWasFreed()
    {
        // Looking through a whole picture takes time, and games almost never free anything while they draw.
        if (device is null || device.FreedCount == freedCountAtStart)
        {
            return;
        }

        CheckForFreed(DrawList);
        CheckForFreed(ScreenDrawList);
    }

    private CameraPose CreateScreenPose(ScreenSize screenSize)
    {
        screenCamera.Target = new Vector3(screenSize.Width / 2f, -screenSize.Height / 2f, 0f);
        screenCamera.ViewHeight = screenSize.Height;
        return new CameraPose(screenCamera, screenSize.AspectRatio);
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

    private static void CheckForFreed(DrawList list)
    {
        const string Remedy = "It was freed after it was drawn on this picture. Free it in the game's Update method instead.";

        foreach (Texture texture in list.SpriteTextures)
        {
            ThrowIfFreed(texture, Remedy);
        }

        foreach (MeshInstance mesh in list.Meshes)
        {
            ThrowIfFreed(mesh.Mesh, Remedy);
            ThrowIfFreed(mesh.Texture, Remedy);
        }
    }

    private static void ThrowIfFreed(Texture texture, string remedy)
    {
        if (texture.IsFreed)
        {
            throw CreateFreedError(nameof(Texture), $"This {texture.Width} by {texture.Height} texture", remedy);
        }
    }

    private static void ThrowIfFreed(Mesh mesh, string remedy)
    {
        if (mesh.IsFreed)
        {
            throw CreateFreedError(nameof(Mesh), $"This mesh with {mesh.IndexCount / 3} triangles", remedy);
        }
    }

    private static ObjectDisposedException CreateFreedError(string type, string description, string remedy)
    {
        return new ObjectDisposedException(type, $"{description} no longer exists. {remedy}");
    }

    private void ThrowIfUnusable(Texture texture)
    {
        ThrowIfFromAnotherDevice(texture.Device);
        ThrowIfFreed(texture, "The game called Dispose on it. Free a texture only when nothing draws it anymore.");
    }

    private void ThrowIfUnusable(Mesh mesh)
    {
        ThrowIfFromAnotherDevice(mesh.Device);
        ThrowIfFreed(mesh, "The game called Dispose on it. Free a mesh only when nothing draws it anymore.");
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
