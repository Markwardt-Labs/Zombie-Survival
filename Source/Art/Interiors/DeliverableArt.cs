namespace Markwardt.ZombieSurvival;

/// <summary>The things that show what is wanted and what was brought: a chalk card with the item beside a survivor who asks, a crate that waits for it and one that is full, and the small icons of goods.</summary>
public static class DeliverableArt
{
    private static readonly Color outline = new(0.07f, 0.06f, 0.07f);

    private static readonly Color wood = new(0.52f, 0.36f, 0.22f);

    private static readonly Color darkWood = new(0.3f, 0.2f, 0.13f);

    private static readonly Color slate = new(0.16f, 0.2f, 0.2f);

    private static readonly Color chalk = new(0.86f, 0.88f, 0.84f);

    private static readonly Color ribbon = new(0.8f, 0.24f, 0.22f);

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the icon of an item at half size with its own outline, for goods drawn in the world.</summary>
    public static PixelCanvas Small(string item)
    {
        PixelCanvas full = ItemIcons.Shown(item);
        PixelCanvas small = new(14, 14);
        for (int y = 0; y < 12; y++)
        {
            for (int x = 0; x < 12; x++)
            {
                // The most colorful opaque pixel of each block of four keeps the item readable; a dark outline pixel would swallow it.
                Color best = Colors.Transparent;
                float score = -1f;
                int opaque = 0;
                for (int i = 0; i < 4; i++)
                {
                    Color color = full.Get((x * 2) + (i % 2), (y * 2) + (i / 2));
                    if (color.A < 0.5f)
                    {
                        continue;
                    }

                    opaque++;
                    float weight = (color.V * 2f) + color.S;
                    if (weight > score)
                    {
                        best = color;
                        score = weight;
                    }
                }

                if (opaque > 1)
                {
                    small.Set(x + 1, y + 1, best);
                }
            }
        }

        small.Outline(outline);
        return small;
    }

