namespace Markwardt.ZombieSurvival;

/// <summary>The further shapes of the distant skylines: burnt out towers, gas holders, cooling towers, clock towers, pylons, stepped crowns and bare hoardings. Each draws through the caller, which wraps x so the strip tiles.</summary>
internal static class SkyShapes
{
    private static readonly Color clear = new(0f, 0f, 0f, 0f);

    /// <summary>A gas holder, a drum inside a taller frame, or a waisted cooling tower with its steam.</summary>
    public static void Industry(Action<int, int, Color> put, RandomNumberGenerator random, bool cooling, int x, int top, int width, int ground, Color body, Color rim)
    {
        int mid = x + (width / 2);
        if (cooling)
        {
            int height = ground - top;
            for (int y = top; y < ground; y++)
            {
                float down = (y - top) / (float)height;

                // Narrowest a third of the way down, flaring a little to the lip and wide at the foot.
                float half = width * (down < 0.3f ? 0.36f - (down * 0.2f) : 0.3f + ((down - 0.3f) * 0.3f));
                for (int px = mid - (int)half; px <= mid + (int)half; px++)
                {
                    put(px, y, y == top ? rim : body);
                }
            }

            for (int puff = 0; puff < 4; puff++)
            {
                Color steam = body.Lightened(0.18f).WithAlpha(0.5f - (puff * 0.09f));
                int radius = 5 + (puff * 2);
                int cx = mid + (puff * 5) + random.RandiRange(-2, 2);
                int cy = top - 5 - (puff * 7);
                for (int dy = -radius / 2; dy <= radius / 2; dy++)
                {
                    int half = (int)(radius * MathF.Sqrt(Math.Max(0f, 1f - MathF.Pow(dy / (radius / 2f), 2f))));
                    for (int dx = -half; dx <= half; dx++)
                    {
                        put(cx + dx, cy + dy, steam);
                    }
                }
            }

            return;
        }

        for (int px = x; px < x + width; px++)
        {
            float f = (px - mid) / (width / 2f);
            int dome = (int)((1f - MathF.Sqrt(Math.Max(0f, 1f - (f * f)))) * 6f);
            for (int y = top + dome; y < ground; y++)
            {
                put(px, y, y == top + dome ? rim : body);
            }
        }

        for (int post = 0; post <= 4; post++)
        {
            int px = x + (post * (width - 1) / 4);
            for (int y = top - 14; y < top + 6; y++)
            {
                put(px, y, body);
            }
        }

        for (int px = x; px < x + width; px++)
        {
            put(px, top - 14, body);
            put(px, top - 7, body);
        }
    }

    /// <summary>A tower with its head burnt out: floors broken away unevenly, bare steel standing and holes through to the sky.</summary>
    public static void Gutted(Action<int, int, Color> put, RandomNumberGenerator random, int x, int top, int width, Color body, Color rim)
    {
        int drop = random.RandiRange(2, 6);
        for (int px = x; px < x + width; px += 3)
        {
            drop = Math.Clamp(drop + random.RandiRange(-5, 6), 0, 15);
            for (int dx = 0; dx < 3 && px + dx < x + width; dx++)
            {
                for (int y = top; y < top + drop; y++)
                {
                    put(px + dx, y, clear);
                }

                put(px + dx, top + drop, rim);
            }
        }

        for (int steel = x + 2; steel < x + width - 1; steel += random.RandiRange(5, 9))
        {
            for (int y = top - random.RandiRange(0, 7); y < top + 16; y++)
            {
                put(steel, y, body);
            }
        }

        // A floor slab still hanging across the break.
        for (int px = x + 1; px < x + width - 3; px++)
        {
            put(px, top + 8 + ((px - x) / 9), body);
        }

        for (int hole = 0; hole < 3; hole++)
        {
            int hx = x + random.RandiRange(2, Math.Max(3, width - 6));
            int hy = top + random.RandiRange(18, 40);
            for (int y = hy; y < hy + 4; y++)
            {
                for (int px = hx; px < hx + 3; px++)
                {
                    put(px, y, clear);
                }
            }
        }
    }

