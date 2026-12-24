using System.Numerics;
using Shvlchck.Core;

namespace Shvlchck.Graphics;

/// <summary>
/// The light on a picture's meshes: one that shines everywhere from the same direction, like the sun, and a softer one that
/// comes from everywhere. Use it with <see cref="Frame.UseLight"/>.
/// </summary>
/// <remarks>
/// A surface that gets a full light of 1 from the two together shows exactly the color of its texture. Strengths are added up
/// the way real light is, so the result looks right to the eye. More than 1 makes the surface brighter than its texture, but never brighter than white.
/// <br/>
/// A new light comes from the upper left behind the viewer, and is a good start for most games.
/// </remarks>
public sealed class Light
{
    /// <summary>Gets or sets the way that the light travels. (0, -1, 0) shines straight down. The length makes no difference.</summary>
    /// <exception cref="ArgumentException">
    /// Thrown when the value is not a direction, such as when all its parts are 0.
    /// </exception>
    public Vector3 Direction
    {
        get;
        set
        {
            NumberCheck.ThrowIfNotDirection(value, nameof(Direction));
            field = Vector3.Normalize(value);
        }
    } = Vector3.Normalize(new Vector3(0.4f, -1f, -0.5f));

    /// <summary>Gets or sets the color of the light with a direction. Its alpha makes no difference.</summary>
    public Color Color { get; set; } = Color.White;

    /// <summary>Gets or sets how much light a surface gets when it faces the light directly. 0 turns this light off.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the strength is not an ordinary number of at least 0.
    /// </exception>
    public float Strength
    {
        get;
        set
        {
            NumberCheck.ThrowIfBelowZero(value, nameof(Strength));
            field = value;
        }
    } = 0.8f;

    /// <summary>Gets or sets the color of the light from everywhere. Its alpha makes no difference.</summary>
    public Color AmbientColor { get; set; } = Color.White;

    /// <summary>Gets or sets how much light every surface gets, also in a shadow and on the side that faces away.</summary>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the strength is not an ordinary number of at least 0.
    /// </exception>
    public float AmbientStrength
    {
        get;
        set
        {
            NumberCheck.ThrowIfBelowZero(value, nameof(AmbientStrength));
            field = value;
        }
    } = 0.25f;

    /// <summary>Gets or sets whether things throw shadows.</summary>
    /// <remarks>
    /// Solid lit meshes and <see cref="SpriteFacing.Upright"/> sprites throw shadows, and every lit mesh shows them.
    /// </remarks>
    public bool HasShadows { get; set; } = true;

    /// <summary>
    /// Gets or sets how far from the camera's target shadows are drawn, or null for twice the height that the camera shows there.
    /// </summary>
    /// <remarks>
    /// Shadows fade out just before this distance. A smaller distance makes their edges sharper. Set it when the camera zooms,
    /// because the edges move a little whenever the distance changes.
    /// </remarks>
    /// <exception cref="ArgumentOutOfRangeException">
    /// Thrown when the distance is not an ordinary number above 0.
    /// </exception>
    public float? ShadowDistance
    {
        get;
        set
        {
            if (value is float distance)
            {
                NumberCheck.ThrowIfNotAboveZero(distance, nameof(ShadowDistance));
            }

            field = value;
        }
    }
}
