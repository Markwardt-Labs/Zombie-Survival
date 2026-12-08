namespace Markwardt.ZombieSurvival;

internal static partial class SkyClouds
{
    /// <summary>The cloud forms of round eight, painted over the older ones from a stream of their own so the older clouds stay where they were.</summary>
    public enum NinthForm
    {
        /// <summary>A smooth almond shaped lens.</summary>
        Lenticular,

        /// <summary>Rows of small puffs, a mackerel sky.</summary>
        Mackerel,

        /// <summary>A thin straight trail with a fading tail.</summary>
        Contrail,

        /// <summary>Lumpy pouches hanging under a dark bank.</summary>
        Pouch,

        /// <summary>A dark column of smoke that leans away in the wind.</summary>
        LeaningPlume,

        /// <summary>A low wide soft bank of fog.</summary>
        FogBank,
    }

    private static readonly float[][] ninthWeights =
    [
        // Lenticular, Mackerel, Contrail, Pouch, LeaningPlume, FogBank
        [0.5f, 1f, 0.3f, 0f, 0f, 0.5f],
        [0.3f, 0.5f, 1.5f, 0f, 0.3f, 0f],
        [0.3f, 0.5f, 2f, 0f, 0.5f, 0f],
        [0.5f, 1f, 1f, 0f, 0f, 0.3f],
        [1f, 0.5f, 1.5f, 0.3f, 0f, 0.3f],
        [0f, 0.3f, 0.3f, 0.5f, 3f, 0.5f],
        [0.5f, 1f, 0.3f, 0.3f, 0f, 2f],
        [0.5f, 1.5f, 0f, 0.5f, 0.3f, 1f],
    ];

    /// <summary>Returns the weights of the round eight forms of a district, in the order of <see cref="NinthForm"/>.</summary>
    public static float[] NinthWeights(District district)
        => ninthWeights[(int)district];

    private static void PaintNinth(byte[] data, int seed, SkyStyle style, District district, float smog)
    {
        RandomNumberGenerator r = StreetPalette.Random(seed + 7070 + ((int)district * 97));
        float[] weights = NinthWeights(district);
        int count = r.RandiRange(2, 3);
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

            int cx = r.RandiRange(0, width - 1);
            switch ((NinthForm)form)
            {
                case NinthForm.Lenticular:
                    Lens(data, r, style, cx, r.RandiRange(34, 80), smog);
                    break;
                case NinthForm.Mackerel:
                    Mackerel(data, r, style, cx, r.RandiRange(18, 56), smog);
                    break;
                case NinthForm.Contrail:
                    Contrail(data, r, style, cx, r.RandiRange(14, 60));
                    break;
                case NinthForm.Pouch:
                    Pouches(data, r, style, cx, r.RandiRange(60, 96), smog);
                    break;
                case NinthForm.LeaningPlume:
                    Plume(data, r, style, cx, r.RandiRange(96, 130), smog);
                    break;
                default:
                    Fog(data, r, style, cx, r.RandiRange(120, 148), smog);
                    break;
            }
        }
    }

    private static void Lens(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int cy, float smog)
    {
        int length = r.RandiRange(46, 84);
        int half = r.RandiRange(4, 7);
        for (int x = -length / 2; x <= length / 2; x++)
        {
            float t = 1f - Math.Abs(x) / (length / 2f);
            int h = (int)MathF.Round(half * MathF.Sqrt(t));
            for (int row = -h; row <= h; row++)
            {
                Put(data, cx + x, cy + row, Lit(style, cy + row, row < 0 ? 0.6f * (1f - (Math.Abs(row) / (float)Math.Max(1, h))) : 0f, smog));
            }
        }
    }

    private static void Mackerel(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int cy, float smog)
    {
        int rows = r.RandiRange(2, 3);
        for (int row = 0; row < rows; row++)
        {
            int length = r.RandiRange(60, 110) - (row * 12);
            for (int x = -length / 2; x < length / 2; x += r.RandiRange(5, 8))
            {
                int radius = r.RandiRange(2, 3);
                int y = cy + (row * 6);
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius - 1; dx <= radius + 1; dx++)
                    {
                        if ((dx * dx / 2f) + (dy * dy) <= radius * radius)
                        {
                            Put(data, cx + x + dx, y + dy, Lit(style, y + dy, dy < 0 ? 0.6f : 0f, smog));
                        }
                    }
                }
            }
        }
    }

    private static void Contrail(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int cy)
    {
        int length = r.RandiRange(90, 170);
        int slope = r.RandiRange(-12, 12);
        for (int x = 0; x < length; x++)
        {
            float fade = x / (float)length;
            if (r.Randf() < fade * 0.6f)
            {
                continue;
            }

            int y = cy + (int)(slope * x / (float)length);
            Put(data, cx + x, y, Lit(style, y, 0.9f - fade * 0.5f, 0f));
            if (x < length / 2)
            {
                Put(data, cx + x, y + 1, Lit(style, y + 1, 0.3f, 0f));
            }
        }
    }

    private static void Pouches(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int length = r.RandiRange(80, 140);
        for (int x = -length / 2; x < length / 2; x++)
        {
            float edge = Math.Min(x + (length / 2), (length / 2) - 1 - x);
            int top = (int)(7 * Math.Min(1f, (edge + 2f) / 14f));
            for (int row = 0; row < top; row++)
            {
                Put(data, cx + x, baseY - row, Lit(style, baseY - row, 0f, smog + 0.2f));
            }

            float lump = MathF.Abs(MathF.Sin(x * 0.28f));
            int hang = (int)(lump * 6f * Math.Min(1f, edge / 10f));
            for (int row = 1; row <= hang; row++)
            {
                Put(data, cx + x, baseY + row, Lit(style, baseY + row, 0f, smog + 0.25f));
            }
        }
    }

    private static void Plume(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int height = r.RandiRange(46, 80);
        int lean = r.Randf() < 0.5f ? -1 : 1;
        for (int row = 0; row < height; row++)
        {
            float t = row / (float)height;
            int w = (int)(3 + (t * 12f));
            int y = baseY - row;
            int x0 = cx + (int)(lean * t * t * 40f);
            for (int x = -w / 2; x <= w / 2; x++)
            {
                if (r.Randf() < 0.05f + (t * 0.25f))
                {
                    continue;
                }

                Put(data, x0 + x, y, Lit(style, y, x < 0 ? 0.1f : 0f, smog + 0.3f));
            }
        }
    }

    private static void Fog(byte[] data, RandomNumberGenerator r, SkyStyle style, int cx, int baseY, float smog)
    {
        int length = r.RandiRange(150, 260);
        for (int x = -length / 2; x < length / 2; x++)
        {
            float edge = Math.Min(x + (length / 2), (length / 2) - 1 - x);
            int h = (int)(9 * Math.Min(1f, (edge + 2f) / 36f));
            for (int row = 0; row < h; row++)
            {
                if ((x + row) % 3 == 0 && row < 2)
                {
                    continue;
                }

                Put(data, cx + x, baseY - row, Lit(style, baseY - row, 0.2f, smog));
            }
        }
    }
}
