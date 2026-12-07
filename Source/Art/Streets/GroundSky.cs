namespace Markwardt.ZombieSurvival;

/// <summary>The dusk sky backdrop with its distant skyline, and the corner vignette.</summary>
internal static class GroundSky
{
    private static readonly int[] Bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    /// <summary>Paints the sky of one time of day as separate layers, so each can scroll at its own speed: the backdrop with stars, sun and moon, the clouds and three ranks of distant skyline. The clouds and skyline tile horizontally.</summary>
    public static SkyLayers Layers(int seed, SkyPhase phase)
    {
        SkyStyle style = SkyStyle.For(phase);
        RandomNumberGenerator random = StreetPalette.Random(seed + 909);
        int w = 640;
        int h = 200;
        byte[] data = new byte[w * h * 4];
        Color[] bands = style.Bands;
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
        for (int i = 0; i < style.Stars; i++)
        {
            int x = random.RandiRange(0, w - 1);
            int y = (int)(MathF.Pow(random.Randf(), 1.6f) * 105f);
            Color star = random.Randf() < 0.5f ? StreetPalette.Hex(0xdcd8f0) : StreetPalette.Hex(0x9a96c0);
            Set(data, w, x, y, star);
            if (style.Stars > 40 && random.Randf() < 0.12f)
            {
                Set(data, w, x - 1, y, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x + 1, y, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x, y - 1, StreetPalette.Hex(0x7a76a0));
                Set(data, w, x, y + 1, StreetPalette.Hex(0x7a76a0));
            }
        }

        if (style.Moon)
        {
            Moon(data, w, 508, 42);
        }

        if (style.SunY > 0)
        {
            Sun(data, w, style.SunX, style.SunY, style.SunColor);
        }

        Image backdrop = Image.CreateFromData(w, h, false, Image.Format.Rgba8, data);
        byte[] cloudData = new byte[w * h * 4];
        random = StreetPalette.Random(seed + 5050);

        // Cloud streaks that take the color of the sky behind them.
        for (int i = 0; i < style.Clouds; i++)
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
                        ? below.Mixed(style.CloudLight, style.CloudLightAmount + (warm * 0.2f))
                        : below.Mixed(style.CloudShade, style.CloudShadeAmount - (warm * 0.1f));
                    Set(cloudData, w, px, py, col);
                }
            }
        }

        byte[][] skyline = [new byte[w * h * 4], new byte[w * h * 4], new byte[w * h * 4]];
        Skyline(skyline, w, h, StreetPalette.Random(seed + 7070), style);
        return new SkyLayers(
            ImageTexture.CreateFromImage(backdrop),
            ImageTexture.CreateFromImage(Image.CreateFromData(w, h, false, Image.Format.Rgba8, cloudData)),
            skyline.Select(layer => (Texture2D)ImageTexture.CreateFromImage(Image.CreateFromData(w, h, false, Image.Format.Rgba8, layer))).ToArray());
    }

    private static void Moon(byte[] data, int w, int mx, int my)
    {
        Glow(data, w, mx, my, 13f, 34f, StreetPalette.Hex(0xc8b8e0), 0.2f);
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
    }

    private static void Glow(byte[] data, int w, int cx, int cy, float inner, float outer, Color color, float strength)
    {
        int reach = (int)MathF.Ceiling(outer);
        for (int y = cy - reach; y <= cy + reach; y++)
        {
            for (int x = cx - reach; x <= cx + reach; x++)
            {
                float d = MathF.Sqrt(((x - cx) * (x - cx)) + ((y - cy) * (y - cy)));
                if (d > inner && d < outer && x >= 0 && y >= 0 && x < w && y < data.Length / (w * 4))
                {
                    float fade = 1f - ((d - inner) / (outer - inner));
                    Set(data, w, x, y, Get(data, w, x, y).Mixed(color, strength * fade * fade));
                }
            }
        }
    }

    private static void Sun(byte[] data, int w, int sx, int sy, Color color)
    {
        Glow(data, w, sx, sy, 10f, 40f, color, 0.45f);
        for (int y = sy - 11; y <= sy + 11; y++)
        {
            for (int x = sx - 11; x <= sx + 11; x++)
            {
                float d = MathF.Sqrt(((x - sx) * (x - sx)) + ((y - sy) * (y - sy)));
                if (d <= 10.5f)
                {
                    Set(data, w, x, y, d > 8.5f ? color.Mixed(Colors.White, 0.35f) : color.Mixed(Colors.White, 0.75f));
                }
            }
        }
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

    private static void Skyline(byte[][] layers, int w, int h, RandomNumberGenerator random, SkyStyle sky)
    {
        Color[] bodies = sky.Skyline;
        int[] minHeight = [135, 118, 104];
        int[] maxHeight = [185, 160, 138];
        for (int layer = 0; layer < 3; layer++)
        {
            byte[] data = layers[layer];
            Color body = bodies[layer];
            Color rim = body.Mixed(sky.Rim, 0.35f);
            void Put(int px, int py, Color color)
                => Set(data, w, ((px % w) + w) % w, py, color);

            int x = -random.RandiRange(0, 14);
            while (x < w)
            {
                int bw = random.RandiRange(12, 34);
                int bh = random.RandiRange(minHeight[layer], maxHeight[layer]);
                int top = h - bh;
                int style = random.RandiRange(0, 11);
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
                        Put(px, py, body);
                    }

                    Put(px, localTop, rim);
                }

                if (style == 4)
                {
                    int ax = x + (bw / 2);
                    for (int py = top - random.RandiRange(8, 16); py < top; py++)
                    {
                        Put(ax, py, body);
                    }

                    if (layer == 2 && random.Randf() < 0.6f)
                    {
                        Put(ax, top - 10, StreetPalette.Hex(0xd04040));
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
                                Put(px, py, body);
                            }
                        }
                    }
                }

                int mid = x + (bw / 2);
                switch (style)
                {
                    case 6:
                        for (int py = top - random.RandiRange(16, 30); py < top; py++)
                        {
                            Put(mid, py, body);
                            Put(mid + 1, py, body);
                        }

                        break;
                    case 7:
                        int radius = Math.Max(5, bw / 2);
                        for (int dx = -radius; dx <= radius; dx++)
                        {
                            int rise = (int)(MathF.Sqrt((radius * radius) - (dx * dx)) * 0.7f);
                            for (int py = top - rise; py < top; py++)
                            {
                                Put(mid + dx, py, py == top - rise ? rim : body);
                            }
                        }

                        for (int py = top - (int)(radius * 0.7f) - 5; py < top - (int)(radius * 0.7f); py++)
                        {
                            Put(mid, py, body);
                        }

                        break;
                    case 8:
                        int mast = x + bw - 5;
                        int jib = top - 30;
                        for (int py = jib; py < top; py++)
                        {
                            Put(mast, py, body);
                        }

                        for (int px = mast - 26; px <= mast + 5; px++)
                        {
                            Put(px, jib, body);
                        }

                        for (int i = 0; i < 12; i++)
                        {
                            Put(mast - 3 - (i * 2), jib + 1 + (i / 3), body);
                        }

                        Put(mast - 24, jib + 6, body);
                        Put(mast - 24, jib + 7, body);
                        Put(mast + 3, jib + 1, body);
                        Put(mast + 4, jib + 1, body);
                        Put(mast + 3, jib + 2, body);
                        Put(mast + 4, jib + 2, body);
                        break;
                    case 9:
                        int tank = x + (bw / 2) - 4;
                        for (int py = top - 6; py < top; py++)
                        {
                            Put(tank + 1, py, body);
                            Put(tank + 7, py, body);
                        }

                        for (int py = top - 14; py < top - 6; py++)
                        {
                            for (int px = tank; px < tank + 9; px++)
                            {
                                Put(px, py, body);
                            }
                        }

                        for (int px = tank + 2; px < tank + 7; px++)
                        {
                            Put(px, top - 16, body);
                        }

                        break;
                    case 10:
                        int upperW = Math.Max(6, bw / 2);
                        for (int py = top - 14; py < top; py++)
                        {
                            for (int px = mid - (upperW / 2); px < mid + (upperW / 2); px++)
                            {
                                Put(px, py, py == top - 14 ? rim : body);
                            }
                        }

                        break;
                    case 11:
                        int stack = x + 2 + random.RandiRange(0, Math.Max(0, bw - 8));
                        int stackH = random.RandiRange(14, 24);
                        for (int py = top - stackH; py < top; py++)
                        {
                            Put(stack, py, body);
                            Put(stack + 1, py, body);
                            Put(stack + 2, py, body);
                        }

                        for (int puff = 0; puff < 4; puff++)
                        {
                            int size = 2 + puff;
                            Color smoke = body.Lightened(0.15f).WithAlpha(0.45f - (puff * 0.08f));
                            for (int dy = 0; dy < size; dy++)
                            {
                                for (int dx = 0; dx < size + 1; dx++)
                                {
                                    Put(stack + dx + (puff * 2), top - stackH - 3 - (puff * 5) + dy, smoke);
                                }
                            }
                        }

                        break;
                    default:
                        break;
                }

                if (layer > 0)
                {
                    for (int wy = top + 5; wy < h - 4; wy += 5)
                    {
                        for (int wx = x + 3; wx < x + bw - 3; wx += 4)
                        {
                            if (random.Randf() < 0.3f)
                            {
                                Put(wx, wy, body.Lightened(layer == 2 ? 0.07f : 0.05f));
                                Put(wx + 1, wy, body.Lightened(layer == 2 ? 0.07f : 0.05f));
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
