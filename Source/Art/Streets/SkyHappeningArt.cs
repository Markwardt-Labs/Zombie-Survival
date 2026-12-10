namespace Markwardt.ZombieSurvival;

/// <summary>The far off things that cross the sky (<see cref="SkyHappenings"/>), painted small and a little hazy so they read as distant. Everything faces right. Painting is plain CPU work; the textures are made on the main thread.</summary>
public static class SkyHappeningArt
{
    /// <summary>The number of wing poses of a goose.</summary>
    public static readonly int GoosePoses = 3;

    /// <summary>The number of rotor poses of the helicopter.</summary>
    public static readonly int RotorPoses = 2;

    /// <summary>The number of wing poses of a bat.</summary>
    public static readonly int BatPoses = 2;

    private static readonly Dictionary<(SkyHappeningKind Kind, int Pose), Texture2D> textures = [];

    /// <summary>Returns the texture of a pose of a kind, made on first use. Kinds drawn from lines alone (shooting stars and the rocket) have none and must not be asked for.</summary>
    public static Texture2D Texture(SkyHappeningKind kind, int pose)
    {
        if (!textures.TryGetValue((kind, pose), out Texture2D? texture))
        {
            texture = ImageTexture.CreateFromImage(Paint(kind, pose).Image);
            textures[(kind, pose)] = texture;
        }

        return texture;
    }