    /// <summary>Returns the chalk card that names a wanted item, with one stroke for each one wanted up to eight.</summary>
    public static Texture2D WantCard(string item, int count)
        => Cached($"card:{item}:{Math.Min(count, 8)}", () =>
        {
            PixelCanvas c = new(22, 26);
            c.Rect(2, 1, 18, 21, wood);
            c.Rect(4, 3, 14, 17, slate);
            c.Blit(Small(item), 4, 2);
            for (int i = 0; i < Math.Min(count, 8); i++)
            {
                c.Rect(5 + ((i % 4) * 3), 16 + ((i / 4) * 2), 1, 2, chalk);
            }

            c.Line(5, 22, 3, 25, darkWood);
            c.Line(16, 22, 18, 25, darkWood);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the note pinned to the job board for a wanted item: a red pin, the item and a stroke for each one up to eight.</summary>
    public static Texture2D PinnedWant(string item, int count)
        => Cached($"pin:{item}:{Math.Min(count, 8)}", () =>
        {
            PixelCanvas c = new(20, 24);
            c.Rect(1, 2, 18, 21, new Color(0.9f, 0.82f, 0.55f));
            c.Blit(Small(item), 3, 4);
            for (int i = 0; i < Math.Min(count, 8); i++)
            {
                c.Rect(3 + (i * 2), 19, 1, 3, darkWood);
            }

            c.Rect(9, 1, 3, 3, ribbon);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the chalk slate of a request that asks for no item: a house to clear, a spyglass for a scouting trip or a barricade to hold.</summary>
    public static Texture2D TaskSlate(RequestKind kind)
        => Cached($"task:{(int)kind}", () =>
        {
            PixelCanvas c = new(22, 26);
            c.Rect(2, 1, 18, 21, wood);
            c.Rect(4, 3, 14, 17, slate);
            if (kind == RequestKind.Clear)
            {
                c.Line(6, 10, 11, 5, chalk);
                c.Line(11, 5, 16, 10, chalk);
                c.Frame(7, 10, 9, 8, chalk);
                c.Line(9, 12, 13, 16, ribbon);
                c.Line(13, 12, 9, 16, ribbon);
            }
            else if (kind == RequestKind.Scout)
            {
                c.Ellipse(5, 9, 6, 6, chalk);
                c.Ellipse(11, 9, 6, 6, chalk);
                c.Ellipse(7, 11, 2, 2, slate);
                c.Ellipse(13, 11, 2, 2, slate);
                c.Rect(10, 10, 2, 2, chalk);
            }
            else if (kind == RequestKind.Burial)
            {
                c.Rect(10, 5, 2, 12, chalk);
                c.Rect(7, 8, 8, 2, chalk);
                c.Line(6, 17, 15, 17, chalk);
            }
            else if (kind == RequestKind.Notices)
            {
                c.Frame(6, 5, 10, 13, chalk);
                c.Ellipse(8, 7, 6, 6, chalk);
                c.Set(10, 9, slate);
                c.Set(12, 9, slate);
                c.Rect(8, 15, 6, 1, chalk);
                c.Rect(10, 4, 2, 2, ribbon);
            }
            else if (kind == RequestKind.Lantern)
            {
                c.Frame(8, 8, 6, 8, chalk);
                c.Rect(10, 11, 2, 3, new Color(1f, 0.78f, 0.3f));
                c.Line(9, 7, 11, 5, chalk);
                c.Line(11, 5, 13, 7, chalk);
                c.Rect(7, 16, 8, 1, chalk);
            }
            else if (kind == RequestKind.Pump)
            {
                c.Rect(9, 8, 3, 10, chalk);
                c.Line(12, 10, 15, 11, chalk);
                c.Line(9, 8, 5, 5, chalk);
                c.Rect(14, 14, 2, 3, new Color(0.55f, 0.75f, 0.95f));
                c.Rect(7, 18, 8, 1, chalk);
            }
            else
            {
                c.Line(5, 17, 16, 7, chalk, 2);
                c.Line(6, 7, 17, 17, chalk, 2);
                c.Rect(5, 12, 12, 2, chalk);
            }

            c.Line(5, 22, 3, 25, darkWood);
            c.Line(16, 22, 18, 25, darkWood);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the open empty crate that waits for a delivery.</summary>
    public static Texture2D WaitingCrate()
        => Cached("waiting", () =>
        {
            PixelCanvas c = new(24, 16);
            c.Polygon([new(2, 6), new(6, 2), new(22, 2), new(18, 6)], darkWood.Darkened(0.4f));
            c.Bevel(2, 6, 17, 9, wood);
            c.Polygon([new(19, 6), new(22, 2), new(22, 11), new(19, 14)], darkWood);
            c.Rect(5, 8, 2, 5, darkWood);
            c.Rect(14, 8, 2, 5, darkWood);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the crate once the delivery was made: full of the goods and tied with a ribbon.</summary>
    public static Texture2D FilledCrate(string item)
        => Cached($"filled:{item}", () =>
        {
            PixelCanvas c = new(26, 24);
            c.Blit(Small(item), 1, 3);
            c.Blit(Small(item), 11, 1);
            c.Bevel(2, 14, 19, 9, wood);
            c.Polygon([new(21, 14), new(24, 10), new(24, 19), new(21, 22)], darkWood);
            c.Rect(10, 14, 3, 9, ribbon);
            c.Rect(8, 13, 3, 2, ribbon);
            c.Rect(12, 13, 3, 2, ribbon);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the slate with a green tick that stands where a task was seen through.</summary>
    public static Texture2D DoneSlate()
        => Cached("done", () =>
        {
            PixelCanvas c = new(22, 26);
            c.Rect(2, 1, 18, 21, wood);
            c.Rect(4, 3, 14, 17, slate);
            Color tick = new(0.55f, 0.85f, 0.45f);
            c.Line(6, 11, 10, 15, tick, 2);
            c.Line(10, 15, 16, 6, tick, 2);
            c.Line(5, 22, 3, 25, darkWood);
            c.Line(16, 22, 18, 25, darkWood);
            c.Outline(outline);
            return c;
        });

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = paint().ToTexture();
            cache[key] = texture;
        }

        return texture;
    }
}
