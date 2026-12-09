namespace Markwardt.ZombieSurvival;

/// <summary>Paints the large full moon with a bright halo that hangs in the night sky during a bright moon night. Plain CPU painting, so it is safe on a worker thread.</summary>
internal static class SkyMoonArt
{
    /// <summary>The width and height of the picture.</summary>
    public static readonly int Size = 112;

    /// <summary>The radius of the disc, a little under twice that of the ordinary moon.</summary>
    public static readonly int DiscRadius = 21;

    /// <summary>Paints the moon centred in a square, with a soft halo around the disc.</summary>
    public static Image Paint()
    {
        PixelCanvas c = new(Size, Size);
        int mid = Size / 2;
        Color halo = StreetPalette.Hex(0xd8e4ff);
        for (int y = 0; y < Size; y++)
        {
            for (int x = 0; x < Size; x++)
            {
                float d = MathF.Sqrt(((x - mid) * (x - mid)) + ((y - mid) * (y - mid)));
                if (d > DiscRadius && d < mid)
                {
                    float fade = 1f - ((d - DiscRadius) / (mid - DiscRadius));
                    c.Set(x, y, halo.WithAlpha(0.36f * fade * fade));
                }
            }
        }

        for (int y = mid - DiscRadius - 1; y <= mid + DiscRadius + 1; y++)
        {
            for (int x = mid - DiscRadius - 1; x <= mid + DiscRadius + 1; x++)
            {
                float d = MathF.Sqrt(((x - mid) * (x - mid)) + ((y - mid) * (y - mid)));
                if (d > DiscRadius)
                {
                    continue;
                }

                float shade = MathF.Sqrt(((x - mid + 7) * (x - mid + 7)) + ((y - mid + 7) * (y - mid + 7)));
                Color color = shade > 22f ? StreetPalette.Hex(0xcfd0c8) : shade > 15f ? StreetPalette.Hex(0xe6e6d8) : StreetPalette.Hex(0xf6f4e4);
                c.Put(x, y, color);
            }
        }

        (int X, int Y, int R)[] craters = [(-7, -5, 3), (6, 4, 5), (-4, 10, 2), (11, -7, 2), (0, -14, 2), (-12, 3, 2)];
        foreach ((int cx, int cy, int r) in craters)
        {
            for (int y = -r; y <= r; y++)
            {
                for (int x = -r; x <= r; x++)
                {
                    if ((x * x) + (y * y) <= r * r)
                    {
                        c.Put(mid + cx + x, mid + cy + y, StreetPalette.Hex(0xc4c6bc));
                    }
                }
            }
        }

        return c.Image;
    }
}