    /// <summary>A tower with a clock and a steep cap standing on its block.</summary>
    public static void ClockTower(Action<int, int, Color> put, int x, int top, int width, Color body, Color rim, bool face)
    {
        int mid = x + (width / 2);
        for (int y = top - 20; y < top; y++)
        {
            for (int px = mid - 4; px <= mid + 4; px++)
            {
                put(px, y, y == top - 20 ? rim : body);
            }
        }

        for (int row = 0; row < 11; row++)
        {
            int half = 5 - (row / 2);
            for (int px = mid - half; px <= mid + half; px++)
            {
                put(px, top - 21 - row, row == 10 ? rim : body);
            }
        }

        for (int y = top - 36; y < top - 31; y++)
        {
            put(mid, y, body);
        }

        if (face)
        {
            Color dial = body.Lightened(0.16f);
            for (int dy = 0; dy < 5; dy++)
            {
                int half = dy is 0 or 4 ? 1 : 2;
                for (int dx = -half; dx <= half; dx++)
                {
                    put(mid + dx, top - 17 + dy, dial);
                }
            }

            put(mid, top - 15, body);
            put(mid, top - 16, body);
            put(mid + 1, top - 15, body);
        }
    }

    /// <summary>A lattice pylon with its arms, rising from a low block.</summary>
    public static void Pylon(Action<int, int, Color> put, RandomNumberGenerator random, int mid, int top, Color body)
    {
        int height = random.RandiRange(46, 62);
        for (int y = 0; y < height; y++)
        {
            int half = 2 + ((height - y) * 8 / height);
            put(mid - (10 - half), top - y, body);
            put(mid + (10 - half), top - y, body);
        }

        for (int y = 0; y < height - 8; y += 8)
        {
            int half = 10 - (2 + ((height - y) * 8 / height));
            int next = 10 - (2 + ((height - y - 8) * 8 / height));
            for (int step = 0; step <= 8; step++)
            {
                put(mid - half + ((half + next) * step / 8), top - y - step, body);
                put(mid + half - ((half + next) * step / 8), top - y - step, body);
            }
        }

        for (int arm = 0; arm < 3; arm++)
        {
            int y = top - height + (arm * 9);
            for (int dx = -(8 + (arm * 2)); dx <= 8 + (arm * 2); dx++)
            {
                put(mid + dx, y, body);
            }

            put(mid - (8 + (arm * 2)), y + 1, body);
            put(mid - (8 + (arm * 2)), y + 2, body);
            put(mid + 8 + (arm * 2), y + 1, body);
            put(mid + 8 + (arm * 2), y + 2, body);
        }

        for (int y = top - height - 6; y < top - height; y++)
        {
            put(mid, y, body);
        }
    }

    /// <summary>A crown of ever narrower setbacks under a needle.</summary>
    public static void Crown(Action<int, int, Color> put, int x, int top, int width, Color body, Color rim)
    {
        int mid = x + (width / 2);
        int y = top;
        for (int step = 1; step <= 3; step++)
        {
            int half = Math.Max(2, (width / 2) - (step * width / 8));
            for (int py = y - 6; py < y; py++)
            {
                for (int px = mid - half; px <= mid + half; px++)
                {
                    put(px, py, py == y - 6 ? rim : body);
                }
            }

            y -= 6;
        }

        for (int py = y - 14; py < y; py++)
        {
            put(mid, py, body);
        }
    }

    /// <summary>An empty hoarding on posts over a roof, its sheets partly torn away.</summary>
    public static void Hoarding(Action<int, int, Color> put, int x, int top, int width, Color body, Color rim)
    {
        int left = x + 2;
        int right = x + Math.Max(10, width - 3);
        for (int y = top - 15; y < top; y++)
        {
            put(left + 2, y, body);
            put(right - 2, y, body);
        }

        for (int px = left; px <= right; px++)
        {
            put(px, top - 16, rim);
            put(px, top - 6, body);

            // The sheets left on it, ragged along the foot.
            int torn = ((px * 7) ^ (px / 3 * 13)) & 7;
            if (px - left < (right - left) * 2 / 3)
            {
                for (int y = top - 15; y < top - 6 - torn / 2; y++)
                {
                    put(px, y, body);
                }
            }
        }

        for (int y = top - 16; y < top - 5; y++)
        {
            put(right, y, body);
        }
    }
}
