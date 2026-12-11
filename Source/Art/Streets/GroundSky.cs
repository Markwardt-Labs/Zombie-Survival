namespace Markwardt.ZombieSurvival;

/// <summary>The dusk sky backdrop with its distant skyline.</summary>
internal static class GroundSky
{
    private static readonly int[] bayer = [0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5];

    /// <summary>Paints the sky of one time of day as separate layers, so each can scroll at its own speed: the backdrop with stars, sun and moon, the clouds and three ranks of distant skyline. The clouds and skyline tile horizontally.</summary>
    public static SkyPaint Layers(int seed, SkyPhase phase)
    {
        SkyStyle style = SkyStyle.For(phase);
        int w = 640;
        int h = 200;
        byte[] data = BackdropData(seed, style);
        Image backdrop = Image.CreateFromData(w, h, false, Image.Format.Rgba8, data);
        byte[] cloudData = new byte[w * h * 4];
        RandomNumberGenerator random = StreetPalette.Random(seed + 5050);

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
        Skyline(skyline, w, h, StreetPalette.Random(seed + 7070), style, District.Downtown);
        return new SkyPaint(
            backdrop,
            Image.CreateFromData(w, h, false, Image.Format.Rgba8, cloudData),
            skyline.Select(layer => Image.CreateFromData(w, h, false, Image.Format.Rgba8, layer)).ToArray());
    }

