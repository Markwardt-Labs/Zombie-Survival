namespace Markwardt.ZombieSurvival;

/// <summary>Streaks of rain that fall over the screen while a storm rages outdoors, drawn under the vignette.</summary>
public sealed partial class RainOverlay : Control
{
    private static readonly int DropCount = 150;

    private static readonly Color DropColor = new(0.72f, 0.8f, 0.95f, 0.5f);

    private readonly Vector2[] drops = new Vector2[DropCount];

    private readonly float[] speeds = new float[DropCount];

    private readonly SeededRandom random = new(77);

    private float level;

    public RainOverlay()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        Visible = false;
        for (int i = 0; i < DropCount; i++)
        {
            drops[i] = new Vector2(random.Range(0f, 660f), random.Range(0f, 380f));
            speeds[i] = random.Range(260f, 380f);
        }
    }

    /// <summary>Gets or sets how hard it rains, from zero for none to one for a storm; it eases toward this value.</summary>
    public float Target { get; set; }

    /// <summary>Gets how hard it rains on screen now.</summary>
    public float Level => level;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        level = Mathf.MoveToward(level, Target, dt * 0.4f);
        Visible = level > 0.01f;
        if (!Visible)
        {
            return;
        }

        for (int i = 0; i < DropCount; i++)
        {
            Vector2 drop = drops[i];
            drop.Y += speeds[i] * dt;
            drop.X -= speeds[i] * dt * 0.22f;
            if (drop.Y > 370f || drop.X < -10f)
            {
                drop = new Vector2(random.Range(0f, 700f), random.Range(-30f, 0f));
            }

            drops[i] = drop;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (level <= 0.01f)
        {
            return;
        }

        DrawRect(new Rect2(Vector2.Zero, new Vector2(640f, 360f)), new Color(0.12f, 0.16f, 0.26f, 0.16f * level));
        int count = (int)(DropCount * level);
        Color color = new(DropColor.R, DropColor.G, DropColor.B, DropColor.A * Math.Min(1f, level + 0.2f));
        for (int i = 0; i < count; i++)
        {
            Vector2 drop = drops[i];
            float length = 5f + (speeds[i] - 260f) / 40f;
            DrawLine(drop.Round(), (drop + new Vector2(-length * 0.22f, length)).Round(), color, 1f);
        }
    }
}