    /// <summary>Paints a pose of a kind that has a picture.</summary>
    public static PixelCanvas Paint(SkyHappeningKind kind, int pose)
        => kind switch
        {
            SkyHappeningKind.Geese => Goose(pose),
            SkyHappeningKind.Helicopter => Helicopter(pose),
            SkyHappeningKind.Balloon => Balloon(),
            SkyHappeningKind.Kite => Kite(),
            SkyHappeningKind.Jet => Jet(),
            SkyHappeningKind.Bats => Bat(pose),
            SkyHappeningKind.Lanterns => Lantern(),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

    private static PixelCanvas Goose(int pose)
    {
        PixelCanvas c = new(17, 11);
        Color body = new(0.34f, 0.31f, 0.36f);
        Color wing = new(0.46f, 0.43f, 0.48f);
        Color head = new(0.15f, 0.13f, 0.18f);
        c.Rect(4, 5, 7, 2, body);
        c.Rect(5, 7, 5, 1, new Color(0.82f, 0.8f, 0.78f));
        c.Rect(1, 4, 3, 2, head);
        c.Line(11, 5, 14, 4, body, 1);
        c.Rect(14, 3, 2, 2, head);
        c.Set(14, 4, new Color(0.9f, 0.89f, 0.86f));
        c.Set(16, 4, new Color(0.45f, 0.35f, 0.2f));
        int tip = pose switch { 0 => 0, 1 => 5, _ => 10 };
        c.Line(8, 5, 5, tip, wing, 2);
        c.Set(4, tip, head);
        return c;
    }

    private static PixelCanvas Helicopter(int pose)
    {
        PixelCanvas c = new(46, 19);
        Color hull = new(0.3f, 0.34f, 0.32f);
        Color dark = new(0.16f, 0.18f, 0.2f);
        Color glass = new(0.62f, 0.74f, 0.8f);
        c.Line(3, 8, 20, 9, hull, 3);
        c.Rect(1, 3, 3, 8, hull);
        c.Ellipse(18, 6, 22, 10, hull);
        c.Ellipse(30, 7, 9, 6, glass);
        c.Rect(31, 8, 2, 1, new Color(0.9f, 0.96f, 1f));
        c.Rect(23, 9, 4, 4, dark);
        c.Rect(21, 13, 15, 1, dark);
        c.Rect(23, 14, 1, 3, dark);
        c.Rect(33, 14, 1, 3, dark);
        c.Rect(19, 17, 20, 1, dark);
        c.Rect(28, 3, 2, 3, dark);
        if (pose == 0)
        {
            c.Rect(8, 2, 38, 1, dark);
            c.Rect(2, 1, 1, 11, dark);
        }
        else
        {
            c.Rect(19, 2, 20, 1, dark);
            c.Rect(8, 2, 6, 1, new Color(dark, 0.45f));
            c.Rect(40, 2, 6, 1, new Color(dark, 0.45f));
            c.Rect(0, 5, 5, 1, dark);
        }

        return c;
    }

    private static PixelCanvas Balloon()
    {
        PixelCanvas c = new(36, 52);
        Color red = new(0.72f, 0.28f, 0.24f);
        Color cream = new(0.9f, 0.84f, 0.66f);
        Color mustard = new(0.82f, 0.6f, 0.2f);
        Color teal = new(0.25f, 0.46f, 0.48f);
        Color[] gores = [red, cream, mustard, red, cream, teal, red];
        for (int y = 0; y < 38; y++)
        {
            // A round crown that narrows to the neck.
            float t = y / 37f;
            float half = t < 0.45f ? 17f * MathF.Sqrt(Math.Max(0f, 1f - MathF.Pow((0.45f - t) / 0.47f, 2f))) : 17f - (13f * MathF.Pow((t - 0.45f) / 0.55f, 1.4f));
            int left = (int)MathF.Round(18f - half);
            int right = (int)MathF.Round(18f + half);
            for (int x = left; x < right; x++)
            {
                float across = (x + 0.5f - left) / Math.Max(1, right - left);
                Color color = gores[Math.Clamp((int)(across * gores.Length), 0, gores.Length - 1)];
                c.Set(x, y, across > 0.74f ? color.Darkened(0.18f) : across < 0.2f && t < 0.5f ? color.Lightened(0.14f) : color);
            }
        }

        c.Rect(9, 12, 6, 5, new Color(0.45f, 0.5f, 0.3f));
        c.Frame(9, 12, 6, 5, new Color(0.24f, 0.22f, 0.18f));
        Color rope = new(0.2f, 0.16f, 0.14f);
        c.Line(14, 38, 14, 44, rope, 1);
        c.Line(21, 38, 21, 44, rope, 1);
        c.Rect(13, 44, 10, 7, new Color(0.55f, 0.38f, 0.2f));
        c.Rect(13, 44, 10, 1, new Color(0.72f, 0.52f, 0.28f));
        c.Rect(15, 41, 2, 3, new Color(0.2f, 0.2f, 0.26f));
        c.Rect(15, 40, 2, 2, new Color(0.84f, 0.66f, 0.52f));
        return c;
    }

    private static PixelCanvas Kite()
    {
        PixelCanvas c = new(15, 19);
        Color red = new(0.82f, 0.22f, 0.2f);
        Color yellow = new(0.94f, 0.76f, 0.22f);
        c.Polygon([new(7, 0), new(14, 7), new(7, 7)], red);
        c.Polygon([new(7, 0), new(0, 7), new(7, 7)], yellow);
        c.Polygon([new(0, 7), new(7, 7), new(7, 18)], red);
        c.Polygon([new(14, 7), new(7, 7), new(7, 18)], yellow);
        Color spar = new(0.28f, 0.18f, 0.12f);
        c.Rect(7, 0, 1, 18, spar);
        c.Rect(1, 7, 13, 1, spar);
        return c;
    }

    private static PixelCanvas Jet()
    {
        PixelCanvas c = new(25, 11);
        Color hull = new(0.86f, 0.89f, 0.95f);
        Color shade = new(0.26f, 0.3f, 0.44f);
        c.Rect(3, 5, 18, 2, hull);
        c.Rect(3, 7, 17, 1, shade);
        c.Rect(21, 5, 2, 2, hull);
        c.Rect(23, 6, 2, 1, shade);
        c.Line(14, 5, 8, 0, shade, 2);
        c.Line(14, 6, 8, 10, shade, 2);
        c.Line(5, 5, 2, 2, shade, 2);
        c.Rect(16, 5, 4, 1, shade);
        return c;
    }

    private static PixelCanvas Bat(int pose)
    {
        PixelCanvas c = new(9, 5);
        Color skin = new(0.3f, 0.22f, 0.36f);
        c.Rect(4, 2, 1, 2, skin);
        c.Set(3, 1, skin);
        c.Set(5, 1, skin);
        int tip = pose == 0 ? 0 : 4;
        c.Line(3, 2, 0, tip, skin, 1);
        c.Line(5, 2, 8, tip, skin, 1);
        c.Set(2, 2, skin);
        c.Set(6, 2, skin);
        return c;
    }

    private static PixelCanvas Lantern()
    {
        PixelCanvas c = new(9, 11);
        Color paper = new(1f, 0.7f, 0.34f);
        c.Rect(2, 0, 5, 1, paper.Darkened(0.12f));
        c.Rect(1, 1, 7, 6, paper);
        c.Rect(2, 7, 5, 2, paper.Darkened(0.08f));
        c.Rect(3, 3, 3, 4, new Color(1f, 0.9f, 0.6f));
        c.Rect(1, 1, 1, 6, paper.Darkened(0.2f));
        c.Rect(7, 1, 1, 6, paper.Darkened(0.3f));
        c.Rect(3, 9, 3, 1, new Color(0.35f, 0.2f, 0.12f));
        c.Set(4, 10, new Color(1f, 0.95f, 0.7f));
        return c;
    }
}
