using System.Numerics;
using Shvlchck.Games.Spadework.Art.Drawing;
using Shvlchck.Games.Spadework.Art.Files;

namespace Shvlchck.Games.Spadework.Art.Scenery;

/// <summary>Draws a picture that stands behind the level. Its right edge fits its left one, so copies can stand side by side.</summary>
internal sealed class BackgroundPicture
{
    /// <summary>The tones of a sky, from the horizon to the top.</summary>
    private static readonly Tone[] SkyTones = [Tone.Light, Tone.Middle, Tone.Dark, Tone.Line];

    /// <summary>How far trees stand in the ground, so that none stands beside a steep hill.</summary>
    private const int TreeInGround = 3;

    /// <summary>Over how many pixels one tone goes over into the next. Everything else is calm.</summary>
    private const int MixedPixels = 20;

    private readonly BackgroundArt art;
    private readonly Shading shading;
    private readonly InkPicture picture;

    private BackgroundPicture(BackgroundArt art, Shading shading)
    {
        this.art = art;
        this.shading = shading;
        picture = new InkPicture(art.Width, art.Height);
    }

    public static InkPicture Draw(BackgroundArt art, Shading shading)
    {
        BackgroundPicture background = new(art, shading);

        if (art.Sky is SkyArt sky)
        {
            background.DrawSky(sky);
        }

        for (int index = 0; index < art.Clouds.Count; index++)
        {
            background.DrawCloud(art.Clouds[index], art.Seed + index);
        }

        for (int index = 0; index < art.Ridges.Count; index++)
        {
            background.DrawRidge(art.Ridges[index], art.Seed + (100 * (index + 1)));
        }

        return background.picture;
    }

    /// <summary>Finds how high a row of hills is.</summary>
    public static float FindHeight(RidgeArt ridge, float x, int width)
    {
        return ridge.Height + ridge.Waves.Sum(
            wave => wave.Height * MathF.Sin(2f * MathF.PI * ((x / width * wave.Times) - wave.Shift)));
    }

    private void DrawSky(SkyArt sky)
    {
        for (int fromBottom = 0; fromBottom < art.Height; fromBottom++)
        {
            float bandHeight = (sky.Top - sky.Horizon) / (float)(SkyTones.Length - 1);
            int band = Math.Clamp((int)((fromBottom - sky.Horizon) / bandHeight), 0, SkyTones.Length - 2);
            float middleOfBand = sky.Horizon + ((band + 0.5f) * bandHeight);

            for (int x = 0; x < art.Width; x++)
            {
                Tone tone = IsBeyond(x, fromBottom, fromBottom - middleOfBand) ? SkyTones[band + 1] : SkyTones[band];
                SetPixel(x, fromBottom, new Ink(sky.Material, tone));
            }
        }
    }

    private void DrawCloud(CloudArt cloud, int seed)
    {
        IReadOnlyList<(Vector2 Center, float Radius)> balls = CreateCloudBalls(cloud, seed);
        Vector2 towardLight = new Vector2(shading.IsFromRight ? 0.5f : -0.5f, 0.85f) * (cloud.Height * 0.2f);

        for (int fromBottom = cloud.Y; fromBottom <= cloud.Y + cloud.Height; fromBottom++)
        {
            for (int x = cloud.X - cloud.Width; x <= cloud.X + cloud.Width; x++)
            {
                Vector2 place = new(x + 0.5f, fromBottom + 0.5f);

                if (IsInside(place))
                {
                    Tone tone = !IsInside(place + towardLight) ? Tone.Light
                        : place.Y - cloud.Y < cloud.Height * 0.16f ? Tone.Dark : Tone.Middle;
                    SetPixel(x, fromBottom, new Ink(cloud.Material, tone));
                }
            }
        }

        bool IsInside(Vector2 place)
        {
            return balls.Any(ball => Vector2.DistanceSquared(place, ball.Center) <= ball.Radius * ball.Radius);
        }
    }

    /// <summary>The balls in the middle are the largest ones, and each one overlaps the next.</summary>
    private static IReadOnlyList<(Vector2 Center, float Radius)> CreateCloudBalls(CloudArt cloud, int seed)
    {
        int count = Math.Max(3, 5 * cloud.Width / (2 * cloud.Height));
        List<(Vector2 Center, float Radius)> balls = [];

        for (int index = 0; index < count; index++)
        {
            float share = (index + 0.5f) / count;
            float size = (0.4f + (0.6f * MathF.Sin(MathF.PI * share))) * (0.65f + (0.35f * Noise.Get(index, 0, seed)));
            float radius = cloud.Height * size * 0.6f;
            balls.Add((new Vector2(cloud.X + ((share - 0.5f) * cloud.Width), cloud.Y + (radius * 0.5f)), radius));
        }

        return balls;
    }

