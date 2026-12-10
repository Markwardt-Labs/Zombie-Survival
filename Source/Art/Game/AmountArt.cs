namespace Markwardt.ZombieSurvival;

/// <summary>The pictures of the signs that grow or shrink with a number (<see cref="AmountShowRules"/>).</summary>
public static class AmountArt
{
    private static readonly Color outline = new(0.07f, 0.06f, 0.07f);

    private static readonly Color wax = new(0.93f, 0.88f, 0.72f);

    private static readonly Color tin = new(0.5f, 0.53f, 0.58f);

    private static readonly Color glass = new(0.72f, 0.86f, 0.92f);

    private static readonly Color brew = new(0.3f, 0.88f, 0.4f);

    private static readonly Color burlap = new(0.66f, 0.55f, 0.35f);

    private static readonly Color chalk = new(0.9f, 0.92f, 0.88f);

    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the candle on its tin saucer at a stage of burning down, from a guttering stub (0) to a whole one (4), with spilt wax that grows as it burns.</summary>
    public static Texture2D Candle(int stage)
        => Cached($"candle:{stage}", () =>
        {
            PixelCanvas c = new(14, 28);
            int tall = 3 + (Math.Clamp(stage, 0, AmountShowRules.CandleStages - 1) * 4);
            int top = 24 - tall;
            c.Rect(1, 24, 12, 2, tin);
            c.Rect(3, 26, 8, 1, tin.Darkened(0.3f));
            c.Rect(5, top, 4, tall, wax);
            c.Rect(8, top, 1, tall, wax.Darkened(0.2f));
            int spill = AmountShowRules.CandleStages - 1 - stage;
            c.Rect(5 - Math.Min(3, spill), 23, 4 + Math.Min(6, spill * 2), 1, wax.Darkened(0.1f));
            c.Rect(5, top + 1, 1, Math.Min(tall - 1, 2 + spill), wax.Lightened(0.2f));
            c.Rect(7, top - 2, 1, 2, outline);
            c.Outline(outline);
            c.Rect(6, top - 6, 3, 4, new Color(1f, 0.62f, 0.18f));
            c.Rect(7, top - 7, 1, 2, new Color(1f, 0.62f, 0.18f));
            c.Rect(7, top - 4, 1, 2, new Color(1f, 0.95f, 0.65f));
            return c;
        });

