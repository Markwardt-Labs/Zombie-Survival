namespace Markwardt.ZombieSurvival;

public static partial class SceneArt
{
    // Flat banked clouds: stacked bars, widest in the lower middle, so they read as paint and never darken where they meet.
    private static void Clouds(PixelCanvas c, SeededRandom random, int top, int bottom, Color color, int count)
    {
        float[] shape = [0.34f, 0.62f, 0.9f, 1f, 0.72f];
        for (int i = 0; i < count; i++)
        {
            int middle = (i * c.Width / count) + random.Int(0, c.Width / count);
            int y = random.Int(top, bottom);
            int width = random.Int(70, 170);
            int shift = random.Int(-width / 6, width / 6);
            for (int row = 0; row < shape.Length; row++)
            {
                int w = (int)(width * shape[row]);
                int x = middle - (w / 2) + (shift * (shape.Length - row) / shape.Length);
                Fill(c, x, y + (row * 3), w, 3, color.WithAlpha(row == shape.Length - 1 ? color.A * 0.6f : color.A));
            }
        }
    }

    private static void Crate(PixelCanvas c, int x, int baseY, int size, Color wood)
    {
        Fill(c, x, baseY - size, size, size, wood);
        Fill(c, x, baseY - size, size, 2, wood.Lightened(0.18f));
        Fill(c, x, baseY - 2, size, 2, wood.Darkened(0.3f));
        c.Line(x + 1, baseY - size + 2, x + size - 2, baseY - 3, wood.Darkened(0.25f));
        Fill(c, x, baseY - size, 2, size, wood.Darkened(0.15f));
        Fill(c, x + size - 2, baseY - size, 2, size, wood.Darkened(0.15f));
    }

    private static void Barrel(PixelCanvas c, int x, int baseY, Color paint)
    {
        Fill(c, x, baseY - 22, 16, 22, paint);
        Fill(c, x + 2, baseY - 22, 4, 22, paint.Lightened(0.14f));
        Fill(c, x - 1, baseY - 18, 18, 2, paint.Darkened(0.35f));
        Fill(c, x - 1, baseY - 6, 18, 2, paint.Darkened(0.35f));
        Fill(c, x, baseY - 23, 16, 2, paint.Lightened(0.22f));
    }

    private static void WashLine(PixelCanvas c, SeededRandom random, int from, int to, int y, int baseY, Color pole)
    {
        Fill(c, from, y - 2, 3, baseY - y + 2, pole);
        Fill(c, to, y - 2, 3, baseY - y + 2, pole);
        c.Line(from + 1, y, to + 1, y, pole);
        Color[] cloth = [Rgb(120, 70, 64), Rgb(78, 96, 122), Rgb(150, 140, 120), Rgb(86, 112, 90)];
        for (int x = from + 8; x < to - 14; x += random.Int(17, 24))
        {
            Color color = cloth[random.Int(0, cloth.Length)].Darkened(0.2f);
            int length = random.Int(10, 20);
            Fill(c, x, y + 1, 12, length, color);
            Fill(c, x - 3, y + 1, 3, 6, color);
            Fill(c, x + 12, y + 1, 3, 6, color);
        }
    }

