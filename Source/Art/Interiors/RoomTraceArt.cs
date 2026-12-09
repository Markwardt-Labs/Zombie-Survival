namespace Markwardt.ZombieSurvival;

/// <summary>The paint of the traces people leave on a floor: a bedroll, a cooking pot with its tins and a dragged blood trail. Made on demand and kept in a small cache.</summary>
public static class RoomTraceArt
{
    private static readonly int cacheLimit = 48;

    private static readonly Dictionary<(RoomTraceKind, int, int, int), Texture2D> cache = [];

    private static readonly Color[] blankets = [new(0.3f, 0.38f, 0.28f), new(0.42f, 0.22f, 0.22f), new(0.24f, 0.3f, 0.45f), new(0.5f, 0.4f, 0.24f)];

    /// <summary>Returns the picture of a trace and where its top left corner goes on the floor.</summary>
    public static (Texture2D Texture, Vector2 Corner) Get(RoomTrace trace)
    {
        Vector2 run = trace.To - trace.At;
        (RoomTraceKind, int, int, int) key = trace.Kind == RoomTraceKind.BloodTrail ? (trace.Kind, trace.Seed % 4, (int)run.X, (int)run.Y) : (trace.Kind, trace.Seed % 8, 0, 0);
        if (!cache.TryGetValue(key, out Texture2D? texture))
        {
            if (cache.Count >= cacheLimit)
            {
                cache.Clear();
            }

            texture = (trace.Kind switch
            {
                RoomTraceKind.Bedroll => Bedroll(trace.Seed % 8),
                RoomTraceKind.CookPot => CookPot(trace.Seed % 8),
                _ => Trail(run, trace.Seed % 4),
            }).ToTexture();
            cache[key] = texture;
        }

        Vector2 corner = trace.Kind == RoomTraceKind.BloodTrail
            ? new Vector2(Math.Min(trace.At.X, trace.To.X) - 8f, Math.Min(trace.At.Y, trace.To.Y) - 6f)
            : trace.At - new Vector2(texture.GetWidth() / 2f, texture.GetHeight() / 2f);
        return (texture, corner.Round());
    }

    /// <summary>Paints a bedroll with a lumpy pillow, a turned down corner and the strap it was rolled with, and for some a book or a bundled coat beside it.</summary>
    public static PixelCanvas Bedroll(int variant)
    {
        PixelCanvas c = new(46, 20);
        Color blanket = blankets[variant % blankets.Length];
        Color sheet = new(0.75f, 0.72f, 0.64f);
        bool flipped = variant >= 4;
        c.Ellipse(1, 5, 40, 14, new Color(0f, 0f, 0f, 0.28f));

        // A mat with rounded ends under the blanket.
        Color mat = new(0.28f, 0.26f, 0.2f);
        c.Rect(4, 3, 32, 14, mat);
        c.Rect(2, 5, 36, 10, mat);
        int from = flipped ? 3 : 12;
        c.Rect(from, 4, 24, 12, blanket);
        c.Rect(from, 4, 24, 2, blanket.Lightened(0.2f));
        c.Rect(from, 14, 24, 2, blanket.Darkened(0.35f));

        // Folds across the blanket and the corner somebody threw back.
        c.Line(from + 6, 6, from + 10, 13, blanket.Darkened(0.25f));
        c.Line(from + 7, 6, from + 11, 13, blanket.Lightened(0.16f));
        c.Line(from + 16, 5, from + 14, 11, blanket.Darkened(0.2f));
        int corner = flipped ? from + 23 : from;
        int lean = flipped ? -1 : 1;
        c.Polygon([new Vector2I(corner, 4), new Vector2I(corner + (lean * 8), 4), new Vector2I(corner, 11)], sheet);
        c.Line(corner + (lean * 8), 4, corner, 11, blanket.Darkened(0.4f));
        int pillow = flipped ? 28 : 3;
        c.Ellipse(pillow, 5, 9, 10, sheet.Darkened(0.15f));
        c.Ellipse(pillow + 1, 5, 7, 8, sheet.Lightened(0.15f));
        int strap = flipped ? 6 : 31;
        c.Rect(strap, 4, 2, 12, new Color(0.18f, 0.13f, 0.1f));
        if (variant % 2 == 0)
        {
            c.Rect(39, 12, 6, 5, new Color(0.45f, 0.18f, 0.16f));
            c.Rect(39, 16, 6, 1, new Color(0.85f, 0.82f, 0.72f));
        }
        else
        {
            c.Ellipse(36, 2, 9, 6, blanket.Darkened(0.4f));
            c.Line(38, 4, 43, 5, blanket.Darkened(0.1f));
        }

        return c;
    }

