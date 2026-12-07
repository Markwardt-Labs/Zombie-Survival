namespace Markwardt.ZombieSurvival;

/// <summary>A quick bright flash and ring where a firecracker or an alarm goes off.</summary>
public sealed partial class BangFlash : Node2D
{
    private static readonly float life = 0.28f;

    private float age;

    /// <summary>Creates a flash at a spot on the ground.</summary>
    public BangFlash(Vector2 position)
    {
        Position = position + new Vector2(0f, -4f);
        ZIndex = 40;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        QueueRedraw();
        if (age >= life)
        {
            QueueFree();
        }
    }

    public override void _Draw()
    {
        float t = age / life;
        float fade = 1f - t;
        float radius = 5f + (22f * t);
        DrawCircle(Vector2.Zero, radius * 0.55f, new Color(1f, 0.95f, 0.7f, 0.8f * fade));
        DrawArc(Vector2.Zero, radius, 0f, MathF.Tau, 20, new Color(1f, 0.6f, 0.2f, fade), 2f);
        for (int i = 0; i < 6; i++)
        {
            float angle = i * MathF.Tau / 6f;
            Vector2 direction = new(MathF.Cos(angle), MathF.Sin(angle) * 0.6f);
            DrawLine(direction * radius * 0.6f, direction * radius * 1.4f, new Color(1f, 0.85f, 0.4f, fade), 1f);
        }
    }
}