    // What the people of the base have set down in the yard: a tent, stores, washing, a pickup and two figures at the fire.
    private static void Yard(PixelCanvas c, SeededRandom random, bool dawn)
    {
        float light = dawn ? 0.3f : 0f;
        Color wood = Rgb(62, 44, 32).Lightened(light);
        WashLine(c, random, 96, 188, 270, 304, wood.Darkened(0.2f));
        Color canvas = Rgb(66, 76, 62).Lightened(light);
        c.Polygon([new Vector2I(34, 334), new Vector2I(82, 292), new Vector2I(134, 334)], canvas);
        c.Polygon([new Vector2I(82, 292), new Vector2I(166, 318), new Vector2I(198, 334), new Vector2I(134, 334)], canvas.Darkened(0.22f));
        c.Polygon([new Vector2I(66, 334), new Vector2I(82, 304), new Vector2I(98, 334)], Rgb(20, 16, 18));
        Color figure = dawn ? Rgb(34, 26, 34) : Rgb(12, 10, 16);
        Disc(c, 212, 271, 5, figure);
        Fill(c, 207, 275, 11, 12, figure);
        Fill(c, 214, 284, 13, 5, figure);
        Disc(c, 290, 273, 5, figure);
        Fill(c, 285, 277, 11, 11, figure);
        Fill(c, 274, 284, 13, 5, figure);
        // The glow of the fire on their near sides.
        Fill(c, 217, 274, 1, 11, Rgb(255, 150, 60).WithAlpha(0.7f));
        Fill(c, 285, 276, 1, 11, Rgb(255, 150, 60).WithAlpha(0.7f));
        Crate(c, 352, 304, 22, wood);
        Crate(c, 376, 304, 18, wood.Darkened(0.1f));
        Crate(c, 361, 282, 17, wood.Lightened(0.06f));
        Barrel(c, 406, 304, Rgb(70, 84, 96).Lightened(light));
        Barrel(c, 424, 306, Rgb(104, 58, 46).Lightened(light));
        Color paint = Rgb(72, 52, 54).Lightened(light);
        Fill(c, 470, 310, 130, 22, paint);
        Fill(c, 470, 310, 130, 2, paint.Lightened(0.2f));
        c.Polygon([new Vector2I(540, 310), new Vector2I(550, 290), new Vector2I(582, 290), new Vector2I(592, 310)], paint.Darkened(0.12f));
        Fill(c, 554, 294, 12, 13, Rgb(70, 90, 116).Lightened(light));
        Fill(c, 569, 294, 12, 13, Rgb(54, 70, 94).Lightened(light));
        Crate(c, 484, 310, 16, wood);
        Barrel(c, 506, 312, Rgb(60, 70, 52).Lightened(light));
        foreach (int x in new[] { 494, 576 })
        {
            Disc(c, x, 332, 11, Rgb(12, 10, 14));
            Disc(c, x, 332, 4, Rgb(90, 90, 100));
        }

        for (int i = 0; i < 60; i++)
        {
            int x = random.Int(0, 640);
            int y = random.Int(330, 358);
            c.Line(x, y, x + random.Int(-2, 3), y - random.Int(3, 8), Rgb(52, 66, 46).Lightened(light));
        }
    }

    // The things somebody has carried up to the roof: a water tank on its stand, washing, planters and a radio.
    private static void RoofThings(PixelCanvas c, SeededRandom random)
    {
        Color dark = Rgb(34, 28, 36);
        Color wood = Rgb(78, 56, 48);
        foreach (int x in new[] { 452, 466, 486, 500 })
        {
            Fill(c, x, 262, 3, 40, dark);
        }

        c.Line(453, 300, 501, 266, dark);
        c.Line(501, 300, 453, 266, dark);
        Fill(c, 446, 220, 64, 44, wood);
        for (int x = 452; x < 508; x += 8)
        {
            Fill(c, x, 220, 1, 44, wood.Darkened(0.3f));
        }

        Fill(c, 446, 228, 64, 3, dark);
        Fill(c, 446, 252, 64, 3, dark);
        c.Polygon([new Vector2I(440, 222), new Vector2I(478, 202), new Vector2I(516, 222)], dark);
        // The low sun catches one side of the tank.
        Fill(c, 446, 220, 3, 44, Rgb(220, 140, 96));
        WashLine(c, random, 130, 230, 252, 296, dark);
        for (int i = 0; i < 3; i++)
        {
            int x = 390 + (i * 52) + (i == 2 ? 100 : 0);
            Fill(c, x, 318, 40, 12, wood);
            Fill(c, x, 318, 40, 2, wood.Lightened(0.2f));
            for (int leaf = 0; leaf < 14; leaf++)
            {
                int lx = x + random.Int(2, 38);
                int h = random.Int(4, 12);
                Fill(c, lx, 318 - h, 1, h, Rgb(66, 94, 60));
                Fill(c, lx - 1, 318 - h, 3, 2, Rgb(100, 134, 76));
            }
        }

        Crate(c, 296, 312, 18, wood);
        Fill(c, 298, 286, 14, 8, dark);
        c.Line(310, 286, 318, 270, dark);
        Fill(c, 301, 289, 2, 2, Rgb(150, 220, 130));
        Barrel(c, 596, 306, Rgb(72, 80, 100));
        Crate(c, 60, 322, 24, wood.Darkened(0.2f));
        Crate(c, 86, 322, 16, wood.Darkened(0.3f));
    }

