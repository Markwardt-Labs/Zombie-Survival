namespace Markwardt.ZombieSurvival;

/// <summary>A pet in the world: a stray waiting to be befriended, a follower trailing its owner, or a pet at the base. It is drawn and simulated locally on every machine from the roster and the position of its owner, because it is only company: it has no collider, takes no damage, is never a target and makes no noise zombies can hear.</summary>
public sealed partial class PetActor : Node2D, ISightHideable
{
    private static readonly float shoulderHeight = 26f;

    private readonly GameWorld world;

    private readonly Sprite2D body = new() { Centered = false };

    private readonly Sprite2D shadow = new() { Centered = true };

    private readonly PetLabel label;

    private readonly SeededRandom random;

    private readonly PetSpeciesInfo info;

    private readonly PetFrames frames;

    private FigureFire? fire;

    private PetState state = PetState.Idle;

    private float stateTime;

    private float stateDuration = 2f;

    private float roll;

    private float clipTime;

    private float delay;

    private float fade = 1f;

    private float lateral;

    private float lateralTimer;

    private bool lateralOk = true;

    private bool sightHidden;

    private bool moving;

    private bool faceRight = true;

    private bool flutters;

    private Vector2 goal;

    private Vector2 velocity;

    private PetClip clip = PetClip.Idle;

    public PetActor(GameWorld world, int id, PetSpecies species, int variant, string petName, bool wild)
    {
        this.world = world;
        Id = id;
        Species = species;
        Variant = variant;
        PetName = petName;
        Wild = wild;
        info = PetCatalog.Info(species);
        random = SeededRandom.From(id, 8310);
        PetArt.Prepare(species, variant);
        frames = PetArt.Frames(species, variant);
        Name = $"Pet{id}";
        shadow.Texture = ArtLibrary.Shadow(Math.Clamp(frames.Of(PetClip.Idle)[0].GetWidth() + 4, 8, 18));
        label = new PetLabel(petName) { Position = new Vector2(0f, 3f) };
        AddChild(shadow);
        AddChild(body);
        AddChild(label);
        roll = random.Float();
        clipTime = id * 0.37f;
        stateDuration = PetBehaviorRules.Seconds(PetState.Idle, roll);
        goal = Position;
        ShowFrame();
    }

    /// <summary>Gets the id, which is the number of the stray.</summary>
    public int Id { get; }

    public PetSpecies Species { get; }

    public int Variant { get; }

    public string PetName { get; }

    /// <summary>Gets whether the pet is still a stray.</summary>
    public bool Wild { get; }

    public int Zone { get; set; }

    /// <summary>Gets or sets where a stray or a pet of the base lives, around which it wanders.</summary>
    public Vector2 Home { get; set; }

    /// <summary>Gets or sets what the pets of its owner share, or null for a stray and a pet of the base.</summary>
    public PetOwnerState? Walker { get; set; }

    /// <summary>Gets or sets which follower of its owner it is, which decides how far back it trails.</summary>
    public int Index { get; set; }

    /// <summary>Gets what the pet is doing.</summary>
    public PetState State => state;

    /// <summary>Gets the clip it shows.</summary>
    public PetClip Clip => clip;

    /// <summary>Gets whether the pet faces right.</summary>
    public bool FacingRight => faceRight;

    /// <summary>Gets whether the pet is out of sight, hiding, not yet arrived or in a part of the room the player cannot see.</summary>
    public bool Unseen => delay > 0f || fade < 0.05f || sightHidden;

    /// <summary>Gets whether it sits on the shoulder of its owner.</summary>
    public bool Perched => state == PetState.Perch && Walker != null;

    /// <summary>Gets the height an action marker over this pet sits at.</summary>
    public float MarkerHeight => (frames.Of(PetClip.Idle)[0].GetHeight()) + 6f;

    /// <summary>Hides or shows the pet because it stands in a part of a room the local player does not see.</summary>
    public void SetSightHidden(bool hidden)
    {
        sightHidden = hidden;
        Visible = !hidden && delay <= 0f && fade > 0.01f;
    }

