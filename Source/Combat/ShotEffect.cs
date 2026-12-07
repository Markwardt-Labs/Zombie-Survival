namespace Markwardt.ZombieSurvival;

/// <summary>The look of one shot: a bright tracer line that fades, a muzzle flash and a spent casing that tumbles to the ground.</summary>
public sealed partial class ShotEffect : Node2D
{
    private static readonly float tracerLife = 0.09f;

    private static readonly float flashLife = 0.07f;

    private readonly Vector2? tracerEnd;

    private readonly bool flash;

    private readonly Color tracerColor;

    private readonly float facing;

    private readonly float groundY;

    private Vector2 casing;

    private Vector2 casingVelocity;

    private readonly bool hasCasing;

    private readonly Color casingColor;

    private float age;

    /// <summary>Creates a shot effect at the muzzle. A null end draws no tracer; a flash draws the muzzle flash; a casing ejects a spent shell.</summary>
    public ShotEffect(Vector2 muzzle, Vector2? end, float facing, bool flash, bool ejectCasing, bool shell, bool bolt, float ground)
    {
        Position = muzzle;
        tracerEnd = end == null ? null : end.Value - muzzle;
        this.flash = flash;
        this.facing = facing;
        groundY = ground - muzzle.Y;
        hasCasing = ejectCasing;
        casingColor = shell ? new Color(0.78f, 0.2f, 0.16f) : new Color(0.92f, 0.76f, 0.3f);
        tracerColor = bolt ? new Color(0.85f, 0.8f, 0.7f) : new Color(1f, 0.93f, 0.62f);
        casingVelocity = new Vector2(-facing * (14f + (muzzle.X % 7f)), -52f - (muzzle.Y % 11f));
        casing = new Vector2(-facing * 10f, 4f);
        ZIndex = 21;
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        age += dt;
        if (hasCasing && age < 1.2f)
        {
            casingVelocity.Y += 380f * dt;
            casing += casingVelocity * dt;
            if (casing.Y > groundY)
            {
                casing.Y = groundY;
                casingVelocity = new Vector2(casingVelocity.X * 0.3f, 0f);
            }
        }

        if (age > (hasCasing ? 1.2f : Math.Max(tracerLife, flashLife)))
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        if (tracerEnd is { } end && age < tracerLife)
        {
            float fade = 1f - (age / tracerLife);
            DrawLine(Vector2.Zero, end, new Color(tracerColor.R, tracerColor.G, tracerColor.B, 0.28f * fade), 3f);
            DrawLine(Vector2.Zero, end, new Color(tracerColor.R, tracerColor.G, tracerColor.B, fade), 1f);
        }

        if (flash && age < flashLife)
        {
            Color core = new(1f, 0.97f, 0.8f);
            Color rim = new(1f, 0.7f, 0.25f);
            float size = age < flashLife * 0.5f ? 1f : 0.6f;
            DrawColoredPolygon(
                [new Vector2(0f, 0f), new Vector2(facing * 3f * size, -3f * size), new Vector2(facing * 8f * size, 0f), new Vector2(facing * 3f * size, 3f * size)],
                rim);
            DrawColoredPolygon(
                [new Vector2(0f, 0f), new Vector2(facing * 2f * size, -1.5f * size), new Vector2(facing * 5f * size, 0f), new Vector2(facing * 2f * size, 1.5f * size)],
                core);
        }

        if (hasCasing && age < 1.2f)
        {
            DrawRect(new Rect2(MathF.Round(casing.X), MathF.Round(casing.Y), 2f, 1f), casingColor);
        }
    }
}
