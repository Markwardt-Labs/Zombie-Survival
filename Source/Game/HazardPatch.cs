namespace Markwardt.ZombieSurvival;

/// <summary>What a patch on the ground is made of; numbers match the network form.</summary>
public enum HazardKind : byte
{
    /// <summary>A toxic cloud left by a bloater.</summary>
    Gas = 0,

    /// <summary>Flames left by a burned zombie.</summary>
    Fire = 1,

    /// <summary>A short lived puddle of acid spat by a spitter.</summary>
    Acid = 2,
}

/// <summary>A cloud of gas or a patch of fire that lasts a few seconds. Every machine draws it; only the host uses it to hurt players.</summary>
public sealed partial class HazardPatch : Node2D
{
    private readonly int seed;

    private float age;

    private float tick;

    public HazardPatch(HazardKind kind, int zone, Vector2 center, int seed, float age = 0f)
    {
        this.age = age;
        Kind = kind;
        Zone = zone;
        this.seed = seed;
        Position = center;
        ZIndex = 8;
    }

    /// <summary>Gets the radius of the patch along the ground.</summary>
    public static float RadiusOf(HazardKind kind)
        => kind switch { HazardKind.Gas => 54f, HazardKind.Acid => 26f, _ => 30f };

    /// <summary>Gets how many seconds the patch lasts.</summary>
    public static float LifeOf(HazardKind kind)
        => kind switch { HazardKind.Gas => 7f, HazardKind.Acid => 6f, _ => 5f };

    /// <summary>Gets the damage a player inside takes at each tick.</summary>
    public static float DamageOf(HazardKind kind)
        => kind switch { HazardKind.Gas => 4f, HazardKind.Acid => 3f, _ => 6f };

    /// <summary>Gets the seconds between two ticks of damage.</summary>
    public static float TickOf(HazardKind kind)
        => kind switch { HazardKind.Gas => 0.8f, HazardKind.Acid => 0.7f, _ => 0.6f };

    /// <summary>Gets the seconds the patch has been there.</summary>
    public float Age => age;

    /// <summary>Gets the number the look of the patch is drawn from.</summary>
    public int Seed => seed;

    public HazardKind Kind { get; }

    public int Zone { get; }

    public float Radius => RadiusOf(Kind);

    public float Life => LifeOf(Kind);

    /// <summary>Gets whether the patch is still there.</summary>
    public bool Active => age < Life;

    /// <summary>Returns whether a spot on the ground is inside the patch; the ground of the street is shallow, so it is much narrower than it is wide.</summary>
    public bool Contains(Vector2 point)
    {
        float dx = (point.X - Position.X) / Radius;
        float dy = (point.Y - Position.Y) / (Radius * 0.4f);
        return (dx * dx) + (dy * dy) <= 1f;
    }

    /// <summary>Counts time on the host and returns true each time the patch should hurt whoever is standing in it.</summary>
    public bool Advance(float dt)
    {
        tick += dt;
        if (tick < TickOf(Kind))
        {
            return false;
        }

        tick = 0f;
        return Active;
    }

    public override void _Process(double delta)
    {
        age += (float)delta;
        if (age >= Life + 0.05f)
        {
            QueueFree();
            return;
        }

        QueueRedraw();
    }

    public override void _Draw()
    {
        float fade = Math.Min(Math.Min(1f, age / 0.5f), Math.Max(0f, (Life - age) / 1.4f));
        if (Kind == HazardKind.Gas)
        {
            DrawGas(fade);
        }
        else if (Kind == HazardKind.Acid)
        {
            DrawAcid(fade);
        }
        else
        {
            DrawFire(fade);
        }
    }

