namespace Markwardt.ZombieSurvival;

/// <summary>Paints the pictures behind the main menu and at the end of the game through <see cref="PixelCanvas"/>, 640 by 360 pixels each, from a seed. Painting touches no node, so it runs on a worker.</summary>
public static partial class SceneArt
{
    /// <summary>The width of every picture.</summary>
    public static readonly int Width = 640;

    /// <summary>The height of every picture.</summary>
    public static readonly int Height = 360;

    /// <summary>Paints a picture and returns it with its moving parts. The street kinds are not painted here.</summary>
    public static (PixelCanvas Canvas, SceneLife Life) Paint(SceneKind kind, int seed)
    {
        PixelCanvas c = new(Width, Height);
        SeededRandom random = SeededRandom.From(seed, 7702, (int)kind);
        SceneLife life = kind switch
        {
            SceneKind.BaseNight => BaseNight(c, random, false),
            SceneKind.DawnBase => BaseNight(c, random, true),
            SceneKind.Rooftop => Rooftop(c, random),
            SceneKind.Harbour => Harbour(c, random),
            SceneKind.BeaconLit => Beacon(c, random),
            SceneKind.EmptyStreet => EmptyStreet(c, random),
            SceneKind.Candles => Candles(c, random),
            SceneKind.Overpass => Overpass(c, random),
            SceneKind.LitWindow => LitWindow(c, random),
            SceneKind.Subway => Subway(c, random),
            SceneKind.Park => Park(c, random),
            _ => new SceneLife([], [], 0, false),
        };
        return (c, life);
    }

    private static Color Rgb(int r, int g, int b)
        => new(r / 255f, g / 255f, b / 255f);

    private static void Fill(PixelCanvas c, int x, int y, int width, int height, Color color)
    {
        int x0 = Math.Max(0, x);
        int y0 = Math.Max(0, y);
        int x1 = Math.Min(c.Width, x + width);
        int y1 = Math.Min(c.Height, y + height);
        if (x1 > x0 && y1 > y0)
        {
            if (color.A >= 0.999f)
            {
                c.Image.FillRect(new Rect2I(x0, y0, x1 - x0, y1 - y0), color);
            }
            else
            {
                c.Rect(x0, y0, x1 - x0, y1 - y0, color);
            }
        }
    }

    // A vertical gradient in a few bands, which reads as painted sky instead of a smooth ramp.
    private static void Sky(PixelCanvas c, Color top, Color bottom, int to, int bands = 28)
    {
        for (int b = 0; b < bands; b++)
        {
            int y0 = to * b / bands;
            int y1 = to * (b + 1) / bands;
            Fill(c, 0, y0, c.Width, y1 - y0, top.Mixed(bottom, (b + 0.5f) / bands));
        }
    }

    private static void Stars(PixelCanvas c, SeededRandom random, int count, int maxY)
    {
        for (int i = 0; i < count; i++)
        {
            float bright = 0.35f + (random.Float() * 0.6f);
            c.Set(random.Int(0, c.Width), random.Int(0, maxY), new Color(0.9f, 0.92f, 1f, bright));
        }
    }

    private static void Disc(PixelCanvas c, int cx, int cy, int radius, Color color)
        => c.Ellipse(cx - radius, cy - radius, radius * 2, radius * 2, color);

    private static void Glow(PixelCanvas c, int cx, int cy, int radius, Color color, float strength)
    {
        for (int r = radius; r > 0; r -= 2)
        {
            float t = 1f - (r / (float)radius);
            Disc(c, cx, cy, r, color.WithAlpha(strength * t * t * 0.5f));
        }
    }

    private static void Skyline(PixelCanvas c, SeededRandom random, int baseY, int minHeight, int maxHeight, Color body, Color window, float lit, int minWidth = 18, int maxWidth = 44)
    {
        int x = -random.Int(0, 20);
        while (x < c.Width)
        {
            int width = random.Int(minWidth, maxWidth);
            int height = random.Int(minHeight, maxHeight);
            Fill(c, x, baseY - height, width, height + 4, body);
            if (random.Chance(0.3f))
            {
                Fill(c, x + (width / 2), baseY - height - random.Int(4, 12), 1, 12, body);
            }

            if (lit > 0f)
            {
                for (int wy = baseY - height + 4; wy < baseY - 4; wy += 5)
                {
                    for (int wx = x + 3; wx < x + width - 3; wx += 5)
                    {
                        if (random.Chance(lit))
                        {
                            Fill(c, wx, wy, 2, 2, window);
                        }
                    }
                }
            }

            x += width + random.Int(0, 3);
        }
    }

