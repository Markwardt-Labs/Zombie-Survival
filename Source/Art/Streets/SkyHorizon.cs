namespace Markwardt.ZombieSurvival;

/// <summary>Paints the far horizon of a district (hills, far towers, a ridge, a sea line, a sprawl or a citadel hill) and the columns of smoke that climb from far fires, as one layer that tiles across 640 pixels and sits behind every skyline rank.</summary>
internal static class SkyHorizon
{
    private static readonly int width = 640;

    private static readonly int height = 200;

    public static Image Paint(int seed, SkyStyle style, District district)
    {
        byte[] data = new byte[width * height * 4];
        RandomNumberGenerator r = StreetPalette.Random(seed + 8181 + ((int)district * 97));
        Color haze = SkyClouds.BandColor(style, 150);
        Color body = style.Skyline[0].Mixed(haze, 0.28f);
        Color rim = body.Mixed(style.Rim, 0.28f);
        int baseTop = SkyDetail.HorizonTop(district);
        int[] tops = new int[width];
        Array.Fill(tops, height);
        switch (SkyDetail.HorizonOf(district))
        {
            case SkyDetail.Horizon.Hills:
                Ridge(data, tops, r, baseTop, [(2, 9f), (5, 4f), (11, 2f)], body, rim);
                Trees(data, tops, r, body.Darkened(0.08f), 70);
                break;
            case SkyDetail.Horizon.FarCity:
                FarTowers(data, tops, r, baseTop + 14, district == District.Medical ? 20 : 44, body, rim);
                break;
            case SkyDetail.Horizon.Ridge:
                Ridge(data, tops, r, baseTop, [(3, 22f), (7, 11f), (17, 4f)], body, rim, true);
                Mast(data, tops, r, body);
                break;
            case SkyDetail.Horizon.Sprawl:
                Sprawl(data, tops, r, baseTop + 14, body, rim, style);
                break;
            case SkyDetail.Horizon.Sea:
                Sea(data, tops, r, baseTop + 20, body, rim, style);
                break;
            default:
                Ridge(data, tops, r, baseTop + 18, [(2, 7f), (4, 3f)], body, rim);
                Citadel(data, tops, r, body, rim);
                break;
        }

        int columns = SkyDetail.SmokeColumns(district);
        for (int i = 0; i < columns; i++)
        {
            int x = ((i * width / columns) + r.RandiRange(30, (width / columns) - 30)) % width;
            Smoke(data, tops[x], r, x, body, style);
        }

        Landmark(data, tops, StreetPalette.Random(seed + 8282 + ((int)district * 97)), district, body, rim);
        return Image.CreateFromData(width, height, false, Image.Format.Rgba8, data);
    }

    /// <summary>Adds the one far landmark a district can be told by from its street, from a random of its own so nothing painted before it moves: a water tower on the suburban hills (every other district already has a landmark building or a far shape that shows over its skyline).</summary>
    private static void Landmark(byte[] data, int[] tops, RandomNumberGenerator r, District district, Color body, Color rim)
    {
        if (district != District.Suburbs)
        {
            return;
        }

        int x = r.RandiRange(60, width - 60);
        int top = tops[x];
        switch (district)
        {
            case District.Suburbs:
                for (int dx = -6; dx <= 6; dx++)
                {
                    for (int y = top - 23; y < top - 15; y++)
                    {
                        Put(data, x + dx, y, y == top - 23 ? rim : body);
                    }
                }

                for (int dy = 0; dy < 4; dy++)
                {
                    for (int dx = -(6 - (dy * 2)); dx <= 6 - (dy * 2); dx++)
                    {
                        Put(data, x + dx, top - 24 - dy, dy == 3 ? rim : body);
                    }
                }

                foreach (int leg in new[] { -5, -2, 2, 5 })
                {
                    for (int y = top - 15; y < top; y++)
                    {
                        Put(data, x + leg, y, body);
                    }
                }

                for (int i = 0; i < 12; i++)
                {
                    Put(data, x - 5 + i, top - 14 + (i / 2), body);
                    Put(data, x + 5 - i, top - 14 + (i / 2), body);
                }

                break;
        }
    }

    private static void Put(byte[] data, int x, int y, Color color)
    {
        if (y < 0 || y >= height)
        {
            return;
        }

        int i = ((y * width) + (((x % width) + width) % width)) * 4;
        data[i] = (byte)MathF.Round(color.R * 255f);
        data[i + 1] = (byte)MathF.Round(color.G * 255f);
        data[i + 2] = (byte)MathF.Round(color.B * 255f);
        data[i + 3] = (byte)MathF.Round(color.A * 255f);
    }

    private static void Column(byte[] data, int[] tops, int x, int top, Color body, Color rim)
    {
        int wx = ((x % width) + width) % width;
        if (top < tops[wx])
        {
            tops[wx] = top;
        }

        for (int y = top; y < height; y++)
        {
            Put(data, wx, y, y == top ? rim : body);
        }
    }

