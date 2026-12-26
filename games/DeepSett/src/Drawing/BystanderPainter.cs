using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws the villagers and the honeyguide, who take no part in a fight.</summary>
internal sealed class BystanderPainter : IDisposable
{
    private readonly Dictionary<string, FigurePicture> villagers;
    private readonly FigurePicture? honeyguide;

    /// <param name="look">Their shadows.</param>
    /// <param name="figures">Their animations.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    public BystanderPainter(LookFile look, FigureFiles figures, int pixelsPerTile, GraphicsDevice graphics)
    {
        villagers = figures.Villagers.ToDictionary(
            villager => villager.Key,
            villager => new FigurePicture(villager.Value.Sheet, look.Villagers.Shadow, hitColor: null, pixelsPerTile, graphics));
        honeyguide = figures.Honeyguide is FigureAnimations bird
            ? new FigurePicture(bird.Sheet, look.Honeyguide.Shadow, hitColor: null, pixelsPerTile, graphics)
            : null;
    }

    public void DrawVillager(Frame frame, VillagerAnimator villager)
    {
        villagers[villager.Mark].Draw(frame, villager.Player.Cell, villager.Ground);
    }

    /// <param name="frame">The frame.</param>
    /// <param name="bird">The bird.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void DrawHoneyguide(Frame frame, HoneyguideAnimator bird, float blend)
    {
        BirdPlace place = BirdPlace.Lerp(bird.PreviousPlace, bird.Place, blend);
        honeyguide?.Draw(frame, bird.Player.Cell, place.Ground, place.Height, bird.IsFlying ? DrawLayer.Flying : DrawLayer.Standing);
    }

    public void Dispose()
    {
        foreach (FigurePicture picture in villagers.Values)
        {
            picture.Dispose();
        }

        honeyguide?.Dispose();
    }
}
