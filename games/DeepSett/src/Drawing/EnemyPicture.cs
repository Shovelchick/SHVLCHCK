using System.Numerics;
using Shvlchck.Core;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>The pictures of one kind of enemy on the graphics card.</summary>
internal sealed class EnemyPicture : IDisposable
{
    private readonly EnemyLook look;
    private readonly ShapePicture shadow;
    private readonly ShapePicture body;
    private readonly ShapePicture head;

    /// <summary>The same shapes in the color of somebody who was just hit.</summary>
    private readonly ShapePicture hitBody;
    private readonly ShapePicture hitHead;

    public EnemyPicture(EnemyLook look, Color hitColor, int pixelsPerTile, GraphicsDevice graphics)
    {
        this.look = look;
        shadow = new ShapePicture(look.Shadow, pixelsPerTile, graphics);
        body = new ShapePicture(look.Body, pixelsPerTile, graphics);
        head = new ShapePicture(look.Head, pixelsPerTile, graphics);
        hitBody = new ShapePicture(Paint(look.Body, hitColor), pixelsPerTile, graphics);
        hitHead = new ShapePicture(Paint(look.Head, hitColor), pixelsPerTile, graphics);
    }

    /// <summary>Gets how high above the feet its signs show, in tiles.</summary>
    public float SignUp => look.SignUp;

    /// <param name="frame">The frame.</param>
    /// <param name="ground">The middle of its box on the ground.</param>
    /// <param name="enemy">What it does.</param>
    /// <param name="isJustHit">Whether the shovel has just hit it.</param>
    public void Draw(Frame frame, Vector2 ground, Enemy enemy, bool isJustHit)
    {
        float opacity = 1f - enemy.BeatenProgress;
        float scale = 1f + ((look.SwellsTo - 1f) * enemy.WarningProgress);
        Vector2 feet = ground - (enemy.Aim * (look.DrawsBackTiles * enemy.WarningProgress));
        Vector2 headFeet = feet + (enemy.Aim * (look.HeadTiles * scale));
        shadow.Draw(frame, feet, scale, opacity: opacity);

        // Its head is behind the body when it looks up, away from the viewer.
        bool isHeadBehind = enemy.Aim.Y > 0f;
        (ShapePicture shownBody, ShapePicture shownHead) = isJustHit ? (hitBody, hitHead) : (body, head);

        if (isHeadBehind)
        {
            shownHead.Draw(frame, headFeet, scale, opacity: opacity);
        }

        shownBody.Draw(frame, feet, scale, opacity: opacity);

        if (!isHeadBehind)
        {
            shownHead.Draw(frame, headFeet, scale, opacity: opacity);
        }
    }

    public void Dispose()
    {
        shadow.Dispose();
        body.Dispose();
        head.Dispose();
        hitBody.Dispose();
        hitHead.Dispose();
    }

    private static ShapesLook Paint(ShapesLook look, Color color)
    {
        return look with { Shapes = [.. look.Shapes.Select(shape => shape with { Color = color })] };
    }
}
