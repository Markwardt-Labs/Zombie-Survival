namespace Markwardt.ZombieSurvival;

/// <summary>A short burst of square particles that flies out and falls. Blood droplets are physical: they fall until they reach the ground under the wound, then lie there as small flat stains that dry, fade and are counted so only <see cref="BloodStainRules.MaxStains"/> bursts keep theirs.</summary>
public sealed partial class BurstEffect : Node2D
{
    private static readonly List<BurstEffect> stained = [];

    private readonly List<Drop> particles = [];

    private readonly Color color;

    private readonly Color accent;

    private readonly bool blood;

    private readonly bool shards;

    private float age;

    private float stainAge;

    private bool settled;

    private readonly float life;

    private readonly float gravity;

    private readonly bool breath;

    public BurstEffect(FxKind kind, SeededRandom random)
    {
        blood = HitSprayRules.IsBlood(kind);
        shards = kind == FxKind.Shards;
        breath = kind == FxKind.Breath;
        gravity = kind is FxKind.Puff or FxKind.Soot ? 28f : breath ? -7f : 260f;
        (color, accent, int count, float speed, life) = kind switch
        {
            FxKind.Breath => (new Color(0.86f, 0.9f, 0.96f, 0.5f), new Color(0.7f, 0.77f, 0.88f, 0.38f), 3, 11f, 1.1f),
            FxKind.Puff => (new Color(0.62f, 0.59f, 0.54f, 0.7f), new Color(0.46f, 0.43f, 0.4f, 0.6f), 4, 16f, 0.45f),
            FxKind.Splash => (new Color(0.72f, 0.84f, 0.92f, 0.85f), new Color(0.45f, 0.62f, 0.74f, 0.8f), 5, 42f, 0.32f),
            FxKind.Pebbles => (new Color(0.66f, 0.62f, 0.55f), new Color(0.36f, 0.33f, 0.29f), 4, 48f, 0.34f),
            FxKind.Rust => (new Color(0.72f, 0.38f, 0.16f), new Color(0.5f, 0.24f, 0.1f), 3, 34f, 0.32f),
            FxKind.Grit => (new Color(0.76f, 0.68f, 0.54f, 0.85f), new Color(0.54f, 0.46f, 0.36f, 0.8f), 3, 26f, 0.36f),
            FxKind.Hide => (new Color(0.56f, 0.46f, 0.42f), new Color(0.34f, 0.26f, 0.26f), 5, 40f, 0.5f),
            FxKind.Soot => (new Color(0.4f, 0.36f, 0.33f, 0.9f), new Color(0.26f, 0.23f, 0.21f, 0.85f), 8, 22f, 0.7f),
            FxKind.Shards => (new Color(0.8f, 0.92f, 0.96f, 0.9f), new Color(0.55f, 0.72f, 0.8f, 0.8f), 11, 70f, 2.4f),
            _ when HitSprayRules.IsBlood(kind) => (new Color(0.62f, 0.08f, 0.08f), new Color(0.38f, 0.04f, 0.06f), HitSprayRules.Spray(kind).Count, HitSprayRules.Spray(kind).Speed, 0.5f),
            FxKind.Wood => (new Color(0.55f, 0.38f, 0.2f), new Color(0.35f, 0.22f, 0.12f), 10, 80f, 0.55f),
            FxKind.Dust => (new Color(0.6f, 0.58f, 0.54f), new Color(0.4f, 0.38f, 0.36f), 12, 50f, 0.7f),
            FxKind.Spark => (new Color(1f, 0.85f, 0.4f), new Color(1f, 0.55f, 0.2f), 8, 90f, 0.35f),
            _ => (new Color(0.9f, 0.9f, 0.9f), new Color(0.6f, 0.6f, 0.6f), 6, 40f, 0.4f),
        };
        (_, _, float from, float to, float big) = HitSprayRules.Spray(kind);
        int way = HitSprayRules.Direction(kind);
        for (int i = 0; i < count; i++)
        {
            float angle = breath ? random.Range(-0.7f, 0.1f) : blood ? random.Range(from, to) : random.Range(-Mathf.Pi, 0f);
            float power = random.Range(0.3f, 1f) * speed;
            float size = breath ? 1 : kind == FxKind.Soot ? (random.Chance(0.5f) ? 3 : 2) : random.Chance(blood ? big : 0.4f) ? 2 : 1;
            Vector2 velocity = new(MathF.Cos(angle) * power * (way < 0 ? -1f : 1f), (MathF.Sin(angle) * power) - (breath ? 0f : 20f));
            particles.Add(new Drop(Vector2.Zero, velocity, size, BloodStainRules.GroundDepth + random.Range(-3f, 4f)));
        }

        ZIndex = 20;
    }

    /// <summary>Gets how many blood bursts keep stains on the ground now.</summary>
    public static int StainedCount => stained.Count;

    /// <summary>Returns whether a settled blood stain lies within a few pixels of a floor point of the zone a view shows; boots that step there carry blood.</summary>
    public static bool StainNear(Node2D zoneHolder, Vector2 point)
    {
        foreach (BurstEffect burst in stained)
        {
            if (!IsInstanceValid(burst) || burst.GetParent() != zoneHolder)
            {
                continue;
            }

            foreach (Drop drop in burst.particles)
            {
                Vector2 at = burst.Position + drop.Position;
                if (Math.Abs(at.X - point.X) <= 7f && Math.Abs(at.Y - point.Y) <= 5f)
                {
                    return true;
                }
            }
        }

        return false;
    }

