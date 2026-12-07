namespace Markwardt.ZombieSurvival;

/// <summary>Small flat things lying on the ground.</summary>
internal static class GroundDecals
{
    public static PixelCanvas[] All(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 1111);
        return
        [
            Cracks(random), Oil(random), Blood(random), Leaves(random), Newspaper(random), Manhole(), Puddle(random),
            Bones(random), Casings(random), Smear(random), Glass(random), Skid(random),
        ];
    }

    private static PixelCanvas Cracks(RandomNumberGenerator random)
    {
        PixelCanvas c = new(26, 20);
        Color dark = StreetPalette.Hex(0x14141a);
        Color light = StreetPalette.Hex(0x4e4e5a);
        for (int arm = 0; arm < 6; arm++)
        {
            int x = 13;
            int y = 10;
            int dx = arm < 3 ? 1 : -1;
            int dy = (arm % 3) - 1;
            for (int i = 0; i < 12 + random.RandiRange(0, 4); i++)
            {
                c.Put(x, y, dark);
                c.Set(x, y + 1, light);
                float r = random.Randf();
                if (r < 0.55f)
                {
                    x += dx;
                }
                else if (r < 0.9f)
                {
                    y += dy == 0 ? random.RandiRange(-1, 1) : dy;
                }
                else
                {
                    x += dx;
                    y += random.RandiRange(-1, 1);
                }
            }
        }

        return c;
    }

    private static PixelCanvas Oil(RandomNumberGenerator random)
    {
        PixelCanvas c = new(22, 14);
        Blob(c, 11, 7, 9, 5, StreetPalette.Hex(0x14141c), random);
        Blob(c, 9, 5, 5, 3, StreetPalette.Hex(0x24243a), random);
        c.Set(7, 4, StreetPalette.Hex(0x3a4a6a));
        c.Set(8, 4, StreetPalette.Hex(0x4a3a6a));
        c.Set(12, 8, StreetPalette.Hex(0x3a5a4a));
        c.Set(16, 11, StreetPalette.Hex(0x14141c));
        return c;
    }

    private static PixelCanvas Blood(RandomNumberGenerator random)
    {
        PixelCanvas c = new(26, 18);
        Color dark = StreetPalette.Hex(0x4a1018);
        Color mid = StreetPalette.Hex(0x6a1820);
        Color wet = StreetPalette.Hex(0x8a2a2a);
        Blob(c, 13, 9, 7, 4, dark, random);
        for (int i = 0; i < 9; i++)
        {
            double angle = random.Randf() * Math.PI * 2;
            int len = random.RandiRange(5, 11);
            for (int s = 3; s < len; s++)
            {
                c.Put(13 + (int)(Math.Cos(angle) * s), 9 + (int)(Math.Sin(angle) * s * 0.65), s > len - 2 ? mid : dark);
            }
        }

        for (int i = 0; i < 12; i++)
        {
            c.Put(random.RandiRange(1, 24), random.RandiRange(1, 16), random.Randf() < 0.5f ? mid : dark);
        }

        Blob(c, 12, 8, 4, 2, mid, random);
        c.Set(10, 7, wet);
        c.Set(11, 7, wet);
        c.Set(15, 10, wet);
        return c;
    }

    private static PixelCanvas Leaves(RandomNumberGenerator random)
    {
        PixelCanvas c = new(18, 12);
        Color[] tones = [StreetPalette.Hex(0x8a5a2c), StreetPalette.Hex(0x6a4a24), StreetPalette.Hex(0x7a7430), StreetPalette.Hex(0x5a3a22), StreetPalette.Hex(0xa0702e)];
        for (int i = 0; i < 11; i++)
        {
            int x = random.RandiRange(1, 15);
            int y = random.RandiRange(1, 9);
            Color col = tones[random.RandiRange(0, tones.Length - 1)];
            c.Put(x, y, col);
            c.Put(x + 1, y, col.Lightened(0.12f));
            c.Put(x + (random.Randf() < 0.5f ? 1 : 0), y + 1, col.Darkened(0.25f));
        }

        return c;
    }

    private static PixelCanvas Newspaper(RandomNumberGenerator random)
    {
        PixelCanvas c = new(20, 12);
        c.Polygon([new(2, 3), new(13, 1), new(15, 8), new(4, 10)], StreetPalette.Hex(0xb8b4a6));
        c.Polygon([new(6, 4), new(16, 3), new(17, 9), new(8, 11)], StreetPalette.Hex(0xa8a496));
        for (int i = 0; i < 4; i++)
        {
            c.Rect(4 + i, 4 + i, 6, 1, StreetPalette.Hex(0x6a6a70));
        }

        c.Rect(4, 3, 3, 1, StreetPalette.Hex(0x3a3a40));
        c.Ellipse(15, 6, 4, 5, StreetPalette.Hex(0x7a8090));
        c.Set(16, 7, StreetPalette.Hex(0xc8ccd8));
        c.Set(17, 9, StreetPalette.Hex(0x4a4e5a));
        c.Set(1, 8, StreetPalette.Hex(0x8a7a5a));
        c.Set(2, 9, StreetPalette.Hex(0x8a7a5a));
        return c;
    }

    private static PixelCanvas Manhole()
    {
        PixelCanvas c = new(24, 14);
        c.Ellipse(0, 1, 24, 13, StreetPalette.Hex(0x1a1a22));
        c.Ellipse(0, 0, 24, 13, StreetPalette.Hex(0x50505c));
        c.Ellipse(1, 1, 22, 11, StreetPalette.Hex(0x3a3a46));
        c.Ellipse(3, 2, 18, 9, StreetPalette.Hex(0x42424e));
        for (int x = 5; x < 20; x += 3)
        {
            c.Rect(x, 3, 1, 7, StreetPalette.Hex(0x2a2a34));
        }

        for (int y = 4; y < 9; y += 2)
        {
            c.Rect(5, y, 15, 1, StreetPalette.Hex(0x2a2a34));
        }

        c.Rect(3, 3, 3, 1, StreetPalette.Hex(0x6a6a78));
        c.Rect(2, 4, 1, 3, StreetPalette.Hex(0x6a6a78));
        c.Rect(9, 5, 6, 1, StreetPalette.Hex(0x5a5a68));
        c.Rect(19, 8, 3, 1, StreetPalette.Hex(0x24242c));
        c.Set(14, 4, StreetPalette.Hex(0x8a4a2c));
        c.Set(8, 9, StreetPalette.Hex(0x8a4a2c));
        return c;
    }

    private static PixelCanvas Puddle(RandomNumberGenerator random)
    {
        PixelCanvas c = new(30, 10);
        Blob(c, 15, 5, 14, 4, StreetPalette.Hex(0x1e2434), random);
        Blob(c, 15, 5, 12, 3, StreetPalette.Hex(0x2e405a), random);
        Blob(c, 13, 4, 8, 2, StreetPalette.Hex(0x40587a), random);
        c.Rect(8, 3, 7, 1, StreetPalette.Hex(0x6a84a4));
        c.Rect(18, 5, 4, 1, StreetPalette.Hex(0xb08870));
        c.Rect(19, 6, 2, 1, StreetPalette.Hex(0xd0a080));
        c.Set(10, 6, StreetPalette.Hex(0x6a84a4));
        return c;
    }

    private static PixelCanvas Bones(RandomNumberGenerator random)
    {
        PixelCanvas c = new(20, 10);
        Color bone = StreetPalette.Hex(0xcac2a8);
        Color shade = StreetPalette.Hex(0x8a8270);
        c.Line(2, 7, 11, 5, shade);
        c.Line(2, 6, 11, 4, bone);
        c.Rect(1, 5, 2, 2, bone);
        c.Rect(11, 3, 2, 3, bone);
        c.Line(6, 9, 15, 8, shade);
        c.Line(6, 8, 15, 7, bone);
        c.Rect(15, 6, 2, 3, bone);
        c.Ellipse(13, 1, 6, 5, bone);
        c.Rect(14, 3, 2, 1, StreetPalette.Hex(0x2a2428));
        c.Rect(17, 3, 1, 1, StreetPalette.Hex(0x2a2428));
        c.Rect(15, 5, 3, 1, shade);
        c.Set(5, 2, bone);
        c.Set(6, 1, bone);
        c.Set(7, 2, shade);
        return c;
    }

    private static PixelCanvas Casings(RandomNumberGenerator random)
    {
        PixelCanvas c = new(14, 8);
        for (int i = 0; i < 6; i++)
        {
            int x = random.RandiRange(1, 10);
            int y = random.RandiRange(1, 5);
            bool flat = random.Randf() < 0.5f;
            c.Put(x, y, StreetPalette.Hex(0xe4bc50));
            c.Put(flat ? x + 1 : x, flat ? y : y + 1, StreetPalette.Hex(0xa07830));
            c.Put(flat ? x + 2 : x, flat ? y : y + 2, StreetPalette.Hex(0x6a4c22));
        }

        return c;
    }

    private static PixelCanvas Smear(RandomNumberGenerator random)
    {
        PixelCanvas c = new(34, 10);
        Color dark = StreetPalette.Hex(0x4a1018);
        Color mid = StreetPalette.Hex(0x6a1820);
        for (int x = 1; x < 30; x++)
        {
            int center = 5 + (int)(MathF.Sin(x * 0.35f) * 2f);
            int half = x < 6 ? 2 : x > 24 ? 1 : 2 + (random.Randf() < 0.5f ? 1 : 0);
            for (int y = center - half; y <= center + half; y++)
            {
                c.Put(x, y, y == center - half ? mid : dark);
            }

            if (random.Randf() < 0.3f)
            {
                c.Put(x, center - half - 1, dark);
            }
        }

        for (int i = 0; i < 5; i++)
        {
            c.Put(random.RandiRange(26, 32), random.RandiRange(2, 8), mid);
        }

        c.Put(5, 4, StreetPalette.Hex(0x8a2a2a));
        c.Put(6, 4, StreetPalette.Hex(0x8a2a2a));
        return c;
    }

    private static PixelCanvas Glass(RandomNumberGenerator random)
    {
        PixelCanvas c = new(16, 10);
        for (int i = 0; i < 9; i++)
        {
            int x = random.RandiRange(1, 12);
            int y = random.RandiRange(1, 7);
            int s = random.RandiRange(1, 2);
            c.Polygon([new(x, y), new(x + s + 1, y), new(x + 1, y + s + 1)], StreetPalette.Hex(0x7a98aa));
            c.Put(x, y, StreetPalette.Hex(0xc8e0ec));
        }

        c.Put(8, 4, Colors.White);
        c.Put(3, 6, Colors.White);
        return c;
    }

    private static PixelCanvas Skid(RandomNumberGenerator random)
    {
        PixelCanvas c = new(34, 8);
        for (int track = 0; track < 2; track++)
        {
            int baseY = 1 + (track * 4);
            for (int x = 0; x < 34; x++)
            {
                int y = baseY + (int)MathF.Round(MathF.Sin(x * 0.12f) * 1.4f);
                if (x > 3 && x < 31 || random.Randf() < 0.5f)
                {
                    c.Put(x, y, ((x + track) & 1) == 0 || x > 8 ? StreetPalette.Hex(0x16161c) : StreetPalette.Hex(0x24242c));
                    if (random.Randf() < 0.4f)
                    {
                        c.Put(x, y + 1, StreetPalette.Hex(0x24242c));
                    }
                }
            }
        }

        return c;
    }

    private static void Blob(PixelCanvas c, int cx, int cy, int rx, int ry, Color color, RandomNumberGenerator random)
    {
        for (int y = cy - ry - 1; y <= cy + ry + 1; y++)
        {
            for (int x = cx - rx - 1; x <= cx + rx + 1; x++)
            {
                float nx = (x - cx) / (float)rx;
                float ny = (y - cy) / (float)ry;
                if ((nx * nx) + (ny * ny) + ((random.Randf() - 0.5f) * 0.35f) <= 1f)
                {
                    c.Put(x, y, color);
                }
            }
        }
    }
}
