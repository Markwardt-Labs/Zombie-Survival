namespace Markwardt.ZombieSurvival;

/// <summary>A dog in the world: a hungry stray waiting to be fed, or a befriended dog that follows its owner or guards the base. On the host it thinks and fights; elsewhere it follows snapshots.</summary>
public sealed partial class DogActor : Node2D
{
    private readonly GameWorld world;

    private readonly Sprite2D body = new() { Centered = false };

    private readonly Sprite2D shadow = new() { Centered = true };

    private readonly SeededRandom random;

    private readonly DogFrames frames;

    private float time;

    private float clipLeft;

    private Vector2 puppetTarget;

    private bool puppetReady;

    private Vector2 lastPosition;

    private bool faceRight = true;

    private DogClip clip = DogClip.Idle;

    private DogCommand puppetCommand = DogCommand.Follow;

    private readonly Sprite2D bowl = new() { Centered = false, Visible = false };

    private CrewTool shownDish = CrewTool.None;

    private float eatLeft;

    private float downTimer;

    private DownedSigns? signs;

    private FigureFire? fire;

    public DogActor(GameWorld world, int id, DogBreed breed, string dogName, bool puppet, bool wild)
    {
        this.world = world;
        Id = id;
        Breed = breed;
        DogName = dogName;
        IsPuppet = puppet;
        Wild = wild;
        random = SeededRandom.From(id, 8020);
        frames = DogArt.Frames(breed, DogRules.CoatFor(id), DogRules.TraitFor(id));
        Health = DogRules.MaxHealth;
        Name = $"Dog{id}";
        shadow.Texture = ArtLibrary.Shadow(20);
        AddChild(shadow);
        AddChild(body);
        AddChild(bowl);
        time = id * 0.37f;
        if (wild)
        {
            SetClip(DogClip.Sit);
        }

        Show(0f);
        lastPosition = Position;
    }

    /// <summary>Gets the id, which is the number of the stray.</summary>
    public int Id { get; }

    public DogBreed Breed { get; }

    public string DogName { get; }

    /// <summary>Gets whether the dog only follows snapshots of the host.</summary>
    public bool IsPuppet { get; }

    /// <summary>Gets whether the dog is still a stray.</summary>
    public bool Wild { get; }

    /// <summary>Gets or sets the name of the player it walks with.</summary>
    public string OwnerName { get; set; } = string.Empty;

    /// <summary>Gets or sets whether the dog guards the base gate.</summary>
    public bool AtBase { get; set; }

    /// <summary>Gets or sets what the dog was told to do while its owner walks on (host only).</summary>
    public DogCommand Command { get; set; } = DogCommand.Follow;

    public int Zone { get; set; }

    public float Health { get; set; }

    /// <summary>Gets whether the dog lies hurt.</summary>
    public bool Down { get; private set; }

    /// <summary>Gets the seconds a hurt dog has lain, the same on every machine.</summary>
    public float DownedFor => Down ? downTimer : 0f;

    /// <summary>Lays the dog down hurt as a save left it, with some of the wait behind it.</summary>
    public void LieDown(float lain)
    {
        Health = 0f;
        Down = true;
        downTimer = lain;
        SetClip(DogClip.Down);
    }

    /// <summary>Takes a bite of fire (host only); a dog out of health lies hurt at its next thought.</summary>
    public void Scorch(float damage)
    {
        if (!Down)
        {
            // Left well under zero when spent, so the healing of the next thought does not lift it back up before it falls.
            Health = Health > damage ? Health - damage : -1f;
        }
    }

    /// <summary>Sees to the dog's wounds: whole again, and on its feet at once if it lay hurt.</summary>
    public void Treat()
    {
        Health = DogRules.MaxHealth;
        if (Down)
        {
            // Left lying, the end of the wait would set its health back to the little a dog gets up with.
            Down = false;
            SetClip(DogClip.Idle);
        }
    }

    /// <summary>Gets or sets whether the dog is hungry and so will not fight or warn.</summary>
    public bool Hungry { get; set; }

