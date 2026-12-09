namespace Markwardt.ZombieSurvival;

/// <summary>A thick column of dark smoke that rises from a base the raiders overran: a few soft squares that climb, widen and fade, with a dull ember glow at the foot. Redrawn only while the base is in view.</summary>
public sealed partial class RaidSmoke : Node2D
{
    private static readonly int puffs = 8;

    private static readonly float riseSeconds = 7f;

    private readonly float phaseOffset;

    private float age;

    /// <summary>Creates a column with its own phase so two columns do not move in step.</summary>
    public RaidSmoke(int seed)
    {
        phaseOffset = (Math.Abs(seed) % 7) / 7f;
        TextureFilter = TextureFilterEnum.Nearest;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(-5f, -2f, 10f, 3f), new Color(0.9f, 0.35f, 0.12f, 0.5f));
        for (int i = 0; i < puffs; i++)
        {
            float phase = ((age / riseSeconds) + (i / (float)puffs) + phaseOffset) % 1f;
            float size = 8f + (phase * 22f);
            float drift = MathF.Sin((phase * 4f) + i) * 6f * phase;
            float alpha = 0.62f * MathF.Sin(phase * MathF.PI);
            Vector2 at = new(MathF.Round(drift - (size / 2f)), MathF.Round(-phase * 80f));
            DrawRect(new Rect2(at, new Vector2(MathF.Round(size), MathF.Round(size * 0.8f))), new Color(0.13f, 0.12f, 0.13f, alpha));
            DrawRect(new Rect2(at + new Vector2(2f, 2f), new Vector2(MathF.Round(size * 0.55f), MathF.Round(size * 0.35f))), new Color(0.3f, 0.28f, 0.27f, alpha * 0.7f));
        }
    }
}
