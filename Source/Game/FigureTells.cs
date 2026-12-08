namespace Markwardt.ZombieSurvival;

/// <summary>The one off tells of a figure.</summary>
public enum TellPulse : byte
{
    /// <summary>A zombie notices someone: red eyes flare and dust kicks up at its feet.</summary>
    Notice,

    /// <summary>A zombie gives up the chase: a grey sigh.</summary>
    GaveUp,

    /// <summary>A skill gains a level: a ring of light at the feet.</summary>
    LevelUp,

    /// <summary>A flake of worn armor breaks off.</summary>
    Flake,

    /// <summary>A small gold glint, as for an achievement.</summary>
    Glint,

    /// <summary>A short sparkle, as after a good rest.</summary>
    Sparkle,

    /// <summary>Splinters and chips fly off a worn weapon as it lands a blow.</summary>
    Chip,

    /// <summary>A weapon snaps: a burst of pieces.</summary>
    Snap,

    /// <summary>Heavy plate rattles at a step: two small sparks at the feet.</summary>
    Rattle,
}

/// <summary>The small effects that sit on one figure and show what is going on with it: blood drips, breath, sweat, Z puffs, sparkles, a bandage patch, a shimmer, a net. A bounded handful of square particles and a few flat shapes, drawn on top of the figure and sorted with it. It only wakes while a tell is on.</summary>
public sealed partial class FigureTells : Node2D
{
    private static readonly int mostParticles = 40;

    private static readonly Color[] powerColors =
    [
        new(0.9f, 0.45f, 0.35f), new(0.45f, 0.8f, 1f), new(0.7f, 0.9f, 0.5f), new(1f, 0.7f, 0.3f),
        new(0.9f, 0.9f, 0.55f), new(0.85f, 0.65f, 1f), new(0.55f, 0.95f, 0.75f), new(1f, 0.55f, 0.7f),
    ];

    private readonly List<Particle> particles = [];

    private readonly Random random;

    private readonly float[] timers = new float[24];

    private FigureTell tells;

    private float clock;

    private float eyesLeft;

    private float ringLeft;

    private Color ringColor = new(1f, 0.85f, 0.4f);

    private int powers;

    private Color? glint;

    private int badges;

    private float sheen;

    /// <summary>Creates the tells of one figure; the seed keeps its drips and puffs from falling in step with its neighbours.</summary>
    public FigureTells(int seed)
    {
        random = new Random(seed);
        for (int i = 0; i < timers.Length; i++)
        {
            timers[i] = (float)random.NextDouble();
        }

        SetProcess(false);
    }

    /// <summary>Gets or sets the height of the figure's body, so the head and hands are found.</summary>
    public float Height { get; set; } = 36f;

    /// <summary>Gets or sets the side the figure faces: 1 for right, -1 for left.</summary>
    public float Facing { get; set; } = 1f;

    /// <summary>Gets the tells that are on.</summary>
    public FigureTell Active => tells;

    /// <summary>Gets how many particles are alive, which never goes over the limit.</summary>
    public int ParticleCount => particles.Count;

    /// <summary>Gets whether the red eyes of a zombie that just noticed someone are on.</summary>
    public bool EyesOn => eyesLeft > 0f;

    /// <summary>Sets the glint of a fitted weapon mod at the front of the figure, or none with null: a sparkle every second or two in the color of the mod.</summary>
    public void SetGlint(Color? color)
    {
        if (glint == color)
        {
            return;
        }

        glint = color;
        Wake();
    }

    /// <summary>Sets which of the zombie powers have been researched, as a bit for each, shown as dots round the feet.</summary>
    public void SetPowers(int mask)
    {
        if (powers == (mask & 0xFF))
        {
            return;
        }

        powers = mask & 0xFF;
        Wake();
    }

    /// <summary>Sets the skill pips on the belt: three bits for each skill, the number of perks unlocked from zero to four, so a trained figure wears a row of colored pips.</summary>
    public void SetBadges(int packed)
    {
        if (badges == packed)
        {
            return;
        }

        badges = packed;
        Wake();
    }