    public DogClip Clip => clip;

    public bool FacingRight => faceRight;

    /// <summary>Gets the direction of the zombies the dog warns about, or zero.</summary>
    public int AlertDirection => alertLeft > 0f ? alertSide : 0;

    /// <summary>Gets whether the dog sits at something its nose found.</summary>
    public bool Sniffing { get; private set; }

    /// <summary>Gets whether the dog shows its empty bowl: it is hungry and standing or sitting still.</summary>
    public bool ShowsEmptyBowl => Hungry && !Eating && !Down && !Wild && !Sniffing && clip is DogClip.Idle or DogClip.Sit;

    /// <summary>Gets whether the dog sits at its bowl and eats the meal it was given.</summary>
    public bool Eating => eatLeft > 0f;

    /// <summary>Sits the dog down with a bowl of the meal it was given for a few seconds (host).</summary>
    public void Eat()
    {
        eatLeft = DogRules.EatSeconds;
    }

    /// <summary>Gets whether the dog is hurt enough to limp: it has lost more than half its health and is not lying down.</summary>
    public bool Limps => !Down && DogRules.Limps(Health);

    /// <summary>Gets whether a speech bubble of this dog is up.</summary>
    public bool HasBubble { get; set; }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        time += dt;
        ZIndex = world.ActorLayer(Zone, Position);
        if (IsPuppet && puppetReady)
        {
            UpdatePuppet(dt);
        }

        if (clipLeft > 0f)
        {
            clipLeft -= dt;
        }

        if (eatLeft > 0f && !IsPuppet)
        {
            eatLeft -= dt;
        }

        if (Wild)
        {
            StepOutOfFire(dt);
        }

