namespace Shvlchck.Graphics;

/// <summary>How a camera turns the world into a picture.</summary>
public enum CameraView
{
    /// <summary>Things keep their size however far away they are, which suits 2D games.</summary>
    Flat,

    /// <summary>Things look smaller when they are farther away, as they do in real life.</summary>
    Perspective,
}
