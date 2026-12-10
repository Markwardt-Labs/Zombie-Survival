namespace Markwardt.ZombieSurvival;

/// <summary>Paints the cloud layer of a district: its own mix of streaks, heaps, wisps, banks and storm towers over the colors of the sky behind them, tiling across 640 pixels.</summary>
internal static partial class SkyClouds
{
    private static readonly int width = 640;

    private static readonly int height = 200;

    private static readonly int[] bandEnds = [20, 42, 64, 84, 102, 118, 132, 144, 156, 200];

    /// <summary>Returns the color of the sky gradient at a row.</summary>
    public static Color BandColor(SkyStyle style, int y)
    {
        int band = 0;
        while (band < bandEnds.Length - 1 && y >= bandEnds[band])
        {
            band++;
        }

        return style.Bands[band];
    }

    public static Image Paint(int seed, SkyStyle style, District district)
    {
        byte[] data = new byte[width * height * 4];
        RandomNumberGenerator r = StreetPalette.Random(seed + 5050 + ((int)district * 131));
        float[] weights = SkyDetail.CloudWeights(district);
        float smog = SkyDetail.Smog(district);
        int count = style.Clouds + (district is District.Industrial or District.Waterfront ? 2 : 0);
        for (int i = 0; i < count; i++)
        {
            float roll = r.Randf() * weights.Sum();
            int form = 0;
            for (; form < weights.Length - 1; form++)
            {
                roll -= weights[form];
                if (roll < 0f)
                {
                    break;
                }
            }

            int cy = r.RandiRange(16, 110);
            int cx = r.RandiRange(0, width - 1);
            switch ((SkyDetail.CloudForm)form)
            {
                case SkyDetail.CloudForm.Cumulus:
                    Cumulus(data, r, style, cx, Math.Clamp(cy + 24, 40, 120), smog);
                    break;
                case SkyDetail.CloudForm.Cirrus:
                    Cirrus(data, r, style, cx, Math.Min(cy, 70));
                    break;
                case SkyDetail.CloudForm.Stratus:
                    Stratus(data, r, style, cx, Math.Clamp(cy + 30, 70, 128), smog);
                    break;
                case SkyDetail.CloudForm.Anvil:
                    Anvil(data, r, style, cx, Math.Clamp(cy + 40, 90, 130), smog);
                    break;
                default:
                    Streak(data, r, style, cx, cy, smog);
                    break;
            }
        }

        PaintNinth(data, seed, style, district, smog);
        if (style.CloudAlpha < 1f)
        {
            for (int i = 3; i < data.Length; i += 4)
            {
                data[i] = (byte)MathF.Round(data[i] * style.CloudAlpha);
            }
        }

        return Image.CreateFromData(width, height, false, Image.Format.Rgba8, data);
    }

