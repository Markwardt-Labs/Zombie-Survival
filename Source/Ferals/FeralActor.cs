namespace Markwardt.ZombieSurvival;

/// <summary>A wild dog in the world. The host decides what it does; the other machines show what the snapshot says.</summary>
public sealed partial class FeralActor : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D body = new() { Centered = false };

    private readonly Sprite2D shadow = new() { Centered = true };

    private readonly FeralFrames frames;

    private readonly SeededRandom random;

    private List<Vector2> path = [];

    private float pathTimer;

    private float stuckTime;

    private float detourTime;

    private Vector2 detour;

    private float time;

    private FigureFire? fire;

    private Vector2 puppetTarget;

    private bool puppetLimps;

    private bool drawsBlood;

    /// <summary>Makes the actor of a dog at a place.</summary>
    public FeralActor(GameWorld world, FeralDog dog, int zone, Vector2 position, bool puppet)
    {
        this.world = world;
        Dog = dog;
        Zone = zone;
        IsPuppet = puppet;
        Position = position;
        puppetTarget = position;
        random = SeededRandom.From(dog.Id, 9923);
        frames = FeralArt.Frames(dog);
        Health = MaxHealth;
        Name = $"Feral{dog.Id}";
        shadow.Texture = ArtLibrary.Shadow(20);
        AddChild(shadow);
        AddChild(body);
        time = dog.Id * 0.41f;
        Refresh();
    }

    /// <summary>Gets the dog this is.</summary>
    public FeralDog Dog { get; }

    /// <summary>Gets whether the dog only follows snapshots of the host.</summary>
    public bool IsPuppet { get; }

    /// <summary>Gets the street the dog is in.</summary>
    public int Zone { get; }

    /// <summary>Gets or sets the health.</summary>
    public float Health { get; set; }

    /// <summary>Gets the most health the dog has.</summary>
    public float MaxHealth => Dog.Alpha ? FeralRules.AlphaHealth : FeralRules.Health;

    /// <summary>Gets what the dog is doing.</summary>
    public FeralState State { get; private set; } = FeralState.Stand;

    /// <summary>Gets the seconds the dog has been doing it.</summary>
    public float StateAge { get; private set; }

    /// <summary>Gets whether the dog still lives.</summary>
    public bool Alive => State != FeralState.Dead;

    /// <summary>Gets whether the dog is threatening someone: growling, running at them or snapping.</summary>
    public bool Threatening => State is FeralState.Growl or FeralState.Run or FeralState.Bite;

    /// <summary>Gets whether the dog faces right.</summary>
    public bool FacingRight { get; private set; } = true;

    /// <summary>Gets or sets the seconds before the dog may snap again (host).</summary>
    public float BiteWait { get; set; }

    /// <summary>Gets or sets whether the teeth of the current snap have landed (host).</summary>
    public bool Landed { get; set; }

    /// <summary>Gets or sets the zombie the current snap is for, or null when it is for a person (host).</summary>
    public ZombieActor? Prey { get; set; }

    /// <summary>Gets or sets where a roaming dog is heading (host).</summary>
    public Vector2 Roam { get; set; }

    /// <summary>Gets or sets the seconds before a roaming dog picks something else to do (host).</summary>
    public float RoamWait { get; set; }

    /// <summary>Gets or sets the seconds before a zombie beside the dog can claw it again (host).</summary>
    public float ScratchWait { get; set; }

    /// <summary>Gets or sets the seconds a trap still holds the dog (host).</summary>
    public float HoldLeft { get; set; }

    /// <summary>Gets or sets the seconds the dog stays lame after a trap (host).</summary>
    public float LimpLeft { get; set; }

    /// <summary>Gets whether the dog goes lame: it drags a bleeding paw and keeps well under its pace.</summary>
    public bool Limping => Alive && (IsPuppet ? puppetLimps : LimpLeft > 0f);

    /// <summary>Starts doing something; doing what it already does goes on without starting over.</summary>
    public void SetState(FeralState state)
    {
        if (State == state)
        {
            return;
        }

        State = state;
        StateAge = 0f;
        time = 0f;
    }

    /// <summary>Turns the dog toward a distance along the street.</summary>
    public void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            FacingRight = dx > 0f;
        }
    }

    /// <summary>Moves toward a point at a pace in a state, going round what is in the way, and returns whether it is there (host).</summary>
    public bool MoveToward(Vector2 goal, float speed, float dt, FeralState moving)
    {
        if (Position.DistanceTo(goal) < 6f)
        {
            return true;
        }

        ZoneInfo zone = world.City.Zones[Zone];
        Vector2 aim = goal;
        if (zone.BodyLineClear(Position, goal))
        {
            path.Clear();
        }
        else
        {
            pathTimer -= dt;
            if (pathTimer <= 0f || path.Count == 0 || path[^1].DistanceTo(goal) > 24f)
            {
                path = world.City.Navigation(Zone).FindPath(Position, goal) ?? [new Vector2(Position.X, CityMap.LaneY), new Vector2(goal.X, CityMap.LaneY), goal];
                pathTimer = random.Range(0.6f, 1.2f);
            }

            while (path.Count > 1 && (Position.DistanceTo(path[0]) < 6f || zone.BodyLineClear(Position, path[1])))
            {
                path.RemoveAt(0);
            }

            aim = path.Count > 0 ? path[0] : goal;
        }

        if (detourTime > 0f)
        {
            detourTime -= dt;
            aim = Position + (detour * 40f);
        }

        Vector2 direction = aim - Position;
        if (direction.LengthSquared() < 1f)
        {
            return true;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * speed * (Limping ? FeralRules.LimpPace : 1f) * dt);
        Face(direction.X);
        SetState(moving);
        if (Position.DistanceTo(before) > 0.01f)
        {
            stuckTime = 0f;
            return false;
        }

        stuckTime += dt;
        if (stuckTime > 0.4f && detourTime <= 0f)
        {
            stuckTime = 0f;
            detourTime = 0.7f;
            float sign = random.Chance(0.5f) ? 1f : -1f;
            detour = Math.Abs(direction.X) > Math.Abs(direction.Y) ? new Vector2(0f, sign) : new Vector2(sign, 0f);
        }

        return false;
    }

    /// <summary>Moves the dog by a step, sliding along whatever stops it.</summary>
    public void Slide(Vector2 step)
    {
        Vector2 target = Position + step;
        if (world.CanWalkLiving(Zone, Position, target, false))
        {
            Position = target;
            return;
        }

        Vector2 along = new(Position.X + step.X, Position.Y);
        if (step.X != 0f && world.CanWalkLiving(Zone, Position, along, false))
        {
            Position = along;
            return;
        }

        Vector2 across = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0f && world.CanWalkLiving(Zone, Position, across, false))
        {
            Position = across;
        }
    }

    /// <summary>Sets what a puppet shows from a snapshot of the host.</summary>
    public void ApplySnapshot(Vector2 position, FeralState state, bool right, float health, bool limps = false)
    {
        puppetLimps = limps;
        puppetTarget = position;
        FacingRight = right;
        Health = health;
        SetState(state);
    }

    /// <inheritdoc />
    public override void _Process(double delta)
    {
        float dt = (float)delta;
        time += dt;
        StateAge += dt;
        if (IsPuppet)
        {
            Position = Position.DistanceTo(puppetTarget) > 140f ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        }

        ZIndex = world.ActorLayer(Zone, Position);
        Refresh();
        fire ??= new FigureFire(this);
        fire.Show(dt, Alive && world.InBurningFuel(Zone, Position), body.Texture?.GetHeight() ?? 16f, FacingRight);
        body.SelfModulate = FigureLift.At(GlobalPosition) * (fire.Burning ? new Color(1.05f, 0.82f, 0.7f) : Colors.White);
    }

    /// <inheritdoc />
    public override void _Draw()
    {
        if (!Limping && State != FeralState.Held)
        {
            return;
        }

        // Drops from the torn paw, left behind it as it goes.
        float back = FacingRight ? -1f : 1f;
        for (int i = 0; i < 4; i++)
        {
            float along = State == FeralState.Held ? (i - 1.5f) * 4f : (back * (3f + (i * 7f))) - (back * (time * 9f % 7f));
            DrawRect(new Rect2(MathF.Round(along), -1 + (i % 2 * 2), i == 0 ? 3 : 2, 1), new Color(0.55f, 0.05f, 0.06f, 0.9f - (i * 0.18f)));
        }
    }

    private void Refresh()
    {
        Texture2D[] list = frames.Of(State);
        float rate = State switch
        {
            FeralState.Run or FeralState.Flee => 11f,
            FeralState.Prowl => Limping ? 3.5f : 6f,
            FeralState.Held => 7f,
            FeralState.Growl => 7f,
            FeralState.Eat => 4f,
            FeralState.Lie => 1.2f,
            _ => 1.8f,
        };
        int frame = State == FeralState.Bite ? (StateAge < FeralRules.BiteLands ? 0 : 1) : (int)(time * rate) % list.Length;
        body.Texture = list[frame];
        body.FlipH = !FacingRight;
        float feetX = FacingRight ? DogArt.FeetX : list[frame].GetWidth() - DogArt.FeetX;
        // A growling dog trembles; a corpse fades out at the end of its wait.
        float shake = State is FeralState.Growl or FeralState.Held && (int)(time * 18f) % 2 == 0 ? 1f : 0f;
        // A lame dog drops onto its bad leg at every other step.
        float hitch = Limping && State is FeralState.Prowl or FeralState.Run or FeralState.Flee && (int)(time * 7f) % 2 == 0 ? 2f : 0f;
        body.Position = new Vector2(-feetX + shake, -DogArt.FeetY + hitch);
        if (Limping || State == FeralState.Held)
        {
            QueueRedraw();
            drawsBlood = true;
        }
        else if (drawsBlood)
        {
            drawsBlood = false;
            QueueRedraw();
        }
        shadow.Visible = State != FeralState.Dead;
        Modulate = State == FeralState.Dead && !IsPuppet ? new Color(1f, 1f, 1f, Math.Clamp((FeralRules.CorpseSeconds - StateAge) / 5f, 0f, 1f)) : Colors.White;
    }
}
