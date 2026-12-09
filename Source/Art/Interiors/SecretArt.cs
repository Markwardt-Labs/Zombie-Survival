namespace Markwardt.ZombieSurvival;

/// <summary>Paints the overlay of a secret on the furniture that hides it: a few pixels of a different colour and some scuff marks, drawn only where the furniture itself is opaque. It looks the same before and after the stash is found.</summary>
public static class SecretArt
{
    private static readonly Dictionary<string, Texture2D> cache = [];

    /// <summary>Returns the overlay of a prop that hides a secret, in the size of the prop.</summary>
    public static Texture2D Overlay(PropDef def, int propSeed, SecretKind kind)
    {
        string key = $"{def.Id}:{propSeed % InteriorArt.Variants(def.Id)}:{kind}";
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            texture = Paint(def, propSeed, kind).ToTexture();
            cache[key] = texture;
        }

        return texture;
    }

    /// <summary>Paints the overlay of a prop that hides a secret.</summary>
    public static PixelCanvas Paint(PropDef def, int propSeed, SecretKind kind)
    {
        PixelCanvas baseArt = InteriorArt.Prop(def.Id, propSeed % InteriorArt.Variants(def.Id));
        PixelCanvas canvas = new(def.Width, def.Height);
        RandomNumberGenerator random = new() { Seed = (ulong)(((def.Id.GetHashCode(StringComparison.Ordinal) & 0xffffff) * 31) + (int)kind + (propSeed % 3)) };
        Hint(canvas, baseArt, kind, def.Placement, random);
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
}