        fire ??= new FigureFire(this);
        fire.Show(dt, world.InBurningFuel(Zone, Position), 18f, faceRight);
        body.SelfModulate = FigureLift.At(GlobalPosition) * (fire.Burning ? new Color(1.05f, 0.82f, 0.7f) : Colors.White);
        UpdateDowned(dt);
        Show(dt);
    }

    // A stray thinks nowhere, so every machine has it jump clear of burning fuel by itself.
    private void StepOutOfFire(float dt)
    {
        if (world.FireEscape(Zone, Position) is { } way)
        {
            faceRight = way.X > Position.X;
            Position = Position.MoveToward(way, 140f * dt);
            SetClip(DogClip.Walk);
        }
        else if (clip == DogClip.Walk)
        {
            SetClip(DogClip.Sit);
        }
    }

    // The pool under a hurt dog, spreading as it lies. The host counts the seconds; a puppet runs its own count between snapshots.
    private void UpdateDowned(float dt)
    {
        if (!Down)
        {
            signs?.Show(false, 0f, faceRight, DogRules.DownSeconds);
            return;
        }

        if (IsPuppet)
        {
            downTimer += dt;
        }

        signs ??= DownedSigns.Under(this, true);
        signs.Show(true, downTimer, faceRight, DogRules.DownSeconds);
    }

    /// <summary>Sets what a puppet shows from a snapshot of the host.</summary>
    public void ApplySnapshot(Vector2 position, int zone, DogClip newClip, bool right, float health, int flags, float downSeconds)
    {
        if ((flags & 16) != 0 && (!Down || Math.Abs(downTimer - downSeconds) > 1.5f))
        {
            downTimer = downSeconds;
        }

        if (Zone != zone)
        {
            Zone = zone;
            Position = position;
            world.OnActorZoneChanged(this, zone);
        }

        puppetTarget = position;
        if (!puppetReady)
        {
            Position = position;
            lastPosition = position;
            puppetReady = true;
        }

        faceRight = right;
        Health = health;
        puppetCommand = DogCommandRules.FromFlags(flags);
        Down = (flags & 16) != 0;
        Hungry = (flags & 8) != 0;
        Sniffing = (flags & 4) != 0;
        if ((flags & 128) != 0)
        {
            eatLeft = 1f;
        }
        else
        {
            eatLeft = 0f;
        }

        alertLeft = (flags & 1) != 0 ? 0.5f : 0f;
        alertSide = (flags & 2) != 0 ? 1 : -1;
        if (newClip == DogClip.Bark && clip != DogClip.Bark)
        {
            world.ShowDogBark(this);
        }

        if (newClip is DogClip.Bark or DogClip.Bite or DogClip.Sit or DogClip.Down)
        {
            SetClip(newClip);
            clipLeft = 0.2f;
        }
        else if (clip is DogClip.Bark or DogClip.Bite or DogClip.Sit or DogClip.Down)
        {
            SetClip(newClip);
        }
    }

    /// <summary>Returns the flags of the snapshot: alert, alert side, sniffing, hungry, down and the command.</summary>
    public int Flags()
        => (AlertDirection != 0 ? 1 : 0) | (AlertDirection > 0 ? 2 : 0) | (Sniffing ? 4 : 0) | (Hungry ? 8 : 0) | (Down ? 16 : 0) | (Eating ? 128 : 0) | DogCommandRules.ToFlags(Command);

    /// <summary>Puts the dog in a place of a zone at once.</summary>
    public void Teleport(int zone, Vector2 position)
    {
        Zone = zone;
        world.OnActorZoneChanged(this, zone);
        Position = position;
        path.Clear();
        stuckTime = 0f;
    }

    private void UpdatePuppet(float dt)
    {
        Position = Position.DistanceTo(puppetTarget) > 140f ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        if (clip is DogClip.Idle or DogClip.Walk && clipLeft <= 0f)
        {
            SetClip(Position.DistanceTo(lastPosition) > 0.12f ? DogClip.Walk : DogClip.Idle);
        }

        lastPosition = Position;
    }

    private void SetClip(DogClip next)
    {
        if (clip == next)
        {
            return;
        }

        clip = next;
        time = 0f;
    }

    private void Show(float dt)
    {
        _ = dt;
        Texture2D[] list;
        int frame;
        switch (clip)
        {
            case DogClip.Walk:
                list = frames.Walk;
                frame = (int)(time * (Limps ? 6f : 10f)) % list.Length;
                break;
            case DogClip.Sit:
                list = frames.Sit;
                frame = (int)(time * (Sniffing || Wild || Eating ? 3.2f : 1.6f)) % list.Length;
                break;
            case DogClip.Bark:
                list = frames.Bark;
                frame = (int)(time * 5f) % list.Length;
                break;
            case DogClip.Bite:
                list = frames.Bite;
                frame = (int)(time * 7f) % list.Length;
                break;
            case DogClip.Down:
                list = frames.Down;
                frame = DogRules.DownFrame(downTimer);
                break;
            default:
                list = frames.Idle;
                frame = (int)(time * 2f) % list.Length;
                break;
        }

        body.Texture = list[frame];
        body.FlipH = !faceRight;
        float feetX = faceRight ? frames.Feet.X : list[frame].GetWidth() - frames.Feet.X;
        // A hurt dog limps: its stride slows and its body drops a pixel on every other step.
        float sink = Limps && clip == DogClip.Walk ? MathF.Round(MathF.Max(0f, MathF.Sin(time * 6f * MathF.PI))) : 0f;
        body.Position = new Vector2(-feetX, -frames.Feet.Y + sink);
        // A hungry dog that stands about has its empty bowl in front of its nose, so everyone sees why it will not fight.
        bool eating = Eating && clip == DogClip.Sit;
        bool begging = ShowsEmptyBowl;
        if (eating || begging)
        {
            CrewTool dish = eating ? CrewTool.Bowl : CrewTool.EmptyBowl;
            if (dish != shownDish)
            {
                shownDish = dish;
                bowl.Texture = BaseDetailArt.Texture(BaseDetailArt.Tool(dish));
            }
        }

        bowl.Visible = eating || begging;
        bowl.Position = new Vector2(faceRight ? 17f : -17f - 11f, -7f);
    }
}
