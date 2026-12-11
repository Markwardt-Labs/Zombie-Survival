namespace Markwardt.ZombieSurvival;

/// <summary>Paints the far shapes of the skylines as pale silhouettes, 96 by 190 with the ground line at the bottom, which <see cref="SkyLandmarks"/> tints to the haze of the hour.</summary>
internal static class SkyLandmarkArt
{
    /// <summary>The brightness of the body of a silhouette; a tint is divided by it, so the rim comes out a little lighter than the haze.</summary>
    public static readonly float BodyLevel = 0.86f;

    public static readonly int Width = 96;

    public static readonly int Height = 190;

    private static readonly Dictionary<SkyLandmarkKind, Texture2D> textures = [];

    public static Texture2D Texture(SkyLandmarkKind kind)
    {
        if (!textures.TryGetValue(kind, out Texture2D? texture))
        {
            texture = Paint(kind).ToTexture();
            textures[kind] = texture;
        }

        return texture;
    }

    public static PixelCanvas Paint(SkyLandmarkKind kind)
    {
        PixelCanvas c = new(Width, Height);
        Color body = new(BodyLevel, BodyLevel, BodyLevel);
        Color rim = Colors.White;
        Color deep = new(BodyLevel * 0.9f, BodyLevel * 0.9f, BodyLevel * 0.9f);
        void Block(int x, int top, int width, int bottom = 190)
        {
            c.Rect(x, top, width, bottom - top, body);
            c.Rect(x, top, width, 1, rim);
        }

        void Strut(int x0, int y0, int x1, int y1, int thick = 1)
            => c.Line(x0, y0, x1, y1, body, thick);

        // A cone or cap: rows widening downward from a point.
        void Cone(int mid, int top, int height, int half)
        {
            for (int row = 0; row < height; row++)
            {
                int reach = row * half / Math.Max(1, height - 1);
                c.Rect(mid - reach, top + row, (reach * 2) + 1, 1, body);
                c.Set(mid - reach, top + row, rim);
            }
        }

        switch (kind)
        {
            case SkyLandmarkKind.WaterTower:
                Block(32, 40, 32, 68);
                Cone(48, 30, 11, 17);
                foreach (int leg in new[] { 34, 43, 52, 61 })
                {
                    Strut(leg, 68, leg + ((leg - 48) / 5), 189, 2);
                }

                for (int y = 74; y < 170; y += 24)
                {
                    Strut(35, y, 61, y + 18);
                    Strut(61, y, 35, y + 18);
                    c.Rect(33, y + 18, 31, 1, body);
                }

                break;
            case SkyLandmarkKind.RadioMast:
                for (int y = 8; y < 190; y++)
                {
                    int half = 1 + ((y - 8) / 22);
                    c.Set(48 - half, y, body);
                    c.Set(48 + half, y, body);
                    if (y % 11 == 0 && y + 10 < Height)
                    {
                        Strut(48 - half, y, 48 + half, y + 10);
                        c.Rect(48 - half, y, (half * 2) + 1, 1, body);
                    }
                }

                c.Rect(48, 2, 1, 8, body);
                Block(38, 34, 5, 44);
                Block(53, 52, 5, 64);
                Strut(43, 38, 47, 38);
                Strut(49, 58, 53, 58);
                break;
            case SkyLandmarkKind.Windmill:
                Cone(48, 22, 14, 10);
                for (int y = 36; y < 190; y++)
                {
                    int half = 10 + ((y - 36) / 14);
                    c.Rect(48 - half, y, (half * 2) + 1, 1, body);
                    c.Set(48 - half, y, rim);
                }

                foreach ((int dx, int dy) in new[] { (30, -20), (-30, 20), (20, 30), (-20, -30) })
                {
                    Strut(48, 36, 48 + dx, 36 + dy, 2);
                    for (int i = 2; i <= 6; i++)
                    {
                        int x = 48 + (dx * i / 6);
                        int y = 36 + (dy * i / 6);
                        Strut(x, y, x - (dy / 6), y + (dx / 6));
                    }
                }

                break;
            case SkyLandmarkKind.BrokenTower:
                Block(28, 42, 36);
                for (int x = 28; x < 64; x += 3)
                {
                    int rise = ((x * 37) % 23) - 6;
                    if (x > 50)
                    {
                        rise -= 14;
                    }

                    if (rise > 0)
                    {
                        Block(x, 42 - rise, 3, 43);
                    }
                    else
                    {
                        c.Erase(x, 42, 3, -rise);
                        c.Rect(x, 42 - rise, 3, 1, rim);
                    }
                }

                foreach (int steel in new[] { 31, 38, 47, 55, 61 })
                {
                    c.Rect(steel, 18 + ((steel * 7) % 17), 1, 40, body);
                }

                c.Rect(31, 33, 17, 1, body);
                foreach ((int x, int y) in new[] { (34, 70), (50, 62), (42, 88), (54, 102), (33, 112) })
                {
                    c.Erase(x, y, 5, 6);
                }

                for (int y = 66; y < 150; y += 9)
                {
                    c.Rect(30, y, 32, 1, deep);
                }

                break;
            case SkyLandmarkKind.Cathedral:
                // Nave, two west towers with spires and a dome over the crossing.
                Block(16, 96, 62);
                foreach (int tower in new[] { 14, 28 })
                {
                    Block(tower, 62, 11);
                    Cone(tower + 5, 28, 34, 6);
                    c.Rect(tower + 5, 22, 1, 7, body);
                    c.Rect(tower + 3, 24, 5, 1, body);
                    c.Erase(tower + 4, 70, 3, 10);
                }

                for (int row = 0; row < 18; row++)
                {
                    int half = (int)(18f * MathF.Sqrt(1f - MathF.Pow((17 - row) / 17f, 2f)));
                    c.Rect(60 - half, 66 + row, (half * 2) + 1, 1, body);
                    c.Set(60 - half, 66 + row, rim);
                }

                Block(46, 84, 29, 97);
                Block(57, 54, 7, 67);
                Cone(60, 44, 11, 4);
                c.Rect(60, 38, 1, 7, body);
                break;
            case SkyLandmarkKind.SpireTower:
                Block(33, 70, 30);
                Block(37, 52, 22, 71);
                Block(41, 38, 14, 53);
                Block(44, 28, 8, 39);
                Cone(48, 4, 25, 3);
                for (int x = 36; x < 62; x += 5)
                {
                    c.Rect(x, 76, 1, 80, deep);
                }

                break;
            case SkyLandmarkKind.Chimney:
                for (int y = 26; y < 190; y++)
                {
                    int half = 5 + ((y - 26) / 40);
                    c.Rect(48 - half, y, (half * 2) + 1, 1, (y - 26) % 18 < 5 && y < 90 ? rim : body);
                }

                Block(41, 22, 15, 27);
                Block(58, 112, 20);
                Block(20, 130, 22);
                break;
            case SkyLandmarkKind.RadarDome:
                for (int row = -17; row <= 14; row++)
                {
                    int half = (int)MathF.Sqrt(Math.Max(0, (18 * 18) - (row * row)));
                    c.Rect(48 - half, 48 + row, (half * 2) + 1, 1, body);
                    c.Set(48 - half, 48 + row, rim);
                }

                for (int x = 36; x <= 60; x += 8)
                {
                    c.Line(x, 36, 48 + ((x - 48) * 2 / 3), 31, deep);
                    c.Line(x, 36, x, 60, deep);
                }

                c.Rect(31, 50, 35, 1, deep);
                Block(30, 63, 37, 68);
                foreach (int leg in new[] { 33, 47, 62 })
                {
                    Strut(leg, 68, leg + ((leg - 47) / 4), 189, 2);
                }

                Strut(34, 70, 62, 110);
                Strut(62, 70, 34, 110);
                Strut(32, 112, 64, 156);
                Strut(64, 112, 32, 156);
                break;
            case SkyLandmarkKind.CoolingTowers:
                foreach ((int mid, int top, int wide) in new[] { (28, 58, 24), (68, 76, 21) })
                {
                    for (int y = top; y < 190; y++)
                    {
                        float down = (y - top) / (float)(190 - top);
                        int half = (int)(wide * (down < 0.3f ? 0.78f - (down * 0.5f) : 0.63f + ((down - 0.3f) * 0.52f)));
                        c.Rect(mid - half, y, (half * 2) + 1, 1, body);
                        c.Set(mid - half, y, rim);
                    }

                    c.Rect(mid - (int)(wide * 0.78f), top, (int)(wide * 1.56f), 2, rim);
                }

                Color steam = new(BodyLevel, BodyLevel, BodyLevel, 0.45f);
                foreach ((int x, int y, int size) in new[] { (30, 40, 20), (40, 24, 26), (56, 8, 30), (72, 58, 18) })
                {
                    c.Ellipse(x - (size / 2), y, size, size * 2 / 3, steam);
                }

                break;
            case SkyLandmarkKind.Gantry:
                foreach (int leg in new[] { 24, 66 })
                {
                    c.Rect(leg, 44, 3, 146, body);
                    c.Rect(leg + 8, 44, 2, 146, body);
                    for (int y = 50; y < 180; y += 14)
                    {
                        Strut(leg + 2, y, leg + 8, y + 13);
                    }
                }

                Block(6, 40, 86, 46);
                c.Rect(6, 52, 86, 1, body);
                for (int x = 8; x < 88; x += 10)
                {
                    Strut(x, 45, x + 5, 52);
                    Strut(x + 5, 52, x + 10, 45);
                }

                Block(42, 54, 9, 62);
                c.Rect(46, 62, 1, 34, body);
                Block(37, 96, 19, 105);
                Strut(25, 44, 45, 24);
                Strut(45, 24, 68, 44);
                c.Rect(45, 18, 1, 7, body);
                break;
            default:
                for (int y = 46; y < 190; y++)
                {
                    int half = 7 + ((y - 46) / 24);
                    c.Rect(48 - half, y, (half * 2) + 1, 1, (y - 46) % 36 < 16 ? body : rim);
                }

                Block(38, 43, 21, 47);
                Block(42, 32, 13, 44);
                c.Erase(44, 35, 4, 6);
                c.Erase(50, 35, 3, 6);
                Cone(48, 21, 12, 8);
                c.Rect(48, 15, 1, 7, body);
                break;
        }

        return c;
    }
}
