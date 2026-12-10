namespace Markwardt.ZombieSurvival;

/// <summary>Paints the creatures that only live indoors and what they leave there: the mouse and its hole, the spider and its web. Every animal faces right.</summary>
public static class IndoorArt
{
    /// <summary>The number of frames of a mouse: sitting, sniffing and two of running.</summary>
    public static readonly int MouseFrames = 4;

    private static readonly Dictionary<string, Texture2D> textures = [];

    /// <summary>Returns a frame of a mouse in one of two coats.</summary>
    public static Texture2D MouseTexture(int variant, int frame)
        => Cached($"mouse:{variant}:{frame}", () => Mouse(variant, frame));

    /// <summary>Returns the mouse hole.</summary>
    public static Texture2D HoleTexture()
        => Cached("hole", Hole);

    /// <summary>Returns the spider, its legs drawn in or spread.</summary>
    public static Texture2D SpiderTexture(int frame)
        => Cached($"spider:{frame}", () => Spider(frame));

    /// <summary>Returns a web for the top left corner of a room.</summary>
    public static Texture2D WebTexture(int variant)
        => Cached($"web:{variant}", () => Web(variant));

    /// <summary>Paints a mouse, 11 by 6.</summary>
    public static PixelCanvas Mouse(int variant, int frame)
    {
        PixelCanvas c = new(11, 6);
        Color coat = variant == 1 ? StreetPalette.Hex(0x8a6a48) : StreetPalette.Hex(0x7a7678);
        Color light = coat.Highlighted(0.25f);
        Color dark = coat.Shadowed(0.35f);
        Color skin = StreetPalette.Hex(0xc89088);
        int tail = frame == 1 ? 3 : 4;
        c.Line(0, tail, 2, 4, skin);
        c.Rect(3, 2, 5, 3, coat);
        c.Rect(4, 1, 3, 1, coat);
        c.Rect(4, 2, 3, 1, light);
        int nose = frame == 1 ? 1 : 2;
        c.Rect(7, nose, 3, 3, coat);
        c.Set(10, nose + 2, skin);
        c.Set(7, nose - 1, skin);
        c.Set(9, nose + 1, StreetPalette.Hex(0x141014));
        int stride = frame == 3 ? 1 : 0;
        c.Set(3 + stride, 5, dark);
        c.Set(7 - stride, 5, dark);
        if (frame >= 2)
        {
            c.Set(4 - stride, 5, dark);
            c.Set(8 - (2 * stride), 5, dark);
        }

        return c;
    }

    /// <summary>Paints a hole gnawed at the foot of a wall, 11 by 9, with crumbs of plaster.</summary>
    public static PixelCanvas Hole()
    {
        PixelCanvas c = new(11, 9);
        Color rim = StreetPalette.Hex(0x4a382c);
        Color black = StreetPalette.Hex(0x0c0808);
        c.Rect(2, 2, 7, 7, rim);
        c.Rect(3, 1, 5, 1, rim);
        c.Rect(3, 3, 5, 6, black);
        c.Rect(4, 2, 3, 1, black);
        c.Set(0, 8, StreetPalette.Hex(0xc8bca8));
        c.Set(1, 8, StreetPalette.Hex(0xa89c88));
        c.Set(9, 8, StreetPalette.Hex(0xc8bca8));
        c.Set(10, 8, StreetPalette.Hex(0x8a7e6c));
        return c;
    }

    /// <summary>Paints a spider hanging head down, 9 by 8.</summary>
    public static PixelCanvas Spider(int frame)
    {
        PixelCanvas c = new(9, 8);
        Color body = StreetPalette.Hex(0x1c1418);
        Color leg = StreetPalette.Hex(0x3a2c30);
        int spread = frame == 0 ? 0 : 1;
        for (int i = 0; i < 3; i++)
        {
            int y = 1 + (i * 2);
            c.Line(3, 3, 1 - spread, y + spread, leg);
            c.Line(5, 3, 7 + spread, y + spread, leg);
        }

        c.Rect(3, 1, 3, 4, body);
        c.Rect(4, 0, 1, 1, body);
        c.Rect(3, 5, 3, 2, body.Highlighted(0.12f));
        c.Set(4, 2, StreetPalette.Hex(0xa83830));
        return c;
    }

    /// <summary>Paints a cobweb for the top left corner of a wall, 30 by 26: threads from the corner and sagging rings between them.</summary>
    public static PixelCanvas Web(int variant)
    {
        PixelCanvas c = new(30, 26);
        Color thread = new(0.86f, 0.88f, 0.9f, 0.5f);
        Color faint = new(0.86f, 0.88f, 0.9f, 0.32f);
        Vector2I[] ends = [new(29, 0), new(27, 11), new(19, 21), new(10, 25), new(0, 25)];
        foreach (Vector2I end in ends)
        {
            c.Line(0, 0, end.X, end.Y, thread);
        }

        foreach (float share in variant == 0 ? new[] { 0.34f, 0.56f, 0.8f } : new[] { 0.28f, 0.46f, 0.66f, 0.9f })
        {
            for (int i = 0; i + 1 < ends.Length; i++)
            {
                Vector2 a = (Vector2)ends[i] * share;
                Vector2 b = (Vector2)ends[i + 1] * share;
                Vector2 sag = (a + b) * 0.44f;
                c.Line((int)a.X, (int)a.Y, (int)sag.X, (int)sag.Y, faint);
                c.Line((int)sag.X, (int)sag.Y, (int)b.X, (int)b.Y, faint);
            }
        }

        return c;
    }

    private static Texture2D Cached(string key, Func<PixelCanvas> paint)
    {
        if (!textures.TryGetValue(key, out Texture2D? texture))
        {
            texture = paint().ToTexture();
            textures[key] = texture;
        }

        return texture;
    }
}
