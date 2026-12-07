namespace Markwardt.ZombieSurvival;

public static partial class EncounterPaint
{
    /// <summary>Draws arcs of a signal spreading from a radio aerial.</summary>
    public static void SignalWaves(CanvasItem canvas, Vector2 origin, double clock)
    {
        for (int i = 0; i < 3; i++)
        {
            float phase = (float)(((clock * 0.9) + (i / 3d)) % 1d);
            float radius = 4f + (phase * 22f);
            Color color = new(0.9f, 0.85f, 0.4f, (1f - phase) * 0.8f);
            for (int step = -3; step <= 3; step++)
            {
                float angle = step * 0.32f;
                Vector2 at = origin + new Vector2(MathF.Round(MathF.Sin(angle) * radius), MathF.Round(-MathF.Cos(angle) * radius * 0.6f));
                canvas.DrawRect(new Rect2(at, new Vector2(1f, 1f)), color);
            }
        }
    }

    /// <summary>Draws the flickering flames of the candles of a tended shrine.</summary>
    public static void Candles(CanvasItem canvas, Vector2 foot, double clock)
    {
        for (int i = 0; i < 3; i++)
        {
            float flicker = 0.7f + (0.3f * MathF.Sin((float)(clock * 9d) + (i * 2.1f)));
            Vector2 at = new(foot.X - 12f + (i * 12f), foot.Y - 4f);
            canvas.DrawRect(new Rect2(at + new Vector2(-2f, 0f), new Vector2(4f, 5f)), new Color(0.92f, 0.9f, 0.82f));
            canvas.DrawRect(new Rect2(at + new Vector2(-1f, -3f * flicker), new Vector2(2f, 3f * flicker)), new Color(1f, 0.75f, 0.25f));
            canvas.DrawRect(new Rect2(at + new Vector2(-4f, -6f), new Vector2(8f, 10f)), new Color(1f, 0.7f, 0.3f, 0.12f * flicker));
        }
    }

    /// <summary>Draws a cloud of leaked gas over the ground, heavy while the leak is thick and thin and pale between spells.</summary>
    public static void GasCloud(CanvasItem canvas, Vector2 center, double clock, bool thick, int seed)
    {
        float strength = thick ? 0.42f : 0.12f;
        for (int i = 0; i < 30; i++)
        {
            float a = FigureMath.Hash(seed, i, 1) * MathF.Tau;
            float d = MathF.Sqrt(FigureMath.Hash(seed, i, 2));
            float drift = (float)(clock * 1.6d) + (i * 1.7f);
            float x = (MathF.Cos(a) * d * GasLeakEncounter.Cloud.X * 0.9f) + (MathF.Sin(drift * 0.8f) * 4f);
            float y = (MathF.Sin(a) * d * GasLeakEncounter.Cloud.Y * 0.9f) - 8f - (((float)(clock * 4d) + (i * 3f)) % 14f);
            float size = 8f + (FigureMath.Hash(seed, i, 3) * 10f);
            Color color = i % 3 == 0 ? new Color(0.62f, 0.8f, 0.2f) : i % 3 == 1 ? new Color(0.4f, 0.68f, 0.22f) : new Color(0.3f, 0.5f, 0.2f);
            color.A = strength;
            canvas.DrawRect(new Rect2((int)(center.X + x - (size / 2f)), (int)(center.Y + y - (size / 2f)), (int)size, (int)(size * 0.8f)), color);
        }

        canvas.DrawRect(new Rect2(center.X - (GasLeakEncounter.Cloud.X * 0.8f), center.Y - 5f, GasLeakEncounter.Cloud.X * 1.6f, 10f), new Color(0.3f, 0.5f, 0.15f, strength * 0.5f));
    }

    /// <summary>Draws the sparks that jump off a live cable.</summary>
    public static void Sparks(CanvasItem canvas, Vector2 center, double clock, int seed)
    {
        for (int i = 0; i < 7; i++)
        {
            double t = (clock * 6d) + (i * 1.3d) + seed;
            if (Math.Sin(t * 2.1d) < 0.1d)
            {
                continue;
            }

            float x = ((FigureMath.Hash(seed, i + (int)(t / 3d), 8) - 0.5f) * 2f) * (PowerLineEncounter.Live.X - 6f);
            float y = (FigureMath.Hash(seed, i + (int)(t / 3d), 9) - 0.5f) * 8f;
            Vector2 at = center + new Vector2(MathF.Round(x), MathF.Round(y + 2f));
            canvas.DrawRect(new Rect2(at, new Vector2(2f, 2f)), new Color(1f, 0.95f, 0.5f));
            canvas.DrawRect(new Rect2(at + new Vector2(-2f, -3f), new Vector2(1f, 1f)), new Color(0.6f, 0.8f, 1f));
            canvas.DrawRect(new Rect2(at + new Vector2(2f, -4f), new Vector2(1f, 1f)), new Color(1f, 0.8f, 0.3f));
        }

        canvas.DrawRect(new Rect2(center.X - PowerLineEncounter.Live.X, center.Y - 2f, PowerLineEncounter.Live.X * 2f, 8f), new Color(0.5f, 0.7f, 1f, 0.07f));
    }
}