    /// <summary>Shows a skill level in the color of its skill: a ring of light and sparks, a second wider ring when the level unlocked a perk.</summary>
    public void SkillRing(Color color, bool perk)
    {
        ringLeft = perk ? 1.3f : 0.9f;
        ringColor = color;
        for (int i = 0; i < (perk ? 9 : 5); i++)
        {
            Emit(new Vector2(Rand(-9f, 9f), -Rand(2f, 10f)), new Vector2(0f, -Rand(18f, 30f)), 0.9f, color.Lightened(0.35f), 3, 0, 2);
        }

        Wake();
    }

    /// <summary>Sets the tells that are on.</summary>
    public void Set(FigureTell value)
    {
        if (value == tells)
        {
            return;
        }

        FigureTell started = value & ~tells;
        tells = value;
        if (started.HasFlag(FigureTell.Rested))
        {
            Pulse(TellPulse.Sparkle);
        }

        if (started.HasFlag(FigureTell.Steady))
        {
            clock = 0f;
        }

        Wake();
    }

    /// <summary>Starts a one off tell.</summary>
    public void Pulse(TellPulse pulse, int amount = 1)
    {
        switch (pulse)
        {
            case TellPulse.Notice:
                eyesLeft = 1.1f;
                Emit(new Vector2(0f, -1f), new Vector2(-Facing * 14f, -4f), 0.45f, new Color(0.62f, 0.59f, 0.54f, 0.7f), 5, 0, 3);
                Emit(new Vector2(Facing * 3f, -1f), new Vector2(Facing * 12f, -5f), 0.4f, new Color(0.62f, 0.59f, 0.54f, 0.7f), 5, 0, 3);
                break;
            case TellPulse.GaveUp:
                Emit(new Vector2(Facing * 4f, -Height + 8f), new Vector2(Facing * 6f, 4f), 1.1f, new Color(0.7f, 0.7f, 0.68f, 0.7f), 5, 0, 3);
                Emit(new Vector2(Facing * 4f, -Height + 9f), new Vector2(Facing * 9f, 6f), 0.9f, new Color(0.7f, 0.7f, 0.68f, 0.6f), 5, 0, 2);
                break;
            case TellPulse.LevelUp:
                ringLeft = 0.9f;
                ringColor = new Color(1f, 0.85f, 0.4f);
                for (int i = 0; i < 5; i++)
                {
                    Emit(new Vector2(Rand(-9f, 9f), -Rand(2f, 10f)), new Vector2(0f, -Rand(18f, 30f)), 0.9f, new Color(1f, 0.92f, 0.55f), 3, 0, 2);
                }

                break;
            case TellPulse.Rattle:
                Emit(new Vector2(Rand(-5f, 5f), -Rand(6f, 14f)), new Vector2(Rand(-14f, 14f), -Rand(4f, 12f)), 0.3f, new Color(1f, 0.82f, 0.45f), 3, 0, 2);
                Emit(new Vector2(Rand(-5f, 5f), -Rand(10f, 20f)), new Vector2(Rand(-14f, 14f), -Rand(4f, 12f)), 0.3f, new Color(0.75f, 0.77f, 0.82f), 0, 160f, 2);
                break;
            case TellPulse.Chip:
                for (int i = 0; i < Math.Clamp(amount, 1, 6); i++)
                {
                    Emit(new Vector2(Facing * Rand(10f, 22f), -Height * Rand(0.35f, 0.6f)), new Vector2(Facing * Rand(-8f, 30f), -Rand(8f, 26f)), 0.45f, i % 2 == 0 ? new Color(0.72f, 0.52f, 0.3f) : new Color(0.7f, 0.72f, 0.76f), 0, 210f, 2);
                }

                break;
            case TellPulse.Snap:
                for (int i = 0; i < 10; i++)
                {
                    Emit(new Vector2(Facing * Rand(8f, 20f), -Height * Rand(0.3f, 0.6f)), new Vector2(Rand(-45f, 45f), -Rand(10f, 40f)), 0.6f, i % 3 == 0 ? new Color(1f, 0.85f, 0.4f) : new Color(0.62f, 0.64f, 0.68f), 0, 230f, 2);
                }

                break;
            case TellPulse.Flake:
                for (int i = 0; i < Math.Clamp(amount, 1, 6); i++)
                {
                    Emit(new Vector2(Rand(-3f, 3f), -Height * 0.6f), new Vector2(Rand(-26f, 26f), -Rand(8f, 20f)), 0.5f, new Color(0.55f, 0.55f, 0.58f), 0, 200f, 2);
                }

                break;
            case TellPulse.Glint:
                ringLeft = 0.7f;
                ringColor = new Color(1f, 0.9f, 0.4f);
                Emit(new Vector2(0f, -Height - 4f), new Vector2(0f, -8f), 0.8f, new Color(1f, 0.95f, 0.5f), 3, 0, 3);
                break;
            case TellPulse.Sparkle:
                for (int i = 0; i < 6; i++)
                {
                    Emit(new Vector2(Rand(-8f, 8f), -Rand(4f, Height)), new Vector2(Rand(-4f, 4f), -Rand(6f, 14f)), 0.9f, new Color(1f, 0.97f, 0.65f), 3, 0, 2);
                }

                break;
        }

        Wake();
    }