    // The working clutter of the dock and the broken reflections on the water.
    private static void DockThings(PixelCanvas c, SeededRandom random)
    {
        for (int y = 214; y < 292; y += 4)
        {
            Fill(c, 582 + random.Int(-3, 4), y, random.Int(6, 14), 1, Rgb(210, 205, 200).WithAlpha(0.35f));
            Fill(c, 585 + random.Int(-4, 5), y + 2, random.Int(4, 10), 1, Rgb(255, 232, 150).WithAlpha(0.3f));
            if (y < 250)
            {
                Fill(c, 200 + random.Int(0, 120), y, random.Int(20, 60), 1, Rgb(24, 30, 46).WithAlpha(0.8f));
            }
        }

        // A buoy and a half sunk dinghy.
        Fill(c, 452, 244, 8, 12, Rgb(164, 60, 48));
        Fill(c, 454, 238, 4, 6, Rgb(40, 36, 44));
        Fill(c, 448, 256, 16, 2, Rgb(120, 150, 170));
        c.Polygon([new Vector2I(96, 266), new Vector2I(170, 254), new Vector2I(156, 272), new Vector2I(110, 274)], Rgb(84, 60, 48));
        Fill(c, 92, 273, 84, 2, Rgb(120, 150, 170).WithAlpha(0.6f));
        Color wood = Rgb(100, 72, 50);
        Crate(c, 392, 330, 30, wood);
        Crate(c, 424, 330, 24, wood.Darkened(0.12f));
        Crate(c, 402, 300, 22, wood.Lightened(0.08f));
        Barrel(c, 470, 334, Rgb(66, 96, 110));
        Barrel(c, 490, 338, Rgb(130, 70, 50));
        Barrel(c, 556, 326, Rgb(90, 90, 70));
        // Coiled rope and a net heap.
        for (int i = 0; i < 4; i++)
        {
            c.Ellipse(180 + (i * 3), 326 - (i * 3), 46 - (i * 6), 14 - (i * 2), i % 2 == 0 ? Rgb(172, 146, 100) : Rgb(120, 100, 70));
        }

        for (int i = 0; i < 60; i++)
        {
            int x = random.Int(520, 640);
            int y = random.Int(336, 356);
            c.Line(x, y, x + random.Int(-8, 9), y - random.Int(1, 6), Rgb(80, 120, 104));
        }
    }

