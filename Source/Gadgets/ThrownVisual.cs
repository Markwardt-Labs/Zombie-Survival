namespace Markwardt.ZombieSurvival;

/// <summary>A small thing flying through the air in an arc from the thrower to where it lands, a firecracker or a flare. It frees itself on arrival.</summary>
public sealed partial class ThrownVisual : Node2D
{
    private readonly Vector2 from;

    private readonly Vector2 to;

    private readonly float seconds;

    private readonly bool flare;

    private float age;

    /// <summary>Creates the flight of a thrown gadget.</summary>
    public ThrownVisual(Vector2 from, Vector2 to, float seconds, bool flare)
    {
        this.from = from;
        this.to = to;
        this.seconds = seconds;
        this.flare = flare;
        Position = from;
        ZIndex = 30;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        float t = Math.Clamp(age / seconds, 0f, 1f);
        Vector2 ground = from.Lerp(to, t);
        Position = ground + new Vector2(0f, -22f - (50f * MathF.Sin(t * MathF.PI)));
        Rotation = t * 9f;
        QueueRedraw();
        if (age >= seconds)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        if (flare)
        {
            DrawRect(new Rect2(-3f, -1f, 6f, 2f), new Color(0.75f, 0.12f, 0.1f));
            DrawRect(new Rect2(2f, -1f, 2f, 2f), new Color(1f, 0.85f, 0.6f));
        }
        else
        {
            DrawRect(new Rect2(-2f, -2f, 4f, 4f), new Color(0.78f, 0.15f, 0.12f));
            DrawRect(new Rect2(-2f, -1f, 4f, 1f), new Color(0.95f, 0.8f, 0.3f));
        }
    }
}
