using System.Numerics;
using Shvlchck.Games.Spadework.Animation;
using Shvlchck.Games.Spadework.Creatures;
using Shvlchck.Games.Spadework.Files;
using Shvlchck.Games.Spadework.Rules;
using Shvlchck.Games.Spadework.TileMaps;
using Shvlchck.Graphics;

namespace Shvlchck.Games.Spadework.Drawing;

/// <summary>Draws everything in a level that is neither ground nor the hero. Dispose it when the look changes, which frees its pictures.</summary>
internal sealed class PiecePainter : IDisposable
{
    /// <summary>No picture reaches farther away from its place than this, in tiles.</summary>
    private const int Reach = 3;

    private readonly AnimationSet animations;
    private readonly AnimationPicture pieces;
    private readonly AnimationPicture[] creatures;

    /// <param name="files">The pictures.</param>
    /// <param name="graphics">Makes the pictures.</param>
    public PiecePainter(RoomFiles files, GraphicsDevice graphics)
    {
        animations = files.Pieces.Animations;
        pieces = CreatePicture(files.Pieces);
        creatures = [.. Enum.GetValues<CreatureKind>().Select(kind => CreatePicture(files.Creatures.Sheets[kind]))];

        AnimationPicture CreatePicture(AnimationsFile file)
        {
            return new AnimationPicture(file.Entry, file.Picture, graphics);
        }
    }

    /// <param name="frame">The picture on the screen.</param>
    /// <param name="camera">The camera of the picture.</param>
    /// <param name="room">The level.</param>
    /// <param name="animator">Which frames show.</param>
    /// <param name="blend">How far the picture is between the last two steps, or 1 while everything stands still.</param>
    public void Draw(Frame frame, Camera camera, RoomRun room, RoomAnimator animator, float blend)
    {
        TileRange visible = RoomPainter.FindVisibleTiles(camera, frame.ScreenSize).Grow(Reach);
        DrawFixedPieces(frame, visible, room.Level.Contents, animator);
        DrawCollectables(frame, visible, room, animator);
        DrawPlatforms(frame, visible, room.Platforms, blend);
        DrawCreatures(frame, visible, room.Creatures, animator, blend);
    }

    public void Dispose()
    {
        pieces.Dispose();

        foreach (AnimationPicture picture in creatures)
        {
            picture.Dispose();
        }
    }

    private void DrawFixedPieces(Frame frame, TileRange visible, LevelContents contents, RoomAnimator animator)
    {
        int spikesCell = animations[PieceAnimation.Spikes].GetCell(0);

        for (int index = 0; index < contents.Spikes.Count; index++)
        {
            DrawPiece(frame, visible, spikesCell, contents.Spikes[index], DrawLayer.Pieces);
        }

        for (int index = 0; index < contents.Checkpoints.Count; index++)
        {
            DrawPiece(frame, visible, animator.GetCheckpoint(index).Cell, contents.Checkpoints[index], DrawLayer.Pieces);
        }

        if (contents.Exit is Vector2 exit)
        {
            DrawPiece(frame, visible, animator.Exit.Cell, exit, DrawLayer.Pieces);
        }
    }

    private void DrawCollectables(Frame frame, TileRange visible, RoomRun room, RoomAnimator animator)
    {
        IReadOnlyList<Vector2> seeds = room.Level.Contents.Seeds;

        for (int index = 0; index < seeds.Count; index++)
        {
            if (room.Collectables.IsSeedVisible(index))
            {
                DrawPiece(frame, visible, animator.GetSeed(index).Cell, seeds[index], DrawLayer.Pieces);
            }
        }

        if (room.Collectables.IsGoldenEggVisible)
        {
            DrawPiece(frame, visible, animator.GoldenEgg.Cell, room.Level.Contents.GoldenEgg!.Value, DrawLayer.Pieces);
        }
    }

    private void DrawPlatforms(Frame frame, TileRange visible, IReadOnlyList<MovingPlatform> platforms, float blend)
    {
        for (int index = 0; index < platforms.Count; index++)
        {
            MovingPlatform platform = platforms[index];
            Vector2 upperLeft = Vector2.Lerp(platform.Ledge.PreviousUpperLeft, platform.Ledge.UpperLeft, blend);

            for (int tile = 0; tile < platform.TilesWide; tile++)
            {
                // Her feet are drawn between the last two steps in the same way, so they stay on it.
                int cell = animations[GetPlatformPart(tile, platform.TilesWide)].GetCell(0);
                DrawPiece(frame, visible, cell, upperLeft + new Vector2(tile + 0.5f, -1f), DrawLayer.Platforms);
            }
        }
    }

    private static string GetPlatformPart(int tile, int tilesWide)
    {
        return tilesWide == 1 ? PieceAnimation.PlatformAlone
            : tile == 0 ? PieceAnimation.PlatformLeft
            : tile == tilesWide - 1 ? PieceAnimation.PlatformRight
            : PieceAnimation.PlatformMiddle;
    }

    private void DrawCreatures(Frame frame, TileRange visible, CreatureGroup group, RoomAnimator animator, float blend)
    {
        for (int index = 0; index < group.All.Count; index++)
        {
            Creature creature = group.All[index];
            Vector2 feet = Vector2.Lerp(creature.PreviousFeet, creature.Feet, blend);

            if (!creature.IsGone && visible.Contains(feet))
            {
                int cell = animator.GetCreature(index).GetCellBetweenSteps(blend);
                frame.Draw(creatures[(int)creature.Kind].CreateSprite(cell, feet, isMirrored: !creature.FacesRight) with
                {
                    Layer = DrawLayer.Creatures,
                });
            }
        }
    }

    private void DrawPiece(Frame frame, TileRange visible, int cell, Vector2 place, int layer)
    {
        if (visible.Contains(place))
        {
            frame.Draw(pieces.CreateSprite(cell, place, isMirrored: false) with { Layer = layer });
        }
    }
}
