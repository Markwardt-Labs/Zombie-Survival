namespace Markwardt.ZombieSurvival;

/// <summary>A short burst of square particles that flies out and falls.</summary>
public sealed partial class BurstEffect : Node2D
{
    private readonly List<(Vector2 Position, Vector2 Velocity, float Size)> particles = [];

    private readonly Color color;

    private readonly Color accent;

    private float age;

    private readonly float life;

    private readonly float gravity;

    public BurstEffect(FxKind kind, SeededRandom random)
    {
        gravity = kind == FxKind.Puff ? 28f : 260f;
        (color, accent, int count, float speed, life) = kind switch
        {
            FxKind.Puff => (new Color(0.62f, 0.59f, 0.54f, 0.7f), new Color(0.46f, 0.43f, 0.4f, 0.6f), 4, 16f, 0.45f),
            FxKind.Blood => (new Color(0.62f, 0.08f, 0.08f), new Color(0.38f, 0.04f, 0.06f), 9, 70f, 0.5f),
            FxKind.Wood => (new Color(0.55f, 0.38f, 0.2f), new Color(0.35f, 0.22f, 0.12f), 10, 80f, 0.55f),
            FxKind.Dust => (new Color(0.6f, 0.58f, 0.54f), new Color(0.4f, 0.38f, 0.36f), 12, 50f, 0.7f),
            FxKind.Spark => (new Color(1f, 0.85f, 0.4f), new Color(1f, 0.55f, 0.2f), 8, 90f, 0.35f),
            _ => (new Color(0.9f, 0.9f, 0.9f), new Color(0.6f, 0.6f, 0.6f), 6, 40f, 0.4f),
        };
        for (int i = 0; i < count; i++)
        {
            float angle = random.Range(-Mathf.Pi, 0f);
            float power = random.Range(0.3f, 1f) * speed;
            particles.Add((Vector2.Zero, new Vector2(MathF.Cos(angle) * power, MathF.Sin(angle) * power - 20), random.Chance(0.4f) ? 2 : 1));
        }

        ZIndex = 20;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        age += dt;
        for (int i = 0; i < particles.Count; i++)
        {
            (Vector2 position, Vector2 velocity, float size) = particles[i];
            velocity.Y += gravity * dt;
            position += velocity * dt;
            particles[i] = (position, velocity, size);
        }

        if (age > life)
        {
            QueueFree();
            return;
        }

        Modulate = new Color(1f, 1f, 1f, Math.Clamp((life - age) / (life * 0.4f), 0f, 1f));
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int i = 0; i < particles.Count; i++)
        {
            (Vector2 position, _, float size) = particles[i];
            DrawRect(new Rect2(MathF.Round(position.X), MathF.Round(position.Y), size, size), i % 2 == 0 ? color : accent);
        }
    }
}