    // An underground station: a stopped train with a few cars still lit, a tiled wall, pillars and a lantern left on the platform.
    private static SceneLife Subway(PixelCanvas c, SeededRandom random)
    {
        Fill(c, 0, 0, 640, 360, Rgb(14, 14, 20));
        Color tile = Rgb(70, 84, 82);
        Fill(c, 0, 52, 640, 190, tile);
        for (int y = 52; y < 242; y += 10)
        {
            Fill(c, 0, y, 640, 1, tile.Darkened(0.3f));
            for (int x = ((y / 10) % 2) * 8; x < 640; x += 16)
            {
                Fill(c, x, y, 1, 10, tile.Darkened(0.3f));
                if (random.Chance(0.04f))
                {
                    Fill(c, x + 1, y + 1, 15, 9, Rgb(20, 22, 26));
                }
            }
        }

        // The vault of the ceiling and its ribs.
        for (int i = 0; i < 6; i++)
        {
            Fill(c, 0, i * 10, 640, 10, Rgb(10, 10, 16).Mixed(Rgb(40, 40, 48), i / 6f));
        }

        for (int x = 40; x < 640; x += 110)
        {
            c.Line(x, 0, x + 24, 56, Rgb(52, 50, 58), 3);
        }

        // The train in the track bed behind the platform.
        Color steel = Rgb(120, 126, 136);
        Fill(c, 150, 96, 490, 138, steel);
        Fill(c, 150, 96, 490, 8, steel.Darkened(0.35f));
        Fill(c, 150, 104, 490, 3, steel.Lightened(0.2f));
        Fill(c, 150, 186, 490, 12, Rgb(150, 66, 50));
        c.Polygon([new Vector2I(150, 96), new Vector2I(134, 124), new Vector2I(134, 234), new Vector2I(150, 234)], steel.Darkened(0.25f));
        List<(Vector2, float, Color)> lights = [];
        Color warm = Rgb(236, 214, 140);
        for (int i = 0; i < 6; i++)
        {
            int x = 168 + (i * 80);
            bool door = i % 2 == 1;
            bool lit = i is 2 or 4;
            Fill(c, x, 118, 44, door ? 108 : 48, door ? steel.Darkened(0.18f) : lit ? warm : Rgb(26, 32, 44));
            if (door)
            {
                Fill(c, x + 6, 126, 12, 40, Rgb(26, 32, 44));
                Fill(c, x + 26, 126, 12, 40, Rgb(26, 32, 44));
                Fill(c, x + 21, 118, 2, 108, Rgb(40, 42, 50));
            }
            else
            {
                Fill(c, x + 21, 118, 2, 48, steel.Darkened(0.3f));
                c.Line(x + 4, 160, x + 20, 122, Rgb(210, 220, 235).WithAlpha(0.25f), 2);
                if (lit)
                {
                    // Seats and a hanging strap seen through the glass.
                    Fill(c, x + 5, 148, 12, 18, Rgb(120, 80, 60));
                    Fill(c, x + 27, 148, 12, 18, Rgb(120, 80, 60));
                    Fill(c, x + 12, 118, 1, 12, Rgb(60, 50, 40));
                }
            }
        }

        // Pillars, the platform and its edge.
        Color column = Rgb(52, 66, 70);
        foreach (int x in new[] { 104, 356, 590 })
        {
            Fill(c, x, 40, 22, 230, column);
            Fill(c, x, 40, 5, 230, column.Lightened(0.18f));
            Fill(c, x - 5, 40, 32, 10, column.Darkened(0.2f));
            Fill(c, x, 150, 22, 14, Rgb(206, 196, 168));
        }

        Fill(c, 0, 234, 640, 14, Rgb(8, 8, 12));
        Color floor = Rgb(66, 60, 62);
        Fill(c, 0, 248, 640, 112, floor);
        Fill(c, 0, 248, 640, 6, Rgb(196, 168, 60));
        for (int x = 0; x < 640; x += 12)
        {
            Fill(c, x, 249, 5, 4, Rgb(120, 100, 40));
        }

        for (int y = 270; y < 360; y += 24)
        {
            Fill(c, 0, y, 640, 1, floor.Darkened(0.3f));
        }

        Speckle(c, random, 256, 102, floor.Lightened(0.14f), 700);
        // A bench, a suitcase, loose papers and the lantern.
        Color wood = Rgb(100, 66, 44);
        Fill(c, 396, 270, 110, 6, wood);
        Fill(c, 396, 286, 110, 7, wood.Lightened(0.08f));
        foreach (int x in new[] { 402, 496 })
        {
            Fill(c, x, 270, 4, 38, Rgb(30, 28, 34));
        }

        Fill(c, 520, 292, 30, 22, Rgb(110, 54, 48));
        Fill(c, 530, 286, 10, 6, Rgb(40, 28, 28));
        for (int i = 0; i < 16; i++)
        {
            Fill(c, random.Int(140, 600), random.Int(300, 354), random.Int(5, 11), random.Int(2, 4), Rgb(190, 182, 160));
        }

        Glow(c, 288, 296, 96, Rgb(255, 176, 90), 0.6f);
        Fill(c, 282, 288, 12, 18, Rgb(255, 214, 130));
        Fill(c, 280, 284, 16, 4, Rgb(40, 32, 30));
        Fill(c, 280, 306, 16, 5, Rgb(40, 32, 30));
        c.Line(282, 284, 288, 276, Rgb(40, 32, 30));
        c.Line(294, 284, 288, 276, Rgb(40, 32, 30));
        // The way out, still lit green.
        Fill(c, 40, 74, 44, 16, Rgb(36, 128, 84));
        c.Polygon([new Vector2I(66, 77), new Vector2I(78, 82), new Vector2I(66, 87)], Rgb(220, 240, 224));
        Fill(c, 48, 80, 18, 4, Rgb(220, 240, 224));
        lights.Add((new Vector2(288, 296), 66f, Rgb(255, 176, 90)));
        lights.Add((new Vector2(62, 82), 24f, Rgb(80, 220, 140)));
        lights.Add((new Vector2(350, 142), 30f, warm));
        return new SceneLife([], lights, 0, false);
    }