    /// <summary>Clears every tell and particle.</summary>
    public void Reset()
    {
        tells = FigureTell.None;
        particles.Clear();
        eyesLeft = 0f;
        ringLeft = 0f;
        Wake();
    }

    private float Rand(float low, float high)
        => low + ((float)random.NextDouble() * (high - low));

    private void Wake()
    {
        bool active = glint != null || badges != 0 || tells != FigureTell.None || particles.Count > 0 || eyesLeft > 0f || ringLeft > 0f || powers != 0;
        SetProcess(active);
        QueueRedraw();
    }

    private void Emit(Vector2 at, Vector2 velocity, float life, Color color, byte shape, float gravity, byte size)
    {
        if (particles.Count >= mostParticles)
        {
            return;
        }

        particles.Add(new Particle(at, velocity, 0f, life, color, shape, gravity, size));
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        clock += dt;
        eyesLeft = Math.Max(0f, eyesLeft - dt);
        ringLeft = Math.Max(0f, ringLeft - dt);
        sheen = Math.Max(0f, sheen - dt);
        for (int i = particles.Count - 1; i >= 0; i--)
        {
            Particle p = particles[i];
            Vector2 velocity = p.Velocity + new Vector2(0f, p.Gravity * dt);
            Vector2 position = p.Position + (velocity * dt);
            float age = p.Age + dt;
            if (age >= p.Life || (p.Gravity > 0f && position.Y > 0f))
            {
                particles.RemoveAt(i);
                continue;
            }

            particles[i] = p with { Position = position, Velocity = velocity, Age = age };
        }

        Spawn(dt);
        QueueRedraw();
        if (glint == null && badges == 0 && tells == FigureTell.None && particles.Count == 0 && eyesLeft <= 0f && ringLeft <= 0f && powers == 0)
        {
            SetProcess(false);
        }
    }

    private bool Every(int slot, float dt, float interval)
    {
        timers[slot] -= dt;
        if (timers[slot] > 0f)
        {
            return false;
        }

        timers[slot] = interval * Rand(0.75f, 1.25f);
        return true;
    }