    private static void Ridge(byte[] data, int[] tops, RandomNumberGenerator r, int baseTop, (int Cycles, float Amplitude)[] waves, Color body, Color rim, bool jagged = false)
    {
        float[] phase = [.. waves.Select(_ => r.Randf() * MathF.Tau)];
        for (int x = 0; x < width; x++)
        {
            float h = 0f;
            for (int i = 0; i < waves.Length; i++)
            {
                float a = (waves[i].Cycles * x / (float)width * MathF.Tau) + phase[i];
                float wave = jagged ? (MathF.Abs(MathF.Asin(MathF.Sin(a))) / (MathF.PI / 2f) * 2f) - 1f : MathF.Sin(a);
                h += wave * waves[i].Amplitude;
            }

            Column(data, tops, x, baseTop + (int)MathF.Round(waves[0].Amplitude - h), body, rim);
        }
    }

    private static void Trees(byte[] data, int[] tops, RandomNumberGenerator r, Color leaf, int count)
    {
        for (int i = 0; i < count; i++)
        {
            int x = r.RandiRange(0, width - 1);
            int top = tops[x];
            int h = r.RandiRange(3, 6);
            for (int dy = 0; dy < h; dy++)
            {
                int half = (dy + 1) / 2;
                for (int dx = -half; dx <= half; dx++)
                {
                    Put(data, x + dx, top - h + dy + 1, leaf);
                }
            }
        }
    }

    private static void FarTowers(byte[] data, int[] tops, RandomNumberGenerator r, int baseTop, int maxRise, Color body, Color rim)
    {
        for (int x = 0; x < width;)
        {
            int w = r.RandiRange(4, 9);
            int top = baseTop - r.RandiRange(8, maxRise);
            for (int dx = 0; dx < w; dx++)
            {
                Column(data, tops, x + dx, top + (r.Randf() < 0.1f ? 1 : 0), body, rim);
            }

            if (r.Randf() < 0.25f)
            {
                for (int y = top - r.RandiRange(4, 9); y < top; y++)
                {
                    Put(data, x + (w / 2), y, body);
                    tops[((x + (w / 2)) % width + width) % width] = Math.Min(tops[((x + (w / 2)) % width + width) % width], y);
                }
            }

            x += w + r.RandiRange(-1, 2);
        }

        for (int x = 0; x < width; x++)
        {
            if (tops[x] == height)
            {
                Column(data, tops, x, baseTop, body, rim);
            }
        }
    }

    private static void Mast(byte[] data, int[] tops, RandomNumberGenerator r, Color body)
    {
        int x = r.RandiRange(40, width - 40);
        int top = tops[x];
        for (int y = top - 20; y < top; y++)
        {
            Put(data, x, y, body);
        }

        Put(data, x, top - 21, StreetPalette.Hex(0xd04040));
        for (int dx = -3; dx <= 3; dx++)
        {
            Put(data, x + dx, top - 14, body);
        }
    }

    private static void Sprawl(byte[] data, int[] tops, RandomNumberGenerator r, int baseTop, Color body, Color rim, SkyStyle style)
    {
        for (int x = 0; x < width;)
        {
            int w = r.RandiRange(6, 16);
            int top = baseTop - r.RandiRange(2, 12);
            bool saw = r.Randf() < 0.3f;
            for (int dx = 0; dx < w; dx++)
            {
                Column(data, tops, x + dx, top + (saw ? (dx % 5) / 2 : 0), body, rim);
            }

            if (r.Randf() < 0.35f)
            {
                int sx = x + r.RandiRange(1, Math.Max(2, w - 2));
                int sh = r.RandiRange(12, 26);
                for (int y = top - sh; y < top; y++)
                {
                    Put(data, sx, y, y < top - sh + 2 ? rim : body);
                    Put(data, sx + 1, y, body);
                }

                tops[((sx % width) + width) % width] = Math.Min(tops[((sx % width) + width) % width], top - sh);
                Color lamp = StreetPalette.Hex(0xe04a38);
                if (style.Stars > 40)
                {
                    Put(data, sx, top - sh - 1, lamp);
                }
            }

            x += w;
        }
    }

