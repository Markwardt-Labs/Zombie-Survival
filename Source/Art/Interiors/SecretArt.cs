namespace Markwardt.ZombieSurvival;

/// <summary>Paints the overlay of a secret on the furniture that hides it: before it is found only a few pixels of a different colour and some scuff marks, after it a dark compartment with something glinting in it. Both are drawn only where the furniture itself is opaque.</summary>
public static class SecretArt
{
    private static readonly Dictionary<string, Texture2D> cache = [];

    private static readonly Color cavity = new(0.08f, 0.065f, 0.1f);

    private static readonly Color cavityEdge = new(0.2f, 0.16f, 0.2f);

    private static readonly Color gold = new(0.92f, 0.78f, 0.28f);

    private static readonly Color paper = new(0.9f, 0.86f, 0.74f);

    /// <summary>Returns the overlay of a prop that hides a secret, in the size of the prop, found or not.</summary>
    public static Texture2D Overlay(PropDef def, int propSeed, SecretKind kind, bool found)
    {
        string key = $"{def.Id}:{propSeed % 3}:{kind}:{found}";
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(def, propSeed, kind, found).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints the overlay of a prop that hides a secret.</summary>
    public static PixelCanvas Paint(PropDef def, int propSeed, SecretKind kind, bool found)
    {
        PixelCanvas baseArt = InteriorArt.Prop(def.Id, propSeed % 3);
        PixelCanvas canvas = new(def.Width, def.Height);
        RandomNumberGenerator random = new() { Seed = (ulong)(((def.Id.GetHashCode(StringComparison.Ordinal) & 0xffffff) * 31) + (int)kind + (propSeed % 3)) };
        if (found)
        {
            Open(canvas, baseArt, kind, def.Placement, random);
        }
        else
        {
            Hint(canvas, baseArt, kind, def.Placement, random);
        }

        return canvas;
    }

    private static bool Solid(PixelCanvas art, int x, int y)
        => art.Get(x, y).A > 0.5f;

    private static void Mark(PixelCanvas canvas, PixelCanvas art, int x, int y, Color color)
    {
        if (Solid(art, x, y))
        {
            canvas.Put(x, y, color);
        }
    }

    private static void Fill(PixelCanvas canvas, PixelCanvas art, int x, int y, int width, int height, Color color)
    {
        for (int py = y; py < y + height; py++)
        {
            for (int px = x; px < x + width; px++)
            {
                Mark(canvas, art, px, py, color);
            }
        }
    }

    private static void Hint(PixelCanvas canvas, PixelCanvas art, SecretKind kind, PropPlacement placement, RandomNumberGenerator random)
    {
        int w = canvas.Width;
        int h = canvas.Height;
        int x = Math.Clamp((int)(w * random.RandfRange(0.25f, 0.7f)), 1, Math.Max(1, w - 4));
        int y = Math.Clamp((int)(h * random.RandfRange(0.3f, 0.65f)), 1, Math.Max(1, h - 4));
        switch (kind)
        {
            case SecretKind.Bookcase:
                // One book stands out of line and a different colour.
                Fill(canvas, art, x, y, 2, 4, new Color(0.78f, 0.28f, 0.22f));
                Mark(canvas, art, x, y, new Color(0.92f, 0.76f, 0.34f));
                break;
            case SecretKind.Rug or SecretKind.Hatch:
                // A corner that sits a little high and a worn line across it.
                Fill(canvas, art, x, y, 3, 1, new Color(0.86f, 0.78f, 0.6f));
                Mark(canvas, art, x + 1, y + 1, new Color(0.3f, 0.24f, 0.2f));
                Mark(canvas, art, x + 4, y + 1, new Color(0.3f, 0.24f, 0.2f));
                break;
            default:
                Mark(canvas, art, x, y, new Color(0.84f, 0.8f, 0.7f));
                Mark(canvas, art, x + 1, y + 1, new Color(0.84f, 0.8f, 0.7f));
                Mark(canvas, art, x + 3, y, new Color(0.6f, 0.58f, 0.52f));
                break;
        }

        if (placement is PropPlacement.Back or PropPlacement.Floor)
        {
            // Scuff marks where something heavy was dragged.
            Color scuff = new(0.1f, 0.08f, 0.08f, 0.6f);
            int sx = Math.Clamp(w - 12 - random.RandiRange(0, Math.Max(1, w / 3)), 1, Math.Max(1, w - 8));
            for (int i = 0; i < 6; i++)
            {
                Mark(canvas, art, sx + i, h - 1 - (i / 3), scuff);
            }

            for (int i = 0; i < 4; i++)
            {
                Mark(canvas, art, sx + 3 + i, h - 3 + (i / 2), scuff);
            }
        }
    }

    private static void Open(PixelCanvas canvas, PixelCanvas art, SecretKind kind, PropPlacement placement, RandomNumberGenerator random)
    {
        int w = canvas.Width;
        int h = canvas.Height;
        switch (kind)
        {
            case SecretKind.Rug or SecretKind.Hatch:
                int hw = Math.Max(10, (int)(w * 0.42f));
                int hh = Math.Max(6, (int)(h * 0.6f));
                int hx = (w - hw) / 2;
                int hy = (h - hh) / 2;
                Fill(canvas, art, hx, hy, hw, hh, new Color(0.17f, 0.12f, 0.09f));
                for (int px = hx + 3; px < hx + hw - 1; px += 4)
                {
                    Fill(canvas, art, px, hy, 1, hh, new Color(0.3f, 0.22f, 0.15f));
                }

                Fill(canvas, art, hx, hy, hw, 1, new Color(0.45f, 0.34f, 0.22f));
                Mark(canvas, art, hx + (hw / 2), hy + (hh / 2), new Color(0.75f, 0.7f, 0.6f));
                Fill(canvas, art, hx + hw, hy, Math.Max(1, w / 12), hh, new Color(0.78f, 0.7f, 0.52f));
                if (kind == SecretKind.Hatch)
                {
                    Fill(canvas, art, hx + 2, hy + 2, hw - 4, hh - 4, cavity);
                    Mark(canvas, art, hx + (hw / 2), hy + (hh / 2), gold);
                }

                break;
            case SecretKind.Morgue:
                int dw = (int)(w * 0.72f);
                int dh = Math.Max(5, (int)(h * 0.22f));
                int dx = (w - dw) / 2;
                int dy = (int)(h * 0.45f);
                Fill(canvas, art, dx, dy - 2, dw, 2, cavity);
                Fill(canvas, art, dx, dy, dw, dh, new Color(0.66f, 0.7f, 0.74f));
                Fill(canvas, art, dx, dy, dw, 1, new Color(0.9f, 0.93f, 0.96f));
                Fill(canvas, art, dx + 2, dy + 2, dw - 4, dh - 3, new Color(0.84f, 0.84f, 0.88f));
                Mark(canvas, art, dx + (dw / 2), dy + 2, gold);
                Mark(canvas, art, dx + (dw / 2) + 2, dy + 3, paper);
                break;
            default:
                int cw = kind == SecretKind.Bookcase ? Math.Max(6, w / 5) : Math.Max(8, (int)(w * 0.5f));
                int ch = placement == PropPlacement.Wall ? Math.Max(6, (int)(h * 0.6f)) : Math.Max(10, (int)(h * 0.72f));
                int cx = kind == SecretKind.Bookcase ? w - cw - 2 : (w - cw) / 2;
                int cy = placement == PropPlacement.Wall ? (h - ch) / 2 : Math.Max(2, (int)(h * 0.12f));
                Fill(canvas, art, cx - 1, cy - 1, cw + 2, ch + 2, cavityEdge);
                Fill(canvas, art, cx, cy, cw, ch, cavity);
                for (int py = cy + 3; py < cy + ch - 1; py += 5)
                {
                    Fill(canvas, art, cx + 1, py, cw - 2, 1, new Color(0.16f, 0.13f, 0.17f));
                }

                switch (kind)
                {
                    case SecretKind.Server:
                        for (int i = 0; i < 3; i++)
                        {
                            Mark(canvas, art, cx + 2 + (i * 2), cy + 2, i == 1 ? new Color(0.62f, 0.2f, 0.18f) : new Color(0.24f, 0.5f, 0.3f));
                        }

                        break;
                    case SecretKind.Locker:
                        Fill(canvas, art, cx - 3, cy, 2, ch, new Color(0.36f, 0.4f, 0.28f));
                        break;
                    case SecretKind.Safe:
                        Fill(canvas, art, cx + cw, cy, 3, ch, new Color(0.62f, 0.66f, 0.7f));
                        Mark(canvas, art, cx + cw + 1, cy + (ch / 2), new Color(0.9f, 0.9f, 0.92f));
                        break;
                    case SecretKind.Reliquary:
                        Fill(canvas, art, cx + (cw / 2) - 1, cy + 2, 2, ch - 6, new Color(0.34f, 0.26f, 0.12f));
                        break;
                }

                Mark(canvas, art, cx + 2, cy + ch - 3, gold);
                Mark(canvas, art, cx + 3, cy + ch - 3, gold);
                Mark(canvas, art, cx + cw - 3, cy + ch - 2, paper);
                Mark(canvas, art, cx + (cw / 2), cy + ch - 4, random.Randf() < 0.5f ? gold : paper);
                break;
        }
    }
}