    private void DrawRidge(RidgeArt ridge, int seed)
    {
        if (ridge.Trees is TreesArt trees)
        {
            DrawTrees(ridge, trees, seed);
        }

        for (int x = 0; x < art.Width; x++)
        {
            int height = (int)MathF.Round(FindHeight(ridge, x + 0.5f, art.Width));

            for (int fromBottom = 0; fromBottom < height; fromBottom++)
            {
                int depth = height - 1 - fromBottom;
                Tone tone = depth < ridge.Rim ? Tone.Light
                    : IsBeyond(x, fromBottom, depth - ridge.DarkBelow) ? Tone.Dark : Tone.Middle;
                SetPixel(x, fromBottom, new Ink(ridge.Material, tone));
            }
        }
    }

    private void DrawTrees(RidgeArt ridge, TreesArt trees, int seed)
    {
        int places = Math.Max(1, art.Width / trees.Distance);

        for (int index = 0; index < places; index++)
        {
            if (Noise.Get(index, 1, seed) >= trees.Share)
            {
                continue;
            }

            float x = (index + Noise.Get(index, 2, seed)) * art.Width / places;
            float height = float.Lerp(trees.LeastHeight, trees.MostHeight, Noise.Get(index, 3, seed));
            float ground = FindHeight(ridge, x, art.Width) - TreeInGround;

            if (trees.Kind == TreeKind.Round)
            {
                DrawRoundTree(new Vector2(x, ground), height, trees.Material, seed + (10 * index));
            }
            else
            {
                DrawPointedTree(new Vector2(x, ground), height, trees.Material);
            }
        }
    }

    private void DrawRoundTree(Vector2 ground, float height, string material, int seed)
    {
        float radius = height * 0.3f;

        for (int fromGround = 0; fromGround < height * 0.6f; fromGround++)
        {
            for (int side = 0; side < Math.Max(2, height / 14f); side++)
            {
                SetPixel((int)ground.X + side, (int)ground.Y + fromGround, new Ink(material, Tone.Dark));
            }
        }

        // Two clumps at the sides and one on top make a crown.
        DrawClump(new Vector2(-0.24f, 0.55f), 0.85f, seed);
        DrawClump(new Vector2(0.24f, 0.58f), 0.8f, seed + 1);
        DrawClump(new Vector2(0f, 0.72f), 0.95f, seed + 2);

        void DrawClump(Vector2 place, float size, int clumpSeed)
        {
            Vector2 center = ground + (place * height);
            Leaves.Draw(
                center with { Y = art.Height - center.Y },
                radius * size,
                material,
                shading,
                clumpSeed,
                (x, y, ink) => SetPixel(x, art.Height - 1 - y, ink));
        }
    }

    private void DrawPointedTree(Vector2 ground, float height, string material)
    {
        int branches = Math.Max(3, (int)(height / 7f));

        for (int fromGround = 0; fromGround < height; fromGround++)
        {
            // Each row of branches is wide at its lower side.
            float share = fromGround / height;
            float inBranch = share * branches % 1f;
            float halfWidth = height * 0.2f * (1f - share) * (1.25f - (0.6f * inBranch));

            for (int side = (int)MathF.Round(-halfWidth); side <= halfWidth; side++)
            {
                float toLight = side / MathF.Max(halfWidth, 1f) * (shading.IsFromRight ? 1f : -1f);
                Tone tone = inBranch < 0.2f || toLight < -0.2f ? Tone.Dark : toLight > 0.45f ? Tone.Light : Tone.Middle;
                SetPixel((int)ground.X + side, (int)ground.Y + fromGround, new Ink(material, tone));
            }
        }
    }

    /// <summary>Says whether a pixel is behind a border. Close to it the pixels are mixed.</summary>
    private static bool IsBeyond(int x, int y, float distance)
    {
        return Dithering.IsSecond(x, y, 0.5f + (distance / MixedPixels));
    }

    /// <summary>What goes over one edge of the picture comes back at the other one.</summary>
    private void SetPixel(int x, int fromBottom, Ink ink)
    {
        picture[Noise.Repeat(x, art.Width), art.Height - 1 - fromBottom] = ink;
    }
}
