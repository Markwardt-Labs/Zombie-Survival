namespace Markwardt.ZombieSurvival;

/// <summary>An arrow, bolt or thrown blade that hit: it stands in the body or the ground for a moment. One that can be picked up again then lifts toward the shooter and fades; one that is lost snaps and fades where it stands.</summary>
public sealed partial class StuckAmmo : Node2D
{
    /// <summary>The seconds a recoverable piece stays stuck before it is picked up.</summary>
    public static readonly float StuckSeconds = 1.1f;

    /// <summary>The seconds the piece takes to fly to the shooter or to fade.</summary>
    public static readonly float LeaveSeconds = 0.5f;

    private readonly bool kept;

    private readonly Func<Vector2?> shooter;

    private readonly float lean;

    private float age;

    /// <summary>Creates the piece at a point. A kept piece flies to the point the shooter function gives, when it returns one.</summary>
    public StuckAmmo(Vector2 position, bool kept, float lean, Func<Vector2?> shooter)
    {
        Position = position;
        this.kept = kept;
        this.lean = lean;
        this.shooter = shooter;
        ZIndex = 20;
    }

    /// <summary>Gets whether the piece is picked up again.</summary>
    public bool Kept => kept;

    /// <summary>Returns the stage of a piece at an age: 0 stuck, 1 leaving, 2 gone. A lost piece leaves sooner, since it breaks at once.</summary>
    public static int StageAt(float age, bool kept)
    {
        float stuck = kept ? StuckSeconds : StuckSeconds * 0.45f;
        return age < stuck ? 0 : age < stuck + LeaveSeconds ? 1 : 2;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (StageAt(age, kept) == 2)
        {
            QueueFree();
            return;
        }

        if (StageAt(age, kept) == 1 && kept && shooter() is { } target)
        {
            float t = (age - StuckSeconds) / LeaveSeconds;
            Position = Position.Lerp(target + new Vector2(0f, -18f), Math.Clamp(t * 0.25f, 0f, 1f));
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        float stuck = kept ? StuckSeconds : StuckSeconds * 0.45f;
        float leave = Math.Clamp((age - stuck) / LeaveSeconds, 0f, 1f);
        float alpha = 1f - leave;
        Color shaft = new(0.9f, 0.72f, 0.42f, alpha);
        Color edge = new(0.22f, 0.15f, 0.08f, alpha * 0.8f);
        Color tip = new(0.82f, 0.86f, 0.92f, alpha);
        Color feather = new(0.96f, 0.94f, 0.88f, alpha);
        float lift = kept ? leave * 8f : 0f;
        float slant = lean >= 0f ? 0.3f + (lean * 0.2f) : -0.3f + (lean * 0.2f);
        if (!kept && leave > 0f)
        {
            // A broken piece drops its halves.
            for (int i = 0; i < 5; i++)
            {
                DrawRect(new Rect2(MathF.Round(slant * i * 2f), -9f + i + (leave * 7f), 1f, 1f), shaft);
            }

            DrawRect(new Rect2(-slant * 6f, -2f + (leave * 5f), 3f, 1f), tip);
            return;
        }

        DrawRect(new Rect2(-3f, 0f, 6f, 1f), new Color(0f, 0f, 0f, 0.3f * alpha));
        for (int i = 0; i < 13; i++)
        {
            float x = MathF.Round(slant * i);
            float y = -i - lift;
            DrawRect(new Rect2(x - 1f, y, 3f, 1f), edge);
        }

        for (int i = 0; i < 13; i++)
        {
            DrawRect(new Rect2(MathF.Round(slant * i), -i - lift, 1f, 1f), shaft);
        }

        DrawRect(new Rect2(-1f, -2f - lift, 3f, 3f), tip);
        float topX = MathF.Round(slant * 12f);
        DrawRect(new Rect2(topX - 2f, -13f - lift, 5f, 2f), feather);
        DrawRect(new Rect2(topX - 1f, -15f - lift, 3f, 2f), new Color(0.85f, 0.3f, 0.25f, alpha));
        if (kept && leave > 0f)
        {
            DrawRect(new Rect2(0f, -18f - (leave * 8f), 2f, 2f), new Color(1f, 0.96f, 0.6f, alpha));
        }
    }
}
