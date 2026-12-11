namespace Markwardt.ZombieSurvival;

/// <summary>A vertical blade sign on a corner: the plain painted board and, for neon kinds, the additive layer of lit tubes.</summary>
internal sealed partial class SignNode : Node2D
{
    private readonly BladeSign sign;

    private readonly Sprite2D? lit;

    public SignNode(BladeSign sign, Node2D parent)
    {
        this.sign = sign;
        Texture2D board = AmbientArt.Texture(AmbientArt.Blade(sign.Text, sign.Color, false, sign.RightEdge));
        float x = sign.RightEdge ? sign.Position.X - board.GetWidth() : sign.Position.X;
        Position = new Vector2(x, sign.Position.Y);
        Sprite2D plain = new() { Texture = board, Centered = false };
        AddChild(plain);
        if (sign.Neon)
        {
            lit = new Sprite2D
            {
                Texture = AmbientArt.Texture(AmbientArt.Blade(sign.Text, sign.Color, true, sign.RightEdge)),
                Centered = false,
                LightMask = 2,
                Material = new CanvasItemMaterial { BlendMode = CanvasItemMaterial.BlendModeEnum.Add },
                Modulate = new Color(1f, 1f, 1f, 0f),
            };
            AddChild(lit);
        }

        parent.AddChild(this);
    }

    /// <summary>Sets how strongly the neon burns for the night level, the clock and the scene ambient it must not be dimmed by.</summary>
    public void Apply(float night, float time, Color counter)
    {
        if (lit == null)
        {
            return;
        }

        float level = night * AmbientPlan.NeonLevel(sign.Lit, time, sign.Seed);
        lit.Modulate = new Color(counter.R, counter.G, counter.B, level);
    }
}

/// <summary>A crow that sits on a roof, pole or wire, bobs its head now and then and flutters away when somebody comes close or runs by, returning later.</summary>
internal sealed partial class AmbientCrow : Node2D
{
    private readonly Perch perch;

    private readonly Sprite2D sprite = new() { Centered = false, Offset = new Vector2(-8f, -12f) };

    private readonly RandomNumberGenerator random = new();

    private Vector2 velocity;

    private float flap;

    private float bob;

    private float awayTime;

    private float fade = 1f;

    private bool returning;

    private bool stepped;

    public AmbientCrow(Perch perch, Node2D parent)
    {
        this.perch = perch;
        random.Seed = (ulong)perch.Seed;
        Position = perch.Position;
        sprite.Texture = AmbientArt.Texture(AmbientArt.Crow(0));
        sprite.FlipH = perch.Seed % 2 == 0;
        AddChild(sprite);
        parent.AddChild(this);
        bob = random.RandfRange(0.5f, 3f);
    }

    /// <summary>Gets whether the crow is in the air.</summary>
    public bool Flying { get; private set; }

    /// <summary>Gets whether the crow has flown off and is waiting to come back.</summary>
    public bool Away { get; private set; }

    /// <summary>Puts a perched crow up at a bang that carries to it.</summary>
    public void Hear(LoudSound bang)
    {
        if (Away || Flying || !bang.Reaches(perch.Position.X))
        {
            return;
        }

        float dir = perch.Position.X >= bang.At.X ? 1f : -1f;
        velocity = new Vector2(dir * random.RandfRange(70f, 110f), random.RandfRange(-95f, -65f));
        Flying = true;
        sprite.FlipH = dir < 0f;
    }