    private static Color Lit(SkyStyle style, int y, float light, float smog)
    {
        Color below = BandColor(style, y);
        float warm = Math.Clamp((y - 50) / 80f, 0f, 1f);
        Color col = below.Mixed(style.CloudShade, Math.Clamp(style.CloudShadeAmount - (warm * 0.1f) + smog, 0f, 0.9f));
        return light <= 0f ? col : col.Mixed(style.CloudLight, Math.Clamp(light * (style.CloudLightAmount + (warm * 0.2f)) * (1f - (smog * 1.5f)), 0f, 1f));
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

    private static void Streak(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int cy, float smog)
    {
        int length = r.RandiRange(70, 190);
        int thick = r.RandiRange(5, 8);
        for (int row = 0; row < thick; row++)
        {
            float f = 1f - (Math.Abs(row - ((thick - 1) / 2f)) / thick);
            int rowLength = (int)(length * f);
            int offset = r.RandiRange(-6, 6);
            for (int x = 0; x < rowLength; x++)
            {
                float edge = Math.Min(x, rowLength - 1 - x);
                if (edge < 5f && r.Randf() > (edge + 1f) / 6f)
                {
                    continue;
                }

                Put(data, cx - (rowLength / 2) + x + offset, cy + row, Lit(style, cy + row, row == thick - 1 ? 0.55f : row >= thick / 2 ? 0.25f : 0f, smog));
            }
        }
    }

    private static void Cumulus(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int puffs = r.RandiRange(3, 6);
        int span = puffs * r.RandiRange(9, 13);
        List<(int X, int Y, int R)> circles = [];
        for (int i = 0; i < puffs; i++)
        {
            float t = puffs == 1 ? 0.5f : i / (puffs - 1f);
            int radius = (int)(5 + (MathF.Sin(t * MathF.PI) * r.RandiRange(5, 8)));
            circles.Add((cx - (span / 2) + (int)(t * span), baseY - radius + 2 - r.RandiRange(0, 2), radius));
        }

        int top = circles.Min(c => c.Y - c.R);
        for (int y = top; y <= baseY; y++)
        {
            for (int x = cx - (span / 2) - 12; x <= cx + (span / 2) + 12; x++)
            {
                bool inside = false;
                float light = 0f;
                foreach ((int px, int py, int pr) in circles)
                {
                    float dx = x - px;
                    float dy = y - py;
                    if ((dx * dx) + (dy * dy) <= pr * pr)
                    {
                        inside = true;
                        light = Math.Max(light, (-dy / pr * 0.7f) + (-dx / pr * 0.3f));
                    }
                }

                if (inside)
                {
                    float shade = y > baseY - 3 ? -1f : light;
                    Put(data, x, y, Lit(style, y, Math.Clamp(shade + 0.35f, 0f, 1f), smog));
                }
            }
        }
    }

    private static void Cirrus(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int cy)
    {
        int wisps = r.RandiRange(2, 4);
        for (int w = 0; w < wisps; w++)
        {
            int length = r.RandiRange(40, 110);
            float bend = r.RandfRange(-0.12f, 0.12f);
            int y0 = cy + (w * r.RandiRange(3, 6));
            int x0 = cx + r.RandiRange(-30, 30);
            for (int x = 0; x < length; x++)
            {
                float t = x / (float)length;
                float fade = MathF.Sin(t * MathF.PI);
                if (r.Randf() > 0.35f + (fade * 0.6f))
                {
                    continue;
                }

                int y = y0 + (int)MathF.Round(bend * (x - (length / 2f)) + (MathF.Sin(x * 0.18f) * 0.8f));
                Color below = BandColor(style, y);
                Put(data, x0 + x, y, below.Mixed(style.CloudLight, 0.18f + (style.CloudLightAmount * 0.25f)));
            }
        }
    }

    private static void Stratus(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int length = r.RandiRange(120, 230);
        int thick = r.RandiRange(7, 12);
        int[] tops = new int[length];
        float phase = r.Randf() * 6f;
        for (int x = 0; x < length; x++)
        {
            tops[x] = (int)MathF.Round((MathF.Sin((x * 0.09f) + phase) * 1.6f) + (MathF.Sin((x * 0.31f) + phase) * 0.9f) + r.RandfRange(-0.4f, 0.4f));
        }

        for (int x = 0; x < length; x++)
        {
            float edge = Math.Min(x, length - 1 - x);
            int h = (int)(thick * Math.Min(1f, (edge + 2f) / 22f));
            for (int row = 0; row < h; row++)
            {
                int y = baseY - h + row + tops[x];
                Put(data, cx - (length / 2) + x, y, Lit(style, y, row <= 1 ? 0.8f : 0f, smog + 0.05f));
            }
        }
    }

    private static void Anvil(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int towerH = r.RandiRange(46, 70);
        int baseW = r.RandiRange(18, 26);
        int anvilW = baseW + r.RandiRange(26, 40);
        for (int row = 0; row < towerH; row++)
        {
            float t = row / (float)towerH;
            int w = (int)(baseW * (0.55f + (MathF.Sin(t * 5f) * 0.06f) + ((1f - t) * 0.25f)));
            if (t < 0.18f)
            {
                w = (int)MathF.Max(w, anvilW * (1f - (t / 0.18f * 0.55f)));
            }

            int y = baseY - towerH + row;
            for (int x = -w / 2; x <= w / 2; x++)
            {
                float lit = t < 0.2f ? 0.8f - (t * 2f) : (x < -w / 4 ? 0.35f : 0f);
                if (r.Randf() < 0.04f)
                {
                    continue;
                }

                Put(data, cx + x, y, Lit(style, y, lit, smog + 0.15f));
            }
        }
    }
}
