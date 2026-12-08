namespace Markwardt.ZombieSurvival;

internal static partial class StreetSixthProps
{
    /// <summary>The flat ground decals of this class, painted soft with no outline.</summary>
    public static readonly HashSet<string> Flat = ["burn_mark", "glass_shards", "paper_litter", "leaf_drift", "acid_pool", "drag_blood", "rubble_scatter"];

    public static void BurnMark(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        c.Ellipse(4, 2, 56, 11, StreetPalette.Soot.WithAlpha(0.5f));
        c.Ellipse(10, 3, 42, 8, StreetPalette.Soot.WithAlpha(0.6f));
        c.Ellipse(20, 4, 24, 5, StreetPalette.Hex(0x0e0c10).WithAlpha(0.7f));
        for (int i = 0; i < 18; i++)
        {
            c.Set(r.RandiRange(0, 63), r.RandiRange(1, 12), StreetPalette.Soot.WithAlpha(0.45f));
        }

        if (s == 1)
        {
            c.Rect(24, 6, 3, 2, StreetPalette.Hex(0x5a3a2a).WithAlpha(0.8f));
            c.Rect(36, 5, 4, 2, StreetPalette.Hex(0x4a4a50).WithAlpha(0.8f));
        }
    }

    public static void GlassShards(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        Color glass = StreetPalette.Glass.Glint;
        for (int i = 0; i < 26; i++)
        {
            int x = r.RandiRange(1, 49);
            int y = r.RandiRange(1, 8);
            c.Set(x, y, i % 3 == 0 ? glass.WithAlpha(0.95f) : StreetPalette.Glass.Light.WithAlpha(0.7f));
            if (i % 4 == 0)
            {
                c.Set(x + 1, y, glass.WithAlpha(0.6f));
            }
        }

        c.Line(4, 4, 12, 6, StreetPalette.Glass.Dark.WithAlpha(0.5f), 1);
    }

    public static void PaperLitter(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        for (int i = 0; i < 9; i++)
        {
            int x = r.RandiRange(0, 38);
            int y = r.RandiRange(0, 6);
            Color paper = StreetPalette.Hex(i % 3 == 0 ? 0xe0dcc8 : i % 3 == 1 ? 0xc8c4b0 : 0xd8d4a8);
            c.Rect(x, y, 6, 3, paper);
            c.Rect(x, y, 6, 1, paper.Highlighted(0.2f));
            c.Rect(x, y + 2, 6, 1, paper.Shadowed(0.35f));
            if (i % 2 == 0)
            {
                c.Rect(x + 1, y + 1, 3, 1, StreetPalette.Soot.WithAlpha(0.5f));
            }
        }
    }

    public static void LeafDrift(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        Color[] leaves = [StreetPalette.Hex(0x9a5a2a), StreetPalette.Hex(0x7a6a2a), StreetPalette.Hex(0x8a3a2a), StreetPalette.Hex(0x5a5a2a)];
        for (int i = 0; i < 34; i++)
        {
            int x = r.RandiRange(0, 47);
            int y = r.RandiRange(0, 8);
            Color leaf = leaves[(i + s) % leaves.Length];
            c.Set(x, y, leaf);
            if (i % 3 == 0)
            {
                c.Set(x + 1, y, leaf.Shadowed(0.3f));
            }
        }
    }

    public static void AcidPool(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        Color acid = StreetPalette.Hex(0x7ab030);
        c.Ellipse(2, 1, 32, 8, acid.Shadowed(0.5f).WithAlpha(0.75f));
        c.Ellipse(5, 2, 24, 6, acid.WithAlpha(0.8f));
        c.Ellipse(9, 3, 12, 3, acid.Highlighted(0.35f).WithAlpha(0.85f));
        for (int i = 0; i < 6; i++)
        {
            c.Set(r.RandiRange(0, 35), r.RandiRange(0, 9), StreetPalette.Soot.WithAlpha(0.55f));
        }
    }

    public static void DragBlood(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        Color blood = StreetPalette.Blood.WithAlpha(0.8f);
        int y = 4;
        for (int x = 2; x < 60; x++)
        {
            if (r.Randf() < 0.22f)
            {
                y = Math.Clamp(y + (r.Randf() < 0.5f ? -1 : 1), 2, 7);
            }

            c.Set(x, y, blood);
            c.Set(x, y + 1, blood);
            if (x % 7 == 0)
            {
                c.Set(x, y - 1, blood.WithAlpha(0.5f));
            }
        }

        c.Ellipse(0, 2, 10, 6, StreetPalette.Blood.WithAlpha(0.7f));
    }

    public static void RubbleScatter(PixelCanvas c, RandomNumberGenerator r, int s)
    {
        StreetRamp stone = StreetRamp.Hex(s == 0 ? 0x8a8a90 : s == 1 ? 0x8a6a5a : 0x7a7a74);
        for (int i = 0; i < 14; i++)
        {
            int w = r.RandiRange(2, 6);
            int h = r.RandiRange(2, 4);
            int x = r.RandiRange(0, 44 - w);
            int y = r.RandiRange(4, 13 - h);
            c.Rect(x, y, w, h, stone.Mid);
            c.Rect(x, y, w, 1, stone.Light);
            c.Rect(x, y + h - 1, w, 1, stone.Dark);
        }

        for (int i = 0; i < 20; i++)
        {
            c.Set(r.RandiRange(0, 43), r.RandiRange(8, 13), stone.Dark);
        }
    }
}
