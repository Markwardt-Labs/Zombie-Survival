namespace Markwardt.ZombieSurvival;

/// <summary>A few small particles on a base prop: smoke from a chimney, steam from a pot, sparks from a wheel, bubbles in a flask, a drip, a crackle on a live fence. At most a handful of rectangles, redrawn only while it is switched on and on screen.</summary>
public sealed partial class BasePropFx : Node2D
{
    private struct Particle
    {
        public Vector2 Position;

        public Vector2 Velocity;

        public float Age;

        public float Life;
    }

    private readonly BaseFx kind;

    private readonly Particle[] particles;

    private readonly RandomNumberGenerator random = new();

    private float spawn;

    private float crackle;

    private float burstCooldown;

    /// <summary>Creates the effect for a kind, with its own seeded stream so every machine draws the same pattern.</summary>
    public BasePropFx(BaseFx kind, int seed)
    {
        this.kind = kind;
        random.Seed = (ulong)(seed + 31);
        particles = new Particle[kind == BaseFx.Bubbles ? 6 : kind == BaseFx.Smoke ? 7 : 8];
        for (int i = 0; i < particles.Length; i++)
        {
            particles[i].Age = float.MaxValue;
        }

        LightMask = kind is BaseFx.Sparks or BaseFx.Crackle or BaseFx.Candle ? 2 : 1;
        spawn = random.Randf();
    }

    /// <summary>Gets or sets whether the effect is running, so a forge that is cold shows no smoke.</summary>
    public bool Active { get; set; } = true;

    /// <summary>Throws a few sparks now, at the blow of a hammer; at most one burst in a third of a second and none under reduced flashing.</summary>
    public void Burst()
    {
        if (kind != BaseFx.Sparks || GameSettings.Current.ReduceFlashing || burstCooldown > 0f)
        {
            return;
        }

        burstCooldown = 0.35f;
        for (int i = 0; i < 3; i++)
        {
            Spawn(Vector2.Zero, new Vector2(random.RandfRange(-26f, 26f), -random.RandfRange(18f, 44f)), 0.55f);
        }

        QueueRedraw();
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        burstCooldown = Math.Max(0f, burstCooldown - dt);
        bool any = false;
        for (int i = 0; i < particles.Length; i++)
        {
            if (particles[i].Age >= particles[i].Life)
            {
                continue;
            }

            any = true;
            particles[i].Age += dt;
            particles[i].Position += particles[i].Velocity * dt;
            if (kind == BaseFx.Sparks)
            {
                particles[i].Velocity += new Vector2(0f, 90f * dt);
            }
        }

        crackle = Math.Max(0f, crackle - dt);
        if (Active)
        {
            spawn -= dt;
            if (spawn <= 0f)
            {
                Emit();
                any = true;
            }
        }

        if (any || crackle > 0f)
        {
            QueueRedraw();
        }
    }

