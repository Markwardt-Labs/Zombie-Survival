namespace Markwardt.ZombieSurvival;

/// <summary>A faint ring that spreads over the ground from a noise and fades, so the player can see how far a gunshot, a whistle, a firecracker, an alarm or a sprint carries to the dead. It is drawn flat on the ground, under the figures.</summary>
public sealed partial class NoiseRing : Node2D
{
    private static readonly float lifeSeconds = 0.9f;

    private readonly float radius;

    private readonly Color color;

    private float age;

    /// <summary>Creates a ring at a ground point that spreads to a radius in pixels.</summary>
    public NoiseRing(Vector2 position, float radius, Color color)
    {
        Position = position;
        this.radius = radius;
        this.color = color;
        ZIndex = -1;
    }

    /// <summary>Gets the radius the ring spreads to.</summary>
    public float Radius => radius;

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= lifeSeconds)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        float t = Math.Clamp(age / lifeSeconds, 0f, 1f);
        float eased = 1f - ((1f - t) * (1f - t));
        float alpha = color.A * (1f - t);
        DrawRing(radius * (0.2f + (0.8f * eased)), new Color(color.R, color.G, color.B, alpha));
        if (t > 0.18f)
        {
            DrawRing(radius * (0.2f + (0.8f * eased)) * 0.82f, new Color(color.R, color.G, color.B, alpha * 0.45f));
        }
    }

    private void DrawRing(float r, Color tone)
    {
        Vector2[] points = new Vector2[41];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * MathF.Tau / 40f;
            points[i] = new Vector2(MathF.Round(MathF.Cos(angle) * r), MathF.Round(MathF.Sin(angle) * r * FigureTellRules.RingFlatten));
        }

        DrawPolyline(points, tone, 1f);
    }
}
