namespace Markwardt.ZombieSurvival;

/// <summary>The dusk sky backdrop with its distant skyline, and the corner vignette.</summary>
internal static class GroundSky
{
    private static readonly int[] Bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    public static ImageTexture Sky(int seed)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 909);
        int w = 640;
        int h = 200;
        byte[] data = new byte[w * h * 4];
        Color[] bands =
        [
            StreetPalette.Hex(0x120f2c), StreetPalette.Hex(0x1c1740), StreetPalette.Hex(0x2c1f54), StreetPalette.Hex(0x442a64), StreetPalette.Hex(0x62306a),
            StreetPalette.Hex(0x8a3a68), StreetPalette.Hex(0xb04a62), StreetPalette.Hex(0xd06a52), StreetPalette.Hex(0xe8884a), StreetPalette.Hex(0xf0a85a),
        ];
        int[] ends = [20, 42, 64, 84, 102, 118, 132, 144, 156, 200];
        for (int y = 0; y < h; y++)
        {
            int band = 0;
            while (y >= ends[band])
            {
                band++;
            }

            for (int x = 0; x < w; x++)
            {
                Color col = bands[band];
                int zone = band == bands.Length - 1 ? 0 : 9;
                if (zone > 0 && y >= ends[band] - zone)
                {
                    float t = ((y - (ends[band] - zone)) + 0.5f) / zone;
                    if (((Bayer[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f) < t)
                    {
                        col = bands[band + 1];
                    }
                }

                Set(data, w, x, y, col);
            }
        }

        // Stars, rarer toward the horizon.
        for (int i = 0; i < 70; i++)
        {
            int x = random.RandiRange(0, w - 1);
            int y = (int)(MathF.Pow(random.Randf(), 1.6f) * 105f);
            Color star = random.Randf() < 0.5f ? StreetPalette.Hex(0xdcd8f0) : StreetPalette.Hex(0x9a96c0);
            Set(data, w, x, y, star);
            if (random.Randf() < 0.12f)
            {
                Set(data, w, x - 1, y, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x + 1, y, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x, y - 1, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x, y + 1, StreetPalette.Hex(0x7a76a0));
            }
        }

        // Moon with a dithered glow.
        int mx = 508;
        int my = 42;
        for (int y = my - 26; y <= my + 26; y++)
        {
            for (int x = mx - 26; x <= mx + 26; x++)
            {
                float d = MathF.Sqrt(((x - mx) * (x - mx)) + ((y - my) * (y - my)));
                if (d > 13.5f && d < 26f && ((x + y) & 1) == 0 && (d < 17f || ((x >> 1) + (y >> 1) & 1) == 0 && d < 22f))
                {
                    Set(data, w, x, y, Get(data, w, x, y).Mixed(StreetPalette.Hex(0xc8b8e0), 0.22f));
                }
            }
        }

        for (int y = my - 14; y <= my + 14; y++)
        {
            for (int x = mx - 14; x <= mx + 14; x++)
            {
                float d = MathF.Sqrt(((x - mx) * (x - mx)) + ((y - my) * (y - my)));
                if (d > 12.5f)
                {
                    continue;
                }

                float shade = MathF.Sqrt(((x - mx + 4) * (x - mx + 4)) + ((y - my + 4) * (y - my + 4)));
                Color col = shade > 12f ? StreetPalette.Hex(0xb4b0a0) : shade > 9f ? StreetPalette.Hex(0xd4d0bc) : StreetPalette.Hex(0xece8d0);
                Set(data, w, x, y, col);
            }
        }

        int[,] craters = { { -4, -3, 2 }, { 3, 2, 3 }, { -2, 6, 1 }, { 6, -4, 1 }, { 0, -8, 1 } };
        for (int i = 0; i < craters.GetLength(0); i++)
        {
            for (int y = -craters[i, 2]; y <= craters[i, 2]; y++)
            {
                for (int x = -craters[i, 2]; x <= craters[i, 2]; x++)
                {
                    if ((x * x) + (y * y) <= craters[i, 2] * craters[i, 2])
                    {
                        Set(data, w, mx + craters[i, 0] + x, my + craters[i, 1] + y, StreetPalette.Hex(0xb8b4a0));
                    }
                }
            }
        }

        // Cloud streaks that take the color of the sky behind them.
        int cloudCount = 10;
        for (int i = 0; i < cloudCount; i++)
        {
            int cy = random.RandiRange(18, 126);
            int cx = random.RandiRange(0, w);
            int length = random.RandiRange(70, 190);
            int thick = random.RandiRange(5, 8);
            float warm = Math.Clamp((cy - 50) / 80f, 0f, 1f);
            for (int row = 0; row < thick; row++)
            {
                float f = 1f - (Math.Abs(row - ((thick - 1) / 2f)) / thick);
                int rowLength = (int)(length * f);
                int offset = random.RandiRange(-6, 6);
                for (int x = 0; x < rowLength; x++)
                {
                    float edge = Math.Min(x, rowLength - 1 - x);
                    if (edge < 5f && random.Randf() > (edge + 1f) / 6f)
                    {
                        continue;
                    }

                    int px = ((cx - (rowLength / 2) + x + offset) % w + w) % w;
                    int py = cy + row;
                    Color below = Get(data, w, px, py);
                    Color col = row == thick - 1
                        ? below.Mixed(StreetPalette.Hex(0xf0a070), 0.4f + (warm * 0.2f))
                        : below.Mixed(StreetPalette.Hex(0x2a1e44), 0.5f - (warm * 0.1f));
                    Set(data, w, px, py, col);
                }
            }
        }

        Skyline(data, w, h, random);
        Image image = Image.CreateFromData(w, h, false, Image.Format.Rgba8, data);
        return ImageTexture.CreateFromImage(image);
    }

    public static ImageTexture Vignette()
    {
        int w = 640;
        int h = 360;
        byte[] data = new byte[w * h * 4];
        float[] levels = [0f, 0.2f, 0.4f, 0.62f];
        Color tint = StreetPalette.Hex(0x0a0814);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                float nx = (x - 320f) / 320f;
                float ny = (y - 180f) / 180f;
                float d = Math.Clamp((MathF.Sqrt((nx * nx * 0.85f) + (ny * ny)) - 0.6f) / 0.75f, 0f, 1f);
                d = MathF.Pow(d, 1.4f);
                float scaled = (d * 3f) + (((Bayer[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f) - 0.5f);
                int level = Math.Clamp((int)MathF.Floor(scaled + 0.5f), 0, 3);
                if (level > 0)
                {
                    Set(data, w, x, y, new Color(tint.R, tint.G, tint.B, levels[level]));
                }
            }
        }

        Image image = Image.CreateFromData(w, h, false, Image.Format.Rgba8, data);
        return ImageTexture.CreateFromImage(image);
    }

    private static void Skyline(byte[] data, int w, int h, RandomNumberGenerator random)
    {
        Color[] bodies = [StreetPalette.Hex(0x5e3458), StreetPalette.Hex(0x3a2446), StreetPalette.Hex(0x1e1828)];
        int[] minHeight = [50, 34, 18];
        int[] maxHeight = [96, 82, 62];
        Color[] lights = [StreetPalette.Hex(0xb0704c), StreetPalette.Hex(0xd49048), StreetPalette.Hex(0xf0b858)];
        for (int layer = 0; layer < 3; layer++)
        {
            Color body = bodies[layer];
            Color rim = body.Mixed(StreetPalette.Hex(0xf0905a), 0.35f);
            int x = -random.RandiRange(0, 14);
            while (x < w)
            {
                int bw = random.RandiRange(12, 34);
                int bh = random.RandiRange(minHeight[layer], maxHeight[layer]);
                int top = h - bh;
                int style = random.RandiRange(0, 5);
                for (int px = x; px < x + bw; px++)
                {
                    int localTop = top;
                    if (style == 1 && px - x > bw / 2)
                    {
                        localTop += 8;
                    }
                    else if (style == 2)
                    {
                        localTop += Math.Abs((px - x) - (bw / 2)) / 3;
                    }
                    else if (style == 3 && random.Randf() < 0.25f)
                    {
                        localTop += random.RandiRange(1, 5);
                    }

                    for (int py = localTop; py < h; py++)
                    {
                        Set(data, w, px, py, body);
                    }

                    Set(data, w, px, localTop, rim);
                }

                if (style == 4)
                {
                    int ax = x + (bw / 2);
                    for (int py = top - random.RandiRange(8, 16); py < top; py++)
                    {
                        Set(data, w, ax, py, body);
                    }

                    if (layer == 2 && random.Randf() < 0.6f)
                    {
                        Set(data, w, ax, top - 10, StreetPalette.Hex(0xd04040));
                    }
                }
                else if (style == 5)
                {
                    int tx = x + 3;
                    for (int py = top - 8; py < top; py++)
                    {
                        for (int px = tx; px < tx + 7; px++)
                        {
                            if (py > top - 6 || px == tx + 3)
                            {
                                Set(data, w, px, py, body);
                            }
                        }
                    }
                }

                if (layer > 0)
                {
                    for (int wy = top + 5; wy < h - 4; wy += 5)
                    {
                        for (int wx = x + 3; wx < x + bw - 3; wx += 4)
                        {
                            if (random.Randf() < 0.045f)
                            {
                                Set(data, w, wx, wy, lights[layer]);
                                Set(data, w, wx + 1, wy, lights[layer]);
                                Set(data, w, wx, wy + 1, lights[layer].Shadowed(0.2f));
                                Set(data, w, wx + 1, wy + 1, lights[layer].Shadowed(0.2f));
                            }
                            else if (random.Randf() < 0.3f)
                            {
                                Set(data, w, wx, wy, body.Lightened(layer == 2 ? 0.07f : 0.05f));
                                Set(data, w, wx + 1, wy, body.Lightened(layer == 2 ? 0.07f : 0.05f));
                            }
                        }
                    }
                }

                x += bw + random.RandiRange(-2, 3);
            }
        }
    }

    private static Color Get(byte[] data, int w, int x, int y)
    {
        int i = ((y * w) + x) * 4;
        return new Color(data[i] / 255f, data[i + 1] / 255f, data[i + 2] / 255f, data[i + 3] / 255f);
    }

    private static void Set(byte[] data, int w, int x, int y, Color color)
    {
        int h = data.Length / (w * 4);
        if (x < 0 || y < 0 || x >= w || y >= h)
        {
            return;
        }

        int i = ((y * w) + x) * 4;
        data[i] = (byte)MathF.Round(color.R * 255f);
        data[i + 1] = (byte)MathF.Round(color.G * 255f);
        data[i + 2] = (byte)MathF.Round(color.B * 255f);
        data[i + 3] = (byte)MathF.Round(color.A * 255f);
    }
}