    public void Step(float dt, bool daylight, IReadOnlyList<(Vector2 Position, float Speed)> people, bool sheltering = false)
    {
        // A crow first seen in foul weather is already under cover; one on its perch when it breaks flies off.
        if (sheltering && !stepped)
        {
            Away = true;
            Visible = false;
        }

        stepped = true;
        daylight &= !sheltering;
        float nearest = people.Count == 0 ? float.MaxValue : people.Min(p => p.Position.DistanceTo(perch.Position));
        if (Away)
        {
            awayTime += dt;
            if (daylight && StartleRules.MayReturn(awayTime, nearest))
            {
                Away = false;
                Position = perch.Position + new Vector2(random.RandfRange(-60f, 60f), -90f);
                velocity = (perch.Position - Position).Normalized() * 80f;
                Flying = true;
                returning = true;
                Visible = true;
                fade = 0f;
            }

            return;
        }

        if (!Flying)
        {
            bool bolt = people.Any(p => StartleRules.Bolts(p.Position.DistanceTo(perch.Position), p.Speed, 52f, 120f));
            if (bolt || !daylight)
            {
                Vector2 from = people.Count == 0 ? perch.Position + Vector2.Left : people.OrderBy(p => p.Position.DistanceTo(perch.Position)).First().Position;
                float dir = perch.Position.X >= from.X ? 1f : -1f;
                velocity = new Vector2(dir * random.RandfRange(55f, 95f), random.RandfRange(-85f, -55f));
                Flying = true;
                sprite.FlipH = dir < 0f;
                return;
            }

            bob -= dt;
            if (bob <= 0f)
            {
                bob = random.RandfRange(0.6f, 3.2f);
                sprite.Texture = AmbientArt.Texture(AmbientArt.Crow(sprite.Texture == AmbientArt.Texture(AmbientArt.Crow(0)) ? 1 : 0));
            }

            return;
        }

        flap += dt;
        sprite.Texture = AmbientArt.Texture(AmbientArt.Crow(2 + ((int)(flap * 10f) % 2)));
        Position += velocity * dt;
        fade = Math.Min(1f, fade + (dt * 2f));
        Modulate = new Color(1f, 1f, 1f, fade);

        if (returning)
        {
            velocity = (perch.Position - Position).Normalized() * 80f;
            if (Position.DistanceTo(perch.Position) < 4f)
            {
                Position = perch.Position;
                Flying = false;
                returning = false;
                sprite.Texture = AmbientArt.Texture(AmbientArt.Crow(0));
            }

            return;
        }

        if (Position.Y < perch.Position.Y - 150f || Math.Abs(Position.X - perch.Position.X) > 380f)
        {
            Flying = false;
            Away = true;
            awayTime = 0f;
            Visible = false;
        }
    }
}

/// <summary>A rat that scurries out of its spot in short dashes and darts back when somebody comes near. Where the floor under it is the water of a sewer it swims with a wake behind it, and dives where one on dry ground would slip away.</summary>
internal sealed partial class AmbientRat : Node2D
{
    private static readonly float diveSeconds = 0.8f;

    private readonly RatSpot spot;

    private readonly ZoneInfo zone;

    private readonly Sprite2D sprite = new() { Centered = false, Offset = new Vector2(-5f, -6f) };

    private readonly RandomNumberGenerator random = new();

    private float timer;

    private float run;

    private float direction = 1f;

    private bool fleeing;

    private bool swimming;

    private bool dived;

    // The rings left on the water where it came up or went under.
    private float ripple;

    public AmbientRat(RatSpot spot, ZoneInfo zone, Node2D parent)
    {
        this.spot = spot;
        this.zone = zone;
        random.Seed = (ulong)spot.Seed;
        Position = spot.Position;
        sprite.Texture = AmbientArt.Texture(AmbientArt.Rat(0));
        AddChild(sprite);
        Visible = false;
        timer = random.RandfRange(0.5f, 6f);
        parent.AddChild(this);
    }

    /// <summary>Sends a rat that is out for cover at a bang that carries to it.</summary>
    public void Hear(LoudSound bang)
    {
        if (!Visible || !sprite.Visible || fleeing || !bang.Reaches(Position.X))
        {
            return;
        }

        fleeing = true;
        direction = Position.X >= bang.At.X ? 1f : -1f;
        timer = 0.9f;
    }

    /// <summary>Gets whether it is running for cover.</summary>
    public bool Fleeing => fleeing;

    /// <summary>Returns whether it went under since the last ask.</summary>
    public bool TakeDive()
    {
        bool was = dived;
        dived = false;
        return was;
    }