    // A neighbourhood playground at first light: bare trees, a swing set with one broken chain, a slide, a roundabout and a balloon caught in a branch.
    private static SceneLife Park(PixelCanvas c, SeededRandom random)
    {
        Sky(c, Rgb(104, 126, 160), Rgb(240, 200, 168), 250);
        Glow(c, 470, 212, 130, Rgb(255, 226, 180), 0.8f);
        Disc(c, 470, 216, 18, Rgb(255, 240, 210));
        Clouds(c, random, 30, 130, Rgb(250, 214, 190).WithAlpha(0.35f), 5);
        Skyline(c, random, 250, 20, 60, Rgb(142, 130, 152), Rgb(255, 220, 160), 0.015f, 24, 54);
        // A row of houses and their chimneys.
        Color house = Rgb(96, 86, 108);
        for (int x = -10; x < 640; x += random.Int(66, 96))
        {
            int w = random.Int(44, 62);
            int h = random.Int(24, 38);
            Fill(c, x, 258 - h, w, h + 6, house);
            c.Polygon([new Vector2I(x - 5, 259 - h), new Vector2I(x + (w / 2), 238 - h), new Vector2I(x + w + 5, 259 - h)], house.Darkened(0.2f));
            Fill(c, x + w - 14, 236 - h, 6, 16, house.Darkened(0.2f));
        }

        // Mist lies between the houses and the grass.
        for (int i = 0; i < 6; i++)
        {
            Fill(c, 0, 232 + (i * 7), 640, 7, Rgb(222, 206, 206).WithAlpha(0.1f + (i * 0.06f)));
        }

        Color grass = Rgb(66, 80, 66);
        Fill(c, 0, 270, 640, 90, grass);
        Fill(c, 0, 270, 640, 3, grass.Lightened(0.25f));
        Speckle(c, random, 274, 84, grass.Lightened(0.14f), 800);
        c.Ellipse(230, 292, 330, 52, Rgb(122, 106, 90));
        Color bark = Rgb(46, 36, 44);
        Tree(c, random, 590, 300, 120, bark);
        Tree(c, random, 214, 276, 74, bark.Lightened(0.14f));
        Color iron = Rgb(52, 48, 62);
        // The swings.
        foreach (int x in new[] { 262, 372 })
        {
            c.Line(x, 306, x + 14, 214, iron, 4);
            c.Line(x + 28, 306, x + 14, 214, iron, 4);
        }

        Fill(c, 274, 212, 116, 5, iron);
        c.Line(300, 216, 300, 280, iron);
        c.Line(318, 216, 318, 280, iron);
        Fill(c, 297, 280, 24, 5, Rgb(150, 60, 52));
        c.Line(346, 216, 346, 278, iron);
        c.Line(364, 216, 372, 300, iron);
        c.Polygon([new Vector2I(344, 278), new Vector2I(348, 276), new Vector2I(376, 300), new Vector2I(370, 304)], Rgb(150, 60, 52));
        // The slide.
        Fill(c, 430, 240, 4, 66, iron);
        Fill(c, 448, 240, 4, 66, iron);
        for (int y = 250; y < 300; y += 10)
        {
            Fill(c, 432, y, 18, 2, iron);
        }

        Fill(c, 428, 236, 28, 6, Rgb(196, 150, 60));
        c.Polygon([new Vector2I(452, 238), new Vector2I(460, 238), new Vector2I(526, 298), new Vector2I(546, 302), new Vector2I(544, 308), new Vector2I(518, 306)], Rgb(176, 184, 196));
        c.Line(458, 240, 524, 300, Rgb(232, 236, 244), 2);
        // The roundabout.
        c.Ellipse(104, 312, 112, 26, iron);
        c.Ellipse(108, 310, 104, 20, Rgb(70, 110, 120));
        foreach (int x in new[] { 124, 158, 196 })
        {
            Fill(c, x, 290, 3, 30, iron);
        }

        c.Line(124, 292, 160, 284, iron, 2);
        c.Line(160, 284, 198, 292, iron, 2);
        // The balloon and a small bicycle on its side.
        c.Line(556, 214, 548, 262, Rgb(70, 60, 70));
        c.Ellipse(546, 192, 20, 24, Rgb(196, 62, 66));
        Fill(c, 551, 197, 4, 6, Rgb(240, 150, 150));
        foreach (int x in new[] { 330, 366 })
        {
            c.Ellipse(x, 328, 24, 12, iron);
            c.Ellipse(x + 4, 330, 16, 8, Rgb(122, 106, 90));
        }

        c.Line(342, 334, 360, 324, Rgb(70, 100, 150), 3);
        c.Line(360, 324, 378, 334, Rgb(70, 100, 150), 3);
        for (int i = 0; i < 110; i++)
        {
            int x = random.Int(0, 640);
            int y = random.Int(310, 358);
            c.Line(x, y, x + random.Int(-3, 4), y - random.Int(3, 10), grass.Darkened(random.Float() * 0.35f));
        }

        return new SceneLife([], [], 6, false);
    }

    private static void Tree(PixelCanvas c, SeededRandom random, int x, int baseY, int height, Color bark)
    {
        Fill(c, x - 3, baseY - (height / 2), 7, height / 2, bark);
        Branch(c, random, x, baseY - (height / 2), -MathF.PI / 2f, height / 4f, 4, bark);
    }

    private static void Branch(PixelCanvas c, SeededRandom random, int x, int y, float angle, float length, int depth, Color bark)
    {
        int tx = x + (int)(MathF.Cos(angle) * length);
        int ty = y + (int)(MathF.Sin(angle) * length);
        c.Line(x, y, tx, ty, bark, Math.Max(1, depth - 1));
        if (depth <= 0)
        {
            return;
        }

        Branch(c, random, tx, ty, angle - 0.35f - (random.Float() * 0.4f), length * 0.82f, depth - 1, bark);
        Branch(c, random, tx, ty, angle + 0.35f + (random.Float() * 0.4f), length * 0.78f, depth - 1, bark);
    }
}
