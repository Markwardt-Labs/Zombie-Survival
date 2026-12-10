namespace Markwardt.ZombieSurvival;

/// <summary>A survivor waiting in a building: stands idle, turns toward whoever is near and cowers while zombies still hold the building. Once a player has seen them, zombies go after them; they fight back, run from threats that are too big and are hard to kill. The host decides all of it, other machines follow snapshots.</summary>
public sealed partial class SurvivorActor : Node2D, IZombieQuarry
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SeededRandom random;

    private readonly NpcIdle idle;

    private float checkTimer;

    private bool cowering;

    private float thinkTimer;

    private float attackTimer;

    private float hurtTimer;

    private float invulnerable;

    private float downTimer;

    private int blows;

    private DownedSigns? signs;

    private float deadAge;

    private float calmSeconds;

    private float stuckTime;

    private float standLeft;

    private float heading;

    private float headingSeconds;

    private SurvivorDiscovery discovery;

    private ZombieActor? zombieTarget;

    private float threatX;

    private float threatTotal;

    private Vector2 puppetTarget;

    private Vector2 lastPosition;

    public SurvivorActor(GameWorld world, SurvivorEncounter encounter, bool puppet)
    {
        this.world = world;
        Encounter = encounter;
        IsPuppet = puppet;
        random = SeededRandom.From(encounter.Id, 47);
        Name = $"Survivor{encounter.Id}";
        Position = encounter.Position;
        puppetTarget = Position;
        lastPosition = Position;
        Health = SurvivorDefenseRules.MaxHealth;
        AddChild(sprite);
        sprite.ShowSurvivor(encounter.Look, PartyRules.WeaponFor(encounter.Trade));
        sprite.FollowWeather(() => world.SkyOver(encounter.Zone));
        sprite.Face(encounter.Id % 2 == 0);
        sprite.Step(encounter.Id * 0.37f);
        sprite.Hit += OnHit;
        sprite.StoopsWhenHurt = true;
        SurvivorHabit habit = world.StoryOf(encounter.Id, encounter.Trade).Habit;
        idle = new NpcIdle(world, sprite, encounter.Look, NpcKeys.Of(NpcKind.Encounter, encounter.Id), encounter.Zone, encounter.Position, new NpcIdleContext(world.City.Zones[encounter.Zone].IsRoom, encounter.Trade == SurvivorTrade.Soldier, habit == SurvivorHabit.Craft, habit == SurvivorHabit.Cook, habit == SurvivorHabit.Clerk, Pace: false));
        ZIndex = world.ActorLayer(encounter.Zone, Position);
    }

    /// <summary>Gets the calm idle pose the figure shows now, for checks.</summary>
    public NpcIdlePose IdlePose => idle.Current;

    /// <summary>Gets the survivor this figure shows.</summary>
    public SurvivorEncounter Encounter { get; }

    /// <summary>Gets whether this figure only follows snapshots of the host.</summary>
    public bool IsPuppet { get; }

    public int Zone => Encounter.Zone;

    public float Health { get; private set; }

    /// <summary>Gets how many blood marks the figure shows.</summary>
    public int WoundStage => sprite.WoundStage;

    /// <summary>Gets whether a player has seen the survivor and not lost them since. Only the host knows; until then zombies ignore the survivor.</summary>
    public bool Discovered => discovery.Active;

    public bool Dead { get; private set; }

    /// <summary>Gets whether a specialist lies knocked down.</summary>
    public bool Down { get; private set; }

    /// <summary>Gets the seconds a knocked down specialist has lain, the same on every machine.</summary>
    public float DownedFor => Down ? downTimer : 0f;

    /// <summary>Gets whether the figure was taken out of the world and must not be touched.</summary>
    public bool Retired { get; private set; }

    public SurvivorStance Stance { get; private set; }

    public bool FacingRight => sprite.FacingRight;

    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets what the snapshot tells the other machines: the clip, with the way of striking of a swing.</summary>
    public AnimClip WireClip => SwingRules.ToWire(sprite.Clip, sprite.AskedSwing);

    /// <summary>Gets whether the dead body has lain long enough to be removed.</summary>
    public bool Expired => Dead && deadAge > SurvivorDefenseRules.BodySeconds;

    /// <summary>Gets whether zombies may go after the survivor: only once discovered, and not while down or dead.</summary>
    public bool Targetable => !Retired && Discovered && !Dead && !Down;

    /// <inheritdoc />
    public int QuarryKey => NpcKeys.OfSurvivor(Encounter.Id);

    /// <inheritdoc />
    public float Power => SurvivorDefenseRules.Strength(Encounter.Trade) / NpcRules.FleeFactor;

    /// <summary>Gets how far the survivor's noise carries; zero until discovered.</summary>
    public float Noise => !Targetable ? 0f : SurvivorDefenseRules.Noise(sprite.Clip == AnimClip.Attack, sprite.Clip == AnimClip.Walk);

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        sprite.SetWounds(Health / SurvivorDefenseRules.MaxHealth, Encounter.Id);
        sprite.ShowAlight(dt, !Dead && world.InBurningFuel(Zone, Position));
        ZIndex = world.ActorLayer(Zone, Position);
        if (Dead)
        {
            deadAge += dt;
            return;
        }

        if (IsPuppet)
        {
            UpdatePuppet(dt);
        }

        UpdateDowned(dt);
    }

    // Poses a knocked down specialist for the time they have lain. The host counts the seconds; a puppet runs its own count between snapshots.
    private void UpdateDowned(float dt)
    {
        if (!Down)
        {
            signs?.Show(false, 0f, sprite.FacingRight, SurvivorDefenseRules.DownSeconds);
            return;
        }

        if (IsPuppet)
        {
            downTimer += dt;
        }

        signs ??= DownedSigns.Under(this);
        signs.Show(true, downTimer, sprite.FacingRight, SurvivorDefenseRules.DownSeconds);
        (int up, int breath) = PartyRules.DownPosture(downTimer, SurvivorDefenseRules.DownSeconds);
        sprite.Sprawl(up, breath);
    }

    /// <summary>Turns the figure toward a point beside them.</summary>
    public void Glance(float x)
        => sprite.Face(x >= Position.X);

    /// <summary>Takes the figure out of the world for good, so zombies let go of it.</summary>
    public void Retire()
        => Retired = true;

    /// <summary>Lays a specialist who was knocked down before back where they fell, with the seconds already lain.</summary>
    public void LieAgain(Vector2 at, float seconds)
    {
        Position = at;
        puppetTarget = at;
        lastPosition = at;
        Health = 0f;
        Down = true;
        downTimer = Math.Clamp(seconds, 0f, SurvivorDefenseRules.DownSeconds);
        sprite.Play(AnimClip.Die, true);
    }

    /// <summary>Lays the survivor down dead. Does nothing when already dead.</summary>
    public void Collapse()
    {
        if (Dead)
        {
            return;
        }

        Dead = true;
        Health = 0f;
        deadAge = 0f;
        sprite.Play(AnimClip.Die, true);
    }

    /// <summary>Runs one tick of host side behavior.</summary>
    public void HostThink(float dt)
    {
        if (Dead)
        {
            return;
        }

        attackTimer = Math.Max(0f, attackTimer - dt);
        invulnerable = Math.Max(0f, invulnerable - dt);
        thinkTimer -= dt;
        UpdateDiscovery(dt);
        if (Down)
        {
            downTimer += dt;
            if (downTimer >= SurvivorDefenseRules.DownSeconds)
            {
                Down = false;
                Health = SurvivorDefenseRules.MaxHealth * SurvivorDefenseRules.RiseShare;
                invulnerable = 1.5f;
                sprite.Play(AnimClip.Rise, true);
            }

            return;
        }

        if (world.FireEscape(Zone, Position) is { } way)
        {
            Slide((way - Position).LimitLength(SurvivorDefenseRules.FleeSpeed * dt));
            Face(way.X - Position.X);
            sprite.Play(AnimClip.Walk);
            return;
        }

        if (hurtTimer > 0f)
        {
            hurtTimer -= dt;
            return;
        }

        if (sprite.Clip is AnimClip.Attack or AnimClip.Rise && !sprite.Finished)
        {
            return;
        }

        standLeft = Math.Max(0f, standLeft - dt);
        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.25f + (random.Float() * 0.1f);
            Assess();
        }

        calmSeconds = Stance == SurvivorStance.Calm ? calmSeconds + dt : 0f;
        if (Health < SurvivorDefenseRules.MaxHealth)
        {
            Health = Math.Min(SurvivorDefenseRules.MaxHealth, Health + SurvivorDefenseRules.Regen(calmSeconds, dt));
        }

        if (Stance != SurvivorStance.Flee)
        {
            heading = 0f;
        }

        switch (Stance)
        {
            case SurvivorStance.Flee:
                Flee(dt);
                break;
            case SurvivorStance.Fight:
                Fight(dt);
                break;
            default:
                Settle(dt);
                break;
        }
    }

    /// <summary>Takes a blow on the host. Only a discovered survivor can be hit, and a regular one who runs out of health dies for good.</summary>
    public void Hurt(float damage, float directionX)
    {
        if (Dead || Down || invulnerable > 0f)
        {
            return;
        }

        Health -= SurvivorDefenseRules.Reduce(damage);
        invulnerable = SurvivorDefenseRules.HitProtection;
        hurtTimer = 0.28f;
        calmSeconds = 0f;
        sprite.Play(AnimClip.Hurt, true);
        Slide(new Vector2(directionX * 4f, 0f));
        FallIfSpent();
    }

    /// <summary>Takes a bite of fire, which does not stagger them so they can get out. It reaches them whether or not a player has seen them.</summary>
    public void Scorch(float damage)
    {
        if (Dead || Down || invulnerable > 0f)
        {
            return;
        }

        Health -= SurvivorDefenseRules.Reduce(damage);
        calmSeconds = 0f;
        FallIfSpent();
    }

    private void FallIfSpent()
    {
        switch (SurvivorDefenseRules.Fall(Health, Encounter.Specialist != null))
        {
            case SurvivorFall.Down:
                Health = 0f;
                Down = true;
                downTimer = 0f;
                sprite.Play(AnimClip.Die, true);
                break;
            case SurvivorFall.Dead:
                Collapse();
                world.SurvivorDied(this);
                break;
        }
    }

    /// <summary>Sets the snapshot state on a puppet.</summary>
    public void ApplySnapshot(Vector2 position, AnimClip clip, bool faceRight, float healthFraction, bool down, float downSeconds)
    {
        if (Dead)
        {
            return;
        }

        if (down && (!Down || Math.Abs(downTimer - downSeconds) > 1.5f))
        {
            downTimer = downSeconds;
        }

        puppetTarget = position;
        sprite.Face(faceRight);
        Health = healthFraction * SurvivorDefenseRules.MaxHealth;
        Down = down;
        (clip, FigureSwing swing) = SwingRules.FromWire(clip);
        if (clip == AnimClip.Attack && sprite.Clip != AnimClip.Attack)
        {
            sprite.AttackDuration = 0.45f;
        }

        if (clip is AnimClip.Walk or AnimClip.Idle)
        {
            // A blow, a flinch or a rise that has played out is over once the host says so, or the figure would stay in its last frame.
            if (sprite.Clip is AnimClip.Attack or AnimClip.Hurt or AnimClip.Rise or AnimClip.Die && sprite.Finished && !down)
            {
                sprite.Play(clip);
            }

            return;
        }

        bool lies = SurvivorDefenseRules.LiesAlready(down, downSeconds) && sprite.Clip != AnimClip.Die;
        sprite.Play(clip);
        sprite.Swing(swing);
        if (lies)
        {
            sprite.Step(2f);
        }
    }

    private void UpdatePuppet(float dt)
    {
        Position = Position.DistanceTo(puppetTarget) > 140f ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        bool moving = Position.DistanceTo(lastPosition) > 0.15f;
        if (!Down && sprite.Clip is not (AnimClip.Attack or AnimClip.Hurt or AnimClip.Rise or AnimClip.Die))
        {
            sprite.Play(moving ? AnimClip.Walk : AnimClip.Idle);
        }

        idle.Update(dt, Down || moving || sprite.Clip is not AnimClip.Idle);

        lastPosition = Position;
    }

    private void UpdateDiscovery(float dt)
    {
        bool seen = false;
        float nearest = float.PositiveInfinity;
        foreach (PlayerActor player in world.Players.Values)
        {
            if (player.Dead || player.Zone != Zone)
            {
                continue;
            }

            seen |= SurvivorDefenseRules.Sees(player.Position.X - Position.X, player.Position.Y - Position.Y);
            nearest = Math.Min(nearest, Math.Abs(player.Position.X - Position.X));
        }

        bool was = discovery.Active;
        discovery = SurvivorDefenseRules.Discover(discovery, seen, nearest, dt);
        if (was && !discovery.Active)
        {
            Stance = SurvivorStance.Calm;
            zombieTarget = null;
        }
    }

    private void Assess()
    {
        zombieTarget = null;
        threatTotal = 0f;
        if (!Discovered)
        {
            Stance = SurvivorStance.Calm;
            return;
        }

        float best = float.MaxValue;
        float sumX = 0f;
        int count = 0;
        foreach (ZombieActor zombie in world.ZombiesInZone(Zone))
        {
            if (!zombie.Targetable || zombie.InHiding || !world.Zombies.ContainsKey(zombie.Id))
            {
                continue;
            }

            float distance = Reach(zombie.Position);
            if (distance > SurvivorDefenseRules.ThreatRadius)
            {
                continue;
            }

            threatTotal += zombie.Threat;
            sumX += zombie.Position.X;
            count++;
            if (distance < best)
            {
                best = distance;
                zombieTarget = zombie;
            }
        }

        threatX = count > 0 ? sumX / count : Position.X;
        standLeft = SurvivorDefenseRules.Cornered(standLeft, stuckTime);
        bool cornered = standLeft > 0f;
        float allies = count > 0 ? world.AllyPower(Zone, Position, QuarryKey) : 0f;
        Stance = NpcRules.Decide(threatTotal, Power, allies, Stance == SurvivorStance.Flee, cornered);
    }

    private float Reach(Vector2 point)
        => MathF.Sqrt(((point.X - Position.X) * (point.X - Position.X)) + ((point.Y - Position.Y) * (point.Y - Position.Y) * 4f));

    private void Flee(float dt)
    {
        float away = SurvivorDefenseRules.FleeHeading(heading, headingSeconds, Position.X, threatX, sprite.FacingRight);
        headingSeconds = away == heading ? headingSeconds + dt : 0f;
        heading = away;
        Vector2 before = Position;
        Slide(new Vector2(away * SurvivorDefenseRules.FleeSpeed * dt, 0f));
        Face(away);
        bool moved = Position.DistanceTo(before) > 0.01f;
        sprite.Play(moved ? AnimClip.Walk : AnimClip.Idle);
        stuckTime = moved ? 0f : stuckTime + dt;
    }

    private void Fight(float dt)
    {
        stuckTime = 0f;
        if (zombieTarget == null || !IsInstanceValid(zombieTarget) || !zombieTarget.Targetable)
        {
            Stance = SurvivorStance.Calm;
            return;
        }

        Vector2 goal = zombieTarget.Position;
        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        Face(goal.X - Position.X);
        if (dx <= SurvivorDefenseRules.Reach && dy <= 12f)
        {
            if (attackTimer <= 0f)
            {
                attackTimer = SurvivorDefenseRules.AttackCooldown + random.Range(0f, 0.25f);
                sprite.AttackDuration = 0.45f;
                sprite.Strike(blows++);
                world.PlaySound("swing", Position, Zone);
            }
            else
            {
                sprite.Play(AnimClip.Idle);
            }

            return;
        }

        if (Reach(goal) <= SurvivorDefenseRules.EngageRadius)
        {
            StepToward(goal, SurvivorDefenseRules.EngageSpeed, dt);
            return;
        }

        sprite.Play(AnimClip.Idle);
    }

    private void Settle(float dt)
    {
        stuckTime = 0f;
        checkTimer -= dt;
        if (checkTimer <= 0f)
        {
            checkTimer = 0.4f;
            cowering = world.BuildingHeld(Encounter.Home);
            PlayerActor? near = null;
            float nearest = 140f;
            foreach (PlayerActor player in world.Players.Values)
            {
                float distance = player.Position.DistanceTo(Position);
                if (!player.Dead && player.Zone == Zone && distance < nearest)
                {
                    nearest = distance;
                    near = player;
                }
            }

            if (near != null && !idle.AtWork)
            {
                sprite.Face(near.Position.X >= Position.X);
            }
        }

        if (Position.DistanceTo(Encounter.Position) > 6f)
        {
            idle.Update(dt, true);
            StepToward(Encounter.Position, SurvivorDefenseRules.HomeSpeed, dt);
            return;
        }

        sprite.Play(cowering ? AnimClip.Hurt : AnimClip.Idle);
        idle.Update(dt, cowering);
    }

    private void StepToward(Vector2 goal, float speed, float dt)
    {
        Vector2 direction = goal - Position;
        if (direction.LengthSquared() < 1f)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * speed * dt);
        Face(direction.X);
        sprite.Play(Position.DistanceTo(before) > 0.01f ? AnimClip.Walk : AnimClip.Idle);
    }

    private void OnHit()
    {
        if (!IsPuppet && !Dead && !Down)
        {
            world.SurvivorStrike(this);
        }
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            sprite.Face(dx > 0f);
        }
    }

    private void Slide(Vector2 step)
    {
        Vector2 target = Position + step;
        if (world.CanWalkLiving(Zone, Position, target, false))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0f && world.CanWalkLiving(Zone, Position, xOnly, false))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0f && world.CanWalkLiving(Zone, Position, yOnly, false))
        {
            Position = yOnly;
        }
    }
}
