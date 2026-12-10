namespace Markwardt.ZombieSurvival;

public static partial class ItemIcons
{
    /// <summary>The longest side, in pixels, of an item seen in a figure's hand, outline apart.</summary>
    public static readonly int InHandSize = 11;

    /// <summary>Shrinks an icon to the size it is held in a figure's hand and outlines it again, since thin icon lines would break up if the icon were only drawn smaller.</summary>
    public static PixelCanvas InHand(PixelCanvas icon)
    {
        Rect2I used = icon.Image.GetUsedRect();
        float scale = Math.Max(1f, Math.Max(used.Size.X, used.Size.Y) / (float)InHandSize);
        int width = Math.Max(1, (int)MathF.Round(used.Size.X / scale));
        int height = Math.Max(1, (int)MathF.Round(used.Size.Y / scale));
        PixelCanvas small = new(width + 2, height + 2);
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                Color sum = new(0f, 0f, 0f, 0f);
                int solid = 0;
                int seen = 0;
                for (int sy = (int)(y * scale); sy < Math.Min(used.Size.Y, (int)((y + 1) * scale + 0.5f)); sy++)
                {
                    for (int sx = (int)(x * scale); sx < Math.Min(used.Size.X, (int)((x + 1) * scale + 0.5f)); sx++)
                    {
                        Color pixel = icon.Image.GetPixel(used.Position.X + sx, used.Position.Y + sy);
                        seen++;
                        if (pixel.A > 0.5f)
                        {
                            sum = new Color(sum.R + pixel.R, sum.G + pixel.G, sum.B + pixel.B, 1f);
                            solid++;
                        }
                    }
                }

                if (solid > 0 && solid * 5 >= seen * 2)
                {
                    small.Set(x + 1, y + 1, new Color(sum.R / solid, sum.G / solid, sum.B / solid, 1f));
                }
            }
        }

        Color outline = new(0.07f, 0.06f, 0.07f);
        List<Vector2I> edge = [];
        for (int y = 0; y < small.Height; y++)
        {
            for (int x = 0; x < small.Width; x++)
            {
                if (small.Get(x, y).A < 0.5f && (Solid(small, x - 1, y) || Solid(small, x + 1, y) || Solid(small, x, y - 1) || Solid(small, x, y + 1)))
                {
                    edge.Add(new Vector2I(x, y));
                }
            }
        }

        foreach (Vector2I at in edge)
        {
            small.Set(at.X, at.Y, outline);
        }

        return small;
    }

    private static bool Solid(PixelCanvas canvas, int x, int y)
        => x >= 0 && y >= 0 && x < canvas.Width && y < canvas.Height && canvas.Get(x, y).A > 0.5f;
}
