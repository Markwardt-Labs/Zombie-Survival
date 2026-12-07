namespace Markwardt.ZombieSurvival;

/// <summary>Paints the pieces of the street encounters that the street prop catalog has no picture for. Every picture is a <see cref="PixelCanvas"/> with its feet at the bottom middle.</summary>
public static partial class EncounterPaint
{
    private static readonly Color ink = new(0.08f, 0.07f, 0.09f);

    private static readonly Color steel = new(0.46f, 0.48f, 0.52f);

    private static readonly Color rust = new(0.55f, 0.3f, 0.18f);

    /// <summary>Paints a fuse box on a short post: dark and dead until the breaker is thrown, with a green lamp once it is, and its door ajar after the road opens.</summary>
    public static PixelCanvas FuseBox(bool powered, bool opened)
    {
        PixelCanvas canvas = new(18, 26);
        canvas.Rect(8, 14, 3, 12, steel.Darkened(0.4f));
        canvas.Bevel(2, 2, 14, 15, new Color(0.34f, 0.4f, 0.36f));
        canvas.Frame(2, 2, 14, 15, ink);
        canvas.Rect(4, 4, 10, 9, opened ? new Color(0.1f, 0.1f, 0.12f) : new Color(0.27f, 0.32f, 0.29f));
        canvas.Rect(5, 6, 3, 1, new Color(0.7f, 0.65f, 0.3f));
        canvas.Rect(10, 6, 3, 1, new Color(0.7f, 0.65f, 0.3f));
        Color lamp = powered ? new Color(0.35f, 0.95f, 0.4f) : new Color(0.75f, 0.15f, 0.12f);
        canvas.Rect(7, 9, 4, 2, lamp);
        canvas.Rect(7, 8, 4, 1, lamp.WithAlpha(0.35f));
        canvas.Rect(0, 25, 18, 1, new Color(0f, 0f, 0f, 0.3f));
        return canvas;
    }

    /// <summary>Paints the breaker crate: a wooden crate with a lever on the side that points down until it is thrown.</summary>
    public static PixelCanvas SwitchCrate(bool thrown)
    {
        PixelCanvas canvas = new(30, 26);
        Color wood = new(0.5f, 0.36f, 0.22f);
        canvas.Bevel(2, 8, 26, 17, wood);
        canvas.Frame(2, 8, 26, 17, ink);
        canvas.Line(3, 9, 27, 24, wood.Darkened(0.3f));
        canvas.Line(27, 9, 3, 24, wood.Darkened(0.3f));
        canvas.Rect(10, 1, 10, 8, new Color(0.3f, 0.32f, 0.34f));
        canvas.Frame(10, 1, 10, 8, ink);
        canvas.Rect(14, thrown ? 2 : 5, 2, 3, thrown ? new Color(0.9f, 0.8f, 0.3f) : new Color(0.8f, 0.2f, 0.15f));
        canvas.Rect(12, 3, 1, 1, thrown ? new Color(0.35f, 0.95f, 0.4f) : new Color(0.4f, 0.12f, 0.1f));
        return canvas;
    }

    /// <summary>Paints the gate of a pen: a frame of chain link shut against the post, or swung out wide when the latch is open.</summary>
    public static PixelCanvas PenGate(bool opened)
    {
        PixelCanvas canvas = new(26, 34);
        Color wire = new(0.62f, 0.64f, 0.68f);
        canvas.Rect(0, 4, 3, 30, steel.Darkened(0.3f));
        if (opened)
        {
            canvas.Line(3, 6, 22, 30, wire, 2);
            canvas.Line(3, 30, 22, 30, wire.Darkened(0.2f), 1);
            canvas.Line(3, 6, 3, 30, wire.Darkened(0.2f), 1);
            for (int i = 0; i < 6; i++)
            {
                canvas.Line(5 + (i * 3), 8 + (i * 4), 5 + (i * 3), 30, wire.WithAlpha(0.5f));
            }

            return canvas;
        }

        canvas.Frame(3, 6, 20, 26, wire);
        for (int i = 0; i < 20; i += 4)
        {
            canvas.Line(3 + i, 6, 23, 6 + (20 - i), wire.WithAlpha(0.55f));
            canvas.Line(23 - i, 6, 3, 6 + (20 - i), wire.WithAlpha(0.55f));
        }

        canvas.Rect(20, 17, 4, 4, new Color(0.9f, 0.75f, 0.25f));
        canvas.Frame(20, 17, 4, 4, ink);
        canvas.Rect(23, 4, 3, 30, steel.Darkened(0.3f));
        return canvas;
    }

    /// <summary>Paints a dog on four legs facing right, in one of four coats chosen by a seed.</summary>
    public static PixelCanvas Dog(int seed, bool sitting)
    {
        Color[] coats = [new Color(0.62f, 0.44f, 0.26f), new Color(0.2f, 0.18f, 0.18f), new Color(0.78f, 0.7f, 0.55f), new Color(0.5f, 0.5f, 0.52f)];
        Color fur = coats[Math.Abs(seed) % coats.Length];
        PixelCanvas canvas = new(26, 18);
        int top = sitting ? 5 : 3;
        canvas.Rect(5, top + 4, 14, 6, fur);
        canvas.Rect(6, top + 3, 12, 1, fur.Lightened(0.15f));
        canvas.Rect(17, top, 7, 7, fur);
        canvas.Rect(22, top + 3, 4, 3, fur.Darkened(0.2f));
        canvas.Set(25, top + 3, ink);
        canvas.Rect(17, top - 2, 2, 4, fur.Darkened(0.3f));
        canvas.Set(21, top + 2, ink);
        canvas.Rect(17, top + 6, 6, 1, new Color(0.75f, 0.15f, 0.12f));
        canvas.Line(5, top + 4, 2, top, fur.Darkened(0.1f), 2);
        for (int x = 6; x <= 16; x += 5)
        {
            canvas.Rect(x, top + 10, 2, 17 - (top + 10), fur.Darkened(0.2f));
        }

        canvas.Rect(7, top + 8, 10, 1, fur.Darkened(0.2f));
        return canvas;
    }