    /// <summary>Gets whether this burst has settled into stains.</summary>
    public bool Settled => settled;

    /// <summary>Gets or sets the zone the burst lies in, which a save needs to put its stains back.</summary>
    public int Zone { get; set; } = -1;

    /// <summary>Returns the stains lying under a node, oldest first, as a save keeps them.</summary>
    public static List<StainSave> StainsToSave(Node within)
        => [.. stained.Where(b => IsInstanceValid(b) && !b.IsQueuedForDeletion() && b.Zone >= 0 && within.IsAncestorOf(b)).Select(b => b.ToSave())];

    /// <summary>Makes the stains a blood burst leaves once its drops are down, for a blow nobody on this machine watches.</summary>
    public static BurstEffect Landed(FxKind kind, SeededRandom random, Vector2 position, int zone)
    {
        BurstEffect burst = new(kind, random) { Position = position, Zone = zone };
        while (!burst.settled)
        {
            burst._Process(1.0 / 60.0);
        }

        return burst;
    }

    /// <summary>Makes the stains of a save as they lay, already settled.</summary>
    public static BurstEffect Restore(StainSave save)
    {
        BurstEffect burst = new(FxKind.Blood, new SeededRandom(0)) { Position = new Vector2(save.X, save.Y), Zone = save.Zone };
        burst.particles.Clear();
        for (int i = 0; i + 2 < save.Drops.Count; i += 3)
        {
            burst.particles.Add(new Drop(new Vector2(save.Drops[i], save.Drops[i + 1]), Vector2.Zero, save.Drops[i + 2], save.Drops[i + 1]) { Landed = true });
        }

        burst.stainAge = save.Age;
        burst.Settle();
        burst.Dry();
        return burst;
    }

    /// <summary>Returns the stains of this burst as a save keeps them.</summary>
    public StainSave ToSave()
        => new()
        {
            Zone = Zone,
            X = Position.X,
            Y = Position.Y,
            Age = stainAge,
            Drops = [.. particles.SelectMany(d => new[] { (int)MathF.Round(d.Position.X), (int)MathF.Round(d.Position.Y), (int)d.Size })],
        };

    // Not on leaving the tree: stains move from a waiting node into their view and must stay counted.
    public override void _Notification(int what)
    {
        if (what == NotificationPredelete)
        {
            stained.Remove(this);
        }
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        if (settled)
        {
            stainAge += dt;
            if (BloodStainRules.Alpha(stainAge) <= 0f)
            {
                QueueFree();
                return;
            }

            Dry();
            return;
        }

        age += dt;
        bool flying = false;
        for (int i = 0; i < particles.Count; i++)
        {
            Drop drop = particles[i];
            if (drop.Landed)
            {
                continue;
            }

            Vector2 velocity = drop.Velocity;
            velocity.Y += gravity * dt;
            Vector2 position = drop.Position + (velocity * dt);
            if ((blood || shards) && BloodStainRules.Landed(position.Y, drop.Ground) && velocity.Y > 0f)
            {
                particles[i] = drop with { Position = new Vector2(position.X, drop.Ground), Velocity = Vector2.Zero, Landed = true };
                continue;
            }

            flying = true;
            particles[i] = drop with { Position = position, Velocity = velocity };
        }

        if (blood)
        {
            if (!flying || age > 2f)
            {
                Settle();
            }

            QueueRedraw();
            return;
        }

        if (age > life)
        {
            QueueFree();
            return;
        }

        // Shards fade only in the last third of their life, so they lie on the floor a while.
        Modulate = new Color(1f, 1f, 1f, Math.Clamp((life - age) / (life * (shards ? 0.35f : 0.4f)), 0f, 1f));
        QueueRedraw();
    }

    public override void _Draw()
    {
        for (int i = 0; i < particles.Count; i++)
        {
            Drop drop = particles[i];
            Color paint = i % 2 == 0 ? color : accent;
            if (drop.Landed)
            {
                DrawRect(new Rect2(MathF.Round(drop.Position.X), MathF.Round(drop.Position.Y), shards ? 2 : BloodStainRules.StainWidth((int)drop.Size), 1), paint);
            }
            else
            {
                DrawRect(new Rect2(MathF.Round(drop.Position.X), MathF.Round(drop.Position.Y), drop.Size, drop.Size), paint);
            }
        }
    }

    // Stains darken as they dry and fade at the end of their time.
    private void Dry()
    {
        float dry = BloodStainRules.Dryness(stainAge);
        Modulate = new Color(1f - (0.25f * dry), 1f - (0.1f * dry), 1f - (0.1f * dry), BloodStainRules.Alpha(stainAge));
    }

    private void Settle()
    {
        settled = true;
        for (int i = 0; i < particles.Count; i++)
        {
            if (!particles[i].Landed)
            {
                particles[i] = particles[i] with { Position = new Vector2(particles[i].Position.X, particles[i].Ground), Velocity = Vector2.Zero, Landed = true };
            }
        }

        // Under the figures: a stain is part of the ground.
        ZIndex = -1;
        stained.Add(this);
        while (stained.Count > BloodStainRules.MaxStains)
        {
            BurstEffect oldest = stained[0];
            stained.RemoveAt(0);
            if (IsInstanceValid(oldest))
            {
                oldest.QueueFree();
            }
        }

        QueueRedraw();
    }

    private readonly record struct Drop(Vector2 Position, Vector2 Velocity, float Size, float Ground)
    {
        public bool Landed { get; init; }
    }
}