    /// <summary>Paints a pot on a ring of stones with a few tins, warm embers under it for some.</summary>
    public static PixelCanvas CookPot(int variant)
    {
        PixelCanvas c = new(32, 18);
        Color stone = new(0.42f, 0.4f, 0.42f);
        c.Ellipse(3, 11, 18, 6, new Color(0f, 0f, 0f, 0.3f));
        foreach ((int x, int y) in new[] { (2, 11), (6, 14), (13, 15), (18, 12), (4, 8), (16, 8) })
        {
            c.Rect(x, y, 4, 3, stone);
            c.Rect(x, y, 4, 1, stone.Lightened(0.2f));
        }

        Color embers = variant % 2 == 0 ? new Color(0.95f, 0.45f, 0.12f) : new Color(0.2f, 0.18f, 0.18f);
        c.Rect(7, 12, 9, 2, embers);
        Color iron = new(0.2f, 0.2f, 0.24f);
        c.Rect(6, 5, 11, 7, iron);
        c.Rect(7, 12, 9, 1, iron);
        c.Rect(5, 4, 13, 2, iron.Lightened(0.35f));
        c.Rect(7, 7, 1, 4, iron.Lightened(0.25f));
        c.Line(5, 5, 11, 0, iron.Lightened(0.2f));
        c.Line(11, 0, 17, 5, iron.Lightened(0.2f));
        for (int i = 0; i < 1 + (variant % 3); i++)
        {
            int x = 22 + (i * 3);
            int y = 9 + (i % 2 * 4);
            c.Rect(x, y, 4, 5, new Color(0.62f, 0.64f, 0.68f));
            c.Rect(x, y + 1, 4, 2, i % 2 == 0 ? new Color(0.62f, 0.24f, 0.2f) : new Color(0.3f, 0.48f, 0.3f));
        }

        return c;
    }

    /// <summary>Paints a trail of drips and drag marks along a run from a doorway, thick at the end where it stopped.</summary>
    public static PixelCanvas Trail(Vector2 run, int variant)
    {
        int width = (int)Math.Abs(run.X) + 16;
        int height = (int)Math.Abs(run.Y) + 12;
        PixelCanvas c = new(width, height);
        SeededRandom random = SeededRandom.From(variant, 9731);
        Vector2 from = new(run.X >= 0f ? 8f : width - 8f, run.Y >= 0f ? 6f : height - 6f);
        Vector2 to = from + run;
        Color wet = new(0.3f, 0.04f, 0.05f, 0.85f);
        Color dry = new(0.2f, 0.05f, 0.05f, 0.65f);
        float length = run.Length();
        Vector2 across = new Vector2(-run.Y, run.X) / Math.Max(1f, length);
        for (float d = 0f; d < length; d += 5f)
        {
            float t = d / Math.Max(1f, length);
            Vector2 at = from.Lerp(to, t) + (across * (MathF.Sin((d * 0.09f) + variant) * 3f));
            int size = random.Chance(0.35f) ? 4 : 2;
            c.Ellipse((int)at.X - (size / 2), (int)at.Y - 1, size + 1, Math.Max(2, size - 1), t > 0.6f ? wet : dry);

            // Two heels or fingers dragged alongside.
            if (random.Chance(0.55f))
            {
                Vector2 smear = at + (across * (random.Chance(0.5f) ? 4f : -4f));
                Vector2 tail = smear + (run / Math.Max(1f, length) * 4f);
                c.Line((int)smear.X, (int)smear.Y, (int)tail.X, (int)tail.Y, dry);
            }
        }

        c.Ellipse((int)to.X - 6, (int)to.Y - 3, 12, 6, wet);
        c.Ellipse((int)to.X - 3, (int)to.Y - 2, 6, 3, new Color(0.4f, 0.06f, 0.07f, 0.9f));
        return c;
    }
}
