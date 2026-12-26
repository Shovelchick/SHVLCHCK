using Shvlchck.Games.Spadework.Art.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Art;

/// <summary>Many pictures of the same size in one image, and the movements that show them.</summary>
/// <param name="Picture">The image. Each movement begins at the left of a new row.</param>
/// <param name="Frame">The size of each picture.</param>
/// <param name="Motions">The movements.</param>
internal sealed record MotionSheet(Image Picture, FrameSize Frame, IReadOnlyList<SheetMotion> Motions);

/// <summary>A movement in an image.</summary>
/// <param name="Name">The name.</param>
/// <param name="Timing">When its pictures show.</param>
/// <param name="Cells">The place of every picture in the image, counted row by row.</param>
internal sealed record SheetMotion(string Name, IMotionTiming Timing, IReadOnlyList<int> Cells);