    private void DrawGas(float fade)
    {
        for (int i = 0; i < 34; i++)
        {
            float a = FigureMath.Hash(seed, i, 1) * MathF.Tau;
            float d = MathF.Sqrt(FigureMath.Hash(seed, i, 2));
            float drift = (age * 5f) + (i * 1.7f);
            float x = (MathF.Cos(a) * d * Radius * 0.9f) + (MathF.Sin(drift * 0.8f) * 4f);
            float y = (MathF.Sin(a) * d * Radius * 0.36f) - 10f - (((age * 4f) + (i * 3f)) % 14f);
            float size = 8f + (FigureMath.Hash(seed, i, 3) * 10f) + (MathF.Sin(drift) * 1.5f);
            Color color = i % 3 == 0 ? new Color(0.62f, 0.8f, 0.2f) : i % 3 == 1 ? new Color(0.4f, 0.68f, 0.22f) : new Color(0.3f, 0.5f, 0.2f);
            color.A = 0.45f * fade;
            // Round puffs, as the smoke of a thrown bomb is: square blocks read as a fault in the picture.
            FlamePaint.Oval(this, new Vector2((int)x, (int)y), size * 0.6f, size * 0.48f, color);
        }

        Color ground = new(0.3f, 0.5f, 0.15f, 0.22f * fade);
        DrawRect(new Rect2(-Radius * 0.8f, -Radius * 0.2f, Radius * 1.6f, Radius * 0.4f), ground);
    }

    private void DrawAcid(float fade)
    {
        float swell = Math.Min(1f, 0.4f + (age * 2f));
        Color rim = new(0.36f, 0.5f, 0.1f, 0.55f * fade);
        Color pool = new(0.62f, 0.86f, 0.16f, 0.7f * fade);
        DrawRect(new Rect2(-Radius * swell, -Radius * 0.22f * swell, Radius * 2f * swell, Radius * 0.44f * swell), rim);
        DrawRect(new Rect2(-Radius * 0.8f * swell, -Radius * 0.16f * swell, Radius * 1.6f * swell, Radius * 0.32f * swell), pool);
        for (int i = 0; i < 7; i++)
        {
            float x = (FigureMath.Hash(seed, i, 8) - 0.5f) * Radius * 1.4f;
            float y = (FigureMath.Hash(seed, i, 9) - 0.5f) * Radius * 0.28f;
            float rise = ((age * 6f) + (i * 2.1f)) % 9f;
            DrawRect(new Rect2((int)x, (int)(y - rise), 2, 2), new Color(0.86f, 1f, 0.4f, 0.8f * fade * (1f - (rise / 9f))));
        }
    }

    private void DrawFire(float fade)
    {
        Color glow = new(1f, 0.45f, 0.1f, 0.18f * fade);
        DrawRect(new Rect2(-Radius, -Radius * 0.35f, Radius * 2f, Radius * 0.7f), glow);
        for (int i = 0; i < 9; i++)
        {
            float x = (FigureMath.Hash(seed, i, 4) - 0.5f) * Radius * 1.7f;
            float y = (FigureMath.Hash(seed, i, 5) - 0.5f) * Radius * 0.5f;
            float flicker = 0.65f + (0.35f * MathF.Sin((age * 13f) + (i * 2.3f)));
            float height = (7f + (FigureMath.Hash(seed, i, 6) * 9f)) * flicker * fade * FireLight.RainShrink(FireLight.Damp);
            float width = 4f + (FigureMath.Hash(seed, i, 7) * 3f);
            DrawRect(new Rect2((int)(x - (width / 2f)), (int)(y - height), (int)width, (int)height), new Color(0.9f, 0.25f, 0.06f, 0.9f * fade));
            DrawRect(new Rect2((int)(x - (width / 2f) + 1f), (int)(y - (height * 0.75f)), (int)(width - 2f), (int)(height * 0.75f)), new Color(1f, 0.6f, 0.1f, 0.95f * fade));
            DrawRect(new Rect2((int)x - 1, (int)(y - (height * 0.4f)), 2, (int)(height * 0.4f)), new Color(1f, 0.92f, 0.5f, fade));
            if (FireLight.Damp > 0.05f && i % 3 == 0)
            {
                float rise = ((age * 8f) + (i * 4f)) % 14f;
                DrawRect(new Rect2((int)x, (int)(y - height - 3f - rise), 3, 2), new Color(0.88f, 0.9f, 0.92f, 0.5f * fade * Math.Clamp(1f - (rise / 14f), 0f, 1f)));
            }
        }
    }
}