    private void Spawn(float dt)
    {
        if (glint is { } mark && Every(15, dt, 1.8f))
        {
            Emit(new Vector2(Facing * Rand(12f, 20f), -Height * Rand(0.4f, 0.65f)), new Vector2(0f, -4f), 0.5f, mark, 3, 0, 2);
        }

        if (tells == FigureTell.None)
        {
            return;
        }

        float h = Height;
        Vector2 mouth = new(Facing * 4f, -h + 8f);
        if (tells.HasFlag(FigureTell.Bleeding) && Every(0, dt, 0.42f))
        {
            Emit(new Vector2(Rand(-3f, 3f) - (Facing * 2f), -h * 0.5f), new Vector2(0f, 4f), 1f, new Color(0.62f, 0.07f, 0.07f), 0, 230f, 2);
        }

        if (tells.HasFlag(FigureTell.Mending) && Every(1, dt, 0.4f))
        {
            Emit(new Vector2(Rand(-7f, 7f), -Rand(4f, h * 0.7f)), new Vector2(0f, -15f), 1.1f, new Color(0.45f, 0.95f, 0.5f), 1, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Rested) && Every(2, dt, 1.1f))
        {
            Emit(new Vector2(Rand(-8f, 8f), -Rand(4f, h)), new Vector2(0f, -8f), 0.8f, new Color(1f, 0.97f, 0.65f), 3, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Jittery) && Every(3, dt, 0.22f))
        {
            float side = random.Next(2) == 0 ? -1f : 1f;
            Emit(new Vector2(side * 7f, -h * 0.42f), new Vector2(side * 10f, 0f), 0.2f, new Color(1f, 1f, 1f, 0.6f), 4, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Drowsy) && Every(4, dt, 1.5f))
        {
            Emit(mouth + new Vector2(0f, -3f), new Vector2(Facing * 4f, -9f), 1.7f, new Color(0.8f, 0.86f, 1f), 2, 0, 4);
        }

        if (tells.HasFlag(FigureTell.Sick) && Every(5, dt, 4.5f))
        {
            for (int i = 0; i < 3; i++)
            {
                Emit(mouth, new Vector2(Facing * Rand(18f, 34f), -Rand(4f, 10f)), 0.6f, new Color(0.62f, 0.78f, 0.22f), 0, 190f, 2);
            }
        }

        if (tells.HasFlag(FigureTell.Slowed) && Every(6, dt, 0.13f))
        {
            Emit(new Vector2(-Facing * 5f, -Rand(0f, 3f)), new Vector2(-Facing * 14f, 0f), 0.4f, new Color(0.62f, 0.58f, 0.5f, 0.75f), 4, 0, 4);
        }

        if (tells.HasFlag(FigureTell.Poisoned) && Every(7, dt, 0.32f))
        {
            Emit(new Vector2(Rand(-6f, 6f), -Rand(2f, h * 0.7f)), new Vector2(0f, -18f), 0.9f, new Color(0.45f, 0.85f, 0.25f), 0, 0, 2);
        }

        if (tells.HasFlag(FigureTell.ColdBreath) && !tells.HasFlag(FigureTell.Warm) && Every(8, dt, 1.5f))
        {
            Emit(mouth, new Vector2(Facing * 9f, -4f), 1.2f, new Color(0.92f, 0.95f, 1f, 0.7f), 5, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Sweat) && Every(9, dt, 0.5f))
        {
            Emit(new Vector2(Facing * 1f + Rand(-3f, 3f), -h + 6f), new Vector2(0f, 3f), 0.8f, new Color(0.6f, 0.85f, 1f), 0, 90f, 2);
        }

        if (tells.HasFlag(FigureTell.Wet) && Every(10, dt, 0.38f))
        {
            Emit(new Vector2(Rand(-6f, 6f), -h * 0.3f), new Vector2(0f, 2f), 0.6f, new Color(0.5f, 0.72f, 0.95f), 0, 210f, 2);
        }

        if (tells.HasFlag(FigureTell.Winded) && Every(11, dt, 0.65f))
        {
            Emit(mouth, new Vector2(Facing * 10f, -3f), 0.9f, new Color(0.95f, 0.95f, 0.95f, 0.65f), 5, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Regrowing) && Every(12, dt, 0.22f))
        {
            Emit(new Vector2(Rand(-7f, 7f), -Rand(2f, h * 0.8f)), new Vector2(0f, -12f), 0.9f, new Color(0.5f, 1f, 0.55f), 3, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Stunned) && Every(13, dt, 0.16f))
        {
            Emit(new Vector2(Rand(-5f, 5f), -h - 1f), new Vector2(Rand(-14f, 14f), -Rand(6f, 14f)), 0.35f, new Color(1f, 0.9f, 0.4f), 3, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Pricked) && Every(19, dt, 0.28f))
        {
            Emit(new Vector2(Rand(-5f, 5f), -1f), new Vector2(Rand(-8f, 8f), -Rand(8f, 16f)), 0.45f, new Color(0.62f, 0.07f, 0.07f), 0, 230f, 2);
        }

        if (tells.HasFlag(FigureTell.Shadowed) && Every(16, dt, 1.4f))
        {
            Emit(new Vector2(Rand(-8f, 8f), -Rand(2f, h * 0.9f)), new Vector2(Rand(-3f, 3f), -Rand(2f, 5f)), 1.6f, new Color(0.05f, 0.06f, 0.1f, 0.55f), 4, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Howling) && Every(17, dt, 0.5f))
        {
            Emit(mouth + new Vector2(Facing * 2f, -2f), new Vector2(Facing * 26f, -6f), 0.5f, new Color(0.95f, 0.9f, 0.8f, 0.75f), 5, 0, 3);
            Emit(mouth + new Vector2(Facing * 2f, 0f), new Vector2(Facing * 20f, 1f), 0.6f, new Color(0.95f, 0.9f, 0.8f, 0.6f), 5, 0, 4);
        }

        if (tells.HasFlag(FigureTell.Filtered) && Every(18, dt, 2.4f))
        {
            sheen = 0.6f;
        }

        if (tells.HasFlag(FigureTell.Crippled) && Every(14, dt, 1.1f))
        {
            Emit(new Vector2(Rand(-3f, 3f), -h * 0.4f), new Vector2(0f, 3f), 0.8f, new Color(0.3f, 0.06f, 0.06f), 0, 160f, 2);
        }
    }

