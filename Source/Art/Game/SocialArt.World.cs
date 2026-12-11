namespace Markwardt.ZombieSurvival;

public static partial class SocialArt
{
    private static readonly Dictionary<string, Texture2D> fitted = [];

    /// <summary>Returns the tell of a hiding place with someone inside, fitted to the prop itself: a door gap and a latch only where there is something to open, a lid on the top the thing really has, and a lump on the mattress of a bunk or at the mouth of a tent, so nothing of it hangs in the air.</summary>
    public static Texture2D HideOver(string propId, Texture2D prop)
    {
        string key = $"{propId}:{prop.GetInstanceId()}";
        if (!fitted.TryGetValue(key, out Texture2D? texture))
        {
            if (fitted.Count >= mostTextures)
            {
                fitted.Clear();
            }

            texture = FitHide(propId, prop.GetImage()).ToTexture();
            fitted[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints <see cref="HideOver"/> over the image of a prop.</summary>
    internal static PixelCanvas FitHide(string propId, Image prop)
    {
        HideCue cue = SocialVisualRules.CueOf(propId);
        int width = prop.GetWidth();
        int height = prop.GetHeight();
        bool Solid(int x, int y)
            => x >= 0 && y >= 0 && x < width && y < height && prop.GetPixel(x, y).A > 0.5f;

        if (cue == HideCue.Bed)
        {
            int size = Math.Clamp(height / 2, 6, 14);
            bool tent = propId.Contains("tent", StringComparison.Ordinal);
            int top = tent ? height - size - 1 : height > 45 ? (int)(height * 0.62f) - (size / 2) - 2 : Math.Max(1, height / 4);
            return PaintHide(cue, width, height, top, size);
        }

        PixelCanvas result = new(width, height);
        if (cue == HideCue.Vehicle)
        {
            // The car door hangs off the latch: a dark wedge that opens towards the sill, between the window line and the wheels.
            int column = width * 3 / 5;
            int[] rows = [.. Enumerable.Range(0, height).Where(y => Solid(column, y))];
            if (rows.Length > 0)
            {
                int top = rows[0];
                int span = rows[^1] - top + 1;
                PixelCanvas door = PaintCarDoor(width, height, column, top + (span / 5), top + (span * 7 / 10));
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        if (Solid(x, y) && door.Get(x, y).A > 0f)
                        {
                            result.Set(x, y, door.Get(x, y));
                        }
                    }
                }

                return result;
            }
        }

        PixelCanvas tell = PaintHide(cue, width, height);
        if (cue == HideCue.Lid)
        {
            // The first row wide enough to be a top, not a handle or something standing on it.
            int surface = 0;
            for (int y = 0; y < height; y++)
            {
                int run = 0;
                int longest = 0;
                for (int x = 0; x < width; x++)
                {
                    run = Solid(x, y) ? run + 1 : 0;
                    longest = Math.Max(longest, run);
                }

                if (longest >= Math.Max(6, width / 3))
                {
                    surface = y;
                    break;
                }
            }

            result.Blit(tell, 0, Math.Max(0, surface - 2));
            return result;
        }

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (Solid(x, y))
                {
                    result.Set(x, y, tell.Get(x, y));
                }
            }
        }