    /// <summary>Paints the backdrop of a sky for a style: the gradient (smooth for dawn and dusk), stars, moon and sun, as 640 x 200 RGBA bytes.</summary>
    private static byte[] BackdropData(int seed, SkyStyle style)
    {
        RandomNumberGenerator random = StreetPalette.Random(seed + 909);
        int w = 640;
        int h = 200;
        byte[] data = new byte[w * h * 4];
        Color[] bands = style.Bands;
        int[] ends = [20, 42, 64, 84, 102, 118, 132, 144, 156, 200];
        for (int y = 0; style.Smooth && y < h; y++)
        {
            Color row = SmoothBand(bands, ends, y);
            for (int x = 0; x < w; x++)
            {
                // A touch of ordered noise under one level of 8 bits keeps the long ramp free of steps.
                float noise = (((bayer[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f) - 0.5f) / 255f;
                Set(data, w, x, y, new Color(Math.Clamp(row.R + noise, 0f, 1f), Math.Clamp(row.G + noise, 0f, 1f), Math.Clamp(row.B + noise, 0f, 1f)));
            }
        }

        for (int y = 0; !style.Smooth && y < h; y++)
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
                    if (((bayer[((y & 3) * 4) + (x & 3)] + 0.5f) / 16f) < t)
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

        // The moon is not painted here: it is a sprite of the sky view, so its phase follows the day.
        if (style.SunY > 0)
        {
            Sun(data, w, style.SunX, style.SunY, style.SunColor);
        }

        return data;
    }

    /// <summary>Returns the color of a sky gradient at a row by blending linearly between the centres of the bands, so the ramp has no steps.</summary>
    internal static Color SmoothBand(Color[] bands, int[] ends, int y)
    {
        float[] centers = new float[bands.Length];
        int start = 0;
        for (int i = 0; i < bands.Length; i++)
        {
            centers[i] = (start + ends[i]) / 2f;
            start = ends[i];
        }

        if (y <= centers[0])
        {
            return bands[0];
        }

        for (int i = 1; i < bands.Length; i++)
        {
            if (y <= centers[i])
            {
                float t = (y - centers[i - 1]) / (centers[i] - centers[i - 1]);
                t = t * t * (3f - (2f * t));
                return bands[i - 1].Lerp(bands[i], t);
            }
        }

        return bands[^1];
    }

    /// <summary>Returns the moon phase of a night sky from its seed, from a hash so no random draw moves: 0 full, 1 and 7 gibbous, 2 and 6 half, 3 and 5 crescent, (4 is not used). Phases 1 to 3 are waxing (lit on the right).</summary>
    internal static int MoonPhase(int seed)
        => (int)(((uint)seed * 2654435761u) >> 29) switch { 0 or 1 => 0, 2 => 1, 3 => 2, 4 => 3, 5 => 5, 6 => 6, _ => 7 };

    /// <summary>Returns the moon phase of a day number, purely visual: a month of 30 days walks through new, waxing crescent, half, gibbous, full, waning gibbous, half and crescent, in the numbering of <see cref="MoonLit"/>. The first day of a game is a half moon.</summary>
    internal static int MoonPhaseOfDay(int day)
        => moonCycle[((((day + 10) % 30) + 30) % 30) * 8 / 30];

    private static readonly int[] moonCycle = [4, 3, 2, 1, 0, 7, 6, 5];

    /// <summary>The width and height of a moon picture: the disc with its glow.</summary>
    internal static readonly int MoonSize = 69;

    /// <summary>Paints the moon of a phase with its glow on a transparent square, so the sky view can place it over the night sky.</summary>
    internal static Image MoonImage(int phase)
    {
        byte[] data = new byte[MoonSize * MoonSize * 4];
        Color halo = StreetPalette.Hex(0xc8b8e0);
        for (int i = 0; i < data.Length; i += 4)
        {
            data[i] = (byte)MathF.Round(halo.R * 255f);
            data[i + 1] = (byte)MathF.Round(halo.G * 255f);
            data[i + 2] = (byte)MathF.Round(halo.B * 255f);
        }

        Moon(data, MoonSize, MoonSize / 2, MoonSize / 2, phase);
        return Image.CreateFromData(MoonSize, MoonSize, false, Image.Format.Rgba8, data);
    }

    private static bool MoonLit(int phase, int dx, int dy)
    {
        if (phase == 0)
        {
            return true;
        }

        float t = phase switch { 1 or 7 => 0.55f, 2 or 6 => 0f, 3 or 5 => -0.6f, _ => -1f };
        float edge = MathF.Sqrt(MathF.Max(0f, (12.5f * 12.5f) - (dy * dy)));
        float side = phase < 4 ? 1f : -1f;
        return side * dx >= -t * edge;
    }

    private static void Moon(byte[] data, int w, int mx, int my, int phase = 0)
    {
        Glow(data, w, mx, my, 13f, 34f, StreetPalette.Hex(0xc8b8e0), phase == 0 ? 0.2f : phase is 1 or 7 ? 0.16f : 0.1f);
        for (int y = my - 14; y <= my + 14; y++)
        {
            for (int x = mx - 14; x <= mx + 14; x++)
            {
                float d = MathF.Sqrt(((x - mx) * (x - mx)) + ((y - my) * (y - my)));
                if (d > 12.5f)
                {
                    continue;
                }

                if (!MoonLit(phase, x - mx, y - my))
                {
                    // The dark part of the disc shows as a faint earthshine ring only.
                    if (d > 11.2f)
                    {
                        Set(data, w, x, y, StreetPalette.Hex(0x1c2038));
                    }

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
                    if ((x * x) + (y * y) <= craters[i, 2] * craters[i, 2] && MoonLit(phase, craters[i, 0] + x, craters[i, 1] + y))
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

    /// <summary>Paints only the three skyline ranks of a district for a time of day, with the same layout of images as <see cref="Layers"/>; the districts after Downtown have their own shapes (low houses, hospital blocks, hangars, stacks, cranes and masts, spires).</summary>
    public static Image[] SkylineLayers(int seed, SkyPhase phase, District district)
    {
        int w = 640;
        int h = 200;
        byte[][] skyline = [new byte[w * h * 4], new byte[w * h * 4], new byte[w * h * 4]];
        Skyline(skyline, w, h, StreetPalette.Random(seed + 7070 + (int)district), SkyStyle.For(phase, district), district);
        return [.. skyline.Select(layer => Image.CreateFromData(w, h, false, Image.Format.Rgba8, layer))];
    }

    /// <summary>Paints the backdrop of a district for a time of day when the district has its own: dawn and dusk take the palette of the district (<see cref="SkyPalettes"/>), so the result has one image, and the other times of day share the common backdrop and give none.</summary>
    public static Image[] DistrictBackdrop(int seed, SkyPhase phase, District district)
        => phase is SkyPhase.Dawn or SkyPhase.Dusk ? [Image.CreateFromData(640, 200, false, Image.Format.Rgba8, BackdropData(seed, SkyStyle.For(phase, district)))] : [];

    /// <summary>Paints everything a district adds to the shared sky for a time of day: the three skyline ranks, then the far horizon with its smoke and the cloud layer with the clouds of the district.</summary>
    public static Image[] DistrictSky(int seed, SkyPhase phase, District district)
    {
        SkyStyle style = SkyStyle.For(phase, district);
        return [.. SkylineLayers(seed, phase, district), SkyHorizon.Paint(seed, style, district), SkyClouds.Paint(seed, style, district)];
    }

    private static readonly float[][] styleWeights =
    [
        // 0 plain, 1 step, 2 slope, 3 ragged, 4 antenna, 5 vent, 6 mast, 7 dome, 8 crane, 9 tank, 10 setback, 11 stack, 12 gable, 13 spire, 14 ship masts, 15 hangar, 16 hospital cross, 17 tall stack, 18 gutted tower, 19 gas holder, 20 clock tower, 21 cooling tower, 22 pylon, 23 stepped crown, 24 hoarding
        [1f, 1f, 2f, 0.5f, 0.4f, 0, 0, 0, 0, 0.6f, 0, 0, 6f, 1.2f, 0, 0, 0, 0, 0, 0, 0.5f, 0, 0.5f, 0, 0],
        [2f, 1.5f, 0.8f, 1f, 1f, 1f, 0.5f, 0.3f, 0.5f, 1.5f, 1f, 0.4f, 0.6f, 0.2f, 0, 0, 0, 0, 0.7f, 0.4f, 0.4f, 0, 0, 0.4f, 1f],
        [2f, 1.5f, 0.8f, 0.5f, 1.5f, 1f, 0.8f, 0, 0.5f, 0.6f, 2f, 0, 0, 0.4f, 0, 0, 0, 0, 1.2f, 0, 0, 0, 0, 1.6f, 0.7f],
        [2f, 1f, 0, 0, 0.3f, 1f, 0, 0.4f, 0, 0.5f, 1.5f, 0, 0, 0, 0, 0, 2.5f, 0],
        [1.5f, 1f, 0, 0, 1.5f, 1.5f, 1f, 0, 0, 2f, 0, 0, 0, 0, 0, 3f, 0, 0, 0.6f, 0, 0, 0, 0.8f, 0, 0],
        [1f, 0, 0, 1.5f, 0, 1f, 0, 0, 1.5f, 0.6f, 0, 2.5f, 0, 0, 0, 0, 0, 2.5f, 0, 1.4f, 0, 1.2f, 0.8f, 0, 0],
        [1f, 0, 0, 0, 0, 0.5f, 0, 0, 3f, 1f, 0, 0.6f, 0, 0, 3f, 0, 0, 0, 0, 0.7f, 0, 0, 0, 0, 0.3f],
        [0.6f, 0, 1.5f, 1f, 0.3f, 0, 0, 2f, 0, 0, 1f, 0, 2f, 3f, 0, 0, 0, 0, 0.4f, 0, 1.5f, 0, 0, 0, 0],
    ];

    private static readonly float[] heightScale = [0.8f, 1f, 1f, 0.95f, 0.82f, 0.95f, 0.9f, 0.9f];

    private static int PickStyle(RandomNumberGenerator random, District district)
    {
        float[] weights = styleWeights[(int)district];
        float roll = random.Randf() * weights.Sum();
        for (int i = 0; i < weights.Length; i++)
        {
            roll -= weights[i];
            if (roll < 0f)
            {
                return i;
            }
        }

        return 0;
    }

    private static void Skyline(byte[][] layers, int w, int h, RandomNumberGenerator random, SkyStyle sky, District district)
    {
        Color[] bodies = sky.Skyline;
        float scale = heightScale[(int)district];
        int[] minHeight = [.. new[] { 135, 118, 104 }.Select(v => (int)(v * scale))];
        int[] maxHeight = [.. new[] { 185, 160, 138 }.Select(v => (int)(v * scale))];
        for (int layer = 0; layer < 3; layer++)
        {
            byte[] data = layers[layer];
            Color body = bodies[layer];
            Color rim = body.Mixed(sky.Rim, 0.35f);
            void Put(int px, int py, Color color)
                => Set(data, w, ((px % w) + w) % w, py, color);

            // Long swells of height with whole cycles across the strip, so the roofs gather into hills and hollows and still tile.
            float swellA = random.Randf() * MathF.Tau;
            float swellB = random.Randf() * MathF.Tau;
            int x = -random.RandiRange(0, 14);
            while (x < w)
            {
                int bw = random.RandiRange(12, 34);
                int bh = random.RandiRange(minHeight[layer], maxHeight[layer]);
                float at = (x + (bw / 2f)) / w * MathF.Tau;
                bh += (int)(((MathF.Sin((at * 2f) + swellA) * 10f) + (MathF.Sin((at * 5f) + swellB) * 7f)) * scale);
                int top = h - bh;
                int style = PickStyle(random, district);
                if (style is 15 or 14)
                {
                    bw = random.RandiRange(40, 64);
                    bh = (int)(random.RandiRange(minHeight[layer], maxHeight[layer]) * 0.5f);
                    top = h - bh;
                }

                if (style == 12)
                {
                    bw = random.RandiRange(18, 34);
                }

                if (style is 19 or 21)
                {
                    bw = random.RandiRange(30, 44);
                    bh = (int)(bh * (style == 19 ? 0.82f : 0.92f));
                    top = h - bh;
                }
                else if (style == 22)
                {
                    bh = (int)(bh * 0.55f);
                    top = h - bh;
                }

                // A round shell and its frame stand on their own, with no block under them.
                if (style is 19 or 21)
                {
                    SkyShapes.Industry(Put, random, style == 21, x, top, bw, h, body, rim);
                    x += bw + random.RandiRange(-2, 3);
                    continue;
                }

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
                    else if (style == 12)
                    {
                        localTop += Math.Abs((px - x) - (bw / 2)) * 2 / 3;
                    }
                    else if (style == 15)
                    {
                        float f = ((px - x) - (bw / 2f)) / (bw / 2f);
                        localTop += (int)((1f - MathF.Sqrt(Math.Max(0f, 1f - (f * f)))) * 12f);
                    }
                    else if (style == 14)
                    {
                        localTop += px - x < 4 || px - x > bw - 5 ? 4 : 8;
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
                    case 13:
                        int tip = top - random.RandiRange(18, 30);
                        for (int py = tip; py < top; py++)
                        {
                            // A needle at the tip that widens down to the roof.
                            int taper = (py - tip) / 6;
                            for (int px = mid - taper; px <= mid + taper; px++)
                            {
                                Put(px, py, body);
                            }
                        }

                        break;
                    case 14:
                        for (int m = 0; m < 2; m++)
                        {
                            int mx = x + (bw * (m + 1) / 3);
                            int mh = random.RandiRange(22, 34);
                            for (int py = top + 4 - mh; py < top + 4; py++)
                            {
                                Put(mx, py, body);
                            }

                            for (int px = mx - 5; px <= mx + 5; px++)
                            {
                                Put(px, top + 4 - mh + 5, body);
                                Put(px, top + 4 - mh + 12, body);
                            }
                        }

                        break;
                    case 16:
                        // The farthest rank gets no sign, whose cross would be lost in the haze and leave a blank box over the roof. The nearer signs stand on a short wide foot, since a thin mast disappears and they would float.
                        if (layer == 0)
                        {
                            break;
                        }

                        for (int py = top - 2; py < top; py++)
                        {
                            for (int px = mid - 2; px <= mid + 2; px++)
                            {
                                Put(px, py, body);
                            }
                        }

                        for (int py = top - 10; py < top - 2; py++)
                        {
                            for (int px = mid - 4; px <= mid + 4; px++)
                            {
                                Put(px, py, body.Lightened(0.12f));
                            }
                        }

                        // The cross fades into the haze with its rank, or the farthest ones stand out as markers floating in the sky.
                        float clear = layer == 1 ? 0.3f : 0.55f;
                        Color red = body.Lightened(0.12f).Lerp(StreetPalette.Hex(0xd04040), clear);
                        for (int py = top - 9; py < top - 3; py++)
                        {
                            Put(mid, py, red);
                        }

                        Put(mid - 2, top - 6, red);
                        Put(mid - 1, top - 6, red);
                        Put(mid + 1, top - 6, red);
                        Put(mid + 2, top - 6, red);
                        break;
                    case 17:
                        int tall = x + 3 + random.RandiRange(0, Math.Max(0, bw - 9));
                        int tallH = random.RandiRange(34, 56);
                        for (int py = top - tallH; py < top; py++)
                        {
                            for (int px = tall; px < tall + 3; px++)
                            {
                                Put(px, py, py % 9 < 2 ? rim : body);
                            }
                        }

                        for (int puff = 0; puff < 5; puff++)
                        {
                            Color smoke = body.Lightened(0.15f).WithAlpha(0.45f - (puff * 0.07f));
                            for (int dy = 0; dy < 2 + puff; dy++)
                            {
                                for (int dx = 0; dx < 3 + puff; dx++)
                                {
                                    Put(tall + dx + (puff * 3), top - tallH - 3 - (puff * 5) + dy, smoke);
                                }
                            }
                        }

                        break;
                    case 18:
                        SkyShapes.Gutted(Put, random, x, top, bw, body, rim);
                        break;
                    case 20:
                        SkyShapes.ClockTower(Put, x, top, bw, body, rim, layer > 0);
                        break;
                    case 22:
                        SkyShapes.Pylon(Put, random, mid, top, body);
                        break;
                    case 23:
                        SkyShapes.Crown(Put, x, top, bw, body, rim);
                        break;
                    case 24:
                        SkyShapes.Hoarding(Put, x, top, bw, body, rim);
                        break;
                    default:
                        break;
                }

                if (layer > 0)
                {
                    // A gutted tower is dark above the break, so its windows start below it.
                    for (int wy = top + (style == 18 ? 18 : 5); wy < h - 4; wy += 5)
                    {
                        for (int wx = x + 3; wx < x + bw - 3; wx += 4)
                        {
                            if (random.Randf() < 0.3f)
                            {
                                Color pane = body.Lightened(layer == 2 ? 0.07f : 0.05f);
                                int hash = (((wx * 73856093) ^ (wy * 19349663) ^ (layer * 83492791)) & 0x7fffffff) % 100;
                                if (sky.Moon && hash < 35)
                                {
                                    pane = hash < 25 ? StreetPalette.Hex(0xd8b060) : StreetPalette.Hex(0x9ab4d8);
                                }

                                Put(wx, wy, pane);
                                Put(wx + 1, wy, pane);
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