    /// <summary>Paints the aerial of a car: a thin mast with a small tip.</summary>
    public static PixelCanvas Aerial()
    {
        PixelCanvas canvas = new(5, 24);
        canvas.Rect(2, 4, 1, 20, steel.Lightened(0.2f));
        canvas.Rect(1, 2, 3, 3, new Color(0.85f, 0.25f, 0.2f));
        canvas.Rect(2, 0, 1, 2, new Color(1f, 0.6f, 0.4f));
        return canvas;
    }

    /// <summary>Paints a roadside memorial: a stone with photographs, ribbons and withered flowers; lit candles come from <see cref="Candles"/> once it is tended.</summary>
    public static PixelCanvas Shrine(int seed, bool tended)
    {
        PixelCanvas canvas = new(40, 40);
        Color stone = new(0.56f, 0.55f, 0.55f);
        canvas.Bevel(8, 22, 24, 17, stone);
        canvas.Bevel(11, 12, 18, 11, stone.Lightened(0.05f));
        canvas.Rect(17, 2, 6, 11, stone.Darkened(0.05f));
        canvas.Rect(14, 5, 12, 4, stone.Darkened(0.05f));
        canvas.Frame(8, 22, 24, 17, ink.WithAlpha(0.6f));
        Color[] frames = [new Color(0.55f, 0.4f, 0.22f), new Color(0.3f, 0.3f, 0.34f), new Color(0.6f, 0.5f, 0.3f)];
        for (int i = 0; i < 3; i++)
        {
            int x = 11 + (i * 7);
            canvas.Rect(x, 25, 6, 8, frames[(Math.Abs(seed) + i) % frames.Length]);
            canvas.Rect(x + 1, 26, 4, 6, new Color(0.85f, 0.82f, 0.75f));
            canvas.Rect(x + 2, 27, 2, 2, new Color(0.5f, 0.36f, 0.3f));
            canvas.Rect(x + 1, 30, 4, 2, new Color(0.35f, 0.4f, 0.5f));
        }

        Color[] flowers = tended ? [new Color(0.95f, 0.4f, 0.4f), new Color(0.95f, 0.85f, 0.3f), new Color(0.95f, 0.95f, 0.95f)] : [new Color(0.5f, 0.38f, 0.28f), new Color(0.45f, 0.4f, 0.3f), new Color(0.4f, 0.34f, 0.28f)];
        for (int i = 0; i < 6; i++)
        {
            canvas.Rect(9 + (i * 4), 35, 2, 3, flowers[i % flowers.Length]);
            canvas.Set(10 + (i * 4), 37, new Color(0.25f, 0.4f, 0.22f));
        }

        canvas.Rect(19, 6, 2, 2, new Color(0.8f, 0.2f, 0.2f));
        canvas.Rect(0, 39, 40, 1, new Color(0f, 0f, 0f, 0.25f));
        return canvas;
    }

    /// <summary>Paints the valve of a gas pipe: a stand with a red wheel that is turned shut or lies open.</summary>
    public static PixelCanvas Valve(bool shut)
    {
        PixelCanvas canvas = new(18, 22);
        canvas.Rect(8, 8, 3, 14, steel.Darkened(0.2f));
        canvas.Rect(4, 18, 11, 4, steel.Darkened(0.35f));
        canvas.Ellipse(2, 1, 15, 9, shut ? new Color(0.3f, 0.7f, 0.35f) : new Color(0.8f, 0.2f, 0.16f));
        canvas.Ellipse(5, 3, 9, 5, new Color(0f, 0f, 0f, 0f));
        canvas.Rect(8, 4, 3, 1, ink);
        canvas.Line(9, 1, 9, 9, ink.WithAlpha(0.6f));
        canvas.Line(2, 5, 16, 5, ink.WithAlpha(0.6f));
        return canvas;
    }

    /// <summary>Paints a fallen cable lying in a loose curve over the ground, live and bright or dead and grey.</summary>
    public static PixelCanvas Cable(bool dead, int seed)
    {
        PixelCanvas canvas = new(84, 22);
        Color wire = dead ? new Color(0.2f, 0.2f, 0.22f) : new Color(0.1f, 0.1f, 0.12f);
        int y = 11;
        int x = 2;
        int step = 0;
        while (x < 80)
        {
            int nx = x + 7 + (Math.Abs(seed + step) % 4);
            int ny = Math.Clamp(y + (((seed + (step * 5)) % 5) - 2) * 2, 4, 17);
            canvas.Line(x, y, nx, ny, wire, 2);
            x = nx;
            y = ny;
            step++;
        }

        canvas.Rect(0, 9, 4, 5, rust);
        canvas.Rect(80, y - 1, 4, 4, rust);
        if (!dead)
        {
            canvas.Rect(81, y - 2, 2, 2, new Color(1f, 0.95f, 0.5f));
        }

        return canvas;
    }
}
