namespace Markwardt.ZombieSurvival;

/// <summary>A zombie. On the host it thinks and fights; on other machines it only follows snapshots.</summary>
public sealed partial class ZombieActor : Node2D, ISightHideable
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SeededRandom random;

    private List<Vector2> path = [];

    private float pathTimer;

    private bool wayClear;

    private float wayAge;

    private float wayEvery;

    private float wayWait;

    private float routeWait;

    private Vector2 wayGoal;

    private int wayZone = -1;

    private float thinkTimer;

    private float stateTime;

    private bool sightHidden;

    private float attackTimer;

    private float stunTimer;

    private float stuckTime;

    private float detourTime;

    private Vector2 detour;

    private float wanderTimer;

    private readonly PursuitMeter pursuit = new();

    private readonly float temper;

    private float pursuitClock;

    private int pursuitZone = -1;

    private int giveUpPeer = -1;

    private float giveUpTimer;

    /// <summary>The seconds of swinging at a door that an ordinary zombie keeps up before it gives up and leaves.</summary>
    private static readonly float bashPatience = 16f;

    private float retreat;

    private float scentLeft;

    private float bashClock;

    private float sinceBash;

    private float leaveSign;

    private float leaveBlocked;

    private Vector2 wanderDirection;

    private Vector2 knock;

    private int targetPeer = -1;

    private int pendingBash = -1;

    private Vector2 lastPosition;

    private Vector2 puppetTarget;

    private bool puppetReady;

    // Longer than any fall and the wait before it.
    private static readonly float settleSeconds = 10f;

    private bool screamed;

    private bool screaming;

    private bool spitting;

    private float sinceDamage;

    private bool crippled;

    private float hiveTimer;

    private float damageFactor = 1f;

    private readonly float baseSpeed;

    private static readonly float FlinchShare = 0.03f;

    private float shownHealth = 1f;

    private float lastLost;


    /// <summary>How far a screamer's cry carries, in pixels.</summary>
    public static readonly float ScreamRadius = 500f;

    /// <summary>How many seconds a crawler's or swimmer's grip slows the player it hit.</summary>
    public static readonly float GrabSeconds = 2.5f;

    public ZombieActor(GameWorld world, int id, ZombieKind kind, int variant, int zone, bool puppet, int group = 1)
    {
        this.world = world;
        Id = id;
        Kind = kind;
        Variant = variant;
        Zone = zone;
        IsPuppet = puppet;
        random = SeededRandom.From(id, 9);
        Stats = ZombieStats.For(kind, group);
        float scale = kind is ZombieKind.Brute or ZombieKind.Grinder or ZombieKind.Warden or ZombieKind.HiveMother ? 1f : random.Range(0.85f, 1.18f);
        baseSpeed = ZombieRoster.LimitSpeed(Stats.Speed * scale * ZombieRoster.SpeedFactor(group), Stats.Speed);
        MaxHealth = Stats.Health * world.Difficulty.ZombieHealth;
        Health = MaxHealth;
        AddChild(sprite);
        InitTells();
        sprite.SetHardening(CampaignHideRules.Stage(group), id);
        sprite.ShowZombie(kind, variant, kind switch { ZombieKind.Brute => 30, ZombieKind.Mauler => 27, ZombieKind.Rotter => 27, ZombieKind.Bloater => 32, ZombieKind.Crawler => 28, ZombieKind.Grinder => 38, ZombieKind.HiveMother => 44, ZombieKind.Warden => 34, ZombieKind.Juggernaut => 32, ZombieKind.Miasma => 30, ZombieKind.Swarmer => 18, ZombieKind.Soldier or ZombieKind.Revenant => 24, _ => 22 }, ZombieOutfits.StyleOf(id, kind));
        sprite.Modulate = ZombieRoster.Tint(kind) * world.Difficulty.ZombieTint;
        sprite.Hit += OnAttackHit;
        sprite.Phase = ZombieTellRules.PhaseOffset(id);
        sprite.Face(random.Chance(0.5f));
        wanderDirection = Vector2.Zero;
        lastPosition = Position;
        temper = random.Range(0.6f, 1.5f);
    }

    public int Id { get; }

    /// <summary>Gets how many growths of the later campaign groups the figure carries.</summary>
    public int Hardening => sprite.Hardening;

    public ZombieKind Kind { get; }

    public int Variant { get; }

    public int Zone { get; set; }

    public ZombieStats Stats { get; }

    /// <summary>Gets the speed in pixels per second, which is higher in the water for the kinds at home there.</summary>
    public float Speed
    {
        get
        {
            ZoneInfo zone = world.City.Zones[Zone];
            return baseSpeed * ZombieRoster.WaterSpeed(Kind, zone.Kind, zone.Access);
        }
    }

    public float MaxHealth { get; private set; }

    /// <summary>Gets whether this is the elite guardian of a source.</summary>
    public bool Elite { get; private set; }

    /// <summary>Gets the source this elite guards, or null.</summary>
    public SourceKind? EliteSource { get; private set; }

    /// <summary>Gets the peer that last hurt this zombie, or -1.</summary>
    public int LastAttacker { get; private set; } = -1;

    /// <summary>Gets or sets the id of the hive mother that birthed this zombie, or -1.</summary>
    public int Parent { get; set; } = -1;

    /// <summary>Gets whether a revenant has lost its power to heal.</summary>
    public bool Crippled => crippled;

    public float Health { get; set; }

    public ZombieState State { get; set; } = ZombieState.Wander;

    public bool Aggro { get; set; }

    public bool Horde { get; set; }

    /// <summary>Gets or sets whether this zombie is drifting away after a horde ended, to vanish once far from every player.</summary>
    public bool Leaving { get; set; }

    /// <summary>Gets or sets whether a raid or horde has let this zombie go: while it is still leaving it is removed as soon as nobody sees it, wherever it is.</summary>
    public bool Withdrawn { get; set; }

    /// <summary>Gets the peer this zombie is after, or -1.</summary>
    public int TargetPeer => targetPeer;

    /// <summary>Gets whether the zombie is going after someone right now.</summary>
    public bool Pursuing => targetPeer >= 0 && State is ZombieState.Chase or ZombieState.Attack;

    /// <summary>Gets or sets the seconds before a leaving zombie starts to walk off.</summary>
    public float LeaveDelay { get; set; }

    public bool IsPuppet { get; }

    public bool InHiding { get; set; }

    public int HomeBuilding { get; set; } = -1;

    public int HidingProp { get; set; } = -1;

    /// <summary>How many seconds a dead body lies there before it disappears.</summary>
    public static readonly float CorpseLifetime = 300f;

    public float DeadAge { get; private set; }

    /// <summary>Gets whether the body has lain long enough to be removed.</summary>
    public bool CorpseExpired => IsExpired(State, DeadAge);

    /// <summary>Returns whether a zombie in a state that has been dead for some seconds is due to disappear.</summary>
    public static bool IsExpired(ZombieState state, float deadAge)
        => state == ZombieState.Dead && deadAge > CorpseLifetime;

    public bool FacingRight => sprite.FacingRight;

    public bool Alive => State != ZombieState.Dead;

    public bool Targetable => State is not ZombieState.Dead and not ZombieState.Dormant;

    /// <summary>Makes this zombie the marked target of a hunt contract: much tougher and wound in chain, without being the guardian of a source.</summary>
    public void MakeHunted(int group)
    {
        MaxHealth = Stats.Health * ElitePlan.HealthFactor(Kind, group) * world.Difficulty.ZombieHealth;
        Health = MaxHealth;
        damageFactor = ElitePlan.DamageFactor;
        Aggro = false;
        ShowElite();
    }

    /// <summary>Makes this zombie the elite guardian of a source: much tougher, harder hitting and relentless.</summary>
    public void MakeElite(SourceKind source, int group)
    {
        EliteSource = source;
        MaxHealth = Stats.Health * ElitePlan.HealthFactor(Kind, group) * world.Difficulty.ZombieHealth;
        Health = MaxHealth;
        damageFactor = ElitePlan.DamageFactor;
        Aggro = false;
        ShowElite();
    }

    /// <summary>Marks this zombie as an elite, also on the machines that follow the snapshot. It hits harder, lasts longer and its figure is wound in chain.</summary>
    public void ShowElite()
    {
        Elite = true;
    }

    /// <summary>Gets the snapshot code of the current animation.</summary>
    public AnimClip Clip => sprite.Clip;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        UpdateTells(dt);
        UpdateRemains(dt);
        ZIndex = world.ActorLayer(Zone, Position);
        if (IsPuppet)
        {
            UpdatePuppet(dt);
        }
    }

    /// <summary>Runs one tick of host side behavior.</summary>
    public void HostThink(float dt)
    {
        stateTime += dt;
        sinceDamage += dt;
        scentLeft = Math.Max(0f, scentLeft - dt);
        TickGadgetState(dt);
        if (ZombieRules.Regenerates(Kind) && !crippled && Alive)
        {
            Health = ZombieRules.Regenerate(Health, MaxHealth, sinceDamage, dt);
            ShowWounds();
        }

        if (Kind == ZombieKind.HiveMother && State is not (ZombieState.Dead or ZombieState.Dormant))
        {
            hiveTimer -= dt;
            if (hiveTimer <= 0f)
            {
                hiveTimer = ZombieRules.HiveInterval;
                world.HostHiveBirth(this);
            }
        }

        TickHowl(dt);
        TickBosses(dt);
        giveUpTimer = Math.Max(0f, giveUpTimer - dt);
        sinceBash += dt;
        if (sinceBash > 8f)
        {
            bashClock = 0f;
        }

        pursuitClock += dt;
        attackTimer = Math.Max(0, attackTimer - dt);
        thinkTimer -= dt;
        retargetTimer -= dt;
        pathTimer -= dt;
        if (knock.LengthSquared() > 1f)
        {
            Slide(knock * dt);
            knock *= Math.Max(0f, 1f - (dt * 7f));
        }

        switch (State)
        {
            case ZombieState.Dead:
                DeadAge += dt;
                return;
            case ZombieState.Hurt:
                stunTimer -= dt;
                if (stunTimer <= 0f)
                {
                    // A flash can leave a zombie reeling with nobody to go back to.
                    SetState(targetPeer < 0 && partyTarget == null ? ZombieState.Wander : ZombieState.Chase);
                }

                return;
            case ZombieState.Dormant:
                if (thinkTimer <= 0f)
                {
                    thinkTimer = 0.15f;
                    CheckAmbush();
                }

                return;
            case ZombieState.Rising:
                if (sprite.Finished)
                {
                    SetState(ZombieState.Chase);
                }

                return;
            case ZombieState.Attack:
                if (sprite.Finished)
                {
                    SetState(ZombieState.Chase);
                }

                return;
        }

        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.22f + (random.Float() * 0.1f);
            using (StartupTrace.Begin("zombie acquire"))
            {
                AcquireTarget();
                ReconsiderPursuit();
                ChooseHuman();
            }
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        bool huntingParty = HuntingParty();
        if (huntingParty && target is { Dead: false } && !target.IsHiding && target.Zone == Zone && Math.Abs(target.Position.X - Position.X) <= Stats.Reach && Math.Abs(target.Position.Y - Position.Y) <= 9f)
        {
            // A player within reach is hit first.
            partyTarget = null;
            huntingParty = false;
        }

        if (huntingParty)
        {
            target = null;
        }

        if (target is { IsHiding: true } && SeeksHidden && StumblesOn(target))
        {
            world.RevealPlayer(target);
        }

        if (!huntingParty && (target == null || target.Dead || (target.IsHiding && !StumblesOn(target) && !SeeksHidden)))
        {
            if (target != null && target.IsHiding)
            {
                Aggro = false;
            }

            if (State == ZombieState.Chase)
            {
                SetState(ZombieState.Wander);
            }

            targetPeer = -1;
        }

        using (StartupTrace.Begin("zombie move"))
        {
            if (State == ZombieState.Chase && target != null)
            {
                Chase(target, dt);
            }
            else if (huntingParty)
            {
                ChasePartyMember(dt);
            }
            else if (Halted)
            {
                sprite.Play(AnimClip.Idle);
            }
            else
            {
                Wander(dt);
            }
        }

        using (StartupTrace.Begin("zombie separate"))
        {
            Separate(dt);
        }
    }

    /// <summary>Applies a hit; returns true if it killed the zombie.</summary>
    public bool TakeHit(float damage, Vector2 impulse, int attackerPeer, bool quiet = false)
    {
        if (!Alive || State == ZombieState.Dormant)
        {
            return false;
        }

        float taken = Stats.Absorb(damage);
        if (ZombieRules.Regenerates(Kind) && ZombieRules.Cripples(taken, Health, MaxHealth))
        {
            crippled = true;
        }

        sinceDamage = 0f;
        LastAttacker = attackerPeer;
        Health -= taken;
        ShowWounds();
        knock = impulse * (1f - Stats.Resist);
        if (quiet)
        {
            if (Health <= 0f)
            {
                Health = 0f;
                SetState(ZombieState.Dead);
                return true;
            }

            return false;
        }

        if (targetPeer < 0 || State == ZombieState.Wander)
        {
            targetPeer = attackerPeer;
            if (State == ZombieState.Hurt)
            {
                // A blow does not wake a dazed zombie early; it goes for the attacker once the daze has worn off.
                pursuit.Begin(Zone);
                pursuitZone = Zone;
            }
            else
            {
                SetState(ZombieState.Chase);
            }
        }

        if (Health <= 0f)
        {
            Health = 0f;
            SetState(ZombieState.Dead);
            return true;
        }

        if (screaming)
        {
            screaming = false;
            screamed = true;
            world.AlertZombies(this, targetPeer, ZombieRules.CryRadius(Kind));
        }

        if (random.Float() > Stats.Resist)
        {
            stunTimer = Math.Max(State == ZombieState.Hurt ? stunTimer : 0f, 0.32f);
            SetState(ZombieState.Hurt);
        }

        return false;
    }

    /// <summary>Makes the zombie go for a player.</summary>
    public void AssignTarget(int peer)
        => targetPeer = peer;

    /// <summary>Calls the zombie to hunt a player, as a screamer's cry does.</summary>
    public void Alert(int peer)
    {
        Aggro = true;
        Leaving = false;
        leaveCommitted = false;
        leaveGoal = null;
        giveUpTimer = 0f;
        retreat = 0f;
        targetPeer = peer;
        path.Clear();
        if (State == ZombieState.Wander)
        {
            SetState(ZombieState.Chase);
        }
    }

    /// <summary>Hides or shows the zombie because it stands in a room the local player does not see; a zombie in a hiding place stays hidden either way.</summary>
    public void SetSightHidden(bool hidden)
    {
        sightHidden = hidden;
        Visible = !InHiding && !hidden;
    }

    /// <summary>Wakes a hidden or lying zombie.</summary>
    public void Wake()
    {
        if (State != ZombieState.Dormant)
        {
            return;
        }

        InHiding = false;
        Visible = !sightHidden;
        SetState(ZombieState.Rising);
        if (Kind == ZombieKind.Gnawer)
        {
            world.GnawerBurst(this);
        }
        else
        {
            world.PlaySound(SoundPicks.Voice(Kind), Position, Zone);
        }
    }

    /// <summary>Puts a zombie to rest in a place, either hidden in furniture or lying on the floor.</summary>
    public void MakeDormant(bool hidden)
    {
        InHiding = hidden;
        Visible = !hidden && !sightHidden;
        State = ZombieState.Dormant;
        sprite.Play(AnimClip.Die, true);
        sprite.Step(2f);
    }

    /// <summary>Sets the snapshot state on a puppet.</summary>
    public void ApplySnapshot(Vector2 position, int zone, ZombieState state, bool faceRight, float healthFraction)
    {
        if (Zone != zone)
        {
            Zone = zone;
            Position = position;
            world.OnActorZoneChanged(this, zone);
        }

        puppetTarget = position;
        bool first = !puppetReady;
        if (first)
        {
            Position = position;
            lastPosition = position;
            puppetReady = true;
        }

        sprite.Face(faceRight);
        Health = healthFraction * MaxHealth;
        ShowWounds();
        if (state != State)
        {
            NoteTransition(State, state);
            State = state;
            switch (state)
            {
                case ZombieState.Attack:
                    sprite.AttackDuration = Kind == ZombieKind.Pitcher ? 1f : 0.6f;
                    sprite.Play(AnimClip.Attack, true);
                    break;
                case ZombieState.Hurt:
                    sprite.Play(AnimClip.Hurt, true);
                    break;
                case ZombieState.Dead:
                    BeginDeath();
                    break;
                case ZombieState.Rising:
                    sprite.Play(AnimClip.Rise, true);
                    break;
                case ZombieState.Dormant:
                    sprite.Play(AnimClip.Die, true);
                    sprite.Step(2f);
                    break;
                default:
                    sprite.Play(AnimClip.Idle);
                    break;
            }
        }

        // A body that was already down when this machine first heard of it lies there; it does not fall again for a late joiner.
        if (first && state == ZombieState.Dead)
        {
            foundDead = true;
            sprite.Step(settleSeconds);
        }
    }

    private void UpdatePuppet(float dt)
    {
        if (!puppetReady)
        {
            return;
        }

        Position = Position.DistanceTo(puppetTarget) > 140 ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        if (State is ZombieState.Wander or ZombieState.Chase)
        {
            bool moved = Position.DistanceTo(lastPosition) > 0.15f;
            sprite.Play(moved ? MoveClip() : State == ZombieState.Wander ? IdleClip() : AnimClip.Idle);
        }

        lastPosition = Position;
    }

    /// <summary>Shows blood marks on the body as the health falls, from the id of the zombie so every peer sees the same ones.</summary>
    private void ShowWounds()
    {
        float left = MaxHealth > 0f ? Health / MaxHealth : 1f;
        float lost = shownHealth - left;
        shownHealth = left;
        sprite.SetWounds(left, Id);

        // A blow that does not stun still rocks the body; the slow burn of a fire does not.
        if (lost >= FlinchShare && State is not (ZombieState.Dead or ZombieState.Dormant))
        {
            lastLost = lost;
            Reel();
        }
    }

    private void Reel()
    {
        (float lean, Vector2 shift) = ZombieTellRules.HitReaction(Id, shownHealth, lastLost);
        sprite.Kick(lean, shift);
    }

    private void SetState(ZombieState state)
    {
        if (state == ZombieState.Chase && State is ZombieState.Wander or ZombieState.Dormant or ZombieState.Rising)
        {
            pursuit.Begin(Zone);
            pursuitZone = Zone;
        }

        NoteTransition(State, state);
        State = state;
        flashed &= state == ZombieState.Hurt;
        stateTime = 0;
        if (state != ZombieState.Attack)
        {
            spitting = false;
            pitching = false;
        }

        switch (state)
        {
            case ZombieState.Attack:
                sprite.AttackDuration = Kind == ZombieKind.Pitcher ? 1f : 0.6f;
                sprite.Play(AnimClip.Attack, true);
                break;
            case ZombieState.Hurt:
                sprite.Play(AnimClip.Hurt, true);
                break;
            case ZombieState.Dead:
                BeginDeath();
                break;
            case ZombieState.Rising:
                sprite.Play(AnimClip.Rise, true);
                break;
            case ZombieState.Chase:
            case ZombieState.Wander:
                sprite.Play(AnimClip.Idle);
                break;
        }
    }

    private void CheckAmbush()
    {
        foreach (PlayerActor player in world.PlayersInZone(Zone))
        {
            if (player.Dead)
            {
                continue;
            }

            float radius = ZombieRoster.WakeRadius(Kind, InHiding, player.FlashlightOn);
            if (Math.Abs(player.Position.X - Position.X) < radius && Math.Abs(player.Position.Y - Position.Y) < (Kind == ZombieKind.Stalker ? 40f : 26f))
            {
                targetPeer = player.PeerId;
                Wake();
                world.OnAmbush(this);
                return;
            }
        }
    }

    /// <summary>Returns whether this zombie is close enough to a hidden player to find them.</summary>
    private bool StumblesOn(PlayerActor player)
        => player.Zone == Zone && Math.Abs(player.Position.X - Position.X) < Shelters.FindDistance && Math.Abs(player.Position.Y - Position.Y) < 26f;

    private void AcquireTarget()
    {
        noticedPlayers.Clear();
        float best = float.MaxValue;
        int bestPeer = -1;
        bool edge = false;
        float edgeDelta = 0f;
        foreach (PlayerActor player in world.AllPlayers)
        {
            if (player.Dead)
            {
                continue;
            }

            if (player.IsHiding)
            {
                if (StumblesOn(player))
                {
                    world.RevealPlayer(player);
                }
                else if (!(SeeksHidden && MayHunt(player)))
                {
                    continue;
                }
            }

            float distance;
            if (player.Zone == Zone)
            {
                Vector2 delta = player.Position - Position;
                distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 5.5f));
                float noise = Math.Clamp(world.NoiseOf(player) / 70f, 0.55f, 2.8f);
                float range = Stats.Detect * noise * (world.City.Zones[Zone].IsOutdoors ? 1f : 0.8f) * world.Campaign.DetectMultiplier * world.EventDetect * world.Difficulty.DetectRange * ZombieRoster.DetectFactor(Kind, player.FlashlightOn);
                range *= world.StealthFactor(player) * ZombieBehaviorRules.WoundScent(player.Health, PlayerActor.MaxHealth) * ZombieBehaviorRules.KindNotice(Kind, world.IsNightNow);
                if (world.Floodlit(player, this))
                {
                    range *= 0.3f;
                }

                bool already = player.PeerId == targetPeer && State == ZombieState.Chase;
                if (already)
                {
                    range *= 1.7f;
                }
                else if (ZombieBehaviorRules.Smells(player.Health, PlayerActor.MaxHealth, distance, range))
                {
                    scentLeft = ZombieBehaviorRules.SniffSeconds;
                }

                if (player.PeerId == giveUpPeer && giveUpTimer > 0f)
                {
                    if (distance > Stats.Detect * (retreat > 0f ? 0.2f : 0.5f))
                    {
                        continue;
                    }
                }
                else if (!Aggro && distance > range)
                {
                    if (distance <= range * ZombieAlertRules.EdgeBand)
                    {
                        edge = true;
                        edgeDelta = delta.X;
                    }

                    continue;
                }
            }
            else if (Aggro && MayHunt(player) && !(player.PeerId == giveUpPeer && giveUpTimer > 0f))
            {
                int hops = world.City.Distance(Zone, player.Zone);
                if (hops < 0 || hops > 7)
                {
                    continue;
                }

                distance = 5000f + (hops * 2000f);
            }
            else
            {
                continue;
            }

            if (player.Zone == Zone)
            {
                NotePlayer(player, distance);
            }

            if (distance < best)
            {
                best = distance;
                bestPeer = player.PeerId;
            }
        }

        NoteAlert(bestPeer >= 0, edge, edgeDelta);
        if (bestPeer < 0 && Leaving && State == ZombieState.Chase)
        {
            targetPeer = -1;
            SetState(ZombieState.Wander);
        }

        if (bestPeer >= 0)
        {
            if (bestPeer != targetPeer || State == ZombieState.Wander)
            {
                if (State == ZombieState.Wander && random.Chance(0.5f))
                {
                    world.PlaySound(SoundPicks.Voice(Kind), Position, Zone);
                }

                world.OnZombieNotice(this);

                path.Clear();
                pathTimer = 0;
            }

            targetPeer = bestPeer;
            if (Elite)
            {
                Aggro = true;
            }

            if (State == ZombieState.Wander)
            {
                SetState(ZombieState.Chase);
                if (Kind is ZombieKind.Screamer or ZombieKind.Howler && !screamed)
                {
                    BeginScream();
                }
            }
        }
    }

    /// <summary>Opens the mouth and cries out; the cry itself lands in the middle of the animation.</summary>
    private void BeginScream()
    {
        screamed = true;
        screaming = true;
        howlLeft = ZombieRules.HowlInterval;
        pendingBash = -1;
        attackTimer = Stats.Cooldown;
        SetState(ZombieState.Attack);
        sprite.AttackDuration = 0.95f;
    }

    /// <summary>Rears back and spits; the acid lands where the target stands when the blow of the animation lands.</summary>
    private void BeginSpit(Vector2 goal)
    {
        Face(goal.X - Position.X);
        pendingBash = -1;
        attackTimer = ZombieRules.SpitInterval;
        SetState(ZombieState.Attack);
        spitting = true;
        sprite.AttackDuration = 0.9f;
    }

    /// <summary>Weighs whether the chase is still worth it; the world decides whether enough others keep going for this zombie to quit.</summary>
    private void ReconsiderPursuit()
    {
        float seconds = pursuitClock;
        pursuitClock = 0f;
        if (Elite)
        {
            return;
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (State != ZombieState.Chase || target == null || target.Dead)
        {
            return;
        }

        if (Zone != pursuitZone)
        {
            pursuitZone = Zone;
            pursuit.Enter(Zone);
        }

        if (SeeksHidden)
        {
            return;
        }

        bool sameZone = target.Zone == Zone;
        float distance = sameZone ? Position.DistanceTo(target.Position) : float.MaxValue;
        bool sight = sameZone && world.City.Zones[Zone].LineClear(Position, target.Position);
        bool close = sameZone && distance <= Stats.Detect * 0.6f;
        pursuit.Update(seconds, new PursuitSituation(close, sight, !sameZone || distance > Stats.Detect * 1.7f));
        if (pursuit.Exceeds(Stats.Tenacity, temper) && world.TryGiveUp(this))
        {
            giveUpPeer = targetPeer;
            giveUpTimer = 14f;
            targetPeer = -1;
            Aggro = false;
            path.Clear();
            SetState(ZombieState.Wander);
        }
    }

    /// <summary>Counts a swing at a barricade and, once the zombie has been at it too long, makes it give up: it stops hunting that player and, out in the street, walks away.</summary>
    private void TireOfBashing()
    {
        bashClock += Stats.Cooldown;
        sinceBash = 0f;
        if (Elite || ZombieRules.NeverTiresOfDoors(Kind))
        {
            return;
        }

        if (bashClock < bashPatience * temper * Stats.Tenacity || State == ZombieState.Dead)
        {
            return;
        }

        bashClock = 0f;
        giveUpPeer = targetPeer;
        giveUpTimer = 40f;
        targetPeer = -1;
        Aggro = false;
        pendingBash = -1;
        path.Clear();
        if (world.City.Zones[Zone].IsOutdoors && !world.City.Zones[Zone].IsRoof)
        {
            Leaving = true;
            LeaveDelay = random.Range(0.5f, 3f);
        }
        else
        {
            retreat = random.Range(20f, 30f);
            leaveSign = 0f;
        }

        SetState(ZombieState.Wander);
    }

    private void Chase(PlayerActor target, float dt)
    {
        if (target.Zone == Zone)
        {
            ChaseSameZone(target, dt);
            return;
        }

        GateInfo? gate = world.City.NextGate(Zone, target.Zone);
        if (gate == null)
        {
            Wander(dt);
            return;
        }

        if (!world.MayCross(this, gate))
        {
            GiveUpAtPlace();
            return;
        }

        ApproachGate(gate, dt);
    }

    private void ChaseSameZone(PlayerActor target, float dt)
    {
        Vector2 goal = target.Position;
        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        if (Kind == ZombieKind.Spitter && ZombieRules.MaySpit(attackTimer, dx, dy, Stats.Standoff, world.City.Zones[Zone].LineClear(Position, goal)))
        {
            BeginSpit(goal);
            return;
        }

        if (Kind == ZombieKind.Pitcher && ZombieRules.MaySpit(attackTimer, dx, dy, Stats.Standoff, world.City.Zones[Zone].LineClear(Position, goal)))
        {
            Face(goal.X - Position.X);
            BeginPitch();
            return;
        }

        if (Stats.Standoff > 0f && dx < Stats.Standoff - 25f && BackAway(goal, dt))
        {
            return;
        }

        if (dx <= Stats.Reach && dy <= 9f)
        {
            Face(goal.X - Position.X);
            if (attackTimer <= 0f)
            {
                pendingBash = -1;
                attackTimer = Stats.Cooldown;
                strikingQuarry = false;
                SetState(ZombieState.Attack);
                world.WindupSound(Kind, Zone, Position);
            }
            else
            {
                sprite.Play(AnimClip.Idle);
            }

            return;
        }

        int shut = world.ShutDoorBetween(Zone, Position, goal);
        if (shut >= 0)
        {
            BashDoorway(shut, goal, dt);
            return;
        }

        if (Stats.Standoff > 0f && dx <= Stats.Standoff + 35f)
        {
            Face(goal.X - Position.X);
            sprite.Play(AnimClip.Idle);
            return;
        }

        WalkTo(goal, dt, 1f);
    }

    /// <summary>Steps away from a target that has come too close, still facing it; returns false when something is in the way, so the zombie fights instead.</summary>
    private bool BackAway(Vector2 goal, float dt)
    {
        Vector2 before = Position;
        Face(goal.X - Position.X);
        Slide(new Vector2(Position.X >= goal.X ? 1f : -1f, 0f) * Speed * 0.9f * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            return false;
        }

        sprite.Play(AnimClip.Walk);
        return true;
    }

    private void BashDoorway(int doorId, Vector2 goal, float dt)
    {
        _ = dt;
        Face(goal.X - Position.X);
        if (attackTimer <= 0f)
        {
            pursuit.Bash(world.Door(doorId).Barricade);
            pendingBash = doorId;
            attackTimer = Stats.Cooldown * 0.85f;
            SetState(ZombieState.Attack);
        }
        else
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void ApproachGate(GateInfo gate, float dt)
    {
        ZoneInfo zone = world.City.Zones[Zone];
        Vector2 spot = zone.Standing(gate) + (gate.Side.Inward * 6f);
        if (Position.DistanceTo(spot) > 12f)
        {
            WalkTo(spot, dt, 1f);
            return;
        }

        bool passable = true;
        int bash = -1;
        if (gate.Kind == GateKind.ManorGate)
        {
            if (zone.Kind != ZoneKind.Yard && !world.Manor.GateBroken)
            {
                passable = false;
                bash = -2;
            }
        }
        else if (gate.HasDoor)
        {
            DoorState door = world.Door(gate.DoorId);
            if (!door.Passable)
            {
                passable = false;
                bash = gate.DoorId;
            }
        }

        if (passable)
        {
            world.ZombieCross(this, gate, random);
            return;
        }

        Face(gate.Side.IsHorizontalEdge ? 0f : -gate.Side.Inward.X);
        if (attackTimer <= 0f)
        {
            pursuit.Bash(gate.HasDoor ? world.Door(gate.DoorId).Barricade : 0);
            pendingBash = bash;
            attackTimer = Stats.Cooldown * 0.85f;
            SetState(ZombieState.Attack);
        }
        else
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void Wander(float dt)
    {
        if (FollowLure(dt))
        {
            return;
        }

        if (retreat > 0f)
        {
            retreat -= dt;
            WalkAway(dt);
            return;
        }

        if (Leaving)
        {
            LeaveDelay -= dt;
            if (LeaveDelay <= 0f)
            {
                WalkAway(dt);
                return;
            }
        }

        wanderTimer -= dt;
        if (wanderTimer <= 0f)
        {
            wanderTimer = random.Range(1.2f, 4f);
            wanderDirection = random.Chance(ZombieBehaviorRules.IdleChance(world.IsNightNow, world.City.Zones[Zone].IsOutdoors)) ? Vector2.Zero : new Vector2(random.Range(-1, 1), random.Range(-0.5f, 0.5f)).Normalized();
        }

        wanderDirection = world.CampfireDeflect(Zone, Position, wanderDirection);
        if (Tether is { } lair && wanderDirection != Vector2.Zero)
        {
            wanderDirection = LairPlan.Pull(Position, lair, wanderDirection);
        }

        wanderDirection = ZombieBehaviorRules.FireShy(Position, wanderDirection, world.FirePoints(Zone));

        if (wanderDirection == Vector2.Zero)
        {
            sprite.Play(IdleClip());
            return;
        }

        Vector2 before = Position;
        Slide(wanderDirection * Speed * 0.3f * ZombieBehaviorRules.WanderPace(world.IsNightNow, world.City.Zones[Zone].IsOutdoors) * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            wanderTimer = 0;
        }

        Face(wanderDirection.X);
        sprite.Play(AnimClip.Walk);
    }

    private void WalkAway(float dt)
    {
        if (leaveGoal is { } goal)
        {
            WalkTo(goal, dt, 0.4f);
            return;
        }

        if (leaveSign == 0f)
        {
            PlayerActor? nearest = world.PlayersInZone(Zone).Where(p => !p.Dead).OrderBy(p => p.Position.DistanceTo(Position)).FirstOrDefault();
            leaveSign = nearest == null ? (random.Chance(0.5f) ? 1f : -1f) : (Position.X >= nearest.Position.X ? 1f : -1f);
        }

        Vector2 before = Position;
        Slide(new Vector2(leaveSign, MathF.Sin(stateTime * 0.7f) * 0.15f) * Speed * 0.4f * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            leaveBlocked += dt;
            if (leaveBlocked > 1.5f && !leaveCommitted)
            {
                leaveBlocked = 0f;
                leaveSign = -leaveSign;
            }
        }
        else
        {
            leaveBlocked = 0f;
        }

        Face(leaveSign);
        sprite.Play(AnimClip.Walk);
    }

    // Looks along the way to a goal and, when it is blocked, picks the way round. Both cost much with a whole crowd, so each zombie looks only a few times a second and the looks of one tick are limited (CrowdBudget); in between it walks on the last answer.
    private Vector2 Aim(Vector2 goal, float dt)
    {
        ZoneInfo zone = world.City.Zones[Zone];
        wayAge += dt;
        bool otherZone = wayZone != Zone;
        if (CrowdRules.NeedsLook(otherZone, wayAge, wayEvery, wayGoal, goal))
        {
            if (world.CrowdLooks.Grant(wayWait))
            {
                Look(zone, goal);
            }
            else
            {
                wayWait += dt;
                if (otherZone)
                {
                    return goal;
                }
            }
        }

        if (wayClear)
        {
            return goal;
        }

        while (path.Count > 1 && Position.DistanceTo(path[0]) < 6f)
        {
            path.RemoveAt(0);
        }

        return path.Count > 0 ? path[0] : goal;
    }

    private void Look(ZoneInfo zone, Vector2 goal)
    {
        bool goalMoved = path.Count > 0 && path[^1].DistanceTo(goal) > CrowdRules.GoalMoved;
        if (wayZone != Zone)
        {
            path.Clear();
        }

        wayZone = Zone;
        wayGoal = goal;
        wayAge = 0f;
        wayWait = 0f;
        wayEvery = CrowdRules.NextLook(random.Float());
        using (StartupTrace.Begin("zombie line clear"))
        {
            wayClear = zone.BodyLineClear(Position, goal);
        }

        if (wayClear)
        {
            path.Clear();
            return;
        }

        if (pathTimer <= 0f || path.Count == 0 || goalMoved)
        {
            if (world.CrowdRoutes.Grant(routeWait))
            {
                using (StartupTrace.Begin("zombie find path"))
                {
                    path = world.City.Navigation(Zone).FindPath(Position, goal) ?? [new Vector2(Position.X, CityMap.LaneY), new Vector2(goal.X, CityMap.LaneY), goal];
                }

                pathTimer = random.Range(0.6f, 1.2f);
                routeWait = 0f;
            }
            else
            {
                // Asks again soon, on the way it has.
                wayEvery = CrowdRules.RouteRetry;
                routeWait += wayEvery;
            }
        }

        // Cuts the corner when the point after the next one is already in sight.
        using (StartupTrace.Begin("zombie smooth"))
        {
            while (path.Count > 1 && (Position.DistanceTo(path[0]) < 6f || zone.BodyLineClear(Position, path[1])))
            {
                path.RemoveAt(0);
            }
        }
    }

    private void WalkTo(Vector2 goal, float dt, float factor)
    {
        Vector2 aim = Aim(goal, dt);
        if (detourTime > 0f)
        {
            detourTime -= dt;
            aim = Position + (detour * 40f);
        }

        Vector2 direction = aim - Position;
        if (direction.LengthSquared() < 1f)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 step = direction * Speed * factor * dt;
        Vector2 before = Position;
        Slide(step);
        Face(direction.X);
        bool moved = Position.DistanceTo(before) > 0.01f;
        sprite.Play(moved ? MoveClip() : AnimClip.Idle);
        if (moved)
        {
            stuckTime = 0f;
        }
        else
        {
            stuckTime += dt;
            if (stuckTime > 0.45f && detourTime <= 0f)
            {
                stuckTime = 0f;
                detourTime = 0.7f;
                float sign = random.Chance(0.5f) ? 1f : -1f;
                detour = Math.Abs(direction.X) > Math.Abs(direction.Y) ? new Vector2(0, sign) : new Vector2(sign, 0);
            }
        }
    }

    // Pushes out of the others, in one step for the whole crowd around: a step per neighbour made a packed crowd the most costly thing in the game.
    private void Separate(float dt)
    {
        Vector2 sum = Vector2.Zero;
        foreach (ZombieActor other in world.ZombiesInZone(Zone))
        {
            if (other == this)
            {
                continue;
            }

            Vector2 delta = Position - other.Position;
            if (Math.Abs(delta.X) >= 15f || Math.Abs(delta.Y) >= 15f || !other.Targetable)
            {
                continue;
            }

            float distance = delta.Length();
            if (distance < 15f)
            {
                sum += distance < 0.01f ? new Vector2(random.Range(-1, 1), random.Range(-1, 1)) : delta / distance;
            }
        }

        if (sum != Vector2.Zero)
        {
            Slide(sum.LimitLength(CrowdRules.MostPush) * 38f * dt);
        }
    }

    private void Slide(Vector2 step)
    {
        if (Rooted)
        {
            return;
        }

        Vector2 target = Position + step;
        if (world.CanMove(Zone, Position, target, true))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0 && world.CanMove(Zone, Position, xOnly, true))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0 && world.CanMove(Zone, Position, yOnly, true))
        {
            Position = yOnly;
        }
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            sprite.Face(dx > 0);
        }
    }

    /// <summary>An idle zombie takes a swipe at something small that came too close, such as a wild dog; it has no player to hurt.</summary>
    public void Swat(float x)
    {
        if (State != ZombieState.Wander)
        {
            return;
        }

        Face(x - Position.X);
        pendingBash = -1;
        spitting = false;
        screaming = false;
        strikingQuarry = false;
        targetPeer = -1;
        SetState(ZombieState.Attack);
    }

    private void OnAttackHit()
    {
        if (IsPuppet || State != ZombieState.Attack)
        {
            return;
        }

        if (ReleaseBrick())
        {
            return;
        }

        float damage = Stats.Damage * damageFactor * random.Range(0.85f, 1.2f);
        if (spitting)
        {
            spitting = false;
            PlayerActor? victim = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
            if (victim != null && !victim.Dead && victim.Zone == Zone)
            {
                world.SpitAcid(this, victim.Position);
            }

            return;
        }

        if (screaming)
        {
            screaming = false;
            if (targetPeer >= 0)
            {
                world.AlertZombies(this, targetPeer, ZombieRules.CryRadius(Kind));
            }

            return;
        }

        if (pendingBash >= 0)
        {
            world.BashDoor(pendingBash, Zone, Stats.DoorDamage, Position);
            TireOfBashing();
            return;
        }

        if (pendingBash == -2)
        {
            world.BashGate(Zone, Stats.DoorDamage, Position);
            TireOfBashing();
            return;
        }

        if (strikingQuarry)
        {
            strikingQuarry = false;
            HitParty(damage);
            return;
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (target != null && !target.Dead && target.Zone == Zone && Math.Abs(target.Position.X - Position.X) < Stats.Reach + 12f && Math.Abs(target.Position.Y - Position.Y) < 16f)
        {
            world.HurtPlayer(target, damage, target.Position.X > Position.X ? 1f : -1f);
            world.MaybeBleed(target, Kind, random.Float());
            if (Kind is ZombieKind.Crawler or ZombieKind.Swimmer)
            {
                world.SlowPlayer(target, GrabSeconds);
            }
            else if (Kind is ZombieKind.Drowned or ZombieKind.Sludge)
            {
                world.PoisonPlayer(target, ZombieRules.PoisonPerSecond, ZombieRules.PoisonSeconds);
            }
        }
    }
}