    private static void Person(PixelCanvas c, int x, int baseY, int height, Color color)
    {
        int head = Math.Max(2, height / 5);
        Disc(c, x, baseY - height + head, head, color);
        Fill(c, x - (head * 2 / 3), baseY - height + (head * 2), (head * 4 / 3) + 1, height / 2, color);
        Fill(c, x - (head / 2), baseY - (height / 3), Math.Max(1, head / 2), height / 3, color);
        Fill(c, x + 1, baseY - (height / 3), Math.Max(1, head / 2), height / 3, color);
    }

    private static void Speckle(PixelCanvas c, SeededRandom random, int y, int height, Color color, int count)
    {
        for (int i = 0; i < count; i++)
        {
            c.Set(random.Int(0, c.Width), y + random.Int(0, height), color);
        }
    }

    // The fortified base: a house behind a palisade with lit windows, a watchtower, a fire. Once dawn comes the sky turns and people stand on the roof.
    private static SceneLife BaseNight(PixelCanvas c, SeededRandom random, bool dawn)
    {
        Color skyTop = dawn ? Rgb(96, 100, 150) : Rgb(8, 10, 24);
        Color skyBottom = dawn ? Rgb(244, 172, 120) : Rgb(34, 38, 70);
        Sky(c, skyTop, skyBottom, 250);
        if (!dawn)
        {
            Stars(c, random, 130, 150);
            Disc(c, 520, 70, 16, Rgb(228, 230, 214));
            Disc(c, 527, 66, 14, Rgb(14, 18, 36));
            Glow(c, 520, 70, 46, Rgb(160, 170, 220), 0.3f);
        }
        else
        {
            Glow(c, 130, 235, 90, Rgb(255, 214, 140), 0.8f);
            Disc(c, 130, 240, 20, Rgb(255, 232, 170));
        }

        Clouds(c, random, 40, 150, dawn ? Rgb(255, 206, 170).WithAlpha(0.4f) : Rgb(70, 78, 120).WithAlpha(0.28f), 5);
        Color far = dawn ? Rgb(88, 74, 100) : Rgb(14, 16, 32);
        Skyline(c, random, 262, 20, 70, far, dawn ? Rgb(255, 200, 130) : Rgb(120, 110, 80), dawn ? 0.02f : 0.06f);
        Skyline(c, random, 270, 14, 44, far.Darkened(0.25f), Rgb(0, 0, 0), 0f, 24, 60);
        Color ground = dawn ? Rgb(66, 54, 58) : Rgb(14, 15, 22);
        Fill(c, 0, 268, 640, 92, ground);
        Fill(c, 0, 268, 640, 2, ground.Lightened(0.12f));
        Speckle(c, random, 272, 88, ground.Lightened(0.1f), 500);

        Color wall = dawn ? Rgb(112, 90, 82) : Rgb(34, 30, 40);
        Color roof = dawn ? Rgb(74, 52, 56) : Rgb(20, 16, 24);
        Color warm = Rgb(255, 196, 96);
        Fill(c, 300, 170, 190, 100, wall);
        c.Polygon([new Vector2I(290, 172), new Vector2I(395, 128), new Vector2I(500, 172)], roof);
        Fill(c, 440, 120, 14, 36, roof.Lightened(0.08f));
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 4; col++)
            {
                int wx = 316 + (col * 44);
                int wy = 184 + (row * 38);
                bool on = !(row == 1 && col == 1) && random.Chance(0.8f);
                Fill(c, wx, wy, 14, 18, on ? warm : wall.Darkened(0.4f));
                Fill(c, wx + 6, wy, 2, 18, wall.Darkened(0.3f));
                Fill(c, wx, wy + 8, 14, 2, wall.Darkened(0.3f));
                if (on)
                {
                    Glow(c, wx + 7, wy + 9, 22, warm, 0.45f);
                }
            }
        }

        Fill(c, 384, 232, 22, 38, Rgb(54, 36, 28));
        Fill(c, 396, 250, 2, 2, warm);

        // Palisade and sandbags.
        Color wood = dawn ? Rgb(92, 66, 48) : Rgb(32, 24, 22);
        for (int x = 0; x < 300; x += 7)
        {
            int top = 232 - random.Int(0, 6);
            Fill(c, x, top, 5, 270 - top, wood.Lightened(random.Float() * 0.08f));
            c.Polygon([new Vector2I(x, top), new Vector2I(x + 2, top - 6), new Vector2I(x + 4, top)], wood);
        }

        for (int x = 500; x < 640; x += 7)
        {
            int top = 236 - random.Int(0, 5);
            Fill(c, x, top, 5, 270 - top, wood);
            c.Polygon([new Vector2I(x, top), new Vector2I(x + 2, top - 6), new Vector2I(x + 4, top)], wood);
        }

        for (int i = 0; i < 6; i++)
        {
            c.Ellipse(180 + (i * 18) + ((i % 2) * 6), 262 - ((i / 3) * 6), 20, 9, dawn ? Rgb(120, 104, 80) : Rgb(40, 36, 34));
        }

        // Watchtower with a lantern.
        Fill(c, 540, 150, 4, 120, wood);
        Fill(c, 570, 150, 4, 120, wood);
        c.Line(542, 270, 572, 190, wood);
        c.Line(572, 270, 542, 190, wood);
        Fill(c, 532, 140, 50, 12, wood.Lightened(0.06f));
        Fill(c, 536, 118, 42, 22, wood.Darkened(0.1f));
        c.Polygon([new Vector2I(530, 120), new Vector2I(557, 102), new Vector2I(584, 120)], roof);
        Fill(c, 550, 124, 14, 8, warm);
        Glow(c, 557, 128, 34, warm, 0.5f);

        // The fire in the yard: a halo, then a few logs around three tongues of flame.
        Glow(c, 250, 276, 70, Rgb(255, 150, 60), 0.6f);
        Fill(c, 232, 280, 36, 4, wood);
        c.Line(236, 280, 250, 270, wood.Lightened(0.1f));
        c.Line(264, 280, 250, 270, wood.Lightened(0.05f));
        c.Polygon([new Vector2I(239, 280), new Vector2I(241, 268), new Vector2I(246, 262), new Vector2I(248, 252), new Vector2I(252, 262), new Vector2I(256, 258), new Vector2I(259, 268), new Vector2I(261, 280)], Rgb(238, 110, 30));
        c.Polygon([new Vector2I(243, 280), new Vector2I(245, 271), new Vector2I(250, 262), new Vector2I(255, 271), new Vector2I(257, 280)], Rgb(255, 190, 70));
        c.Polygon([new Vector2I(247, 280), new Vector2I(250, 270), new Vector2I(253, 280)], Rgb(255, 236, 150));

        Yard(c, random, dawn);
        List<(Vector2, float, Color)> lights = [(new Vector2(250, 274), 62f, Rgb(255, 150, 60)), (new Vector2(557, 128), 34f, warm)];
        if (dawn)
        {
            Color ink = Rgb(30, 22, 30);
            for (int i = 0; i < 5; i++)
            {
                Person(c, 320 + (i * 36) + random.Int(-6, 7), 168 - (i == 0 || i == 4 ? 4 : 18) + (i == 2 ? -26 : 0), 14, ink);
            }

            Fill(c, 396, 96, 1, 36, ink);
            c.Polygon([new Vector2I(397, 96), new Vector2I(414, 101), new Vector2I(397, 108)], Rgb(200, 60, 50));
        }

        return new SceneLife([new Vector2(447, 118), new Vector2(447, 118)], lights, dawn ? 4 : 0, false);
    }

    private static SceneLife Rooftop(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(70, 74, 128), Rgb(250, 170, 118), 230);
        Glow(c, 410, 200, 120, Rgb(255, 200, 130), 0.8f);
        Disc(c, 410, 206, 22, Rgb(255, 224, 160));
        Clouds(c, random, 24, 140, Rgb(255, 178, 140).WithAlpha(0.35f), 6);
        // Three haze layers of skyline, the far ones paler.
        Skyline(c, random, 236, 40, 120, Rgb(122, 104, 140), Rgb(255, 210, 140), 0.03f, 24, 56);
        Skyline(c, random, 250, 34, 100, Rgb(86, 72, 108), Rgb(255, 200, 120), 0.05f, 22, 52);
        Skyline(c, random, 270, 30, 84, Rgb(48, 40, 66), Rgb(255, 190, 100), 0.1f, 22, 48);
        Fill(c, 0, 266, 640, 94, Rgb(44, 36, 50));
        // The roof slab, its parapet and what stands on it.
        Fill(c, 0, 286, 640, 74, Rgb(66, 58, 68));
        Fill(c, 0, 280, 640, 8, Rgb(98, 88, 94));
        Fill(c, 0, 288, 640, 2, Rgb(34, 28, 38));
        Speckle(c, random, 292, 68, Rgb(84, 74, 84), 400);
        Fill(c, 40, 244, 6, 40, Rgb(30, 26, 36));
        Fill(c, 30, 252, 26, 2, Rgb(30, 26, 36));
        Fill(c, 30, 262, 22, 2, Rgb(30, 26, 36));
        Fill(c, 520, 236, 60, 44, Rgb(52, 40, 40));
        Fill(c, 524, 270, 4, 14, Rgb(30, 26, 36));
        Fill(c, 572, 270, 4, 14, Rgb(30, 26, 36));
        c.Polygon([new Vector2I(514, 238), new Vector2I(550, 220), new Vector2I(586, 238)], Rgb(34, 28, 36));
        for (int i = 0; i < 3; i++)
        {
            Fill(c, 120 + (i * 26), 268, 10, 20, Rgb(36, 32, 40));
            Fill(c, 118 + (i * 26), 264, 14, 5, Rgb(48, 42, 52));
        }

        // A bedroll and a figure sitting at the edge, seen from behind, with a mug.
        c.Ellipse(250, 298, 60, 14, Rgb(70, 82, 70));
        Fill(c, 276, 290, 26, 6, Rgb(54, 62, 56));
        Color figure = Rgb(24, 20, 30);
        Disc(c, 362, 262, 6, figure);
        Fill(c, 355, 267, 14, 20, figure);
        Fill(c, 351, 282, 22, 8, figure);
        Fill(c, 364, 258, 8, 2, Rgb(60, 40, 40));
        RoofThings(c, random);
        List<Vector2> smoke = [new Vector2(92, 208), new Vector2(300, 188), new Vector2(560, 218)];
        return new SceneLife(smoke, [(new Vector2(48, 244), 18f, Rgb(255, 120, 80))], 5, false);
    }

    private static SceneLife Harbour(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(98, 118, 150), Rgb(230, 196, 170), 200);
        Glow(c, 140, 196, 110, Rgb(255, 224, 170), 0.8f);
        Disc(c, 140, 198, 18, Rgb(255, 238, 200));
        Clouds(c, random, 26, 130, Rgb(246, 220, 204).WithAlpha(0.32f), 6);
        // Distant shore and cranes.
        Skyline(c, random, 206, 12, 40, Rgb(110, 104, 128), Rgb(255, 220, 150), 0f, 28, 60);
        Color iron = Rgb(52, 56, 70);
        for (int i = 0; i < 3; i++)
        {
            int x = 360 + (i * 80);
            Fill(c, x, 146, 3, 62, iron);
            Fill(c, x + 30, 160, 3, 48, iron);
            Fill(c, x - 6, 146, 62, 3, iron);
            c.Line(x + 1, 146, x + 45, 118, iron);
            c.Line(x + 45, 118, x + 51, 146, iron);
            Fill(c, x + 40, 148, 8, 6, Rgb(160, 80, 60));
        }

        // The water, with streaks of reflected sun.
        Fill(c, 0, 208, 640, 152, Rgb(52, 74, 96));
        for (int y = 210; y < 360; y += 3)
        {
            float depth = (y - 208) / 152f;
            Fill(c, 0, y, 640, 2, Rgb(46, 66, 88).Mixed(Rgb(28, 40, 58), depth));
        }

        for (int i = 0; i < 90; i++)
        {
            int y = random.Int(210, 330);
            int length = random.Int(10, 40);
            float near = Math.Abs((y - 210) / 120f);
            Fill(c, 140 - (length / 2) + random.Int(-40, 40), y, length, 1, Rgb(255, 224, 170).WithAlpha(0.35f * (1f - (near * 0.5f))));
        }

        // A container ship moored far out, and a lighthouse on the mole at the right.
        Fill(c, 190, 188, 200, 22, Rgb(46, 46, 62));
        Fill(c, 360, 170, 30, 22, Rgb(72, 70, 84));
        Fill(c, 372, 156, 8, 16, Rgb(120, 60, 50));
        Color[] boxes = [Rgb(150, 70, 52), Rgb(60, 98, 120), Rgb(128, 120, 70), Rgb(70, 110, 84)];
        for (int row = 0; row < 2; row++)
        {
            for (int col = 0; col < 9; col++)
            {
                Fill(c, 196 + (col * 16), 176 - (row * 10), 15, 9, boxes[random.Int(0, boxes.Length)]);
            }
        }

        Fill(c, 520, 196, 110, 14, Rgb(60, 58, 70));
        Fill(c, 580, 120, 16, 78, Rgb(210, 205, 200));
        for (int i = 0; i < 3; i++)
        {
            Fill(c, 580, 130 + (i * 24), 16, 8, Rgb(164, 50, 48));
        }

        Fill(c, 576, 112, 24, 8, Rgb(36, 34, 44));
        Fill(c, 581, 98, 14, 14, Rgb(255, 232, 150));
        c.Polygon([new Vector2I(578, 98), new Vector2I(588, 86), new Vector2I(598, 98)], Rgb(60, 40, 40));
        // The dock in front.
        Fill(c, 0, 296, 640, 64, Rgb(58, 46, 40));
        for (int x = 0; x < 640; x += 14)
        {
            Fill(c, x, 296, 1, 64, Rgb(34, 26, 24));
        }

        Fill(c, 0, 296, 640, 3, Rgb(96, 80, 66));
        for (int i = 0; i < 4; i++)
        {
            Fill(c, 60 + (i * 170), 280, 8, 18, Rgb(30, 28, 34));
            Fill(c, 58 + (i * 170), 278, 12, 4, Rgb(40, 36, 44));
        }

        c.Polygon([new Vector2I(250, 312), new Vector2I(330, 312), new Vector2I(316, 330), new Vector2I(262, 330)], Rgb(70, 52, 42));
        DockThings(c, random);
        return new SceneLife([new Vector2(376, 156)], [(new Vector2(588, 105), 40f, Rgb(255, 230, 150))], 7, false);
    }

    private static SceneLife Beacon(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(4, 6, 18), Rgb(30, 36, 70), 260);
        Stars(c, random, 180, 170);
        Skyline(c, random, 280, 24, 90, Rgb(12, 14, 26), Rgb(130, 120, 90), 0.05f, 24, 56);
        Skyline(c, random, 296, 16, 54, Rgb(8, 9, 18), Rgb(0, 0, 0), 0f, 28, 70);
        Fill(c, 0, 296, 640, 64, Rgb(10, 10, 16));
        // Two cones of light fan out of the lamp, then the tower itself.
        Color beam = Rgb(255, 238, 180);
        c.Polygon([new Vector2I(320, 96), new Vector2I(40, 40), new Vector2I(40, 120)], beam.WithAlpha(0.07f));
        c.Polygon([new Vector2I(320, 96), new Vector2I(600, 40), new Vector2I(600, 120)], beam.WithAlpha(0.07f));
        c.Polygon([new Vector2I(320, 96), new Vector2I(160, 70), new Vector2I(160, 110)], beam.WithAlpha(0.08f));
        c.Polygon([new Vector2I(320, 96), new Vector2I(480, 70), new Vector2I(480, 110)], beam.WithAlpha(0.08f));
        Glow(c, 320, 96, 120, beam, 0.9f);
        Color iron = Rgb(20, 22, 32);
        c.Polygon([new Vector2I(298, 296), new Vector2I(316, 110), new Vector2I(324, 110), new Vector2I(342, 296)], iron);
        for (int y = 130; y < 290; y += 22)
        {
            float half = 5f + ((y - 110) * 0.11f);
            c.Line(320 - (int)half, y, 320 + (int)half, y + 22, iron.Lightened(0.15f));
            c.Line(320 + (int)half, y, 320 - (int)half, y + 22, iron.Lightened(0.15f));
        }

        Fill(c, 308, 100, 24, 12, iron);
        Disc(c, 320, 96, 7, Rgb(255, 250, 220));
        for (int i = 0; i < 9; i++)
        {
            Person(c, 120 + (i * 52) + random.Int(-10, 10), 330 + random.Int(-6, 6), 12, Rgb(6, 6, 10));
        }

        return new SceneLife([], [(new Vector2(320, 96), 70f, beam)], 0, false);
    }

    private static SceneLife EmptyStreet(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(110, 116, 138), Rgb(214, 190, 176), 200);
        Glow(c, 320, 190, 140, Rgb(255, 224, 190), 0.7f);
        Clouds(c, random, 16, 110, Rgb(232, 214, 210).WithAlpha(0.3f), 4);
        Color near = Rgb(40, 38, 50);
        Color mid = Rgb(66, 62, 76);
        // Two walls of buildings that meet in the middle distance.
        for (int side = 0; side < 2; side++)
        {
            for (int i = 0; i < 6; i++)
            {
                float depth = i / 6f;
                int width = (int)(150f - (depth * 120f));
                int top = (int)(30f + (depth * 120f));
                int x = side == 0 ? (int)(depth * 200f) - 20 : 640 - (int)(depth * 200f) - width + 20;
                Color wall = near.Mixed(mid, depth).Mixed(Rgb(190, 170, 170), depth * 0.35f);
                Fill(c, x, top, width, 260 - top, wall);
                for (int wy = top + 8; wy < 240; wy += 14)
                {
                    for (int wx = x + 6; wx < x + width - 8; wx += 12)
                    {
                        if (random.Chance(0.7f))
                        {
                            Fill(c, wx, wy, 5, 7, wall.Darkened(0.45f));
                        }
                    }
                }
            }
        }

        Fill(c, 0, 250, 640, 110, Rgb(70, 66, 76));
        c.Polygon([new Vector2I(300, 200), new Vector2I(340, 200), new Vector2I(640, 360), new Vector2I(0, 360)], Rgb(84, 80, 90));
        for (int i = 0; i < 6; i++)
        {
            int y = 210 + (i * i * 4);
            Fill(c, 318 - (i * 2), y, 4 + (i * 4), 2 + i, Rgb(190, 176, 120));
        }

        // A dead streetlamp, a wrecked car and one figure walking away.
        Fill(c, 150, 130, 4, 130, Rgb(30, 28, 38));
        Fill(c, 150, 130, 22, 3, Rgb(30, 28, 38));
        Fill(c, 400, 262, 70, 20, Rgb(44, 48, 60));
        Fill(c, 412, 248, 40, 16, Rgb(44, 48, 60));
        Fill(c, 418, 252, 12, 8, Rgb(90, 100, 120));
        Disc(c, 414, 284, 6, Rgb(14, 14, 18));
        Disc(c, 458, 284, 6, Rgb(14, 14, 18));
        Person(c, 322, 226, 26, Rgb(24, 20, 30));
        Fill(c, 316, 214, 4, 9, Rgb(60, 70, 54));
        return new SceneLife([new Vector2(70, 150)], [], 3, false);
    }

    private static SceneLife Candles(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(60, 62, 104), Rgb(236, 170, 140), 240);
        Glow(c, 500, 220, 100, Rgb(255, 210, 150), 0.7f);
        Clouds(c, random, 30, 150, Rgb(244, 190, 170).WithAlpha(0.35f), 5);
        Skyline(c, random, 250, 20, 64, Rgb(84, 70, 100), Rgb(0, 0, 0), 0f, 28, 60);
        // A hill of long grass with rows of small candles in jars and stones.
        Color grass = Rgb(30, 36, 40);
        c.Polygon([new Vector2I(0, 360), new Vector2I(0, 250), new Vector2I(200, 232), new Vector2I(420, 250), new Vector2I(640, 236), new Vector2I(640, 360)], grass);
        Speckle(c, random, 240, 120, Rgb(44, 54, 50), 700);
        List<(Vector2, float, Color)> lights = [];
        for (int row = 0; row < 5; row++)
        {
            int y = 262 + (row * 20);
            int count = 9 + (row * 2);
            for (int i = 0; i < count; i++)
            {
                int x = 20 + (i * (600 / count)) + random.Int(-6, 7);
                Fill(c, x, y, 5, 7, Rgb(210, 200, 180));
                Fill(c, x + 2, y - 3, 1, 3, Rgb(255, 214, 120));
                Glow(c, x + 2, y - 2, 12 + row * 2, Rgb(255, 200, 110), 0.5f);
                if (lights.Count < 12 && random.Chance(0.5f))
                {
                    lights.Add((new Vector2(x + 2, y - 2), 14f, Rgb(255, 200, 110)));
                }
            }
        }

        for (int i = 0; i < 3; i++)
        {
            Person(c, 120 + (i * 190) + random.Int(-10, 10), 258, 24, Rgb(16, 14, 22));
        }

        return new SceneLife([], lights, 2, false);
    }
}
