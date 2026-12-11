namespace Markwardt.ZombieSurvival;

/// <summary>Painters of the tiling ground surfaces; everything wraps so tiles join on every side.</summary>
internal static class GroundTiles
{
    /// <summary>The width of the asphalt picture: wide enough that no two patches or cracks show twice on one screen.</summary>
    public static readonly int AsphaltWidth = 512;

    /// <summary>The width of a sidewalk picture, eight slab blocks of 32 pixels that differ from each other.</summary>
    public static readonly int SidewalkWidth = 256;

    /// <summary>The width of the grass picture, wide enough that a lawn shows no stripes.</summary>
    public static readonly int GrassWidth = 384;

    /// <summary>The height of the grass picture.</summary>
    public static readonly int GrassHeight = 256;

    /// <summary>The width and height of the gravel picture.</summary>
    public static readonly int GravelSize = 128;

    public static PixelCanvas Asphalt(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 101);
        PixelCanvas c = new(AsphaltWidth, 64);
        Color[] tones = [StreetPalette.Hex(0x363640), StreetPalette.Hex(0x3c3c47), StreetPalette.Hex(0x2f2f3a), StreetPalette.Hex(0x45454f)];
        Fill(c, random, tones, [0.5f, 0.3f, 0.14f, 0.06f]);
        for (int i = 0; i < 112; i++)
        {
            Cloud(c, random, random.RandiRange(0, c.Width - 1), random.RandiRange(0, 63), random.RandiRange(5, 12), random.RandiRange(4, 9), random.Randf() < 0.5f ? StreetPalette.Hex(0x2b2b35) : StreetPalette.Hex(0x40404b), 0.45f);
        }

        // Repairs here and there, no two alike.
        for (int i = 0; i < 4; i++)
        {
            Patch(c, (i * 128) + random.RandiRange(6, 90), random.RandiRange(4, 44), random.RandiRange(14, 34), random.RandiRange(8, 15), StreetPalette.Hex(i % 2 == 0 ? 0x303039 : 0x333340), StreetPalette.Hex(i % 2 == 0 ? 0x3e3e49 : 0x40404c), random);
        }

        HLine(c, 30, StreetPalette.Hex(0x1f1f27), StreetPalette.Hex(0x4a4a56), random);
        for (int i = 0; i < 10; i++)
        {
            Crack(c, random, (i * 51) + random.RandiRange(0, 40), random.RandiRange(0, 63), random.RandiRange(12, 40));
        }

        for (int i = 0; i < 480; i++)
        {
            Wrap(c, random.RandiRange(0, c.Width - 1), random.RandiRange(0, 63), random.Randf() < 0.7f ? StreetPalette.Hex(0x5a5a66) : StreetPalette.Hex(0x6a6a74));
        }

        for (int i = 0; i < 40; i++)
        {
            int x = random.RandiRange(0, c.Width - 1);
            int y = random.RandiRange(0, 63);
            Wrap(c, x, y, StreetPalette.Hex(0x70707c));
            Wrap(c, x + 1, y, StreetPalette.Hex(0x4a4a56));
            Wrap(c, x, y + 1, StreetPalette.Hex(0x24242c));
        }