    public override void _Draw()
    {
        float h = Height;
        float flip = Facing;
        foreach (Particle p in particles)
        {
            DrawParticle(p);
        }

        if (ringLeft > 0f)
        {
            float t = 1f - (ringLeft / 0.9f);
            DrawEllipse(Vector2.Zero, 6f + (t * 22f), (6f + (t * 22f)) * 0.4f, new Color(ringColor.R, ringColor.G, ringColor.B, 0.8f * (1f - t)));
        }

        if (powers != 0)
        {
            int index = 0;
            int count = BitOps(powers);
            for (int bit = 0; bit < 8; bit++)
            {
                if ((powers & (1 << bit)) == 0)
                {
                    continue;
                }

                float angle = (clock * 0.6f) + (index * MathF.Tau / Math.Max(1, count));
                Vector2 at = new(MathF.Round(MathF.Cos(angle) * 13f), MathF.Round(MathF.Sin(angle) * 5f));
                Color c = powerColors[bit];
                DrawRect(new Rect2(at, new Vector2(1f, 1f)), new Color(c.R, c.G, c.B, 0.8f));
                index++;
            }
        }

        if (badges != 0)
        {
            DrawBadges(h);
        }

        if (tells.HasFlag(FigureTell.Shadowed))
        {
            DrawEllipse(new Vector2(0f, 1f), 14f, 5f, new Color(0f, 0f, 0.04f, 0.28f), true);
            DrawEllipse(new Vector2(0f, 1f), 18f, 6.5f, new Color(0f, 0f, 0.04f, 0.14f), true);
        }

        if (tells.HasFlag(FigureTell.Pricked))
        {
            Color steel = new(0.78f, 0.82f, 0.9f);
            for (int i = 0; i < 3; i++)
            {
                float x = -5f + (i * 5f);
                DrawLine(new Vector2(x, 0f), new Vector2(x + 1f, -3f), steel, 1f);
                DrawRect(new Rect2(new Vector2(x + 1f, -4f), new Vector2(1f, 1f)), new Color(1f, 1f, 1f, 0.9f));
            }
        }

        if (tells.HasFlag(FigureTell.Wading))
        {
            for (int i = 0; i < 3; i++)
            {
                float t = ((clock * 1.3f) + (i / 3f)) % 1f;
                DrawEllipse(new Vector2(-flip * 3f, 0f), 5f + (t * 15f), (5f + (t * 15f)) * 0.35f, new Color(0.75f, 0.9f, 0.95f, 0.7f * (1f - t)));
            }
        }

        if (tells.HasFlag(FigureTell.Filtered))
        {
            Vector2 filter = new(MathF.Round((flip * 5f) - 1f), MathF.Round(-h + 11f));
            DrawRect(new Rect2(filter, new Vector2(2f, 2f)), new Color(0.4f, 0.45f, 0.4f, 0.9f));
            if (sheen > 0f)
            {
                DrawRect(new Rect2(filter + new Vector2(0f, -1f), new Vector2(1f, 1f)), new Color(0.85f, 1f, 0.8f, Math.Clamp(sheen * 1.6f, 0f, 1f)));
            }
        }

        if (tells.HasFlag(FigureTell.Warm))
        {
            float pulse = 0.5f + (0.5f * MathF.Sin(clock * 2f));
            DrawEllipse(new Vector2(0f, -h * 0.5f), 12f, (h * 0.5f) + 3f, new Color(1f, 0.6f, 0.2f, 0.12f + (0.04f * pulse)), true);
            DrawEllipse(new Vector2(0f, -h * 0.5f), 8f, h * 0.5f, new Color(1f, 0.7f, 0.3f, 0.14f + (0.04f * pulse)), true);
        }

        if (tells.HasFlag(FigureTell.Steady))
        {
            float shimmer = 0.38f + (0.17f * MathF.Sin(clock * 3.2f));
            DrawEllipse(new Vector2(0f, -h * 0.5f), 11f, (h * 0.5f) + 3f, new Color(0.45f, 0.7f, 1f, shimmer));
            DrawEllipse(new Vector2(0f, -h * 0.5f), 12f, (h * 0.5f) + 4f, new Color(0.45f, 0.7f, 1f, shimmer * 0.4f));
        }

        if (tells.HasFlag(FigureTell.Clotted))
        {
            Vector2 patch = new(MathF.Round((-flip * 4f) - 2f), MathF.Round(-h * 0.55f));
            DrawRect(new Rect2(patch - new Vector2(1f, 1f), new Vector2(6f, 5f)), new Color(0.35f, 0.25f, 0.25f, 0.9f));
            DrawRect(new Rect2(patch, new Vector2(4f, 3f)), new Color(0.93f, 0.9f, 0.84f));
            DrawRect(new Rect2(patch + new Vector2(1f, 1f), new Vector2(2f, 1f)), new Color(0.78f, 0.3f, 0.3f));
        }

        if (tells.HasFlag(FigureTell.Rooted))
        {
            Color rope = new(0.62f, 0.45f, 0.24f, 0.95f);
            Color dark = new(0.34f, 0.24f, 0.12f, 0.9f);
            for (int i = 0; i < 4; i++)
            {
                float y = -h * (0.2f + (i * 0.18f));
                DrawLine(new Vector2(-6f, y), new Vector2(6f, y + 2f), i % 2 == 0 ? rope : dark, 1f);
                DrawLine(new Vector2(6f, y), new Vector2(-6f, y + 2f), i % 2 == 0 ? dark : rope, 1f);
            }
        }

        if (eyesLeft > 0f)
        {
            float glow = Math.Clamp(eyesLeft / 0.4f, 0f, 1f);
            Vector2 eye = new(MathF.Round((flip * 3f) - 1f), MathF.Round(-h + 7f));
            DrawRect(new Rect2(eye + new Vector2(-1f, -1f), new Vector2(7f, 4f)), new Color(1f, 0.1f, 0.05f, 0.22f * glow));
            DrawRect(new Rect2(eye, new Vector2(2f, 2f)), new Color(1f, 0.15f, 0.1f, glow));
            DrawRect(new Rect2(eye + new Vector2(4f, 0f), new Vector2(2f, 2f)), new Color(1f, 0.15f, 0.1f, glow));
        }
    }

