namespace Markwardt.ZombieSurvival;

/// <summary>Shows a picture painted by <see cref="SceneArt"/> on a worker thread and animates its few moving parts: smoke that rises and thins, warm lights that waver slowly (never faster than twice a second, and steady when flashing is reduced), birds and rain. The picture covers the control, cropping the sides or the top and bottom when the shape is not 16 to 9.</summary>
public sealed partial class SceneView : Control
{
    private readonly Task<(PixelCanvas Canvas, SceneLife Life)> job;

    private readonly bool leftShade;

    private ImageTexture? texture;

    private SceneLife life = new([], [], 0, false);

    private double clock;

    /// <summary>Creates a view that starts painting a picture at once.</summary>
    public SceneView(SceneKind kind, int seed, bool leftShade = false)
    {
        Kind = kind;
        this.leftShade = leftShade;
        MouseFilter = MouseFilterEnum.Ignore;
        TextureFilter = TextureFilterEnum.Nearest;
        job = WorkerPool.Art.Run(() => SceneArt.Paint(kind, seed));
    }

    /// <summary>Gets the picture shown.</summary>
    public SceneKind Kind { get; }

    /// <summary>Gets whether the picture is painted and on screen.</summary>
    public bool Painted => texture != null;

    /// <summary>Gets the moving parts of the picture, once it is painted.</summary>
    public SceneLife Life => life;

    public override void _Process(double delta)
    {
        clock += delta;
        if (texture == null)
        {
            if (!job.IsCompletedSuccessfully)
            {
                return;
            }

            (PixelCanvas canvas, SceneLife painted) = job.Result;
            texture = canvas.ToTexture();
            life = painted;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        DrawRect(new Rect2(Vector2.Zero, Size), new Color(0.03f, 0.03f, 0.05f));
        if (texture == null)
        {
            return;
        }

        float scale = Math.Max(Size.X / SceneArt.Width, Size.Y / SceneArt.Height);
        Vector2 shown = new Vector2(SceneArt.Width, SceneArt.Height) * scale;
        Vector2 origin = (Size - shown) / 2f;
        DrawTextureRect(texture, new Rect2(origin, shown), false);
        float t = (float)clock;
        bool steady = GameSettings.Current.ReduceFlashing;
        foreach ((Vector2 position, float radius, Color color) in life.Lights)
        {
            float wave = steady ? 0.85f : 0.8f + (0.12f * MathF.Sin((t * 6.2f) + position.X)) + (0.08f * MathF.Sin((t * 3.7f) + position.Y));
            Vector2 at = origin + (position * scale);
            for (int ring = 4; ring >= 1; ring--)
            {
                DrawCircle(at, radius * scale * ring / 4f * wave, color.WithAlpha(0.05f * wave));
            }
        }

        for (int i = 0; i < life.Smoke.Count; i++)
        {
            for (int puff = 0; puff < 7; puff++)
            {
                float phase = (((t * 0.1f) + (puff / 7f) + (i * 0.31f)) % 1f + 1f) % 1f;
                Vector2 at = origin + ((life.Smoke[i] + new Vector2((MathF.Sin((phase * 5f) + puff) * 5f * phase) + (phase * 34f), -phase * 74f)) * scale);
                float alpha = 0.2f * (1f - phase) * Math.Min(1f, phase * 6f);
                DrawCircle(at, (3f + (phase * 10f)) * scale, new Color(0.62f, 0.62f, 0.7f, alpha));
            }
        }

        for (int b = 0; b < life.Birds; b++)
        {
            float x = (((t * (16f + (b * 3f))) + (b * 131f)) % 720f) - 40f;
            float y = 36f + (b * 15f) + (MathF.Sin((t * 0.5f) + b) * 6f);
            float flap = MathF.Sin((t * 4.5f) + b) * 3f;
            Vector2 at = origin + (new Vector2(x, y) * scale);
            Color ink = new(0.06f, 0.05f, 0.09f, 0.8f);
            DrawLine(at + new Vector2(-5f, flap) * scale, at, ink, scale);
            DrawLine(at, at + new Vector2(5f, flap) * scale, ink, scale);
        }

        if (leftShade)
        {
            for (int strip = 0; strip < 20; strip++)
            {
                float alpha = 0.6f * (1f - (strip / 20f));
                DrawRect(new Rect2(strip * 18f * scale, 0f, 18f * scale, Size.Y), new Color(0.02f, 0.01f, 0.04f, alpha));
            }
        }
    }

    /// <summary>Draws rain falling over an area: long thin slanted streaks in two speeds, the same for the same time.</summary>
    public static void DrawRain(CanvasItem item, float t, Vector2 size)
    {
        Color streak = new(0.7f, 0.78f, 0.9f, 0.28f);
        for (int i = 0; i < 90; i++)
        {
            float speed = 260f + ((i % 3) * 90f);
            float x = ((i * 53f) + (t * 40f)) % (size.X + 40f);
            float y = (((i * 97f) % size.Y) + (t * speed)) % size.Y;
            item.DrawLine(new Vector2(x, y), new Vector2(x - 4f, y + 12f), streak, 1f);
        }
    }
}
