using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics.Rendering;

/// <summary>Puts a flat view and its sprites on whole pixels of the picture, so that pixel art stays crisp.</summary>
/// <remarks>
/// Every pixel of the art covers the same whole number of picture pixels in both directions. Positions are rounded to pixels
/// of the picture and not to those of the art, so movement is as smooth as the display can show it.<br/>
/// The numbers are doubles, because a level can be thousands of units long.
/// </remarks>
internal readonly struct PixelArtGrid
{
    /// <summary>How much of the wished view must stay visible when the art is enlarged a little more than wished.</summary>
    /// <remarks>
    /// The title bar makes the picture of a maximized window a little lower than the display. Without this, the art would be
    /// a whole step smaller there than when the game fills the display.
    /// </remarks>
    private const double SmallestVisiblePart = 0.9;

    /// <summary>How finely the wished place of the view is kept, in parts of a pixel.</summary>
    private const double PlacesPerPixel = 256.0;

    private readonly int pixelsPerUnit;

    /// <summary>Where the lower left corner of the wished view is, in pixels of the picture from the origin of the world.</summary>
    private readonly double wishedLeft;
    private readonly double wishedBottom;

    /// <summary>The same corner on whole pixels. This is what the picture shows.</summary>
    private readonly double left;
    private readonly double bottom;

    private PixelArtGrid(int pixelsPerUnit, Vector3 target, ScreenSize screen)
    {
        this.pixelsPerUnit = pixelsPerUnit;
        wishedLeft = MoveOffTheMiddle(((double)target.X * pixelsPerUnit) - (screen.Width / 2.0));
        wishedBottom = MoveOffTheMiddle(((double)target.Y * pixelsPerUnit) - (screen.Height / 2.0));
        left = Round(wishedLeft);
        bottom = Round(wishedBottom);
        ViewHeight = (float)screen.Height / pixelsPerUnit;
        Target = new Vector3(
            (float)((left + (screen.Width / 2.0)) / pixelsPerUnit),
            (float)((bottom + (screen.Height / 2.0)) / pixelsPerUnit),
            target.Z);
    }

    /// <summary>How much of the world fits between the bottom and the top of the picture.</summary>
    public float ViewHeight { get; }

    /// <summary>The point in the middle of the picture. It is at most half a pixel away from the camera's target.</summary>
    public Vector3 Target { get; }

    /// <summary>Makes the grid for a view, or gives null when the view is not drawn as pixel art.</summary>
    /// <param name="camera">The camera. Only a flat one that is not turned has art pixels of one size, in straight rows.</param>
    /// <param name="screen">The size of the picture.</param>
    /// <param name="wishedViewHeight">How much height the camera would show without pixel art.</param>
    public static PixelArtGrid? TryCreate(Camera camera, ScreenSize screen, float wishedViewHeight)
    {
        if (screen.ArtPixelsPerUnit is not int artPixelsPerUnit
            || camera.View != CameraView.Flat
            || !camera.Rotation.IsIdentity)
        {
            return null;
        }

        double wishedEnlargement = screen.Height / ((double)wishedViewHeight * artPixelsPerUnit);
        int enlargement = (int)Math.Max(1.0, Math.Floor(wishedEnlargement / SmallestVisiblePart));
        return new PixelArtGrid(enlargement * artPixelsPerUnit, camera.Target, screen);
    }

    /// <summary>Moves a sprite to whole pixels of the picture, if it is pixel art that stands straight.</summary>
    /// <remarks>
    /// The place is rounded as it was wished on the picture. A character that moves together with the camera then stays on the
    /// same pixels, and tiles that touch in the world still touch.
    /// </remarks>
    public SpriteInstance Place(in SpriteInstance sprite, Texture texture)
    {
        bool isStraight = sprite.Facing == SpriteFacing.Front && sprite.Rotation == 0f;

        if (!isStraight || texture.Filter != TextureFilter.Pixelated)
        {
            return sprite;
        }

        SpriteInstance placed = sprite;
        placed.Center.X = PlaceAlongOneDirection(sprite.Center.X, sprite.Size.X, wishedLeft, left);
        placed.Center.Y = PlaceAlongOneDirection(sprite.Center.Y, sprite.Size.Y, wishedBottom, bottom);
        return placed;
    }

    private static double Round(double value)
    {
        return Math.Floor(value + 0.5);
    }

    /// <summary>Changes a place by less than a visible amount, so that it is never exactly between two pixels.</summary>
    /// <remarks>Tiny errors in the positions of tiles could otherwise round neighbors to different sides.</remarks>
    private static double MoveOffTheMiddle(double place)
    {
        return (Math.Floor(place * PlacesPerPixel) + 0.5) / PlacesPerPixel;
    }

    private float PlaceAlongOneDirection(float center, float size, double wishedViewStart, double viewStart)
    {
        double halfSize = Math.Abs((double)size) * pixelsPerUnit / 2.0;
        double start = ((double)center * pixelsPerUnit) - halfSize;
        double pixelOnPicture = Round(start - wishedViewStart);
        return (float)((viewStart + pixelOnPicture + halfSize) / pixelsPerUnit);
    }
}
