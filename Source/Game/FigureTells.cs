namespace Markwardt.ZombieSurvival;

/// <summary>The one off tells of a figure.</summary>
public enum TellPulse : byte
{
    /// <summary>A zombie notices someone: red eyes flare and dust kicks up at its feet.</summary>
    Notice,

    /// <summary>A zombie gives up the chase: a grey sigh.</summary>
    GaveUp,

    /// <summary>A flake of worn armor breaks off.</summary>
    Flake,

    /// <summary>Splinters and chips fly off a worn weapon as it lands a blow.</summary>
    Chip,

    /// <summary>A weapon snaps: a burst of pieces.</summary>
    Snap,

    /// <summary>Heavy plate rattles at a step: two small sparks at the feet.</summary>
    Rattle,

    /// <summary>A bout of being sick: a spatter from a bent figure's mouth.</summary>
    Retch,

    /// <summary>A lockpick snaps in a lock: its two halves drop to the floor.</summary>
    PickSnap,

    /// <summary>A survivor lies down to rest on a bed, a cot or a bedroll.</summary>
    Nap,
}

/// <summary>The small effects that sit on one figure and show what is going on with it: blood drips, breath, sweat, Z puffs, a bandage patch, a net. A bounded handful of square particles and a few flat shapes, drawn on top of the figure and sorted with it. It only wakes while a tell is on.</summary>
public sealed partial class FigureTells : Node2D
{
    private static readonly int mostParticles = 40;

    private readonly List<Particle> particles = [];

    private readonly Random random;

    private readonly float[] timers = new float[28];

    private FigureTell tells;

    private float clock;

    private DrawLayer? shine;

    private DrawLayer? blaze;

    private float eyesLeft;

    private bool chained;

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

    /// <summary>Gets or sets whether the figure sits on a ride, so nothing is drawn on the ground at its feet, which would lie across the vehicle.</summary>
    public bool Riding { get; set; }

    /// <summary>Gets or sets the side the figure faces: 1 for right, -1 for left.</summary>
    public float Facing { get; set; } = 1f;

    /// <summary>Gets or sets where the eye sits for <see cref="FigureTell.Eyeshine"/>, from the feet and facing right.</summary>
    public Vector2 Eye { get; set; }

    /// <summary>Gets or sets what the figure lifts while a blow is gathered (<see cref="FigureTell.Winding"/>).</summary>
    public Heft Heft { get; set; }

    /// <summary>Gets or sets whether the figure drags old chain wound round it: the guardian of a source or the marked target of a hunt.</summary>
    public bool Chained
    {
        get => chained;
        set
        {
            if (value != chained)
            {
                chained = value;
                Wake();
            }
        }
    }

    /// <summary>Gets the tells that are on.</summary>
    public FigureTell Active => tells;

    /// <summary>Gets how many particles are alive, which never goes over the limit.</summary>
    public int ParticleCount => particles.Count;

    /// <summary>Gets whether the red eyes of a zombie that just noticed someone are on.</summary>
    public bool EyesOn => eyesLeft > 0f;

    /// <summary>Sets the tells that are on.</summary>
    public void Set(FigureTell value)
    {
        if (value == tells)
        {
            return;
        }

        tells = value;
        UpdateShine();
        UpdateBlaze();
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
            case TellPulse.Rattle:
                Emit(new Vector2(Rand(-5f, 5f), -Rand(6f, 14f)), new Vector2(Rand(-14f, 14f), -Rand(4f, 12f)), 0.3f, new Color(1f, 0.82f, 0.45f), 3, 0, 2);
                Emit(new Vector2(Rand(-5f, 5f), -Rand(10f, 20f)), new Vector2(Rand(-14f, 14f), -Rand(4f, 12f)), 0.3f, new Color(0.75f, 0.77f, 0.82f), 0, 160f, 2);
                break;
            case TellPulse.Retch:
                for (int i = 0; i < 12; i++)
                {
                    Emit(new Vector2(Facing * Rand(8f, 13f), -Height * Rand(0.5f, 0.58f)), new Vector2(Facing * Rand(6f, 34f), -Rand(0f, 10f)), 0.9f, i % 3 == 0 ? new Color(0.74f, 0.8f, 0.34f) : new Color(0.52f, 0.68f, 0.18f), 0, 170f, 2);
                }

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
        }