        return c;
    }

    public static PixelCanvas Sidewalk(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 202);
        PixelCanvas c = new(SidewalkWidth, 32);
        Color joint = StreetPalette.Hex(0x4a4a54);
        Color jointLight = StreetPalette.Hex(0xa4a4ac);
        (int X, int Y, int W, int H)[] slabs = [(0, 0, 16, 16), (16, 0, 16, 16), (8, 16, 16, 16), (24, 16, 16, 16)];
        for (int block = 0; block < c.Width; block += 32)
        {
            foreach ((int X, int Y, int W, int H) s in slabs)
            {
                Color baseColor = StreetPalette.Hex(0x8a8a92).Mixed(StreetPalette.Hex(random.Randf() < 0.5f ? 0x7c7c88 : 0x94948a), random.Randf() * 0.5f);
                for (int y = 0; y < s.H; y++)
                {
                    for (int x = 0; x < s.W; x++)
                    {
                        float r = random.Randf();
                        Color col = r < 0.12f ? baseColor.Darkened(0.08f) : r < 0.2f ? baseColor.Lightened(0.06f) : baseColor;
                        Wrap(c, block + s.X + x, s.Y + y, col);
                    }
                }

                for (int x = 0; x < s.W; x++)
                {
                    Wrap(c, block + s.X + x, s.Y, joint);
                    Wrap(c, block + s.X + x, s.Y + 1, jointLight);
                    Wrap(c, block + s.X + x, s.Y + s.H - 1, baseColor.Darkened(0.12f));
                }

                for (int y = 0; y < s.H; y++)
                {
                    Wrap(c, block + s.X, s.Y + y, joint);
                    Wrap(c, block + s.X + 1, s.Y + y, jointLight);
                    Wrap(c, block + s.X + s.W - 1, s.Y + y, baseColor.Darkened(0.1f));
                }

                Wrap(c, block + s.X, s.Y, joint);
            }
        }

        for (int i = 0; i < 34; i++)
        {
            Cloud(c, random, random.RandiRange(0, c.Width - 1), random.RandiRange(0, 31), random.RandiRange(3, 7), random.RandiRange(2, 5), StreetPalette.Hex(random.Randf() < 0.7f ? 0x7a7a84 : 0x80787a), 0.4f);
        }

        for (int i = 0; i < 6; i++)
        {
            Crack(c, random, (i * 43) + random.RandiRange(0, 30), random.RandiRange(0, 31), random.RandiRange(7, 15), StreetPalette.Hex(0x4a4a54));
        }

        for (int i = 0; i < 40; i++)
        {
            Wrap(c, random.RandiRange(0, c.Width - 1), random.RandiRange(0, 31), StreetPalette.Hex(0x4a4642));
        }

        // Weeds come up where the joints meet, in some places and not in others.
        for (int i = 0; i < 16; i++)
        {
            int x = (random.RandiRange(0, (c.Width / 8) - 1) * 8) + random.RandiRange(0, 2);
            int y = (random.RandiRange(0, 1) * 16) + random.RandiRange(0, 2);
            Weed(c, x, y, random.Randf() < 0.35f);
        }

        return c;
    }

    /// <summary>Puts a tuft of weeds into a joint, wrapping like everything on a tile.</summary>
    public static void Weed(PixelCanvas c, int x, int y, bool tall)
    {
        Wrap(c, x, y, StreetPalette.Hex(0x3a5030));
        Wrap(c, x, y - 1, StreetPalette.Hex(0x56703c));
        Wrap(c, x + 1, y - 1, StreetPalette.Hex(0x6a8a48));
        Wrap(c, x - 1, y - 2, StreetPalette.Hex(0x56703c));
        if (tall)
        {
            Wrap(c, x + 2, y - 2, StreetPalette.Hex(0x56703c));
            Wrap(c, x, y - 3, StreetPalette.Hex(0x6a8a48));
            Wrap(c, x - 1, y, StreetPalette.Hex(0x3a5030));
        }
    }

    public static PixelCanvas Curb(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 303);
        PixelCanvas c = new(32, 12);
        for (int x = 0; x < 32; x++)
        {
            c.Put(x, 0, StreetPalette.Hex(0xb6b6be));
            c.Put(x, 1, StreetPalette.Hex(0xa2a2aa));
            c.Put(x, 2, StreetPalette.Hex(0x9696a0));
            c.Put(x, 3, StreetPalette.Hex(0x5a5a66));
            for (int y = 4; y <= 8; y++)
            {
                float r = random.Randf();
                Color col = y < 6 ? StreetPalette.Hex(0x80808a) : StreetPalette.Hex(0x74747e);
                c.Put(x, y, r < 0.15f ? col.Darkened(0.1f) : r < 0.25f ? col.Lightened(0.06f) : col);
            }

            c.Put(x, 9, StreetPalette.Hex(0x30303a));
            c.Put(x, 10, ((x & 1) == 0) ? StreetPalette.Hex(0x2a2a34) : StreetPalette.Hex(0x34343e));
            c.Put(x, 11, ((x & 1) == 1) ? StreetPalette.Hex(0x2a2a34) : StreetPalette.Hex(0x383842));
        }

        for (int y = 0; y <= 8; y++)
        {
            c.Put(0, y, StreetPalette.Hex(0x4a4a56));
            c.Put(1, y, StreetPalette.Hex(y < 3 ? 0xb0b0b8 : 0x8c8c96));
            c.Put(16, y, StreetPalette.Hex(0x5a5a66));
        }

        for (int i = 0; i < 6; i++)
        {
            c.Put(random.RandiRange(2, 31), random.RandiRange(4, 8), StreetPalette.Hex(0x54545e));
        }

        for (int i = 0; i < 3; i++)
        {
            c.Put(random.RandiRange(2, 31), random.RandiRange(0, 2), StreetPalette.Hex(0x4a6a3a));
        }

        c.Rect(18, 5, 5, 1, StreetPalette.Hex(0x6a5a4e));
        c.Rect(21, 6, 3, 1, StreetPalette.Hex(0x5a4a42));
        c.Put(9, 2, StreetPalette.Hex(0x6a6a74));
        c.Put(10, 3, StreetPalette.Hex(0x34343e));
        return c;
    }

    public static PixelCanvas RoadDash(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 404);
        PixelCanvas c = new(28, 3);
        for (int x = 0; x < 28; x++)
        {
            c.Put(x, 0, StreetPalette.Hex(0xd8bc4c));
            c.Put(x, 1, StreetPalette.Hex(0xc4a43a));
            c.Put(x, 2, StreetPalette.Hex(0x9a7c2c));
        }

        for (int x = 0; x < 28; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                float edge = Math.Min(x, 27 - x) < 2 ? 0.4f : 0.1f;
                if (random.Randf() < edge)
                {
                    c.Put(x, y, new Color(0, 0, 0, 0));
                }
                else if (random.Randf() < 0.1f)
                {
                    c.Put(x, y, StreetPalette.Hex(0x8a7440));
                }
            }
        }

        return c;
    }

    public static PixelCanvas Crosswalk(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 505);
        PixelCanvas c = new(48, 10);
        for (int bar = 0; bar < 4; bar++)
        {
            int x0 = 2 + (bar * 12);
            for (int y = 0; y < 10; y++)
            {
                for (int x = 0; x < 8; x++)
                {
                    Color col = y == 0 ? StreetPalette.Hex(0xe0e0da) : y == 9 ? StreetPalette.Hex(0xa8a8a8) : StreetPalette.Hex(0xcacac6);
                    if (x == 0 && y > 0)
                    {
                        col = StreetPalette.Hex(0xd4d4d0);
                    }

                    c.Put(x0 + x, y, col);
                }
            }
        }

        for (int i = 0; i < 40; i++)
        {
            int x = random.RandiRange(0, 47);
            int y = random.RandiRange(0, 9);
            if (c.Get(x, y).A > 0.5f)
            {
                float r = random.Randf();
                c.Put(x, y, r < 0.25f ? new Color(0, 0, 0, 0) : r < 0.7f ? StreetPalette.Hex(0xa09c98) : StreetPalette.Hex(0x7a7672));
            }
        }

        for (int i = 0; i < 8; i++)
        {
            int x = random.RandiRange(0, 47);
            int y = random.RandiRange(0, 8);
            for (int s = 0; s < 3; s++)
            {
                if (c.Get(x + s, y).A > 0.5f)
                {
                    c.Put(x + s, y, StreetPalette.Hex(0x8a8480));
                }
            }
        }

        return c;
    }

    public static PixelCanvas Roof(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 606);
        PixelCanvas c = new(32, 32);
        Color[] tones = [StreetPalette.Hex(0x4a5266), StreetPalette.Hex(0x50586c), StreetPalette.Hex(0x424a5c), StreetPalette.Hex(0x5a6278)];
        Fill(c, random, tones, [0.5f, 0.28f, 0.16f, 0.06f]);
        for (int i = 0; i < 5; i++)
        {
            Cloud(c, random, random.RandiRange(0, 31), random.RandiRange(0, 31), random.RandiRange(4, 8), random.RandiRange(3, 6), StreetPalette.Hex(0x3e4658), 0.5f);
        }

        Patch(c, 3, 4, 14, 8, StreetPalette.Hex(0x444c5e), StreetPalette.Hex(0x545c72), random);
        Patch(c, 18, 19, 11, 9, StreetPalette.Hex(0x434b5e), StreetPalette.Hex(0x565e74), random);
        for (int y = 0; y < 32; y++)
        {
            Wrap(c, 16, y, StreetPalette.Hex(0x343b4a));
            Wrap(c, 17, y, StreetPalette.Hex(0x586078));
        }

        for (int i = 0; i < 40; i++)
        {
            int x = random.RandiRange(0, 31);
            int y = random.RandiRange(0, 31);
            Wrap(c, x, y, random.Randf() < 0.6f ? StreetPalette.Hex(0x6c748a) : StreetPalette.Hex(0x30374a));
            if (random.Randf() < 0.4f)
            {
                Wrap(c, x + 1, y, StreetPalette.Hex(0x7c849a));
            }
        }

        return c;
    }

    public static PixelCanvas Grass(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 707);
        PixelCanvas c = new(GrassWidth, GrassHeight);
        Color[] tones = [StreetPalette.Hex(0x3c4c2e), StreetPalette.Hex(0x425434), StreetPalette.Hex(0x344228), StreetPalette.Hex(0x4a5c3a)];
        Fill(c, random, tones, [0.45f, 0.3f, 0.18f, 0.07f]);
        // Wide soft stretches of richer and poorer growth under the small clumps, so no square of the lawn looks like the next.
        for (int i = 0; i < 34; i++)
        {
            Color wash = StreetPalette.Hex((i % 3) switch { 0 => 0x2f3e25, 1 => 0x4c5e36, _ => 0x55562f });
            Cloud(c, random, random.RandiRange(0, c.Width - 1), random.RandiRange(0, c.Height - 1), random.RandiRange(16, 44), random.RandiRange(9, 24), wash, 0.28f);
        }

        for (int i = 0; i < 380; i++)
        {
            Cloud(c, random, random.RandiRange(0, c.Width - 1), random.RandiRange(0, c.Height - 1), random.RandiRange(3, 8), random.RandiRange(2, 6), random.Randf() < 0.5f ? StreetPalette.Hex(0x2e3c24) : StreetPalette.Hex(0x4c6038), 0.45f);
        }

        for (int i = 0; i < 520; i++)
        {
            Wrap(c, random.RandiRange(0, c.Width - 1), random.RandiRange(0, c.Height - 1), random.Randf() < 0.6f ? StreetPalette.Hex(0x5a4a38) : StreetPalette.Hex(0x6a5a44));
        }

        for (int i = 0; i < 1500; i++)
        {
            int x = random.RandiRange(0, c.Width - 1);
            int y = random.RandiRange(0, c.Height - 1);
            Wrap(c, x, y, StreetPalette.Hex(0x2a3820));
            Wrap(c, x, y - 1, StreetPalette.Hex(0x506a3c));
            float shape = random.Randf();
            if (shape < 0.5f)
            {
                Wrap(c, x - 1, y - 2, StreetPalette.Hex(0x5c7644));
                Wrap(c, x + 1, y - 2, StreetPalette.Hex(0x66804a));
            }
            else if (shape < 0.7f)
            {
                Wrap(c, x, y - 2, StreetPalette.Hex(0x506a3c));
                Wrap(c, x + 1, y - 3, StreetPalette.Hex(0x66804a));
            }
            else if (shape < 0.85f)
            {
                Wrap(c, x - 1, y - 1, StreetPalette.Hex(0x5c7644));
            }
        }

        return c;
    }

    public static PixelCanvas Gravel(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 808);
        PixelCanvas c = new(GravelSize, GravelSize);
        Color[] tones = [StreetPalette.Hex(0x6a5c4a), StreetPalette.Hex(0x72644f), StreetPalette.Hex(0x5e5142), StreetPalette.Hex(0x7a6c58)];
        Fill(c, random, tones, [0.45f, 0.3f, 0.17f, 0.08f]);
        for (int i = 0; i < 70; i++)
        {
            Cloud(c, random, random.RandiRange(0, c.Width - 1), random.RandiRange(0, c.Height - 1), random.RandiRange(4, 11), random.RandiRange(3, 7), random.Randf() < 0.5f ? StreetPalette.Hex(0x54483a) : StreetPalette.Hex(0x7c6e5a), 0.45f);
        }

        for (int i = 0; i < 470; i++)
        {
            int x = random.RandiRange(0, c.Width - 1);
            int y = random.RandiRange(0, c.Height - 1);
            float kind = random.Randf();
            int w = kind < 0.2f ? 3 : 2;
            int h = kind < 0.05f ? 3 : 2;
            Color baseColor = random.Randf() < 0.5f ? StreetPalette.Hex(0x8a7c68) : StreetPalette.Hex(0x7a7a78);
            for (int py = 0; py < h; py++)
            {
                for (int px = 0; px < w; px++)
                {
                    Color col = px == 0 && py == 0 ? baseColor.Lightened(0.25f) : px == w - 1 && py == h - 1 ? baseColor.Darkened(0.4f) : baseColor;
                    Wrap(c, x + px, y + py, col);
                }
            }

            Wrap(c, x + w, y + h, StreetPalette.Hex(0x4a3e32));
        }

        return c;
    }

    private static void Wrap(PixelCanvas c, int x, int y, Color color)
        => c.Put(((x % c.Width) + c.Width) % c.Width, ((y % c.Height) + c.Height) % c.Height, color);

    private static void Fill(PixelCanvas c, RandomNumberGenerator random, Color[] tones, float[] weights)
    {
        for (int y = 0; y < c.Height; y++)
        {
            for (int x = 0; x < c.Width; x++)
            {
                float r = random.Randf();
                int i = 0;
                float acc = weights[0];
                while (r > acc && i < tones.Length - 1)
                {
                    i++;
                    acc += weights[i];
                }

                c.Put(x, y, tones[i]);
            }
        }
    }

    private static void Cloud(PixelCanvas c, RandomNumberGenerator random, int cx, int cy, int rx, int ry, Color color, float density)
    {
        for (int y = -ry; y <= ry; y++)
        {
            for (int x = -rx; x <= rx; x++)
            {
                float nx = x / (float)rx;
                float ny = y / (float)ry;
                if ((nx * nx) + (ny * ny) <= 1f && random.Randf() < density)
                {
                    Wrap(c, cx + x, cy + y, color);
                }
            }
        }
    }

    private static void Patch(PixelCanvas c, int x0, int y0, int w, int h, Color fill, Color edge, RandomNumberGenerator random)
    {
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                Color col = random.Randf() < 0.18f ? fill.Lightened(0.05f) : fill;
                if (y == 0 || x == 0)
                {
                    col = edge;
                }
                else if (y == h - 1 || x == w - 1)
                {
                    col = fill.Darkened(0.14f);
                }

                Wrap(c, x0 + x, y0 + y, col);
            }
        }
    }

    private static void HLine(PixelCanvas c, int y, Color dark, Color light, RandomNumberGenerator random)
    {
        for (int x = 0; x < c.Width; x++)
        {
            if (random.Randf() < 0.85f)
            {
                Wrap(c, x, y, dark);
                Wrap(c, x, y + 1, light);
            }
        }
    }

    private static void Crack(PixelCanvas c, RandomNumberGenerator random, int x, int y, int length, Color? dark = null)
    {
        Color color = dark ?? StreetPalette.Hex(0x1a1a22);
        Color light = StreetPalette.Hex(0x50505c);
        int dx = random.Randf() < 0.5f ? 1 : -1;
        int dy = random.Randf() < 0.5f ? 1 : -1;
        for (int i = 0; i < length; i++)
        {
            Wrap(c, x, y, color);
            if (random.Randf() < 0.3f)
            {
                Wrap(c, x + 1, y + 1, light);
            }

            float r = random.Randf();
            if (r < 0.5f)
            {
                x += dx;
            }
            else if (r < 0.92f)
            {
                y += dy;
            }
            else
            {
                dx = -dx;
            }

            if (random.Randf() < 0.025f)
            {
                Crack(c, random, x, y, length / 3, color);
            }
        }
    }
}