    /// <summary>Puts the pet at a place of a zone at once and keeps it unseen for a moment, as when it comes through a door after its owner. An instant arrival is shown at once.</summary>
    public void Arrive(int zone, Vector2 position, float wait, bool instant)
    {
        Zone = zone;
        Position = position;
        goal = position;
        velocity = Vector2.Zero;
        delay = wait;
        fade = instant ? 1f : 0f;
        Visible = instant && !sightHidden;
        if (state == PetState.Perch)
        {
            Walker?.Shoulder = null;
        }

        Enter(Walker != null ? PetBehaviorRules.Start(true, 0f) : PetBehaviorRules.Start(false, random.Float()));
    }

    public override void _Process(double delta)
    {
        float dt = Math.Min((float)delta, 0.1f);
        if (delay > 0f)
        {
            delay -= dt;
            if (delay > 0f)
            {
                return;
            }

            Visible = !sightHidden;
        }

        clipTime += dt;
        Think(dt);
        Move(dt);
        ShowFrame();
        float target = state == PetState.Hide ? 0f : 1f;
        fade = Mathf.MoveToward(fade, target, dt * 4f);
        Modulate = new Color(1f, 1f, 1f, fade);
        Visible = fade > 0.01f && !sightHidden;
        ZIndex = world.ActorLayer(Zone, Position);
        fire ??= new FigureFire(this);
        fire.Show(dt, state != PetState.Perch && Visible && world.InBurningFuel(Zone, Position), body.Texture?.GetHeight() ?? 12f, faceRight);
        body.SelfModulate = FigureLift.At(GlobalPosition) * (fire.Burning ? new Color(1.05f, 0.82f, 0.7f) : Colors.White);
        label.Show(world.PetLabelId == Id && Visible);
    }

    private void Think(float dt)
    {
        stateTime += dt;
        PetOwnerState? owner = Walker;
        bool danger = owner?.Danger ?? world.PetLocalDanger;
        PetSense sense = new(owner != null, owner?.Moving ?? false, owner?.StillSeconds ?? 0f, info.Perches, owner == null || owner.Shoulder == null || owner.Shoulder == this, true, danger, roll);
        PetStep step = PetBehaviorRules.Next(state, stateTime, stateDuration, sense);
        if (step.Fresh || step.State != state)
        {
            Enter(step);
        }
    }

    private void Enter(PetStep step)
    {
        PetState previous = state;
        if (previous == PetState.Perch && Walker?.Shoulder == this)
        {
            Walker.Shoulder = null;
        }

        state = step.State;
        stateTime = 0f;
        stateDuration = step.Seconds;
        roll = random.Float();
        switch (state)
        {
            case PetState.Perch:
                Walker?.Shoulder = this;
                break;
            case PetState.Idle:
                goal = Walker != null ? Standing(PetRules.GatherOffset(Index, Id)) : Home;
                if (previous != PetState.Idle && roll < 0.3f)
                {
                    world.PetCall(this);
                }

                break;
            case PetState.Wander:
                goal = Walker != null ? Standing(PetRules.GatherOffset(Index, Id) + new Vector2(random.Range(-26f, 26f), random.Range(-8f, 8f))) : Standing(Home - Position + new Vector2(random.Range(-PetRules.WanderRadius, PetRules.WanderRadius), random.Range(-14f, 14f)), true);
                break;
        }
    }

    // A place a pet may stand: the offset from its owner, or from itself when relative is set, if the ground there allows it, otherwise the owner or the pet itself.
    private Vector2 Standing(Vector2 offset, bool fromSelf = false)
    {
        Vector2 center = fromSelf ? Position : Walker?.Player.Position ?? Position;
        ZoneInfo zone = world.City.Zones[Zone];
        Vector2 wanted = center + offset;
        if (zone.CanStandBody(wanted))
        {
            return wanted;
        }

        Vector2 nearer = center + (offset * 0.4f);
        return zone.CanStandBody(nearer) ? nearer : fromSelf ? Position : center;
    }

