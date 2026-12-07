namespace Markwardt.ZombieSurvival;

/// <summary>A very short line drawn effect of the base defense: a muzzle flash, a tracer, a blade slash or an electric arc.</summary>
public sealed partial class DefenderEffect : Node2D
{
    private readonly DefenderEffectKind kind;

    private readonly Vector2 target;

    private readonly float life;

    private readonly List<Vector2> zigzag = [];

    private float age;

    public DefenderEffect(DefenderEffectKind kind, Vector2 from, Vector2 to)
    {
        this.kind = kind;
        Position = from;
        target = to - from;
        life = kind switch
        {
            DefenderEffectKind.Tracer => 0.12f,
            DefenderEffectKind.Flash => 0.09f,
            DefenderEffectKind.Slash => 0.18f,
            _ => 0.14f,
        };
        ZIndex = 30;
        if (kind == DefenderEffectKind.Arc)
        {
            SeededRandom random = new(((int)from.X * 31) + (int)to.Y + System.Environment.TickCount);
            int steps = Math.Max(2, (int)(target.Length() / 5f));
            zigzag.Add(Vector2.Zero);
            for (int i = 1; i < steps; i++)
            {
                float t = i / (float)steps;
                zigzag.Add((target * t) + new Vector2(random.Range(-3f, 3f), random.Range(-3f, 3f)));
            }

            zigzag.Add(target);
        }
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= life)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        float fade = 1f - (age / life);
        switch (kind)
        {
            case DefenderEffectKind.Tracer:
                {
                    Vector2 head = target * Math.Min(1f, 0.35f + (age / life));
                    Vector2 tail = target * Math.Max(0f, (age / life) - 0.15f);
                    DrawLine(tail, head, new Color(1f, 0.92f, 0.5f, fade), 1f);
                    DrawLine(tail, tail.Lerp(head, 0.5f), new Color(1f, 1f, 0.9f, fade), 1f);
                    break;
                }

            case DefenderEffectKind.Flash:
                DrawRect(new Rect2(-3, -3, 7, 7), new Color(1f, 0.85f, 0.4f, fade));
                DrawRect(new Rect2(-1, -1, 3, 3), new Color(1f, 1f, 0.9f, fade));
                DrawLine(new Vector2(-6, 0), new Vector2(7, 0), new Color(1f, 0.7f, 0.3f, fade), 1f);
                break;
            case DefenderEffectKind.Slash:
                {
                    float reach = 14f * Math.Min(1f, 0.4f + (age / life));
                    float side = target.X < 0f ? -1f : 1f;
                    for (int i = 0; i < 3; i++)
                    {
                        float angle = -1.1f + (i * 0.45f) + (age / life * 0.6f);
                        Vector2 a = new(MathF.Cos(angle) * 4f * side, MathF.Sin(angle) * 4f);
                        Vector2 b = new(MathF.Cos(angle) * reach * side, MathF.Sin(angle) * reach);
                        DrawLine(a, b, new Color(1f, 1f, 1f, fade * (1f - (i * 0.25f))), 1f);
                    }

                    break;
                }

            default:
                for (int i = 1; i < zigzag.Count; i++)
                {
                    DrawLine(zigzag[i - 1], zigzag[i], new Color(0.5f, 0.85f, 1f, fade), 2f);
                    DrawLine(zigzag[i - 1], zigzag[i], new Color(1f, 1f, 1f, fade), 1f);
                }

                break;
        }
    }
}
