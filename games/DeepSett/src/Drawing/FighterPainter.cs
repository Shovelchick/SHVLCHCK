using System.Numerics;
using Shvlchck.Games.DeepSett.Animating;
using Shvlchck.Games.DeepSett.Files;
using Shvlchck.Games.DeepSett.Fighting;
using Shvlchck.Games.DeepSett.Walking;
using Shvlchck.Graphics;

namespace Shvlchck.Games.DeepSett.Drawing;

/// <summary>Draws everybody who fights, and what toads spit.</summary>
internal sealed class FighterPainter : IDisposable
{
    private readonly FightLook look;
    private readonly StepTimes times;
    private readonly BoxSize heroBox;
    private readonly HeroPicture hero;
    private readonly EnemyLooks enemyLooks;
    private readonly Dictionary<EnemyKind, FigurePicture> enemies;
    private readonly ShapePicture spit;
    private readonly ShapePicture warningSign;
    private readonly ShapePicture dazedSign;

    /// <param name="look">The colors and shapes.</param>
    /// <param name="figures">The animations of the enemies.</param>
    /// <param name="hero">The pictures of the hero. They belong to somebody else.</param>
    /// <param name="heroBox">The box around her feet.</param>
    /// <param name="times">How many steps make one second.</param>
    /// <param name="pixelsPerTile">How many pixels a tile is wide and high.</param>
    /// <param name="graphics">The graphics card.</param>
    public FighterPainter(
        LookFile look,
        FigureFiles figures,
        HeroPicture hero,
        BoxSize heroBox,
        StepTimes times,
        int pixelsPerTile,
        GraphicsDevice graphics)
    {
        this.look = look.Fight;
        this.hero = hero;
        this.heroBox = heroBox;
        this.times = times;
        enemyLooks = look.Enemies;
        enemies = figures.Enemies.ToDictionary(
            enemy => enemy.Key,
            enemy => new FigurePicture(
                enemy.Value.Sheet, look.Enemies.Get(enemy.Key).Shadow, look.Fight.HitColor, pixelsPerTile, graphics));
        spit = new ShapePicture(look.Spit, pixelsPerTile, graphics);
        warningSign = new ShapePicture(look.Fight.WarningSign, pixelsPerTile, graphics);
        dazedSign = new ShapePicture(look.Fight.DazedSign, pixelsPerTile, graphics);
    }

    /// <summary>Says whether the hero shows. While nothing can hurt her after a hit, she blinks as soon as the player can steer her.</summary>
    /// <param name="shown">The hero.</param>
    /// <param name="stepsOfBlink">For how many steps she shows, and then does not show.</param>
    public static bool IsHeroVisible(Hero shown, int stepsOfBlink)
    {
        bool canBlink = shown.SafeStepsLeft > 0 && shown.Action is not (HeroAction.Hurt or HeroAction.Beaten);
        return !canBlink || shown.SafeStepsLeft / stepsOfBlink % 2 == 0;
    }

    /// <param name="frame">The frame.</param>
    /// <param name="shown">The hero.</param>
    /// <param name="animator">Which picture of her shows.</param>
    /// <param name="feet">Where her feet are drawn.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void DrawHero(Frame frame, Hero shown, HeroAnimator animator, Vector2 feet, float blend)
    {
        if (IsHeroVisible(shown, times.CountAtLeastOne(look.SecondsOfBlink)))
        {
            // The box is where her feet are, so the point between them is in its middle.
            Vector2 ground = feet + new Vector2(0f, heroBox.TilesHigh / 2f);
            hero.Draw(frame, animator.Shown.Motion, animator.Player.GetCellBetweenSteps(blend), ground);
        }
    }

    /// <param name="frame">The frame.</param>
    /// <param name="enemy">The enemy.</param>
    /// <param name="animator">Which picture of it shows.</param>
    /// <param name="feet">Where its feet are drawn.</param>
    /// <param name="blend">How far the picture is between the last two steps.</param>
    public void DrawEnemy(Frame frame, Enemy enemy, EnemyAnimator animator, Vector2 feet, float blend)
    {
        Vector2 ground = feet + new Vector2(0f, enemy.Box.Size.Y / 2f);
        bool isJustHit = enemy.StepsSinceHit < times.Count(look.SecondsOfHitColor);
        int cell = animator.Player.GetCellBetweenSteps(blend);
        enemies[enemy.Kind].Draw(frame, cell, ground, opacity: 1f - enemy.BeatenProgress, isJustHit: isJustHit);

        ShapePicture? sign = enemy.State switch
        {
            EnemyState.Warning => warningSign,
            EnemyState.Dazed => dazedSign,
            _ => null,
        };
        sign?.Draw(frame, ground + new Vector2(0f, enemyLooks.Get(enemy.Kind).SignUp), layer: DrawLayer.Signs);
    }

    /// <param name="frame">The frame.</param>
    /// <param name="place">The middle of its box on the ground.</param>
    public void DrawSpit(Frame frame, Vector2 place)
    {
        spit.Draw(frame, place);
    }

    public void Dispose()
    {
        foreach (FigurePicture picture in enemies.Values)
        {
            picture.Dispose();
        }

        spit.Dispose();
        warningSign.Dispose();
        dazedSign.Dispose();
    }
}