        Wake();
    }

    /// <summary>Clears every tell and particle.</summary>
    public void Reset()
    {
        tells = FigureTell.None;
        chained = false;
        particles.Clear();
        eyesLeft = 0f;
        Wake();
    }

    private float Rand(float low, float high)
        => low + ((float)random.NextDouble() * (high - low));

    private void Wake()
    {
        bool active = tells != FigureTell.None || chained || particles.Count > 0 || eyesLeft > 0f;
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
        UpdateShine();
        UpdateBlaze();
        QueueRedraw();
        if (tells == FigureTell.None && !chained && particles.Count == 0 && eyesLeft <= 0f)
        {
            SetProcess(false);
        }
    }

    // Eyes that shine back are drawn on a layer the dark leaves alone, or the night would swallow them.
    private void UpdateShine()
    {
        bool on = tells.HasFlag(FigureTell.Eyeshine);
        if (!on && shine == null)
        {
            return;
        }

        if (shine == null)
        {
            shine = new DrawLayer(PaintShine, 0) { Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded } };
            AddChild(shine);
        }

        // Two points that blink now and then, never while the red flare of noticing someone is on.
        shine.Visible = on && Eye != Vector2.Zero && eyesLeft <= 0f && (clock + timers[25]) % 3.4f < 3.22f;
        shine.QueueRedraw();
    }

    // The far eye is half hidden by the head.
    private void PaintShine(DrawLayer layer)
    {
        float column = MathF.Floor(Eye.X);
        Vector2 at = new(Facing < 0f ? -column - 1f : column, MathF.Floor(Eye.Y));
        layer.DrawRect(new Rect2(at, new Vector2(1f, 2f)), new Color(0.82f, 1f, 0.5f));
        layer.DrawRect(new Rect2(at + new Vector2(Facing * 2f, 0f), new Vector2(1f, 1f)), new Color(0.6f, 0.9f, 0.35f, 0.85f));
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
        if (tells == FigureTell.None)
        {
            return;
        }

        float h = Height;
        Vector2 mouth = new(Facing * 4f, -h + 8f);
        if (tells.HasFlag(FigureTell.Bleeding) && Every(0, dt, 0.22f))
        {
            Emit(new Vector2(Rand(-3f, 3f) - (Facing * 5f), -h * 0.5f), new Vector2(0f, 4f), 1f, new Color(0.86f, 0.08f, 0.08f), 4, 190f, 2);
        }

        if (tells.HasFlag(FigureTell.Jittery) && Every(3, dt, 0.24f))
        {
            // Tremble lines on both sides of the hands.
            for (int side = -1; side <= 1; side += 2)
            {
                Emit(new Vector2((side * 10f) - 3f, -h * 0.46f), new Vector2(side * 8f, 0f), 0.3f, new Color(1f, 1f, 1f, 0.95f), 4, 0, 5);
                Emit(new Vector2((side * 11f) - 2f, (-h * 0.46f) + 4f), new Vector2(side * 8f, 0f), 0.3f, new Color(1f, 1f, 1f, 0.8f), 4, 0, 4);
            }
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
            Emit(new Vector2(-Facing * Rand(6f, 11f), -Rand(0f, 3f)), new Vector2(-Facing * 14f, -3f), 0.55f, new Color(0.74f, 0.68f, 0.56f, 0.85f), 5, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Poisoned) && Every(7, dt, 0.32f))
        {
            Emit(new Vector2(Rand(-6f, 6f), -Rand(2f, h * 0.7f)), new Vector2(0f, -18f), 0.9f, new Color(0.45f, 0.85f, 0.25f), 0, 0, 2);
        }

        if (tells.HasFlag(FigureTell.ColdBreath) && !tells.HasFlag(FigureTell.Warm) && Every(8, dt, 1.5f))
        {
            // A small cloud of two puffs, held clear of the face.
            Emit(mouth + new Vector2(Facing * 3f, 2f), new Vector2(Facing * 5f, -2f), 1.1f, new Color(0.92f, 0.95f, 1f, 0.85f), 5, 0, 3);
            Emit(mouth + new Vector2(Facing * 6f, 1f), new Vector2(Facing * 8f, -4f), 1.4f, new Color(0.92f, 0.95f, 1f, 0.65f), 5, 0, 4);
        }

        if (tells.HasFlag(FigureTell.Sweat) && Every(9, dt, 0.5f))
        {
            Emit(new Vector2(Facing * 1f + Rand(-3f, 3f), -h + 6f), new Vector2(0f, 3f), 0.8f, new Color(0.6f, 0.85f, 1f), 0, 90f, 2);
        }

        if (tells.HasFlag(FigureTell.Wet) && Every(10, dt, 0.11f))
        {
            Emit(new Vector2(Rand(-8f, 8f), -h * Rand(0.35f, 0.85f)), new Vector2(0f, 4f), 0.7f, new Color(0.72f, 0.88f, 1f), 0, 190f, 2);
        }

        if (tells.HasFlag(FigureTell.Steaming) && Every(27, dt, 0.2f))
        {
            // Pale wisps lift off the shoulders and sleeves and spread as they rise.
            Emit(new Vector2(Rand(-8f, 6f), -h * Rand(0.45f, 0.9f)), new Vector2(Rand(-3f, 3f), -Rand(10f, 16f)), 1.1f, new Color(0.9f, 0.92f, 0.95f, 0.6f), 5, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Winded) && Every(11, dt, 0.65f))
        {
            // The head hangs forward while winded, so the pant starts well out in front of it.
            Emit(mouth + new Vector2(Facing * 8f, 3f), new Vector2(Facing * 10f, -2f), 0.9f, new Color(0.95f, 0.95f, 0.95f, 0.65f), 5, 0, 3);
        }

        if (tells.HasFlag(FigureTell.Flask) && Every(23, dt, 1.1f))
        {
            // A wisp off the open neck of the thermos.
            Emit(new Vector2((-Facing * 8f) - 1f, (-h * 0.4f) - 6f), new Vector2(-Facing * 2f, -9f), 1f, new Color(0.95f, 0.96f, 1f, 0.7f), 5, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Scenting) && Every(24, dt, 0.42f))
        {
            // Two short snorts out of the raised nose: thin streaks of breath, as flat as a nostril blows them.
            Vector2 nose = mouth + new Vector2(Facing * 6f, -4f);
            for (int i = 0; i < 2; i++)
            {
                Vector2 from = nose + new Vector2(Facing < 0f ? -3f : 0f, i * 3f);
                Emit(from, new Vector2(Facing * (20f - (i * 5f)), 3f + (i * 6f)), 0.45f, new Color(0.9f, 0.93f, 0.97f, 0.9f), 4, 0, 4);
                Emit(from + new Vector2(-Facing * 3f, 1f), new Vector2(Facing * (14f - (i * 4f)), 3f + (i * 6f)), 0.4f, new Color(0.62f, 0.66f, 0.74f, 0.8f), 4, 0, 3);
            }
        }

        if (tells.HasFlag(FigureTell.Enraged) && Every(26, dt, 0.3f))
        {
            // Hard breaths blown out both ways from a head thrown forward, and spit with them.
            Vector2 head = mouth + new Vector2(Facing * 5f, 0f);
            Emit(head, new Vector2(Facing * Rand(20f, 30f), -Rand(2f, 10f)), 0.4f, new Color(0.96f, 0.94f, 0.92f, 0.85f), 5, 0, 3);
            Emit(head + new Vector2(-Facing * 8f, -6f), new Vector2(-Facing * Rand(8f, 16f), -Rand(14f, 22f)), 0.5f, new Color(0.9f, 0.9f, 0.9f, 0.7f), 5, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Pricked) && Every(19, dt, 0.28f))
        {
            Emit(new Vector2(Rand(-5f, 5f), -1f), new Vector2(Rand(-8f, 8f), -Rand(8f, 16f)), 0.45f, new Color(0.62f, 0.07f, 0.07f), 0, 230f, 2);
        }

        if (tells.HasFlag(FigureTell.Shadowed) && Every(16, dt, 1.4f))
        {
            Emit(new Vector2(Rand(-8f, 8f), -Rand(2f, h * 0.9f)), new Vector2(Rand(-3f, 3f), -Rand(2f, 5f)), 1.6f, new Color(0.05f, 0.06f, 0.1f, 0.55f), 4, 0, 2);
        }

        if (tells.HasFlag(FigureTell.Burning) && Every(20, dt, 0.16f))
        {
            Emit(new Vector2(Rand(-6f, 6f), -Rand(4f, h * 0.8f)), new Vector2(Rand(-4f, 4f), -Rand(14f, 26f)), 0.7f, Rand(0f, 1f) < 0.5f ? new Color(1f, 0.55f, 0.1f) : new Color(1f, 0.82f, 0.25f), 0, 0, 2);
            if (Every(21, dt, 0.5f))
            {
                Emit(new Vector2(Rand(-3f, 3f), -h - 2f), new Vector2(Facing * 3f, -9f), 1.4f, new Color(0.3f, 0.3f, 0.3f, 0.55f), 5, 0, 3);
            }
        }

        if (tells.HasFlag(FigureTell.Winding) && Heft == Heft.Shoulder && Every(22, dt, 0.2f))
        {
            Emit(new Vector2(-Facing * 3f, -1f), new Vector2(-Facing * 10f, -3f), 0.4f, new Color(0.62f, 0.58f, 0.5f, 0.7f), 4, 0, 3);
        }

        if (tells.HasFlag(FigureTell.BadWound) && Every(15, dt, 2.2f))
        {
            Emit(new Vector2(-Facing * 5f, -h * 0.5f), new Vector2(0f, 3f), 0.9f, new Color(0.55f, 0.6f, 0.2f), 0, 150f, 2);
        }

        if (tells.HasFlag(FigureTell.Crippled) && Every(14, dt, 1.1f))
        {
            Emit(new Vector2(Rand(-3f, 3f), -h * 0.4f), new Vector2(0f, 3f), 0.8f, new Color(0.3f, 0.06f, 0.06f), 0, 160f, 2);
        }
    }

    // The rag of a horde leader: knotted at the neck and streaming back in a few torn strips that sway.
    private void DrawLeaderCloth(float h, float flip)
    {
        Color cloth = new(0.72f, 0.12f, 0.1f);
        Color dark = new(0.42f, 0.06f, 0.06f);
        float neck = -h + 12f;
        DrawRect(new Rect2(MathF.Round((-flip * 1f) - 3f), MathF.Round(neck), 6f, 2f), dark);
        for (int i = 0; i < 3; i++)
        {
            float sway = MathF.Sin((clock * 4.5f) + (i * 1.3f)) * 1.5f;
            float length = 7f + (i * 3f);
            float x = (-flip * (3f + (i * 3f))) + (flip < 0f ? 0f : -1f);
            DrawRect(new Rect2(MathF.Round(x), MathF.Round(neck + 1f + (i * 2f) + sway), 3f, 2f), i == 1 ? dark : cloth);
            DrawRect(new Rect2(MathF.Round(x - (flip * (length - 3f))), MathF.Round(neck + 2f + (i * 2f) + (sway * 1.6f)), 3f, 1f), cloth);
        }
    }

    // A strap of chain over the shoulder, a turn round the waist and a loose end that drags a padlock behind.
    private void DrawChain(float h, float flip)
    {
        float shoulder = MathF.Round(-h * 0.64f);
        float waist = MathF.Round(-h * 0.42f);
        DrawLinks(new Vector2(-flip * 4f, shoulder), new Vector2(flip * 4f, waist));
        DrawLinks(new Vector2(-5f, waist), new Vector2(5f, waist + 1f));
        float sway = MathF.Round(MathF.Sin(clock * 3f));
        Vector2 heel = new(-flip * 8f, -2f);
        Vector2 end = new((-flip * 15f) + sway, -2f);

        // It falls from the hip and then lies along the ground: a straight run reads as a striped pole.
        DrawLinks(new Vector2(-flip * 5f, waist + 1f), heel);
        DrawLinks(heel, end);
        DrawRect(new Rect2(end.X - 2f, -3f, 5f, 4f), new Color(0.07f, 0.07f, 0.09f));
        DrawRect(new Rect2(end.X - 1f, -2f, 3f, 2f), new Color(0.66f, 0.52f, 0.24f));
    }

    // A dark edged run of links, bright and dull in turn.
    private void DrawLinks(Vector2 from, Vector2 to)
    {
        DrawLine(from, to, new Color(0.07f, 0.07f, 0.09f), 2f);
        int count = Math.Max(1, (int)(from.DistanceTo(to) / 3f));
        for (int i = 0; i <= count; i++)
        {
            Vector2 at = from.Lerp(to, i / (float)count).Round();
            Color iron = i % 5 == 3 ? new Color(0.46f, 0.3f, 0.2f) : new Color(0.5f, 0.51f, 0.55f);
            DrawRect(new Rect2(at - Vector2.One, i % 2 == 0 ? new Vector2(3f, 2f) : new Vector2(1f, 3f)), i % 2 == 0 ? iron : iron.Darkened(0.35f));
        }
    }

    // A cloth band tied round the forehead with two short ends flicking out behind.
    private void DrawSweatband(float h, float flip)
    {
        Color cloth = new(0.2f, 0.78f, 0.86f);
        Color edge = new(0.05f, 0.18f, 0.24f);
        float brow = MathF.Round(-h + 4f);
        // Thin cloth tied round the head, knotted at the back: any thicker and it reads as a bar floating over the figure.
        DrawRect(new Rect2(-5f, brow, 10f, 1f), cloth);
        DrawRect(new Rect2(-5f, brow + 1f, 10f, 1f), edge);
        float flick = MathF.Round(MathF.Sin(clock * 3f));
        float knot = flip > 0f ? -7f : 5f;
        DrawRect(new Rect2(knot, brow, 2f, 2f), cloth);
        DrawRect(new Rect2(knot + (flip > 0f ? -1f : 1f), brow + 2f + MathF.Max(0f, flick), 2f, 3f), cloth.Darkened(0.2f));
    }

    // A brass keepsake on a red cord that hangs over the chest and swings a little.
    private void DrawKeepsake(float h)
    {
        Color cord = new(0.78f, 0.12f, 0.14f);
        float neck = MathF.Round(-h + 13f);
        float swing = MathF.Round(MathF.Sin(clock * 2.2f));
        Vector2 charm = new(swing, neck + 7f);
        DrawLine(new Vector2(-4f, neck), charm, cord, 1f);
        DrawLine(new Vector2(4f, neck), charm, cord, 1f);
        DrawRect(new Rect2(charm + new Vector2(-2f, 0f), new Vector2(4f, 4f)), new Color(0.22f, 0.15f, 0.04f));
        DrawRect(new Rect2(charm + new Vector2(-1f, 1f), new Vector2(2f, 2f)), new Color(0.96f, 0.78f, 0.26f));
    }

    // A round army canteen on a webbing strap across the chest, riding on the hip.
    private void DrawCanteen(float h, float flip)
    {
        Color strap = new(0.34f, 0.28f, 0.16f);
        Vector2 hip = new(MathF.Round(-flip * 7f), MathF.Round(-h * 0.4f));
        DrawLine(new Vector2(flip * 4f, -h * 0.68f), hip, strap, 2f);
        DrawRect(new Rect2(hip + new Vector2(-4f, 0f), new Vector2(8f, 9f)), new Color(0.1f, 0.14f, 0.08f));
        DrawRect(new Rect2(hip + new Vector2(-3f, 1f), new Vector2(6f, 7f)), new Color(0.38f, 0.52f, 0.26f));
        DrawRect(new Rect2(hip + new Vector2(-2f, 2f), new Vector2(2f, 3f)), new Color(0.58f, 0.7f, 0.4f));
        DrawRect(new Rect2(hip + new Vector2(-1f, -2f), new Vector2(3f, 2f)), new Color(0.78f, 0.8f, 0.82f));
    }

    // A steel thermos hooked to the belt with its cup off.
    private void DrawFlask(float h, float flip)
    {
        Vector2 hip = new(MathF.Round(-flip * 8f), MathF.Round(-h * 0.4f));
        DrawRect(new Rect2(hip + new Vector2(-3f, -4f), new Vector2(6f, 11f)), new Color(0.12f, 0.13f, 0.16f));
        DrawRect(new Rect2(hip + new Vector2(-2f, -3f), new Vector2(4f, 9f)), new Color(0.7f, 0.74f, 0.8f));
        DrawRect(new Rect2(hip + new Vector2(-2f, -1f), new Vector2(4f, 3f)), new Color(0.78f, 0.2f, 0.18f));
        DrawRect(new Rect2(hip + new Vector2(-1f, -3f), new Vector2(1f, 9f)), new Color(0.95f, 0.97f, 1f, 0.7f));
    }

    private void DrawMuffler(float h, float flip)
    {
        Color wool = new(0.93f, 0.72f, 0.2f);
        Color stripe = new(0.2f, 0.45f, 0.42f);
        Color edge = new(0.22f, 0.14f, 0.08f);
        float neck = MathF.Round(-h + 12f);
        DrawRect(new Rect2(-5f, neck - 1f, 10f, 5f), edge);
        DrawRect(new Rect2(-4f, neck, 8f, 3f), wool);
        DrawRect(new Rect2(MathF.Round((flip * 1f) - 1f), neck, 2f, 3f), stripe);

        // The loose end hangs down the back.
        float tail = MathF.Round(flip > 0f ? -6f : 3f);
        DrawRect(new Rect2(tail, neck + 2f, 3f, 9f), edge);
        DrawRect(new Rect2(tail, neck + 2f, 3f, 3f), wool);
        DrawRect(new Rect2(tail, neck + 5f, 3f, 2f), stripe);
        DrawRect(new Rect2(tail, neck + 7f, 3f, 3f), wool);
    }

    // The arm and what it holds while a heavy blow is gathered: a fist over the head, a hammer behind the shoulder, a brick at the ear, both arms spread to rear up.
    // A forearm flung up across the eyes against a glare or stinging smoke: a sleeve down to a low elbow and the bare arm back up to the brow.
    private void DrawShield(float h, float flip)
    {
        Color skin = new(0.6f, 0.54f, 0.48f);
        Color sleeve = new(0.28f, 0.24f, 0.24f);
        Color edge = new(0.1f, 0.07f, 0.07f);
        Vector2 shoulder = new(0f, MathF.Round(-h * 0.66f));
        Vector2 elbow = new(MathF.Round(flip * 8f), MathF.Round(-h * 0.64f));
        Vector2 hand = new(MathF.Round(flip * 4f), MathF.Round(-h + 7f));
        DrawLine(shoulder, elbow, edge, 5f);
        DrawLine(elbow, hand, edge, 4f);
        DrawLine(shoulder, elbow, sleeve, 3f);
        DrawLine(elbow, hand, skin, 2f);
        DrawRect(new Rect2(hand + new Vector2(-3f, -2f), new Vector2(6f, 4f)), edge);
        DrawRect(new Rect2(hand + new Vector2(-2f, -1f), new Vector2(4f, 2f)), skin);
    }

    private void DrawWindup(float h, float flip)
    {
        Color skin = new(0.6f, 0.54f, 0.48f);
        Color edge = new(0.18f, 0.12f, 0.1f);
        Vector2 shoulder = new(MathF.Round(-flip * 2f), MathF.Round(-h * 0.7f));
        switch (Heft)
        {
            case Heft.Fist:
            case Heft.Hammer:
            case Heft.Brick:
                Vector2 hand = new(MathF.Round(-flip * 6f), MathF.Round(-h - 7f));
                DrawLine(shoulder, hand, edge, 4f);
                DrawLine(shoulder, hand, skin, 2f);
                if (Heft == Heft.Hammer)
                {
                    Vector2 head = hand + new Vector2(flip * -2f, -2f);
                    DrawRect(new Rect2(head + new Vector2(-4f, -3f), new Vector2(8f, 6f)), edge);
                    DrawRect(new Rect2(head + new Vector2(-3f, -2f), new Vector2(6f, 4f)), new Color(0.46f, 0.48f, 0.54f));
                }
                else if (Heft == Heft.Brick)
                {
                    DrawRect(new Rect2(hand + new Vector2(-3f, -4f), new Vector2(7f, 5f)), edge);
                    DrawRect(new Rect2(hand + new Vector2(-2f, -3f), new Vector2(5f, 3f)), new Color(0.62f, 0.34f, 0.26f));
                }
                else
                {
                    DrawRect(new Rect2(hand + new Vector2(-2f, -3f), new Vector2(5f, 4f)), edge);
                    DrawRect(new Rect2(hand + new Vector2(-1f, -2f), new Vector2(3f, 2f)), skin);
                }

                break;
            case Heft.Rear:
                for (int side = -1; side <= 1; side += 2)
                {
                    Vector2 tip = new(MathF.Round(side * 13f), MathF.Round(-h - 4f));
                    DrawLine(new Vector2(side * 4f, -h * 0.7f), tip, edge, 4f);
                    DrawLine(new Vector2(side * 4f, -h * 0.7f), tip, skin, 2f);
                }

                break;
        }
    }

    // A brass hand bell on a cord from a raised hand; it swings while it rings.
    private void DrawBell(float h, float flip)
    {
        float swing = MathF.Sin(clock * 16f) * 4f;
        Vector2 hand = new(MathF.Round(flip * 9f), MathF.Round(-h * 0.8f));
        Vector2 bell = hand + new Vector2(MathF.Round(swing), 6f);
        Color brass = new(0.86f, 0.68f, 0.24f);
        Color edge = new(0.3f, 0.2f, 0.08f);
        DrawLine(new Vector2(flip * 3f, -h * 0.6f), hand, new Color(0.18f, 0.12f, 0.1f), 3f);
        DrawLine(hand, bell, new Color(0.2f, 0.16f, 0.12f), 1f);
        DrawRect(new Rect2(bell + new Vector2(-3f, -1f), new Vector2(6f, 5f)), edge);
        DrawRect(new Rect2(bell + new Vector2(-2f, 0f), new Vector2(4f, 3f)), brass);
        DrawRect(new Rect2(bell + new Vector2(-1f, 4f), new Vector2(2f, 2f)), edge);
    }

    // Fire gives its own light, so the dark leaves it alone.
    private void UpdateBlaze()
    {
        bool on = tells.HasFlag(FigureTell.Burning);
        if (!on && blaze == null)
        {
            return;
        }

        if (blaze == null)
        {
            blaze = new DrawLayer(PaintFlames, 0) { Material = new CanvasItemMaterial { LightMode = CanvasItemMaterial.LightModeEnum.Unshaded } };
            AddChild(blaze);
        }

        blaze.Visible = on;
        blaze.QueueRedraw();
    }

    // The same tongues as burning ground, licking up from the legs and the trunk; they sway slowly and never blink.
    private void PaintFlames(DrawLayer layer)
    {
        float h = Height;
        for (int i = 0; i < 5; i++)
        {
            float tall = (h * (0.26f + (0.09f * (i % 3)))) + (2f * MathF.Sin((clock * 3.2f) + (i * 1.7f)));
            float foot = -h * (0.04f + (0.22f * (i % 2)));
            FlamePaint.Tongue(layer, -8f + (i * 4f), MathF.Round(foot), tall, 5 + (i % 2), (clock * 0.45f) + i);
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

        // A wet red patch soaks through the clothes while a wound is open, with spots on the ground under it.
        if (tells.HasFlag(FigureTell.Bleeding))
        {
            Color blood = new(0.5f, 0.02f, 0.03f);
            Vector2 wound = new(MathF.Round((-flip * 3f) - 2f), MathF.Round(-h * 0.58f));
            DrawRect(new Rect2(wound, new Vector2(4f, 4f)), blood);
            DrawRect(new Rect2(wound + new Vector2(1f, 4f), new Vector2(2f, 4f)), blood);
            DrawRect(new Rect2(wound + new Vector2(1f, 1f), new Vector2(2f, 2f)), new Color(0.86f, 0.08f, 0.08f));
            DrawRect(new Rect2(MathF.Round(-flip * 9f), 0f, 3f, 1f), blood);
            DrawRect(new Rect2(MathF.Round(-flip * 4f), 2f, 2f, 1f), blood);
        }

        // Water runs off soaked clothes into a small puddle around the feet.
        if (tells.HasFlag(FigureTell.Wet) && !Riding)
        {
            DrawEllipse(new Vector2(0f, 1f), 13f, 4f, new Color(0.45f, 0.62f, 0.82f, 0.45f), true);
            DrawEllipse(new Vector2(0f, 1f), 13f, 4f, new Color(0.78f, 0.9f, 1f, 0.55f));
        }

        // A knitted muffler wound round the neck while a warm drink or dish lasts.
        if (tells.HasFlag(FigureTell.Warm))
        {
            DrawMuffler(h, flip);
        }

        if (tells.HasFlag(FigureTell.Steady))
        {
            DrawKeepsake(h);
        }

        if (tells.HasFlag(FigureTell.Rested))
        {
            DrawSweatband(h, flip);
        }

        if (tells.HasFlag(FigureTell.Canteen))
        {
            DrawCanteen(h, flip);
        }

        if (tells.HasFlag(FigureTell.Flask))
        {
            DrawFlask(h, flip);
        }

        if (tells.HasFlag(FigureTell.Umbrella))
        {
            UmbrellaArt.Draw(this, h, flip, clock, 0);
        }

        if (tells.HasFlag(FigureTell.Shadowed) && !Riding)
        {
            DrawEllipse(new Vector2(0f, 1f), 14f, 5f, new Color(0f, 0f, 0.04f, 0.28f), true);
            DrawEllipse(new Vector2(0f, 1f), 18f, 6.5f, new Color(0f, 0f, 0.04f, 0.14f), true);
        }

        if (tells.HasFlag(FigureTell.Blinded))
        {
            DrawShield(h, flip);
        }

        if (tells.HasFlag(FigureTell.Pricked))
        {
            Color steel = new(0.78f, 0.82f, 0.9f);
            for (int i = 0; i < 3; i++)
            {
                float x = -5f + (i * 5f);
                DrawLine(new Vector2(x, 0f), new Vector2(x + 1f, -3f), steel, 1f);
            }
        }

        if (tells.HasFlag(FigureTell.Wading) && !Riding)
        {
            float half = MathF.Max(6f, MathF.Round(Height * 0.18f));
            WaterlineArt.Draw(this, -half, half);
            for (int i = 0; i < 3; i++)
            {
                float t = ((clock * 1.3f) + (i / 3f)) % 1f;
                DrawEllipse(new Vector2(-flip * 3f, -1f), 7f + (t * 13f), (7f + (t * 13f)) * 0.2f, new Color(0.75f, 0.9f, 0.95f, 0.45f * (1f - t)), false);
            }
        }

        if (tells.HasFlag(FigureTell.Filtered))
        {
            Vector2 filter = new(MathF.Round((flip * 5f) - 1f), MathF.Round(-h + 11f));
            DrawRect(new Rect2(filter, new Vector2(2f, 2f)), new Color(0.4f, 0.45f, 0.4f, 0.9f));
        }

        if (chained)
        {
            DrawChain(h, flip);
        }

        if (tells.HasFlag(FigureTell.Leader))
        {
            DrawLeaderCloth(h, flip);
        }

        if (tells.HasFlag(FigureTell.Winding))
        {
            DrawWindup(h, flip);
        }

        if (tells.HasFlag(FigureTell.Tolling))
        {
            DrawBell(h, flip);
        }

        if (tells.HasFlag(FigureTell.Clotted))
        {
            Vector2 patch = new(MathF.Round((-flip * 4f) - 2f), MathF.Round(-h * 0.55f));
            DrawRect(new Rect2(patch - new Vector2(1f, 1f), new Vector2(6f, 5f)), new Color(0.35f, 0.25f, 0.25f, 0.9f));
            DrawRect(new Rect2(patch, new Vector2(4f, 3f)), new Color(0.93f, 0.9f, 0.84f));
            DrawRect(new Rect2(patch + new Vector2(1f, 1f), new Vector2(2f, 1f)), new Color(0.78f, 0.3f, 0.3f));
        }

        if (tells.HasFlag(FigureTell.BadWound))
        {
            // A stained rag on the arm, and two flies that will not leave it alone.
            Vector2 rag = new(MathF.Round((-flip * 4f) - 2f), MathF.Round(-h * 0.55f));
            DrawRect(new Rect2(rag - new Vector2(1f, 1f), new Vector2(6f, 5f)), new Color(0.2f, 0.18f, 0.08f, 0.95f));
            DrawRect(new Rect2(rag, new Vector2(4f, 3f)), new Color(0.62f, 0.58f, 0.3f));
            DrawRect(new Rect2(rag + new Vector2(1f, 1f), new Vector2(2f, 1f)), new Color(0.38f, 0.12f, 0.08f));
            for (int i = 0; i < 2; i++)
            {
                float turn = (clock * (4.2f + (i * 1.7f))) + (i * 2.6f);
                Vector2 fly = rag + new Vector2(MathF.Round(2f + (MathF.Cos(turn) * (7f + (i * 3f)))), MathF.Round(1f + (MathF.Sin(turn * 1.6f) * 5f)));
                DrawRect(new Rect2(fly, new Vector2(2f, 1f)), new Color(0.05f, 0.05f, 0.05f));
                DrawRect(new Rect2(fly + new Vector2(0f, -1f), new Vector2(1f, 1f)), new Color(0.8f, 0.85f, 0.9f, 0.8f));
            }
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

        if (tells.HasFlag(FigureTell.Nailed))
        {
            Color head = new(0.84f, 0.87f, 0.92f);
            Color shank = new(0.32f, 0.33f, 0.38f);
            foreach (float x in new[] { -5f, -2f, 3f, 6f })
            {
                float top = x is -2f or 3f ? -6f : -4f;
                DrawRect(new Rect2(x, top, 1f, -top + 1f), shank);
                DrawRect(new Rect2(x - 1f, top - 1f, 3f, 1f), head);
            }

            DrawRect(new Rect2(-8f, 0f, 2f, 1f), new Color(0.55f, 0.05f, 0.05f, 0.9f));
            DrawRect(new Rect2(8f, 1f, 2f, 1f), new Color(0.55f, 0.05f, 0.05f, 0.9f));
        }

        if (eyesLeft > 0f)
        {
            float glow = Math.Clamp(eyesLeft / 0.4f, 0f, 1f);
            Vector2 eye = Eye == Vector2.Zero ? new(MathF.Round((flip * 3f) - 1f), MathF.Round(-h + 7f)) : new(MathF.Floor(Eye.X * flip) - 2f, MathF.Floor(Eye.Y));
            DrawRect(new Rect2(eye + new Vector2(-1f, -1f), new Vector2(7f, 4f)), new Color(1f, 0.1f, 0.05f, 0.22f * glow));
            DrawRect(new Rect2(eye, new Vector2(2f, 2f)), new Color(1f, 0.15f, 0.1f, glow));
            DrawRect(new Rect2(eye + new Vector2(4f, 0f), new Vector2(2f, 2f)), new Color(1f, 0.15f, 0.1f, glow));
        }
    }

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
                // A flat streak; a falling one (a drop of blood) is as tall as it is wide.
                DrawRect(new Rect2(at, new Vector2(size, p.Gravity > 0f ? size : 1f)), color);
                break;
            case 5:
                // A puff with its corners off, so breath and dust read as small clouds and not as squares.
                float grown = MathF.Round(size + (p.Age / p.Life * 2f));
                Vector2 corner = at - new Vector2(MathF.Floor(grown / 2f), MathF.Floor(grown / 2f));
                DrawRect(new Rect2(corner + new Vector2(1f, 0f), new Vector2(Math.Max(1f, grown - 2f), grown)), color);
                DrawRect(new Rect2(corner + new Vector2(0f, 1f), new Vector2(grown, Math.Max(1f, grown - 2f))), color);
                break;
            default:
                DrawRect(new Rect2(at, new Vector2(size > 1f ? 1f : size, size)), color);
                break;
        }
    }

    private readonly record struct Particle(Vector2 Position, Vector2 Velocity, float Age, float Life, Color Color, byte Shape, float Gravity, byte Size);
}
