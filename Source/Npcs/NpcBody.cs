namespace Markwardt.ZombieSurvival;

/// <summary>The host side of a person who is not a survivor actor: a trader, the person of a place, a stranger, someone of an encounter or a recruit at work. It holds their health, fights back, runs from what is too big and dies. Zombies hunt it like a party member. Nothing here is drawn: the figure of the person follows <see cref="NpcState"/>.</summary>
public sealed class NpcBody : NpcState, IZombieQuarry
{
    private static readonly float homeSpeed = 60f;

    private readonly INpcWorld world;

    private readonly SeededRandom random;

    private float thinkTimer;

    private float attackTimer;

    private float attackLeft;

    private float strikeIn = -1f;

    private float hurtTimer;

    private float invulnerable;

    private float calmSeconds;

    private float stuckTime;

    private float standLeft;

    private float threatX;

    private float threatTotal;

    private float allyPower;

    private float deadAge;

    private float fleeLeft;

    private float heading;

    private float headingSeconds;

    private SurvivorStance stance;

    private IThreatSource? zombieTarget;

    /// <summary>Creates the body of a person at their post.</summary>
    public NpcBody(INpcWorld world, NpcSpec spec)
    {
        this.world = world;
        Spec = spec;
        random = SeededRandom.From(spec.Key, 53);
        Key = spec.Key;
        Zone = spec.Zone;
        Position = spec.Home;
        Health = spec.Profile.MaxHealth;
        thinkTimer = random.Float() * 0.25f;
    }

    /// <summary>Gets who this is.</summary>
    public NpcSpec Spec { get; private set; }

    public float Health { get; private set; }

    /// <summary>Gets what the person does about the zombies around them.</summary>
    public SurvivorStance Stance => stance;

    /// <summary>Gets the seconds the person has lain dead.</summary>
    public float DeadAge => deadAge;

    /// <summary>Gets or sets whether the body was taken out of the world and must not be touched.</summary>
    public bool Retired { get; set; }

    /// <inheritdoc />
    public bool Targetable => !Dead && !Down && !Retired;

    /// <inheritdoc />
    public float Noise => !Targetable ? 0f : NpcRules.Noise(Clip == AnimClip.Attack, Clip == AnimClip.Walk);

    /// <inheritdoc />
    public int QuarryKey => Key;

    /// <inheritdoc />
    public float Power => Spec.Profile.Power;

    /// <summary>Runs one tick of the person on the host.</summary>
    public void Tick(float dt)
    {
        if (Dead)
        {
            deadAge += dt;
            return;
        }

        attackTimer = Math.Max(0f, attackTimer - dt);
        invulnerable = Math.Max(0f, invulnerable - dt);
        thinkTimer -= dt;
        if (Down)
        {
            DownFor += dt;
            if (DownFor >= SurvivorDefenseRules.DownSeconds)
            {
                Down = false;
                Health = Spec.Profile.MaxHealth * SurvivorDefenseRules.RiseShare;
                HealthFraction = SurvivorDefenseRules.RiseShare;
                invulnerable = 1.5f;
                attackLeft = 0.6f;
                Clip = AnimClip.Rise;
                Serial++;
            }

            return;
        }

        if (world.FireEscape(Zone, Position) is { } way)
        {
            // Out of the fire comes before anything else; the walk home follows.
            Engaged = true;
            attackLeft = 0f;
            strikeIn = -1f;
            hurtTimer = 0f;
            StepToward(way, SurvivorDefenseRules.FleeSpeed, dt);
            return;
        }

        if (strikeIn >= 0f)
        {
            strikeIn -= dt;
            if (strikeIn < 0f)
            {
                world.Strike(this);
            }
        }

        if (hurtTimer > 0f)
        {
            hurtTimer -= dt;
            return;
        }

        if (attackLeft > 0f)
        {
            attackLeft -= dt;
            if (attackLeft <= 0f)
            {
                Clip = AnimClip.Idle;
            }

            return;
        }

        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.25f + (random.Float() * 0.1f);
            Assess();
        }