    private static void Sea(byte[] data, int[] tops, RandomNumberGenerator r, int line, Color body, Color rim, SkyStyle style)
    {
        for (int x = 0; x < width; x++)
        {
            Column(data, tops, x, line, body.Mixed(style.Rim, 0.12f), rim);
            Put(data, x, line + 3, ((x / 3) + (x / 7)) % 3 == 0 ? rim.WithAlpha(0.7f) : body);
        }

        int island = r.RandiRange(80, 260);
        for (int dx = -26; dx <= 26; dx++)
        {
            int rise = (int)MathF.Round(MathF.Sqrt(Math.Max(0f, 1f - ((dx / 26f) * (dx / 26f)))) * 9f);
            for (int y = line - rise; y <= line; y++)
            {
                Put(data, island + dx, y, y == line - rise ? rim : body);
            }

            tops[(((island + dx) % width) + width) % width] = Math.Min(tops[(((island + dx) % width) + width) % width], line - rise);
        }

        int light = r.RandiRange(330, 560);
        for (int y = line - 22; y < line; y++)
        {
            Put(data, light, y, y < line - 17 ? rim.Lightened(0.35f) : body);
            Put(data, light + 1, y, body);
        }

        Put(data, light, line - 23, StreetPalette.Hex(style.Stars > 40 ? 0xfff0a0 : 0xe8e0d0));
        for (int i = 0; i < 5; i++)
        {
            int x = r.RandiRange(0, width - 1);
            int h = r.RandiRange(5, 9);
            for (int y = 0; y < h; y++)
            {
                for (int dx = 0; dx <= (h - y) / 3; dx++)
                {
                    Put(data, x + dx, line - h + y, rim.Lightened(0.15f));
                }

                Put(data, x - 1, line - h + y, body);
            }

            Put(data, x, line + 1, body);
        }
    }

    private static void Citadel(byte[] data, int[] tops, RandomNumberGenerator r, Color body, Color rim)
    {
        int[] centers = [r.RandiRange(60, 200), r.RandiRange(340, 560)];
        for (int c = 0; c < centers.Length; c++)
        {
            int cx = centers[c];
            int baseY = tops[cx];
            int wallW = r.RandiRange(34, 56);
            for (int x = cx - (wallW / 2); x < cx + (wallW / 2); x++)
            {
                int top = baseY - 9 - (((x - cx) & 3) < 2 ? 0 : 2);
                Column(data, tops, x, top, body, rim);
            }

            int towers = r.RandiRange(2, 3);
            for (int t = 0; t < towers; t++)
            {
                int tx = cx - (wallW / 2) + 4 + (t * (wallW - 8) / Math.Max(1, towers - 1));
                int th = r.RandiRange(18, 28);
                for (int dx = -2; dx <= 2; dx++)
                {
                    Column(data, tops, tx + dx, baseY - th, body, rim);
                }

                for (int s = 0; s < 6; s++)
                {
                    int half = 3 - (s / 2);
                    for (int dx = -half; dx <= half; dx++)
                    {
                        Put(data, tx + dx, baseY - th - 1 - s, body);
                    }
                }

                tops[((tx % width) + width) % width] = Math.Min(tops[((tx % width) + width) % width], baseY - th - 7);
            }

            if (c == 1)
            {
                int sx = cx + (wallW / 2) + 6;
                for (int y = baseY - 40; y < baseY; y++)
                {
                    int half = Math.Max(0, (y - (baseY - 40)) / 14);
                    for (int dx = -half; dx <= half; dx++)
                    {
                        Put(data, sx + dx, y, body);
                    }
                }

                tops[((sx % width) + width) % width] = Math.Min(tops[((sx % width) + width) % width], baseY - 40);
            }
        }
    }

    /// <summary>A column of smoke from a far fire: it leans with the wind, widens and thins as it rises and glows orange at its foot after dusk.</summary>
    private static void Smoke(byte[] data, int baseY, RandomNumberGenerator r, int x, Color body, SkyStyle style)
    {
        int rise = r.RandiRange(60, 95);
        float lean = r.RandfRange(0.15f, 0.45f) * (r.Randf() < 0.5f ? -1f : 1f);
        float phase = r.Randf() * MathF.Tau;
        Color smoke = body.Darkened(0.22f).Mixed(new Color(0.22f, 0.2f, 0.2f), 0.4f);
        bool dark = style.Stars > 0;
        for (int row = 0; row < rise; row++)
        {
            float t = row / (float)rise;
            float half = 2f + (t * 11f);
            float cx = x + (lean * row) + (MathF.Sin((t * 6f) + phase) * 2.2f * t);
            float alpha = 0.8f * MathF.Pow(1f - t, 0.9f);
            int y = baseY - row - 1;
            for (int dx = -(int)MathF.Ceiling(half); dx <= (int)MathF.Ceiling(half); dx++)
            {
                float d = Math.Abs(dx) / half;
                if (d > 1f || r.Randf() > 0.55f + ((1f - d) * 0.45f))
                {
                    continue;
                }

                Put(data, (int)MathF.Round(cx) + dx, y, smoke.WithAlpha(alpha * (1f - (d * 0.5f))));
            }
        }

        Color ember = StreetPalette.Hex(0xff8430);
        for (int dx = -2; dx <= 2; dx++)
        {
            Put(data, x + dx, baseY - 1, ember.WithAlpha(dark ? 0.9f : 0.55f));
        }

        Put(data, x, baseY - 2, StreetPalette.Hex(0xffd070).WithAlpha(dark ? 1f : 0.7f));
        Put(data, x - 1, baseY - 2, ember.WithAlpha(dark ? 0.8f : 0.4f));
        Put(data, x + 1, baseY - 2, ember.WithAlpha(dark ? 0.8f : 0.4f));
    }
}
