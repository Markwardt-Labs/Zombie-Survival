namespace Markwardt.ZombieSurvival;

/// <summary>Painter of the soft contact shadows under props; the floor tiles are in <see cref="InteriorFloorStyles"/>.</summary>
internal static class InteriorFloors
{
    public static PixelCanvas Shadow(int width)
    {
        int height = Math.Max(2, width / 4);
        PixelCanvas c = new(width, height);
        Color ink = InteriorPalette.Hex(0x14101a);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                float nx = (x + 0.5f - (width / 2f)) / (width / 2f);
                float ny = (y + 0.5f - (height / 2f)) / (height / 2f);
                float d = MathF.Sqrt((nx * nx) + (ny * ny));
                if (d < 0.5f)
                {
                    c.Put(x, y, ink.WithAlpha(0.42f));
                }
                else if (d < 0.78f)
                {
                    c.Put(x, y, ((x + y) & 1) == 0 ? ink.WithAlpha(0.36f) : ink.WithAlpha(0.2f));
                }
                else if (d < 1f && ((x + y) & 1) == 0 && x % 2 == 0)
                {
                    c.Put(x, y, ink.WithAlpha(0.22f));
                }
            }
        }

        return c;
    }
}