    /// <summary>Returns the sick person a medicine request is for, lying on a floor pallet under a blanket with a wet cloth on the brow and a basin beside them.</summary>
    public static Texture2D SickPallet()
        => Cached("sick", () =>
        {
            PixelCanvas c = new(46, 18);
            Color ticking = new(0.74f, 0.72f, 0.66f);
            Color blanket = new(0.42f, 0.3f, 0.38f);
            Color skin = new(0.8f, 0.74f, 0.6f);
            c.Rect(1, 13, 36, 4, ticking);
            c.Rect(1, 16, 36, 1, ticking.Darkened(0.3f));
            c.Rect(2, 10, 9, 4, ticking.Lightened(0.2f));
            c.Ellipse(3, 5, 9, 8, skin);
            c.Rect(3, 5, 8, 2, new Color(0.3f, 0.2f, 0.14f));
            c.Rect(4, 7, 7, 2, new Color(0.62f, 0.78f, 0.9f));
            c.Rect(8, 10, 2, 1, new Color(0.45f, 0.2f, 0.2f));
            c.Polygon([new(11, 9), new(18, 6), new(26, 9), new(33, 8), new(36, 13), new(11, 14)], blanket);
            c.Line(13, 10, 34, 11, blanket.Lightened(0.2f));
            c.Rect(11, 9, 3, 5, ticking.Lightened(0.1f));
            c.Rect(38, 13, 7, 4, tin);
            c.Rect(39, 13, 5, 1, new Color(0.55f, 0.7f, 0.85f));
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the tin pail that stands by someone with a sick stomach.</summary>
    public static Texture2D SickPail()
        => Cached("pail", () =>
        {
            PixelCanvas c = new(12, 10);
            c.Rect(3, 0, 6, 1, tin.Darkened(0.2f));
            c.Set(2, 1, tin);
            c.Set(9, 1, tin);
            c.Rect(1, 3, 10, 2, tin.Lightened(0.15f));
            c.Rect(2, 3, 8, 1, new Color(0.45f, 0.56f, 0.2f));
            c.Rect(2, 5, 8, 5, tin);
            c.Rect(3, 5, 2, 4, tin.Lightened(0.2f));
            c.Rect(8, 5, 2, 5, tin.Darkened(0.2f));
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the glass still of the lab with its brew at a level from empty to full, fed by a bent tube.</summary>
    public static Texture2D Still(int level)
        => Cached($"still:{level}", () =>
        {
            PixelCanvas c = new(20, 32);
            Color pane = new(glass.R, glass.G, glass.B, 0.45f);
            c.Rect(8, 5, 5, 6, pane);
            c.Rect(3, 10, 15, 20, pane);
            int fill = Math.Clamp(level, 0, AmountShowRules.StillLevels) * 18 / AmountShowRules.StillLevels;
            if (fill > 0)
            {
                c.Rect(4, 29 - fill, 13, fill, brew);
                c.Rect(4, 29 - fill, 13, 1, brew.Lightened(0.55f));
                c.Rect(7, 27 - (fill / 3), 2, 2, brew.Lightened(0.4f));
                c.Rect(12, 28 - (fill * 2 / 3), 1, 1, brew.Lightened(0.4f));
            }

            c.Rect(5, 12, 1, 14, Colors.White);
            c.Rect(8, 3, 5, 3, new Color(0.55f, 0.38f, 0.22f));
            c.Line(10, 3, 10, 0, tin);
            c.Line(10, 0, 0, 0, tin);
            c.Line(0, 0, 0, 5, tin);
            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the sandbags piled beside a watch nest: two, then five, then eight with a lamp set on top.</summary>
    public static Texture2D Sandbags(int pile)
        => Cached($"bags:{pile}", () =>
        {
            PixelCanvas c = new(40, 36);
            (int X, int Y)[] bags = [(1, 28), (14, 28), (27, 28), (7, 22), (20, 22), (1, 16), (14, 16), (27, 22)];
            int count = Math.Clamp(pile, 1, AmountShowRules.WatchPiles) switch { 1 => 2, 2 => 5, _ => bags.Length };
            for (int i = 0; i < count; i++)
            {
                (int x, int y) = bags[i];
                c.Rect(x + 1, y, 10, 7, burlap);
                c.Rect(x, y + 1, 12, 5, burlap);
                c.Rect(x + 2, y + 1, 8, 1, burlap.Lightened(0.3f));
                c.Rect(x + 1, y + 6, 10, 1, burlap.Darkened(0.35f));
                c.Rect(x + 10, y + 3, 2, 1, outline);
            }

            if (pile >= AmountShowRules.WatchPiles)
            {
                c.Rect(16, 7, 8, 9, tin.Darkened(0.3f));
                c.Rect(18, 9, 4, 5, new Color(1f, 0.82f, 0.35f));
                c.Rect(17, 5, 6, 2, tin);
                c.Line(18, 4, 21, 4, tin);
            }

            c.Outline(outline);
            return c;
        });

    /// <summary>Returns the slate hung over the job board with a row of chalk strokes for each counting job, crossed in fives.</summary>
    public static Texture2D TallySlate(IReadOnlyList<int> rows)
        => Cached($"tally:{string.Join('.', rows)}", () =>
        {
            PixelCanvas c = new(30, 4 + (rows.Count * 12));
            c.Rect(1, 1, 28, c.Height - 2, new Color(0.52f, 0.36f, 0.22f));
            c.Rect(3, 3, 24, c.Height - 6, new Color(0.15f, 0.2f, 0.19f));
            for (int row = 0; row < rows.Count; row++)
            {
                int y = 4 + (row * 12);
                for (int i = 0; i < Math.Min(rows[row], AmountShowRules.TallyStrokes); i++)
                {
                    int group = i / 5;
                    int x = 5 + (group * 11) + ((i % 5) * 2);
                    if (i % 5 == 4)
                    {
                        c.Line(x - 9, y + 7, x, y + 1, chalk);
                    }
                    else
                    {
                        c.Rect(x, y + 1, 1, 7, chalk);
                    }
                }
            }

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
