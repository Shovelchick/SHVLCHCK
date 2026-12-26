using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>The part of the level that the picture shows. It follows the hero.</summary>
internal sealed class LevelView
{
    private readonly RoomRun room;
    private readonly LevelCamera camera;
    private int knownReturnCount;

    /// <param name="look">How much of the level should be visible.</param>
    /// <param name="settings">How the view follows the hero.</param>
    /// <param name="room">The level with the hero in it.</param>
    /// <param name="stepsPerSecond">How many steps make one second.</param>
    public LevelView(ViewLook look, LevelCameraSettings settings, RoomRun room, int stepsPerSecond)
    {
        this.room = room;
        Camera view = new() { ViewHeight = look.TilesHigh, MinimumViewWidth = look.TilesWide };
        Vector2 levelSize = new(room.Level.Map.Columns, room.Level.Map.Rows);
        camera = new LevelCamera(settings, view, levelSize, room.Character.Feet, stepsPerSecond);
    }

    /// <summary>Gets the middle of the view after the last step, in tiles.</summary>
    public Vector2 Center => camera.Center;

    /// <summary>Follows the hero for one step. Call it after she has moved.</summary>
    /// <param name="screen">The size of the picture during this step.</param>
    public void Step(ScreenSize screen)
    {
        if (room.ReturnCount != knownReturnCount)
        {
            // She goes on far away, and scrolling there would take long.
            knownReturnCount = room.ReturnCount;
            camera.JumpTo(room.Character.Feet);
        }

        camera.Follow(room.Character.Feet, screen, room.Character.IsOnGround);
    }

    /// <summary>Points the camera at the right place for a picture.</summary>
    /// <param name="blend">How far the picture is between the last two steps, from 0 to 1.</param>
    /// <param name="screen">The size of the picture.</param>
    public Camera GetCamera(float blend, ScreenSize screen)
    {
        return camera.GetCamera(blend, screen);
    }
}