    public override void _Draw()
    {
        foreach (Particle p in particles)
        {
            if (p.Age >= p.Life)
            {
                continue;
            }

            float t = p.Age / p.Life;
            Vector2 at = new(MathF.Round(p.Position.X), MathF.Round(p.Position.Y));
            switch (kind)
            {
                case BaseFx.Smoke:
                    float size = 2f + (t * 4f);
                    DrawRect(new Rect2(at - new Vector2(size / 2f, size / 2f), new Vector2(size, size)), new Color(0.55f, 0.55f, 0.58f, 0.55f * (1f - t)));
                    break;
                case BaseFx.Steam:
                    // A cloud with its corners off that swells as it rises, big enough to read across a room.
                    float cloud = MathF.Round(3f + (t * 4f));
                    Color white = new(0.95f, 0.96f, 0.98f, 0.9f * (1f - (t * t)));
                    Vector2 corner = at - new Vector2(MathF.Floor(cloud / 2f), MathF.Floor(cloud / 2f));
                    DrawRect(new Rect2(corner + new Vector2(1f, 0f), new Vector2(cloud - 2f, cloud)), white);
                    DrawRect(new Rect2(corner + new Vector2(0f, 1f), new Vector2(cloud, cloud - 2f)), white);
                    break;
                case BaseFx.Sparks:
                    DrawRect(new Rect2(at, new Vector2(1f, 1f)), new Color(1f, 0.75f - (0.3f * t), 0.25f, 1f - t));
                    break;
                case BaseFx.Bubbles:
                    DrawRect(new Rect2(at, new Vector2(2f, 2f)), new Color(0.6f, 0.95f, 0.7f, 0.9f * (1f - t)));
                    break;
                case BaseFx.Drip:
                    DrawRect(new Rect2(at, new Vector2(1f, 2f)), new Color(0.5f, 0.75f, 1f, 0.9f));
                    break;
                case BaseFx.Flies:
                    // A dark body with a one pixel wing, so a fly reads against dark boards and light ones. Any bigger and a still swarm looks like pairs of eyes.
                    DrawRect(new Rect2(at, new Vector2(2f, 1f)), new Color(0.05f, 0.06f, 0.04f, 1f));
                    DrawRect(new Rect2(at + new Vector2(t < 0.5f ? 0f : 1f, -1f), new Vector2(1f, 1f)), new Color(0.82f, 0.86f, 0.9f, 0.85f));
                    break;
            }
        }

        if (kind == BaseFx.Crackle && crackle > 0f)
        {
            RandomNumberGenerator arc = new() { Seed = (ulong)(Math.Floor(crackle * 40f) + 5f) };
            Vector2 from = new(-24f, 0f);
            for (int i = 0; i < 4; i++)
            {
                Vector2 to = from + new Vector2(12f, arc.RandfRange(-4f, 4f));
                DrawLine(from, to, new Color(0.7f, 0.9f, 1f, 0.9f));
                from = to;
            }
        }
    }

    private void Emit()
    {
        switch (kind)
        {
            case BaseFx.Smoke:
                Spawn(new Vector2(random.RandfRange(-1f, 1f), 0f), new Vector2(random.RandfRange(2f, 8f), -random.RandfRange(10f, 16f)), 2.6f);
                spawn = 0.45f;
                break;
            case BaseFx.Steam:
                Spawn(new Vector2(random.RandfRange(-3f, 3f), 0f), new Vector2(random.RandfRange(-2f, 2f), -random.RandfRange(10f, 15f)), 1.6f);
                spawn = 0.3f;
                break;
            case BaseFx.Sparks:
                if (GameSettings.Current.ReduceFlashing)
                {
                    spawn = 1.5f;
                    break;
                }

                for (int i = 0; i < 3; i++)
                {
                    Spawn(Vector2.Zero, new Vector2(random.RandfRange(-26f, 26f), -random.RandfRange(18f, 44f)), 0.55f);
                }

                spawn = 1.4f + random.Randf();
                break;
            case BaseFx.Bubbles:
                Spawn(new Vector2(random.RandfRange(-3f, 3f), 0f), new Vector2(0f, -random.RandfRange(8f, 13f)), 1.1f);
                spawn = 0.5f;
                break;
            case BaseFx.Drip:
                Spawn(Vector2.Zero, new Vector2(0f, 26f), 0.45f);
                spawn = 2.2f;
                break;
            case BaseFx.Flies:
                Spawn(new Vector2(random.RandfRange(-9f, 9f), random.RandfRange(-6f, 6f)), new Vector2(random.RandfRange(-14f, 14f), random.RandfRange(-10f, 10f)), 0.7f);
                spawn = 0.1f;
                break;
            case BaseFx.Crackle:
                if (!GameSettings.Current.ReduceFlashing)
                {
                    crackle = 0.18f;
                }

                spawn = 1.2f + random.Randf();
                break;
        }
    }

    private void Spawn(Vector2 at, Vector2 velocity, float life)
    {
        for (int i = 0; i < particles.Length; i++)
        {
            if (particles[i].Age >= particles[i].Life)
            {
                particles[i] = new Particle { Position = at, Velocity = velocity, Age = 0f, Life = life };
                return;
            }
        }
    }
}