    public void Step(float dt, IReadOnlyList<(Vector2 Position, float Speed)> people, bool sheltering = false)
    {
        timer -= dt;
        if (ripple > 0f)
        {
            ripple -= dt;
            QueueRedraw();
            if (ripple <= 0f && !sprite.Visible)
            {
                Visible = false;
            }
        }

        (Vector2 Position, float Speed)? scare = people.Where(p => StartleRules.Bolts(p.Position.DistanceTo(Position), p.Speed, 44f, 80f)).Cast<(Vector2 Position, float Speed)?>().FirstOrDefault();
        if (sheltering && Visible && !fleeing)
        {
            fleeing = true;
            timer = 0.6f;
        }

        if (!Visible)
        {
            if (!sheltering && timer <= 0f && people.All(p => p.Position.DistanceTo(spot.Position) > 70f))
            {
                Visible = true;
                sprite.Visible = true;
                Position = spot.Position;
                direction = random.Randf() < 0.5f ? -1f : 1f;
                timer = random.RandfRange(1f, 2.4f);
                fleeing = false;
                ripple = TunnelWater.At(zone, Position) ? diveSeconds : 0f;
                Pose();
            }

            return;
        }

        if (!sprite.Visible)
        {
            return;
        }

        if (scare is { } near && !fleeing)
        {
            fleeing = true;
            direction = Position.X >= near.Position.X ? 1f : -1f;
            timer = 0.9f;
        }

        float speed = fleeing ? (swimming ? 58f : 120f) : swimming ? 17f : 38f;
        float toSpot = spot.Position.X - Position.X;
        if (!fleeing && Math.Abs(toSpot) > spot.Reach)
        {
            direction = Math.Sign(toSpot);
        }

        Position += new Vector2(direction * speed * dt, 0f);
        run += dt * (swimming ? (fleeing ? 7f : 2.5f) : fleeing ? 16f : 9f);
        Pose();
        if (timer <= 0f)
        {
            if (fleeing || random.Randf() < 0.45f)
            {
                if (swimming)
                {
                    sprite.Visible = false;
                    ripple = diveSeconds;
                    dived = true;
                }
                else
                {
                    Visible = false;
                    Position = spot.Position;
                }

                timer = random.RandfRange(4f, 12f);
                fleeing = false;
            }
            else
            {
                direction = -direction;
                timer = random.RandfRange(0.6f, 1.8f);
            }
        }
    }

    public override void _Draw()
    {
        if (ripple > 0f)
        {
            float spread = 1f - (ripple / diveSeconds);
            DrawSetTransform(new Vector2(0f, -1f), 0f, new Vector2(1f, 0.35f));
            DrawArc(Vector2.Zero, 3f + (spread * 11f), 0f, MathF.Tau, 18, new Color(0.55f, 0.72f, 0.76f, 0.8f * (1f - spread)), 1f);
            DrawSetTransform(Vector2.Zero);
        }

        if (!swimming || !sprite.Visible)
        {
            return;
        }

        // The wake opens out behind it, longer the faster it goes.
        int length = fleeing ? 5 : 3;
        for (int i = 1; i <= length; i++)
        {
            float back = -direction * (6f + (i * 4f) - ((run * 2f) % 4f));
            float spread = i * 1.3f;
            Color water = new(0.5f, 0.68f, 0.72f, 0.6f * (1f - ((i - 1f) / length)));
            DrawRect(new Rect2(MathF.Round(back) - 1f, MathF.Round(-1f - spread), 3f, 1f), water);
            DrawRect(new Rect2(MathF.Round(back) - 1f, MathF.Round(-1f + spread), 3f, 1f), water);
        }
    }

    private void Pose()
    {
        bool was = swimming;
        swimming = TunnelWater.At(zone, Position);
        sprite.Texture = swimming ? TunnelLifeArt.Swim((int)run % 2) : AmbientArt.Texture(AmbientArt.Rat((int)run % 2));
        sprite.Offset = swimming ? new Vector2(-7f, -5f) : new Vector2(-5f, -6f);
        sprite.FlipH = direction < 0f;
        if (swimming || was)
        {
            QueueRedraw();
        }
    }
}

/// <summary>A bat that flits over the rooftops at dusk, a dark shape that is not dimmed by the evening.</summary>
internal sealed partial class AmbientBat : Node2D
{
    private readonly Sprite2D sprite = new() { Centered = false, Offset = new Vector2(-7f, -4f) };

    private readonly float baseY;

    private readonly float phase;

    private readonly float speed;

    private float x;

    private float t;

    private bool placed;

    public AmbientBat(int index, Node2D parent)
    {
        phase = index * 2.1f;
        baseY = CityMap.BaseY - 150f + (index * 26f);
        speed = 38f + (index * 12f);
        sprite.Texture = AmbientArt.Texture(AmbientArt.Bat(0));
        AddChild(sprite);
        Modulate = new Color(1f, 1f, 1f, 0f);
        parent.AddChild(this);
    }

    public void Step(float dt, float cameraX, float fade, Color counter)
    {
        if (!placed || Math.Abs(x - cameraX) > 420f)
        {
            x = cameraX + (placed ? (x > cameraX ? -380f : 380f) : (phase * 80f) - 160f);
            placed = true;
        }

        t += dt;
        x += (phase > 3f ? -1f : 1f) * speed * dt;
        Position = new Vector2(x, baseY + (MathF.Sin((t * 1.7f) + phase) * 22f) + (MathF.Sin((t * 4.1f) + phase) * 5f));
        sprite.Texture = AmbientArt.Texture(AmbientArt.Bat((int)(t * 11f) % 2));
        sprite.FlipH = phase > 3f;
        Modulate = new Color(counter.R, counter.G, counter.B, fade);
    }
}