    private void Move(float dt)
    {
        PetOwnerState? owner = Walker;
        if (state != PetState.Perch && world.FireEscape(Zone, Position) is { } way)
        {
            // A pet that finds itself in burning fuel darts out, asleep or not.
            faceRight = way.X > Position.X;
            Position = Position.MoveToward(way, 150f * dt);
            goal = Position;
            velocity = Vector2.Zero;
            moving = true;
            return;
        }

        if (state == PetState.Perch && owner != null)
        {
            Position = owner.Player.Position + new Vector2(0f, 0.4f);
            faceRight = owner.Player.FacingRight;
            moving = false;
            velocity = Vector2.Zero;
            return;
        }

        if (state is PetState.Nap or PetState.Hide)
        {
            velocity = Vector2.Zero;
            moving = false;
            return;
        }

        float cap;
        if (state == PetState.Follow && owner != null)
        {
            goal = FollowGoal(owner, dt);
            cap = Math.Max(120f, owner.Speed * 1.4f);
            if (Position.DistanceTo(goal) > PetRules.SnapDistance)
            {
                Vector2 landing = world.RoundSoftFloor(Zone, goal, goal);
                Position = world.City.Zones[Zone].CanStandBody(landing) ? landing : owner.Player.Position;
            }
        }
        else
        {
            cap = (owner != null ? 46f : 34f) * info.Pace;
        }

        // A bird on the wing crosses soft boards; everything on foot goes round them.
        Vector2 delta = (flutters ? goal : world.RoundSoftFloor(Zone, Position, goal)) - Position;
        float distance = delta.Length();
        float speed = Math.Min(cap, distance * 6f);
        velocity = distance > 0.5f ? delta / distance * speed : Vector2.Zero;
        Vector2 before = Position;
        Position = PetRules.Step(world.City.Zones[Zone], Position, Position + (velocity * dt));
        if ((Position - before).Length() < velocity.Length() * dt * 0.25f)
        {
            // Blocked by a prop or a wall: stand still instead of running on the spot.
            velocity = Vector2.Zero;
        }

        moving = velocity.Length() > 7f;
        if (Math.Abs(velocity.X) > 3f)
        {
            faceRight = velocity.X > 0f;
        }
        else if (!moving && owner != null && state == PetState.Idle && stateTime < 0.1f)
        {
            faceRight = owner.Player.FacingRight;
        }

        flutters = info.Kind == PetKind.Bird && moving && distance > 46f;
    }

    private Vector2 FollowGoal(PetOwnerState owner, float dt)
    {
        lateralTimer -= dt;
        if (lateralTimer <= 0f)
        {
            lateralTimer = 0.3f;
            lateral = PetRules.Lateral(Id, Index);
            Vector2 probe = owner.Trail.PointBehind(PetRules.TrailDistance(Index), owner.Player.Position) + new Vector2(0f, lateral);
            lateralOk = !world.City.Zones[Zone].IsRoom && world.City.Zones[Zone].CanStandBody(probe);
        }

        return owner.Trail.PointBehind(PetRules.TrailDistance(Index), owner.Player.Position) + new Vector2(0f, lateralOk ? lateral : 0f);
    }

    private void ShowFrame()
    {
        clip = flutters ? PetClip.Flutter : PetBehaviorRules.ClipFor(state, moving, info.Kind == PetKind.Bird, roll);
        Texture2D[] list = frames.Of(clip);
        float rate = clip switch
        {
            PetClip.Walk => 9f * info.Pace,
            PetClip.Flutter => 14f,
            PetClip.Nap => 0.8f,
            PetClip.Rest => 1.3f,
            _ => 1.6f,
        };
        Texture2D texture = list[(int)(clipTime * rate) % list.Length];
        body.Texture = texture;
        body.FlipH = !faceRight;
        float width = texture.GetWidth();
        float height = texture.GetHeight();
        float bob = 0f;
        if (moving && info.Kind is PetKind.Bird or PetKind.Small && !flutters)
        {
            bob = MathF.Round(Math.Abs(MathF.Sin(clipTime * 13f)) * 1.6f);
        }
        else if (flutters)
        {
            bob = 4f + MathF.Round(Math.Abs(MathF.Sin(clipTime * 14f)) * 2f);
        }

        if (Perched)
        {
            float side = faceRight ? -3f : 3f;
            body.Position = new Vector2(MathF.Round((-width / 2f) + side), -height - shoulderHeight);
            shadow.Visible = false;
        }
        else
        {
            body.Position = new Vector2(MathF.Round(-width / 2f), -height - bob);
            shadow.Visible = true;
        }
    }
}