        fleeLeft = Math.Max(0f, fleeLeft - dt);
        standLeft = Math.Max(0f, standLeft - dt);
        calmSeconds = stance == SurvivorStance.Calm ? calmSeconds + dt : 0f;
        if (Health < Spec.Profile.MaxHealth)
        {
            Health = Math.Min(Spec.Profile.MaxHealth, Health + NpcRules.Regen(calmSeconds, dt));
            HealthFraction = Health / Spec.Profile.MaxHealth;
        }

        if (stance != SurvivorStance.Flee)
        {
            heading = 0f;
        }

        switch (stance)
        {
            case SurvivorStance.Flee:
                Engaged = true;
                Flee(dt);
                break;
            case SurvivorStance.Fight:
                Engaged = true;
                Fight(dt);
                break;
            default:
                Settle(dt);
                break;
        }
    }

    /// <summary>Lays the person down as a save left them: knocked down, with some of the wait behind them.</summary>
    public void LieDown(Vector2 position, float lain)
    {
        Position = position;
        Health = 0f;
        HealthFraction = 0f;
        Down = true;
        DownFor = Math.Clamp(lain, 0f, SurvivorDefenseRules.DownSeconds);
        Engaged = true;
        Clip = AnimClip.Die;
        Serial++;
    }

    /// <summary>Takes a blow on the host. Returns true when it killed the person.</summary>
    public bool Hurt(float damage, float directionX)
    {
        if (Dead || invulnerable > 0f)
        {
            return false;
        }

        Health -= Math.Max(1f, damage * Spec.Profile.DamageTaken);
        HealthFraction = Math.Max(0f, Health / Spec.Profile.MaxHealth);
        invulnerable = SurvivorDefenseRules.HitProtection;
        hurtTimer = 0.28f;
        attackLeft = 0f;
        strikeIn = -1f;
        calmSeconds = 0f;
        Engaged = true;
        Clip = AnimClip.Hurt;
        Serial++;
        Slide(new Vector2(directionX * 4f, 0f));
        return Health <= 0f && Fall();
    }

    /// <summary>Takes a bite of fire, which does not stagger them so they can get out. Returns true when it killed the person.</summary>
    public bool Scorch(float damage)
    {
        if (Dead || Down || invulnerable > 0f)
        {
            return false;
        }

        Health -= Math.Max(1f, damage * Spec.Profile.DamageTaken);
        HealthFraction = Math.Max(0f, Health / Spec.Profile.MaxHealth);
        calmSeconds = 0f;
        Engaged = true;
        Serial++;
        return Health <= 0f && Fall();
    }

    // Out of health: one who cannot die goes down for a while, anyone else dies, which is what true means.
    private bool Fall()
    {
        Health = 0f;
        HealthFraction = 0f;
        attackLeft = 0f;
        strikeIn = -1f;
        if (Spec.Downs)
        {
            Down = true;
            DownFor = 0f;
            Clip = AnimClip.Die;
            Serial++;
            return false;
        }

        Dead = true;
        deadAge = 0f;
        Clip = AnimClip.Die;
        Serial++;
        return true;
    }

    /// <summary>Moves the post of a person who is calm at their old one, as a recruit's post changes with the hour. One who was posted to another zone, such as to an outpost, goes there whatever they were doing.</summary>
    public void Rehome(NpcSpec spec)
    {
        bool moved = spec.Zone != Spec.Zone;
        if (Dead || (!moved && (Engaged || spec.Home == Spec.Home)))
        {
            return;
        }

        Spec = spec;
        Position = spec.Home;
        if (moved)
        {
            Zone = spec.Zone;
            Engaged = false;
            Clip = AnimClip.Idle;
            stance = SurvivorStance.Calm;
            zombieTarget = null;
        }
    }

    /// <summary>Puts the person back at their post at full health, as when nobody has been near for a while.</summary>
    public void Reset()
    {
        Health = Spec.Profile.MaxHealth;
        HealthFraction = 1f;
        Position = Spec.Home;
        Engaged = false;
        Down = false;
        Clip = AnimClip.Idle;
        stance = SurvivorStance.Calm;
        zombieTarget = null;
        hurtTimer = 0f;
        attackLeft = 0f;
        strikeIn = -1f;
    }

    private void Assess()
    {
        zombieTarget = null;
        threatTotal = 0f;
        float best = float.MaxValue;
        float sumX = 0f;
        int count = 0;
        foreach (IThreatSource zombie in world.Threats(Zone))
        {
            if (!zombie.Present || Math.Abs(zombie.Position.X - Position.X) > NpcRules.ThreatFar)
            {
                continue;
            }

            float distance = Reach(zombie.Position);
            if (distance > NpcRules.ThreatFar)
            {
                continue;
            }

            threatTotal += zombie.Threat * NpcRules.ThreatWeight(distance);
            sumX += zombie.Position.X;
            count++;
            if (distance < best)
            {
                best = distance;
                zombieTarget = zombie;
            }
        }

        threatX = count > 0 ? sumX / count : Position.X;
        if (Spec.Helpless)
        {
            stance = SurvivorStance.Calm;
            return;
        }

        allyPower = count > 0 ? world.AllyPower(Zone, Position, Key) : 0f;
        standLeft = SurvivorDefenseRules.Cornered(standLeft, stuckTime);
        bool cornered = standLeft > 0f;
        SurvivorStance next = NpcRules.Decide(threatTotal, Spec.Profile.Power, allyPower, stance == SurvivorStance.Flee, cornered);
        if (stance == SurvivorStance.Flee && next != SurvivorStance.Flee && !cornered && fleeLeft > 0f)
        {
            // A runner keeps going for a moment so they do not turn back and forth at the edge of the limit.
            return;
        }

        if (next == SurvivorStance.Flee && stance != SurvivorStance.Flee)
        {
            fleeLeft = NpcRules.FleeHoldSeconds;
        }

        stance = next;
    }

    private float Reach(Vector2 point)
        => MathF.Sqrt(((point.X - Position.X) * (point.X - Position.X)) + ((point.Y - Position.Y) * (point.Y - Position.Y) * 4f));

    private void Flee(float dt)
    {
        float away = SurvivorDefenseRules.FleeHeading(heading, headingSeconds, Position.X, threatX, FacingRight);
        headingSeconds = away == heading ? headingSeconds + dt : 0f;
        heading = away;
        Vector2 before = Position;
        Slide(new Vector2(away * SurvivorDefenseRules.FleeSpeed * dt, 0f));
        Face(away);
        bool moved = Position.DistanceTo(before) > 0.01f;
        Clip = moved ? AnimClip.Walk : AnimClip.Idle;
        stuckTime = moved ? 0f : stuckTime + dt;
    }

    private void Fight(float dt)
    {
        stuckTime = 0f;
        if (zombieTarget == null || !zombieTarget.Present)
        {
            stance = SurvivorStance.Calm;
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
                attackTimer = Spec.Profile.Cooldown + random.Range(0f, 0.25f);
                attackLeft = 0.45f;
                strikeIn = 0.2f;
                Clip = AnimClip.Attack;
                Serial++;
                world.Sound("swing", Position, Zone);
            }
            else
            {
                Clip = AnimClip.Idle;
            }

            return;
        }

        if (Reach(goal) <= SurvivorDefenseRules.EngageRadius)
        {
            StepToward(goal, SurvivorDefenseRules.EngageSpeed, dt);
            return;
        }

        Clip = AnimClip.Idle;
    }

    private void Settle(float dt)
    {
        stuckTime = 0f;
        if (Position.DistanceTo(Spec.Home) > 6f)
        {
            Engaged = true;
            StepToward(Spec.Home, homeSpeed, dt);
            return;
        }

        Position = Spec.Home;
        Engaged = false;
        Clip = AnimClip.Idle;
    }

    private void StepToward(Vector2 goal, float speed, float dt)
    {
        Vector2 direction = goal - Position;
        if (direction.LengthSquared() < 1f)
        {
            Clip = AnimClip.Idle;
            return;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * speed * dt);
        Face(direction.X);
        Clip = Position.DistanceTo(before) > 0.01f ? AnimClip.Walk : AnimClip.Idle;
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            FacingRight = dx > 0f;
        }
    }

    private void Slide(Vector2 step)
    {
        Vector2 target = Position + step;
        if (world.CanMove(Zone, Position, target))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0f && world.CanMove(Zone, Position, xOnly))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0f && world.CanMove(Zone, Position, yOnly))
        {
            Position = yOnly;
        }
    }
}
