namespace Markwardt.ZombieSurvival;

/// <summary>Streaks of rain that fall over the screen while a storm rages outdoors, drawn under the vignette. A storm swells between a drizzle and steady rain, a thunderstorm is a downpour of long steep streaks that splash on the ground, and hail falls as short white pellets (<see cref="RainStyle"/>).</summary>
public sealed partial class RainOverlay : Control
{
    private static readonly Color dropColor = new(0.72f, 0.8f, 0.95f);

    private static readonly int splashSpots = 34;

    private readonly Vector2[] drops = new Vector2[RainStyle.MostDrops];

    private readonly float[] speeds = new float[RainStyle.MostDrops];

    private readonly SeededRandom random = new(77);

    private float level;

    private float time;

    private WorldEventKind weather = WorldEventKind.Storm;

    private RainStyle style = RainStyle.For(WorldEventKind.Storm, 1f);

    public RainOverlay()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        Visible = false;
        for (int i = 0; i < RainStyle.MostDrops; i++)
        {
            drops[i] = new Vector2(random.Range(0f, 660f), random.Range(0f, 380f));
            speeds[i] = random.Float();
        }
    }

    /// <summary>Gets or sets how hard it rains, from zero for none to one for a storm; it eases toward this value.</summary>
    public float Target { get; set; }

    /// <summary>Gets or sets the weather the rain belongs to, which picks its style (drizzle and steady rain, downpour or hail).</summary>
    public WorldEventKind Weather
    {
        get => weather;
        set
        {
            if (value != weather)
            {
                weather = value;
                WeatherArt.Prepare(weather);
            }
        }
    }

    /// <summary>Gets how hard it rains on screen now.</summary>
    public float Level => level;

    /// <summary>Gets the style the rain is drawn in now.</summary>
    public RainStyle Style => style;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        level = Mathf.MoveToward(level, Target, dt * 0.4f);
        Visible = level > 0.01f;
        if (!Visible)
        {
            return;
        }

        time += dt;
        style = RainStyle.For(weather, RainStyle.Swell(time));
        for (int i = 0; i < RainStyle.MostDrops; i++)
        {
            float speed = Mathf.Lerp(style.MinSpeed, style.MaxSpeed, speeds[i]);
            Vector2 drop = drops[i];
            drop.Y += speed * dt;
            drop.X -= speed * dt * style.Slant;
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

        DrawRect(new Rect2(Vector2.Zero, new Vector2(640f, 360f)), new Color(0.12f, 0.16f, 0.26f, style.Wash * level));
        int count = (int)(style.Count * level);
        Color color = dropColor with { A = style.Alpha * Math.Min(1f, level + 0.2f) };
        for (int i = 0; i < count; i++)
        {
            Vector2 drop = drops[i];
            float speed = Mathf.Lerp(style.MinSpeed, style.MaxSpeed, speeds[i]);
            if (style.Pellets)
            {
                DrawTexture(WeatherArt.Texture(WeatherArt.Splash(0, true)), drop.Round());
                continue;
            }

            float length = (4f + ((speed - 190f) / 40f)) * style.Length;
            DrawLine(drop.Round(), (drop + new Vector2(-length * style.Slant, length)).Round(), color, speeds[i] > 0.8f && style.Count > 200 ? 2f : 1f);
        }

        DrawSplashes();
    }

    // Splashes on the ground bounce up and settle again at their own pace (at most twice a second each, spread out so the whole never pulses).
    private void DrawSplashes()
    {
        float share = style.Splash * level;
        int shown = (int)(splashSpots * share);
        for (int i = 0; i < shown; i++)
        {
            float cycle = 0.6f + ((i * 7 % 5) * 0.08f);
            float t = ((time / cycle) + (i * 0.37f)) % 1f;
            if (t > 0.34f)
            {
                continue;
            }

            float x = (i * 97f % 620f) + 10f + ((int)((time / cycle) + (i * 0.37f)) * 53f % 40f);
            float y = 214f + (i * 53f % 130f);
            Texture2D splash = WeatherArt.Texture(WeatherArt.Splash(t < 0.17f ? 0 : 1, style.Pellets));
            DrawTexture(splash, new Vector2(MathF.Round(x), MathF.Round(y)), new Color(1f, 1f, 1f, 0.7f * share));
        }
    }
}