    private void DrawBadges(float h)
    {
        int count = 0;
        for (int skill = 0; skill < SkillBadgeRules.Skills; skill++)
        {
            count += SkillBadgeRules.TierOf(badges, skill) > 0 ? 1 : 0;
        }

        float x = -count;
        float y = MathF.Round(-h * 0.36f);
        for (int skill = 0; skill < SkillBadgeRules.Skills; skill++)
        {
            int tier = SkillBadgeRules.TierOf(badges, skill);
            if (tier == 0)
            {
                continue;
            }

            Color c = SkillBadgeRules.ColorOf(skill);
            DrawRect(new Rect2(new Vector2(x, y), new Vector2(1f, tier >= 3 ? 2f : 1f)), new Color(c.R, c.G, c.B, 0.55f + (tier * 0.11f)));
            if (tier >= 4)
            {
                DrawRect(new Rect2(new Vector2(x, y - 1f), new Vector2(1f, 1f)), new Color(1f, 1f, 0.85f, 0.85f));
            }

            x += 2f;
        }
    }

    private static int BitOps(int mask)
        => System.Numerics.BitOperations.PopCount((uint)mask);

    private void DrawEllipse(Vector2 center, float rx, float ry, Color color, bool filled = false)
    {
        Vector2[] points = new Vector2[17];
        for (int i = 0; i < points.Length; i++)
        {
            float angle = i * MathF.Tau / 16f;
            points[i] = center + new Vector2(MathF.Cos(angle) * rx, MathF.Sin(angle) * ry);
        }

        if (filled)
        {
            DrawColoredPolygon(points[..16], color);
        }
        else
        {
            DrawPolyline(points, color, 1f);
        }
    }

