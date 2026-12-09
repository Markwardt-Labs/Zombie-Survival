namespace Markwardt.ZombieSurvival;

/// <summary>Streaks of rain that fall through the world while a storm rages outdoors, drawn under the vignette. The drops and the splashes on the ground stay where they are in the world and the camera passes them as it passes the ground (<see cref="RainField"/>); only the dark wash is on the screen. A storm swells between a drizzle and steady rain, a thunderstorm is a downpour of long steep streaks that splash on the ground, and hail falls as short white pellets (<see cref="RainStyle"/>).</summary>
public sealed partial class RainOverlay : Control
{
    private static readonly Color dropColor = new(0.72f, 0.8f, 0.95f);

    private static readonly int splashSpots = 34;

    private float level;

    private float time;

    private RainFall fall;

    private WorldEventKind weather = WorldEventKind.Storm;

    private RainStyle style = RainStyle.For(WorldEventKind.Storm, 1f);

    public RainOverlay()
    {
        MouseFilter = MouseFilterEnum.Ignore;
        SetAnchorsPreset(LayoutPreset.FullRect);
        Visible = false;
    }

    /// <summary>Gets or sets the top left of the camera in the zone, which the rain is drawn relative to so it stays in place in the world while the player walks.</summary>
    public Vector2 View { get; set; }

    /// <summary>Gets or sets whether the rain stands still in time, for automated runs.</summary>
    public bool DebugFreeze { get; set; }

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

    /// <summary>Rains as hard as <see cref="Target"/> says at once, as when the player arrives in another zone.</summary>
    public void Snap()
    {
        level = Target;
        Visible = level > 0.01f;
        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        level = Mathf.MoveToward(level, Target, dt * 0.4f);
        Visible = level > 0.01f;
        if (!Visible)
        {
            return;
        }

        if (!DebugFreeze)
        {
            time += dt;
            style = RainStyle.For(weather, RainStyle.Swell(time));
            fall = fall.Advance(style, dt);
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
            float share = RainField.Share(i);
            Vector2 drop = RainField.PositionAt(i, fall, View);
            float speed = Mathf.Lerp(style.MinSpeed, style.MaxSpeed, share);
            if (style.Pellets)
            {
                DrawTexture(WeatherArt.Texture(WeatherArt.Splash(0, true)), drop.Round());
                continue;
            }

            float length = (4f + ((speed - 190f) / 40f)) * style.Length;
            DrawLine(drop.Round(), (drop + new Vector2(-length * style.Slant, length)).Round(), color, share > 0.8f && style.Count > 200 ? 2f : 1f);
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

            Texture2D splash = WeatherArt.Texture(WeatherArt.Splash(t < 0.17f ? 0 : 1, style.Pellets));
            DrawTexture(splash, RainField.SplashAt(i, (int)((time / cycle) + (i * 0.37f)), View), new Color(1f, 1f, 1f, 0.7f * share));
        }
    }
}