        return result;
    }

    // The tell of a hiding place with someone inside, painted over the prop at its own size: a door left ajar, a lid propped up, a blanket with a lump under it or a car door off the latch.
    private static PixelCanvas PaintHide(HideCue cue, int width, int height, int? lumpTop = null, int? lumpHeight = null)
    {
        PixelCanvas c = new(width, height);
        Color dark = StreetPalette.Hex(0x120e12);
        Color edge = StreetPalette.Hex(0xd8c8a0);
        Color deep = StreetPalette.Hex(0x2a2024);
        switch (cue)
        {
            case HideCue.Door:
            case HideCue.Vehicle:
                {
                    int x = cue == HideCue.Door ? (width / 2) - 1 : (width * 3 / 5);
                    int top = Math.Max(2, height / 8);
                    int bottom = Math.Max(top + 4, height - (cue == HideCue.Door ? 3 : height / 4));
                    c.Rect(x, top, 3, bottom - top, dark);
                    c.Rect(x - 1, top, 1, bottom - top, edge);
                    c.Rect(x + 3, top, 1, bottom - top, deep);
                    c.Set(x + 1, top + ((bottom - top) / 2), StreetPalette.Hex(0xe0e8c0));
                    break;
                }

            case HideCue.Lid:
                {
                    int left = Math.Max(1, width / 12);
                    c.Rect(left, 0, width - (left * 2), 2, edge);
                    c.Rect(left, 2, width - (left * 2), 2, dark);
                    c.Rect(left + 1, 4, width - (left * 2) - 2, 1, deep);
                    c.Rect(width - left - 6, 0, 6, 1, StreetPalette.Hex(0xf0e6c4));
                    break;
                }

            default:
                {
                    int lump = Math.Max(10, width / 3);
                    int x = Math.Max(2, (width / 2) - (lump / 2));
                    int y = lumpTop ?? Math.Max(1, (height / 4));
                    int tall = lumpHeight ?? Math.Max(6, height / 2);
                    c.Ellipse(x, y, lump, tall, StreetPalette.Hex(0x5a4a5a));
                    c.Ellipse(x + 1, y, lump - 2, Math.Max(4, tall - 2), StreetPalette.Hex(0x7a6a7c));
                    c.Rect(x + 3, y + 1, Math.Max(2, lump / 3), 1, StreetPalette.Hex(0xa898a8));
                    c.Line(x + lump - 4, y + 3, x + lump - 2, y + tall - 1, StreetPalette.Hex(0x3a2c3a));
                    break;
                }
        }

        return c;
    }

    private static PixelCanvas PaintCarDoor(int width, int height, int x, int top, int bottom)
    {
        PixelCanvas c = new(width, height);
        Color dark = StreetPalette.Hex(0x120e12);
        Color edge = StreetPalette.Hex(0xd8c8a0);
        int rows = Math.Max(1, bottom - top);
        for (int y = top; y <= bottom; y++)
        {
            int open = 1 + ((y - top) * 4 / rows);
            c.Rect(x, y, open, 1, dark);
            c.Set(x + open, y, edge);
        }

        c.Rect(x, bottom + 1, 6, 1, edge);
        return c;
    }

    // The chalkboard of a stall: dark green slate with a chalk arrow, up when the day's prices are dear and down when they are kind.
    private static PixelCanvas PaintBoard(int trend)
    {
        PixelCanvas c = new(14, 20);
        Color chalk = StreetPalette.Hex(0xeae6d0);
        c.Rect(2, 17, 2, 3, StreetPalette.WoodDark.Mid);
        c.Rect(10, 17, 2, 3, StreetPalette.WoodDark.Mid);
        c.Rect(0, 0, 14, 17, StreetPalette.Wood.Mid);
        c.Rect(1, 1, 12, 15, StreetPalette.Hex(0x2a3a30));
        c.Rect(1, 1, 12, 1, StreetPalette.Hex(0x3a4e40));
        c.Rect(3, 3, 5, 1, new Color(chalk, 0.55f));
        c.Rect(3, 13, 7, 1, new Color(chalk, 0.4f));
        if (trend > 0)
        {
            c.Line(7, 12, 7, 5, chalk);
            c.Line(7, 5, 4, 8, chalk);
            c.Line(7, 5, 10, 8, chalk);
        }
        else if (trend < 0)
        {
            c.Line(7, 5, 7, 12, chalk);
            c.Line(7, 12, 4, 9, chalk);
            c.Line(7, 12, 10, 9, chalk);
        }
        else
        {
            c.Line(3, 8, 11, 8, chalk);
            c.Line(3, 10, 11, 10, chalk);
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // The stall dressed for a standing: bunting on the awning, then a flower pot, then a banner, as an overlay the size of the stall.
    private static PixelCanvas PaintStallDress(int tier)
    {
        PixelCanvas c = new(TraderArt.StallWidth, TraderArt.StallHeight);
        Color[] flags = [StreetPalette.Hex(0xf0c040), StreetPalette.Hex(0x4a9ad0), StreetPalette.Hex(0xe85a5a), StreetPalette.Hex(0x7ac060)];
        c.Line(8, 17, 91, 17, StreetPalette.WoodDark.Dark);
        for (int x = 12, i = 0; x < 88; x += 8, i++)
        {
            int sag = 1 - (Math.Abs(x - 50) / 24);
            Color flag = flags[i % flags.Length];
            c.Polygon([new Vector2I(x, 17 - sag), new Vector2I(x + 5, 17 - sag), new Vector2I(x + 2, 23 - sag)], flag);
            c.Set(x + 1, 18 - sag, flag.Lightened(0.3f));
        }

        if (tier >= 2)
        {
            c.Rect(6, 60, 8, 6, StreetPalette.Rust.Mid);
            c.Rect(6, 60, 8, 1, StreetPalette.Rust.Light);
            c.Rect(7, 66, 6, 1, StreetPalette.Rust.Dark);
            c.Line(10, 60, 10, 53, StreetPalette.Leaf.Mid);
            c.Ellipse(7, 50, 4, 4, StreetPalette.Hex(0xe85a8a));
            c.Ellipse(10, 52, 4, 4, StreetPalette.Hex(0xf0c040));
            c.Ellipse(12, 49, 3, 3, StreetPalette.Hex(0xf0f0f0));
        }

        if (tier >= 3)
        {
            c.Rect(46, 24, 10, 1, StreetPalette.Hex(0xb89830));
            c.Rect(47, 25, 8, 12, StreetPalette.Hex(0x7a2a24));
            c.Rect(47, 25, 8, 1, StreetPalette.Hex(0xa84a3c));
            c.Polygon([new Vector2I(47, 37), new Vector2I(55, 37), new Vector2I(51, 41)], StreetPalette.Hex(0x7a2a24));
            c.Ellipse(49, 28, 4, 4, StreetPalette.Hex(0xf0c040));
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // Crates of goods by the stall: a stack grows with the stock, a tipped empty crate says a good is scarce and sacks piled on top say there is a glut.
    private static PixelCanvas PaintStock(int crates, int pressure)
    {
        PixelCanvas c = new(46, 38);
        c.Ellipse(0, 31, 46, 7, new Color(0f, 0f, 0f, 0.28f));
        for (int i = 0; i < crates; i++)
        {
            int row = i / 3;
            int column = i % 3;
            int x = 3 + (column * 13) + (row * 6);
            int y = 32 - (row * 11) - 10;
            c.Rect(x, y, 13, 11, StreetPalette.Wood.Mid);
            c.Rect(x, y, 13, 1, StreetPalette.Wood.Light);
            c.Rect(x, y + 10, 13, 1, StreetPalette.Wood.Dark);
            c.Rect(x + 6, y, 1, 11, StreetPalette.Wood.Dark);
            c.Rect(x + 2, y + 3, 9, 1, StreetPalette.WoodDark.Mid);
            c.Rect(x + 3, y + 4, 3, 3, StreetPalette.Hex(i % 2 == 0 ? 0xd8a93a : 0x5a8aa8));
        }

        if (pressure < 0)
        {
            c.Polygon([new Vector2I(33, 31), new Vector2I(44, 28), new Vector2I(45, 34), new Vector2I(34, 35)], StreetPalette.Wood.Dark);
            c.Line(35, 31, 43, 29, StreetPalette.Wood.Light);
            c.Line(36, 33, 43, 31, StreetPalette.WoodDark.Deep);
        }
        else if (pressure > 0)
        {
            c.Ellipse(30, 22, 14, 12, StreetPalette.Hex(0xb8a070));
            c.Ellipse(31, 22, 12, 4, StreetPalette.Hex(0xd8c898));
            c.Line(35, 22, 38, 19, StreetPalette.Hex(0x8a7a50));
            c.Ellipse(32, 14, 11, 9, StreetPalette.Hex(0xa89060));
            c.Ellipse(33, 14, 9, 3, StreetPalette.Hex(0xc8b888));
        }

        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // Days scratched in chalk, five to a group with a stroke through the four.
    // Three groups of five to a row, so a long count reads as chalk on a wall and not as a fence.
    private static PixelCanvas PaintTally(int groups)
    {
        int rows = (groups + 2) / 3;
        PixelCanvas c = new(Math.Min(groups, 3) * 9, (rows * 9) - 1);
        Color chalk = new(0.9f, 0.89f, 0.83f, 0.62f);
        Color faint = new(0.9f, 0.89f, 0.83f, 0.28f);
        for (int g = 0; g < groups; g++)
        {
            int x = (g % 3) * 9;
            int y = (g / 3) * 9;
            for (int i = 0; i < 4; i++)
            {
                c.Line(x + (i * 2), y + 1, x + (i * 2), y + 6, chalk);
                c.Set(x + (i * 2) + 1, y + 2, faint);
            }

            c.Line(x - 1, y + 6, x + 7, y + 1, chalk);
        }

        return c;
    }

    private static PixelCanvas PaintPoster(int look, bool torn, bool faded)
    {
        PixelCanvas c = new(11, 15);
        Color[] papers = [StreetPalette.Hex(0xe0d0a0), StreetPalette.Hex(0xc8d8d0), StreetPalette.Hex(0xe8b8a0), StreetPalette.Hex(0xd8d8e8)];
        Color paper = papers[look % papers.Length];
        c.Rect(0, 0, 11, 15, paper);
        c.Rect(0, 0, 11, 1, paper.Lightened(0.15f));
        Color ink = StreetPalette.Hex(look % 2 == 0 ? 0x4a3030 : 0x2a3a4a);
        c.Rect(2, 2, 7, 2, ink);
        c.Rect(2, 6, 7, 1, ink.Lightened(0.2f));
        c.Rect(2, 8, 5, 1, ink.Lightened(0.2f));
        c.Rect(2, 10, 6, 1, ink.Lightened(0.2f));
        c.Rect(7, 11, 3, 3, look % 3 == 0 ? StreetPalette.Hex(0xb03a2e) : ink);
        if (torn)
        {
            for (int x = 0; x < 11; x++)
            {
                for (int y = 10 + ((x * 7) % 4); y < 15; y++)
                {
                    c.Put(x, y, new Color(0, 0, 0, 0));
                }
            }
        }

        c.Outline(StreetPalette.OutlineWarm);
        if (faded)
        {
            Color sun = StreetPalette.Hex(0xe8e0c8);
            for (int y = 0; y < c.Height; y++)
            {
                for (int x = 0; x < c.Width; x++)
                {
                    Color at = c.Get(x, y);
                    if (at.A > 0f)
                    {
                        c.Put(x, y, at.Lerp(sun, 0.6f) with { A = at.A });
                    }
                }
            }
        }

        return c;
    }

    private static PixelCanvas PaintBoards(int look)
    {
        PixelCanvas c = new(14, 14);
        StreetRamp wood = look == 1 ? StreetPalette.WoodGrey : StreetPalette.Wood;
        c.Line(0, 3 + look, 13, 2 + (look * 2), wood.Dark, 3);
        c.Line(0, 3 + look, 13, 2 + (look * 2), wood.Mid, 2);
        c.Line(0, 9, 13, 8 - look, wood.Dark, 3);
        c.Line(0, 9, 13, 8 - look, wood.Mid, 2);
        c.Line(1, 0, 12, 13, wood.Dark, 2);
        c.Set(2, 3 + look, StreetPalette.Steel.Light);
        c.Set(11, 8 - look, StreetPalette.Steel.Light);
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    private static PixelCanvas PaintSoot(int look)
    {
        PixelCanvas c = new(16, 14);
        SeededRandom random = new(8800 + look);
        for (int i = 0; i < 4; i++)
        {
            int x = 2 + (i * 3) + random.Int(0, 2);
            c.Ellipse(x - 2, 14 - (6 + random.Int(0, 6)), 5, 7 + random.Int(0, 6), new Color(0.05f, 0.04f, 0.05f, 0.28f));
        }

        c.Ellipse(1, 8, 14, 6, new Color(0.05f, 0.04f, 0.05f, 0.34f));
        return c;
    }

    private static PixelCanvas PaintSpark(int frame)
    {
        PixelCanvas c = new(9, 9);
        Color core = StreetPalette.Hex(0xe8f8ff);
        Color glow = StreetPalette.Hex(0x70c8ff);
        switch (frame)
        {
            case 0:
                c.Line(1, 7, 4, 4, glow);
                c.Line(4, 4, 6, 6, glow);
                c.Line(6, 6, 8, 1, core);
                break;
            case 1:
                c.Line(0, 3, 3, 5, glow);
                c.Line(3, 5, 5, 2, core);
                c.Line(5, 2, 8, 6, glow);
                break;
            default:
                c.Line(4, 0, 3, 4, core);
                c.Line(3, 4, 6, 5, glow);
                c.Line(6, 5, 5, 8, glow);
                break;
        }

        c.Set(4, 4, Colors.White);
        return c;
    }

    private static PixelCanvas PaintLamp(bool lit)
    {
        PixelCanvas c = new(8, 10);
        c.Rect(3, 6, 2, 4, StreetPalette.Iron.Mid);
        c.Rect(1, 1, 6, 6, lit ? StreetPalette.Hex(0xe84a3a) : StreetPalette.Hex(0x4a2a2a));
        c.Rect(1, 1, 6, 1, lit ? StreetPalette.Hex(0xff8a70) : StreetPalette.Hex(0x6a4040));
        c.Rect(2, 2, 2, 2, lit ? StreetPalette.Hex(0xffd0b0) : StreetPalette.Hex(0x5a3434));
        c.Outline(StreetPalette.Outline);
        return c;
    }

    // A long pennant that flies from the manor after the win, in the gold, blue and red of the three factions.
    private static PixelCanvas PaintVictory(int look)
    {
        PixelCanvas c = new(30, 14);
        StreetRamp cloth = StreetRamp.Of(FactionColors[Math.Clamp(look, 0, 2)]);
        c.Polygon([new Vector2I(0, 1), new Vector2I(29, 4), new Vector2I(22, 7), new Vector2I(29, 11), new Vector2I(0, 12)], cloth.Mid);
        c.Line(0, 1, 29, 4, cloth.Light);
        c.Line(0, 12, 29, 11, cloth.Dark);
        c.Rect(0, 0, 2, 14, StreetPalette.WoodDark.Mid);
        c.Ellipse(6, 4, 5, 5, StreetPalette.Hex(0xfff0b0));
        c.Outline(StreetPalette.OutlineWarm);
        return c;
    }

    // A tall faint column of light, drawn with additive blending.
    private static PixelCanvas PaintColumn(bool victory)
    {
        PixelCanvas c = new(24, 160);
        Color tint = victory ? new Color(1f, 0.9f, 0.55f) : new Color(1f, 0.8f, 0.5f);
        for (int y = 0; y < 160; y++)
        {
            float fade = y / 160f;
            float half = 3f + ((1f - fade) * 8f);
            for (int x = 0; x < 24; x++)
            {
                float d = Math.Abs(x + 0.5f - 12f);
                if (d > half)
                {
                    continue;
                }

                float soft = 1f - (d / half);
                c.Set(x, y, new Color(tint.R, tint.G, tint.B, 0.5f * fade * soft));
            }
        }

        return c;
    }
}
