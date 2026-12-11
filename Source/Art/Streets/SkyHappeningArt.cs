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

    /// <summary>The number of wing poses of a vulture: level, raised and banking.</summary>
    public static readonly int VulturePoses = 3;

    /// <summary>The number of sizes of a puff of signal smoke.</summary>
    public static readonly int PuffSizes = 3;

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
            SkyHappeningKind.Starlings => Starling(pose),
            SkyHappeningKind.SmokeSignal => Puff(pose),
            SkyHappeningKind.CrateDrop => Crate(),
            SkyHappeningKind.Searchlight => Lamp(),
            SkyHappeningKind.Fireflies => Firefly(),
            SkyHappeningKind.HeatLightning => Anvil(),
            SkyHappeningKind.WeatherBalloon => Sonde(),
            SkyHappeningKind.Vultures => Vulture(pose),
            _ => throw new ArgumentOutOfRangeException(nameof(kind)),
        };

    private static PixelCanvas Starling(int pose)
    {
        PixelCanvas c = new(7, 5);
        Color body = new(0.14f, 0.12f, 0.18f);
        c.Rect(2, 2, 3, 2, body);
        c.Set(5, 2, body);
        c.Set(1, 3, body);
        int tip = pose == 0 ? 0 : 4;
        c.Line(3, 2, 1, tip, body, 1);
        c.Line(3, 2, 5, tip, body, 1);
        return c;
    }

    private static PixelCanvas Puff(int size)
    {
        // Dyed smoke, so a signal is told from the grey smoke of anything merely burning. Many small lobes with a broken rim, since a few large flat discs read as balloons.
        int d = 9 + (Math.Clamp(size, 0, PuffSizes - 1) * 5);
        PixelCanvas c = new(d + 5, d + 3);
        Color smoke = new(0.8f, 0.46f, 0.32f);
        RandomNumberGenerator r = StreetPalette.Random(4711 + size);
        float cx = (d + 5) / 2f;
        float cy = (d + 3) / 2f;
        List<(float X, float Y, float R)> lobes = [(cx, cy, d * 0.3f)];
        for (int i = 0; i < 7; i++)
        {
            float angle = ((i / 7f) * MathF.Tau) + r.RandfRange(-0.4f, 0.4f);
            lobes.Add((cx + (MathF.Cos(angle) * d * 0.3f), cy + (MathF.Sin(angle) * d * 0.25f), d * r.RandfRange(0.13f, 0.23f)));
        }

        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float best = float.MaxValue;
                float rise = 0f;
                foreach ((float X, float Y, float R) lobe in lobes)
                {
                    float dx = x + 0.5f - lobe.X;
                    float dy = y + 0.5f - lobe.Y;
                    float far = MathF.Sqrt((dx * dx) + (dy * dy)) / lobe.R;
                    if (far < best)
                    {
                        best = far;
                        rise = -(dx + (dy * 2f)) / (lobe.R * 3f);
                    }
                }

                bool rim = best > 0.8f;
                if (best > 1.12f || (rim && ((x + y) & 1) == 0))
                {
                    continue;
                }

                Color shade = rise > 0.25f ? smoke.Lightened(0.18f) : rise < -0.3f ? smoke.Darkened(0.2f) : smoke;
                c.Set(x, y, new Color(shade, rim ? 0.55f : 0.82f));
            }
        }

        return c;
    }

    private static PixelCanvas Crate()
    {
        PixelCanvas c = new(23, 30);
        Color silk = new(0.88f, 0.84f, 0.74f);
        Color band = new(0.84f, 0.42f, 0.2f);
        for (int y = 0; y < 9; y++)
        {
            int half = (int)MathF.Round(11f * MathF.Sqrt(1f - MathF.Pow((8 - y) / 9f, 2f)));
            for (int x = 11 - half; x <= 11 + half; x++)
            {
                c.Set(x, y, (x + 30) / 5 % 2 == 0 ? band : silk);
            }
        }

        Color cord = new(0.22f, 0.2f, 0.22f);
        c.Line(1, 9, 9, 21, cord, 1);
        c.Line(8, 9, 10, 21, cord, 1);
        c.Line(14, 9, 12, 21, cord, 1);
        c.Line(21, 9, 13, 21, cord, 1);
        c.Rect(7, 21, 9, 8, new Color(0.62f, 0.45f, 0.24f));
        c.Rect(7, 21, 9, 2, new Color(0.76f, 0.58f, 0.32f));
        c.Line(8, 23, 14, 28, new Color(0.38f, 0.26f, 0.14f), 1);
        return c;
    }

    private static PixelCanvas Lamp()
    {
        PixelCanvas c = new(9, 8);
        Color iron = new(0.2f, 0.22f, 0.28f);
        c.Rect(2, 0, 5, 2, new Color(0.94f, 0.97f, 1f));
        c.Rect(1, 2, 7, 3, iron);
        c.Rect(4, 5, 1, 2, iron);
        c.Rect(2, 7, 5, 1, iron);
        return c;
    }

    private static PixelCanvas Firefly()
    {
        PixelCanvas c = new(7, 7);
        Color glow = new(0.8f, 1f, 0.35f, 0.35f);
        c.Rect(2, 1, 3, 5, glow);
        c.Rect(1, 2, 5, 3, glow);
        c.Rect(3, 3, 1, 1, new Color(1f, 1f, 0.7f));
        return c;
    }

    private static PixelCanvas Anvil()
    {
        PixelCanvas c = new(96, 44);
        Color rim = new(0.36f, 0.35f, 0.5f, 0.9f);
        Color body = new(0.23f, 0.22f, 0.36f, 0.92f);
        Color belly = new(0.15f, 0.14f, 0.26f, 0.92f);

        // The flat spread top, then a tower of billows, each with a paler rim toward the moon.
        c.Ellipse(8, 2, 74, 9, rim);
        c.Ellipse(11, 4, 70, 8, body);
        (int X, int Y, int Size)[] billows = [(34, 8, 18), (46, 10, 15), (26, 15, 16), (55, 18, 17), (38, 17, 22), (14, 24, 15), (66, 24, 14), (28, 25, 20), (48, 24, 21), (4, 31, 11), (80, 31, 11)];
        foreach ((int x, int y, int size) in billows)
        {
            c.Ellipse(x, y, size, size, rim);
            c.Ellipse(x + 1, y + 2, size - 2, size - 2, body);
        }

        c.Rect(8, 34, 80, 6, body);
        for (int x = 8; x < 86; x += 9)
        {
            c.Ellipse(x, 36 + ((x / 9) % 3), 13, 6, belly);
        }

        return c;
    }

    private static PixelCanvas Sonde()
    {
        PixelCanvas c = new(15, 34);
        Color skin = new(0.9f, 0.92f, 0.95f);
        c.Ellipse(1, 0, 13, 15, skin);
        c.Ellipse(3, 2, 5, 6, Colors.White);
        c.Rect(10, 5, 3, 7, skin.Darkened(0.18f));
        c.Rect(6, 15, 3, 2, skin.Darkened(0.3f));
        c.Rect(7, 17, 1, 11, new Color(0.24f, 0.22f, 0.24f));
        c.Rect(4, 28, 7, 5, new Color(0.86f, 0.5f, 0.2f));
        c.Rect(5, 29, 3, 2, new Color(0.24f, 0.24f, 0.28f));
        return c;
    }

    private static PixelCanvas Vulture(int pose)
    {
        PixelCanvas c = new(23, 11);
        Color wing = new(0.19f, 0.15f, 0.16f);
        Color head = new(0.72f, 0.4f, 0.36f);
        (int left, int right) = pose switch { 0 => (4, 4), 1 => (1, 1), _ => (2, 7) };
        c.Line(10, 5, 1, left, wing, 2);
        c.Line(12, 5, 21, right, wing, 2);

        // The splayed tip feathers tell it from any other bird at a distance.
        c.Set(0, left - 1, wing);
        c.Set(0, left + 2, wing);
        c.Set(22, right - 1, wing);
        c.Set(22, right + 2, wing);
        c.Ellipse(9, 4, 5, 4, wing);
        c.Rect(14, 5, 2, 2, head);
        c.Set(16, 6, new Color(0.82f, 0.76f, 0.6f));
        return c;
    }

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
