namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    private static readonly Color straw = new(0.82f, 0.62f, 0.26f);

    /// <summary>Paints a snapped post with a board nailed over its head for a cat to sit on, and the satchel at its foot, shut or turned out.</summary>
    public static PixelCanvas CatPost(int seed, bool emptied)
        => Cached($"catpost:{seed % 3}:{emptied}", () =>
        {
            PixelCanvas canvas = new(34, 42);
            Color timber = seed % 3 == 0 ? wood : wood.Darkened(0.18f);
            canvas.Rect(8, 40, 22, 2, shade);
            canvas.Bevel(14, 6, 6, 35, timber);
            canvas.Frame(14, 6, 6, 35, ink);
            canvas.Line(16, 14, 16, 22, timber.Darkened(0.35f));
            canvas.Line(18, 28, 18, 36, timber.Darkened(0.35f));
            canvas.Line(14, 24, 4, 38, timber.Darkened(0.25f), 2);
            canvas.Bevel(7, 3, 20, 4, timber.Lightened(0.12f));
            canvas.Frame(7, 3, 20, 4, ink);
            canvas.Line(10, 2, 14, 2, new Color(0.72f, 0.2f, 0.16f));
            Color leather = new(0.42f, 0.24f, 0.18f);
            if (emptied)
            {
                canvas.Bevel(20, 34, 11, 7, leather);
                canvas.Frame(20, 34, 11, 7, ink);
                canvas.Rect(21, 35, 9, 2, ink);
                canvas.Bevel(28, 38, 6, 3, leather.Lightened(0.15f));
                canvas.Rect(2, 39, 5, 2, paper);
                canvas.Rect(9, 40, 3, 1, paper);
            }
            else
            {
                canvas.Bevel(20, 31, 12, 10, leather);
                canvas.Frame(20, 31, 12, 10, ink);
                canvas.Rect(20, 31, 12, 4, leather.Lightened(0.15f));
                canvas.Rect(25, 34, 2, 3, new Color(0.86f, 0.74f, 0.3f));
                canvas.Line(22, 31, 20, 20, leather);
                canvas.Line(29, 31, 20, 20, leather);
            }

            return canvas;
        });

    /// <summary>Draws a street cat of a coat in one of its frames (see <see cref="CritterArt"/>), standing on a point.</summary>
    public static void Cat(CanvasItem canvas, Vector2 foot, int coat, int frame, bool faceLeft)
    {
        Texture2D texture = CritterArt.Texture(CritterArt.Key(CritterKind.Cat, coat, frame));
        Vector2 size = texture.GetSize();
        Vector2 at = new(MathF.Round(foot.X - (size.X / 2f)), MathF.Round(foot.Y - size.Y));
        canvas.DrawTextureRect(texture, new Rect2(at, faceLeft ? new Vector2(-size.X, size.Y) : size), false);
    }

    /// <summary>Returns a color that shows as it is through the dark of the night.</summary>
    private static Color Lit(CanvasItem canvas, Color color)
    {
        float lift = canvas is EncounterEffect effect ? effect.Lift : 1f;
        return new Color(color.R * lift, color.G * lift, color.B * lift, color.A);
    }

    /// <summary>Draws a pair of eyes that catch what little light there is.</summary>
    public static void Eyes(CanvasItem canvas, Vector2 left)
    {
        Color shine = Lit(canvas, new Color(0.78f, 1f, 0.5f));
        Vector2 at = left.Round();
        canvas.DrawRect(new Rect2(at, new Vector2(1f, 1f)), shine);
        canvas.DrawRect(new Rect2(at + new Vector2(2f, 0f), new Vector2(1f, 1f)), shine);
    }

    /// <summary>Paints a straw hive down on the walk beside its broken shelf: whole with the comb showing, or tipped over and scraped out.</summary>
    public static PixelCanvas Hive(int seed, bool robbed)
        => Cached($"hive:{seed % 3}:{robbed}", () =>
        {
            PixelCanvas canvas = new(34, 24);
            Color comb = new(0.96f, 0.72f, 0.16f);
            canvas.Rect(4, 22, 28, 2, shade);
            canvas.Bevel(1, 19, 14, 3, wood.Darkened(0.2f));
            canvas.Frame(1, 19, 14, 3, ink);
            if (robbed)
            {
                canvas.Ellipse(10, 10, 20, 13, straw.Darkened(0.15f));
                for (int y = 13; y <= 20; y += 3)
                {
                    canvas.Line(12, y, 27, y, straw.Darkened(0.45f));
                }

                canvas.Ellipse(9, 13, 8, 9, ink);
                canvas.Ellipse(2, 20, 9, 4, comb.Darkened(0.35f));
            }
            else
            {
                canvas.Ellipse(9, 3, 18, 14, straw);
                canvas.Rect(8, 10, 20, 12, straw);
                for (int y = 7; y <= 19; y += 4)
                {
                    canvas.Line(9, y, 26, y, straw.Darkened(0.35f));
                }

                canvas.Line(13, 4, 20, 4, straw.Lightened(0.3f));
                canvas.Ellipse(14, 15, 8, 7, ink);
                canvas.Rect(25, 17, 8, 5, comb);
                canvas.Frame(25, 17, 8, 5, comb.Darkened(0.45f));
                for (int x = 27; x <= 31; x += 2)
                {
                    canvas.Set(x, 19, comb.Darkened(0.4f));
                    canvas.Set(x - 1, 20, comb.Lightened(0.4f));
                }
            }

            return canvas;
        });

    /// <summary>Draws bees circling a point, each on its own loop.</summary>
    public static void Bees(CanvasItem canvas, Vector2 center, double clock, int seed, int count, float reach, float alpha)
    {
        for (int i = 0; i < count; i++)
        {
            double turn = (clock * (3.1d + (i % 4 * 0.6d))) + (i * 1.7d) + (seed % 9);
            float far = reach * (0.45f + (0.55f * (i % 5) / 4f));
            Vector2 at = (center + new Vector2((float)Math.Cos(turn) * far, (float)Math.Sin(turn * 1.6d) * far * 0.6f)).Round();
            canvas.DrawRect(new Rect2(at, new Vector2(2f, 2f)), new Color(0.97f, 0.76f, 0.12f, alpha));
            canvas.DrawRect(new Rect2(at + new Vector2(Math.Sin(turn) > 0d ? 2f : -1f, 0f), new Vector2(1f, 2f)), new Color(0.07f, 0.05f, 0.03f, alpha));
            if ((int)((clock * 18d) + i) % 2 == 0)
            {
                canvas.DrawRect(new Rect2(at + new Vector2(0f, -1f), new Vector2(2f, 1f)), new Color(0.9f, 0.95f, 1f, 0.7f * alpha));
            }
        }
    }

    /// <summary>Draws the smoke of a smouldering rag curling up from the ground.</summary>
    public static void Smoke(CanvasItem canvas, Vector2 foot, double clock)
    {
        canvas.DrawRect(new Rect2(foot.X - 3f, foot.Y - 1f, 6f, 2f), new Color(0.32f, 0.28f, 0.24f));
        canvas.DrawRect(new Rect2(foot.X - 1f, foot.Y - 1f, 2f, 1f), new Color(1f, 0.52f, 0.16f));
        for (int i = 0; i < 4; i++)
        {
            float rise = (float)(((clock * 0.45d) + (i * 0.25d)) % 1d);
            float size = 2f + MathF.Round(rise * 4f);
            Vector2 at = foot + new Vector2(MathF.Sin((rise * 5f) + i) * 4f - (rise * 7f), -3f - (rise * 24f));
            canvas.DrawRect(new Rect2((at - new Vector2(size / 2f, size / 2f)).Round(), new Vector2(size, size)), new Color(0.78f, 0.78f, 0.8f, 0.55f * (1f - rise)));
        }
    }

    /// <summary>Paints a work lamp on three legs with its battery box beside it, the bulb burning or dead.</summary>
    public static PixelCanvas WorkLamp(int seed, bool lit)
        => Cached($"worklamp:{seed % 2}:{lit}", () =>
        {
            PixelCanvas canvas = new(34, 40);
            Color cage = seed % 2 == 0 ? new Color(0.88f, 0.66f, 0.14f) : new Color(0.7f, 0.24f, 0.18f);
            canvas.Rect(6, 38, 24, 2, shade);
            canvas.Line(14, 14, 6, 39, steel.Darkened(0.2f), 2);
            canvas.Line(14, 14, 22, 39, steel.Darkened(0.2f), 2);
            canvas.Line(14, 14, 14, 37, steel.Darkened(0.4f), 2);
            canvas.Bevel(6, 3, 18, 13, cage);
            canvas.Frame(6, 3, 18, 13, ink);
            canvas.Rect(9, 6, 12, 7, lit ? new Color(1f, 0.96f, 0.72f) : new Color(0.22f, 0.24f, 0.28f));
            canvas.Rect(10, 7, 3, 2, lit ? Colors.White : steel);
            canvas.Line(15, 6, 15, 12, cage.Darkened(0.3f));
            canvas.Rect(11, 1, 8, 2, ink);
            canvas.Bevel(23, 31, 10, 8, lit ? new Color(0.24f, 0.3f, 0.4f) : new Color(0.18f, 0.2f, 0.24f));
            canvas.Frame(23, 31, 10, 8, ink);
            if (lit)
            {
                canvas.Rect(25, 29, 2, 2, new Color(0.86f, 0.2f, 0.16f));
                canvas.Line(26, 29, 20, 20, ink);
                canvas.Line(20, 20, 17, 16, ink);
            }
            else
            {
                canvas.Line(23, 38, 18, 39, ink);
            }

            return canvas;
        });

    /// <summary>Draws what a burning work lamp does: by day a faint halo round the bulb, after dark a bright face, a close glow and moths beating round it. The light it throws on the walk is a real one.</summary>
    public static void LampLight(CanvasItem canvas, Vector2 foot, double clock, int seed, bool dark)
    {
        Vector2 bulb = foot + new Vector2(-2f, -30f);
        float waver = clock % 5.3d < 0.12d ? 0.55f : 1f;
        Color warm = new(1f, 0.86f, 0.5f);
        if (!dark)
        {
            canvas.DrawCircle(bulb, 11f, warm with { A = 0.1f * waver });
            return;
        }

        canvas.DrawCircle(bulb, 14f, Lit(canvas, warm with { A = 0.08f * waver }));
        canvas.DrawCircle(bulb, 9f, Lit(canvas, warm with { A = 0.14f * waver }));
        canvas.DrawRect(new Rect2(bulb + new Vector2(-6f, -3f), new Vector2(12f, 7f)), Lit(canvas, new Color(1f, 0.97f, 0.78f, 0.9f * waver)));
        for (int i = 0; i < 4; i++)
        {
            double turn = (clock * (2.2d + (i * 0.5d))) + (i * 2.1d) + (seed % 7);
            Vector2 at = (bulb + new Vector2((float)Math.Cos(turn) * (9f + (i * 3f)), (float)Math.Sin(turn * 1.9d) * (6f + i))).Round();
            bool open = (int)((clock * 11d) + i) % 2 == 0;
            Color wing = Lit(canvas, new Color(0.4f, 0.35f, 0.26f));
            canvas.DrawRect(new Rect2(at, new Vector2(1f, 2f)), new Color(0.28f, 0.22f, 0.16f));
            canvas.DrawRect(new Rect2(at + new Vector2(-2f, open ? -1f : 1f), new Vector2(2f, 1f)), wing);
            canvas.DrawRect(new Rect2(at + new Vector2(1f, open ? -1f : 1f), new Vector2(2f, 1f)), wing);
        }
    }
}