    private void DrawParticle(Particle p)
    {
        float life = 1f - (p.Age / p.Life);
        Color color = new(p.Color.R, p.Color.G, p.Color.B, p.Color.A * Math.Clamp(life * 1.6f, 0f, 1f));
        Vector2 at = new(MathF.Round(p.Position.X), MathF.Round(p.Position.Y));
        float size = p.Size;
        switch (p.Shape)
        {
            case 1:
                DrawRect(new Rect2(at + new Vector2(-1f, 0f), new Vector2(3f, 1f)), color);
                DrawRect(new Rect2(at + new Vector2(0f, -1f), new Vector2(1f, 3f)), color);
                break;
            case 2:
                DrawRect(new Rect2(at, new Vector2(size, 1f)), color);
                DrawRect(new Rect2(at + new Vector2(size - 2f, 1f), new Vector2(1f, 1f)), color);
                DrawRect(new Rect2(at + new Vector2(size - 3f, 2f), new Vector2(1f, 1f)), color);
                DrawRect(new Rect2(at + new Vector2(0f, 3f), new Vector2(size, 1f)), color);
                break;
            case 3:
                DrawRect(new Rect2(at + new Vector2(-1f, 0f), new Vector2(3f, 1f)), color);
                DrawRect(new Rect2(at + new Vector2(0f, -1f), new Vector2(1f, 3f)), color);
                DrawRect(new Rect2(at, new Vector2(1f, 1f)), new Color(1f, 1f, 1f, color.A));
                break;
            case 4:
                DrawRect(new Rect2(at, new Vector2(size, 1f)), color);
                break;
            case 5:
                float grown = size + (p.Age / p.Life * 2f);
                DrawRect(new Rect2(at - new Vector2(MathF.Floor(grown / 2f), MathF.Floor(grown / 2f)), new Vector2(MathF.Round(grown), MathF.Round(grown))), color);
                break;
            default:
                DrawRect(new Rect2(at, new Vector2(size > 1f ? 1f : size, size)), color);
                break;
        }
    }

    private readonly record struct Particle(Vector2 Position, Vector2 Velocity, float Age, float Life, Color Color, byte Shape, float Gravity, byte Size);
}
