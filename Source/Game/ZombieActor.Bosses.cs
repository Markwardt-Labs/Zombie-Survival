namespace Markwardt.ZombieSurvival;

/// <summary>The behaviours that make a zombie read as what it is: the wind-up of a heavy blow, a thrown brick, a rung bell, rustling plastic, a buried gnawer, flames, how it goes down and what it does when nothing hunts it.</summary>
public sealed partial class ZombieActor
{
    private bool pitching;

    private float ringTimer = 1.2f;

    private float sinceRing = 99f;

    private float rustleTimer;

    private float scrapeTimer;

    private float burnLeft;

    private float burnTimer;

    private bool charred;

    private int syncedActs;

    private bool foundDead;

    private float lainBefore;

    private Vector2 rustleLast;

    private RubbleMound? mound;

    /// <summary>Gets or sets the lair the zombie guards (host only): it wanders no further than <see cref="LairPlan.Leash"/> from it until it hunts someone.</summary>
    public Vector2? Tether { get; set; }

    private NestDressing? nest;

    private ZombieIdle idle;

    private double idleScan;

    private IdleContext idleContext;

    private float idleFaceX;

    /// <summary>Gets the act byte the host sends with the snapshot: flames on the body, a bell ringing, a charred body.</summary>
    public byte ActBits => ZombieTellRules.ActBits(burnLeft > 0f && Alive, ZombieTellRules.BellRinging(sinceRing) && Alive, charred, Alive ? 0 : CorpseRules.AgeStep(DeadAge));

    /// <summary>Takes the act byte the host sent on a machine that only follows snapshots.</summary>
    public void ApplyActBits(byte bits)
    {
        syncedActs = bits;
        if (Remains == null)
        {
            // A body first seen after it has lain a while is as old here as on the host.
            lainBefore = Math.Max(lainBefore, foundDead ? CorpseRules.AgeOfStep(ZombieTellRules.CorpseAgeOf(bits)) : 0f);
        }
    }

    /// <summary>Gets the stage of the blow this zombie is making, read off how far through its attack clip it is.</summary>
    public AttackStage BlowStage => State == ZombieState.Attack && sprite.Clip == AnimClip.Attack ? ZombieTellRules.Stage(Kind, sprite.AttackProgress) : AttackStage.None;

    /// <summary>Gets the idle this zombie is in now.</summary>
    public ZombieIdle IdleNow => idle;

    /// <summary>Gets whether this zombie is on fire.</summary>
    public bool Burning => ((IsPuppet ? syncedActs : ActBits) & 1) != 0;

    private bool Ringing => ((IsPuppet ? syncedActs : ActBits) & 2) != 0;

    private bool CharredBody => ((IsPuppet ? syncedActs : ActBits) & 4) != 0;

    // Host side upkeep of the special kinds, run every tick whatever the zombie is doing.
    private void TickBosses(float dt)
    {
        sinceRing += dt;
        if (Burning || burnLeft > 0f)
        {
            burnLeft = Math.Max(0f, burnLeft - dt);
        }

        burnTimer -= dt;
        if (burnTimer <= 0f && Alive)
        {
            burnTimer = 0.25f;
            if (world.OnFire(Zone, Position))
            {
                burnLeft = ZombieTellRules.BurnSeconds;
            }
        }

        switch (Kind)
        {
            case ZombieKind.Bellringer when State is ZombieState.Chase or ZombieState.Attack && targetPeer >= 0:
                ringTimer -= dt;
                if (ringTimer <= 0f)
                {
                    ringTimer = ZombieTellRules.RingEvery * random.Range(0.85f, 1.2f);
                    sinceRing = 0f;
                    world.RingBell(this);
                }

                break;
            case ZombieKind.Shroud when State is ZombieState.Chase or ZombieState.Wander:
                bool walking = Position.DistanceTo(rustleLast) > 0.05f;
                rustleLast = Position;
                rustleTimer -= dt;
                if (walking && rustleTimer <= 0f)
                {
                    rustleTimer = ZombieTellRules.RustleEvery * random.Range(0.8f, 1.25f);
                    world.Rustle(this);
                }

                break;
            case ZombieKind.Welder or ZombieKind.Orderly when State is ZombieState.Chase or ZombieState.Wander or ZombieState.Attack:
                rustleTimer -= dt;
                if (rustleTimer <= 0f)
                {
                    rustleTimer = ZombieTellRules.WalkNoiseEvery(Kind) * random.Range(0.85f, 1.2f);
                    world.WalkNoise(this, ZombieTellRules.WalkNoiseSound(Kind) ?? "torchhiss", 300f);
                }

                break;
            case ZombieKind.Gnawer when State == ZombieState.Dormant:
                scrapeTimer -= dt;
                if (scrapeTimer <= 0f)
                {
                    scrapeTimer = ZombieTellRules.ScrapeEvery * random.Range(0.8f, 1.3f);
                    world.Scrape(this);
                }

                break;
        }
    }

    /// <summary>Begins the pitch of a brick: the arm goes back and the brick leaves the hand when the blow lands.</summary>
    private void BeginPitch()
    {
        pendingBash = -1;
        attackTimer = Stats.Cooldown;
        SetState(ZombieState.Attack);
        pitching = true;
        sprite.AttackDuration = 1f;
    }

    // The blow of the animation lands: a pitcher lets go of the brick toward where its target stands now.
    private bool ReleaseBrick()
    {
        if (!pitching)
        {
            return false;
        }

        pitching = false;
        PlayerActor? victim = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (victim != null && !victim.Dead && victim.Zone == Zone)
        {
            world.HostThrowBrick(this, victim.Position, Stats.Damage * damageFactor);
        }

        return true;
    }

    // The tells that sit on the figure beyond the ones the host sends: the wound up arm and the bell.
    private FigureTell BossTells()
    {
        FigureTell shown = FigureTell.None;
        if (BlowStage == AttackStage.Windup)
        {
            shown |= FigureTell.Winding;
        }

        if (Ringing)
        {
            shown |= FigureTell.Tolling;
        }

        if (Burning && Alive)
        {
            shown |= FigureTell.Burning;
        }

        return shown;
    }

    // The posture of the figure on top of its tells: the gathered pose of a blow, the rock of an idle, the sag of a dying body, the pace of its own gait and how well it shows in the dark.
    private FigurePosture ActingPosture(FigurePosture posture)
    {
        float rate = posture.Rate * ZombieTellRules.GaitRate(Id);
        Color tint = posture.Tint;
        float visibility = ZombieTellRules.Visibility(Kind, world.IsNightNow);
        if (visibility < 1f)
        {
            tint = new Color(tint.R * visibility, tint.G * visibility, tint.B * visibility, tint.A * (0.55f + (0.45f * visibility)));
        }

        if (Burning && Alive)
        {
            tint = new Color(tint.R * 1.05f, tint.G * 0.82f, tint.B * 0.7f, tint.A);
        }

        if (State == ZombieState.Dead)
        {
            if (CharredBody)
            {
                tint = new Color(tint.R * 0.36f, tint.G * 0.33f, tint.B * 0.32f, tint.A);
            }

            if (sprite.Waiting)
            {
                FigurePosture pose = ZombieTellRules.DeathPose(ZombieTellRules.Fitting(ZombieTellRules.DeathOf(Id, Kind), Fall));
                return pose with { Rate = rate, Tint = tint };
            }

            return posture with { Rate = rate, Tint = tint };
        }

        AttackStage stage = BlowStage;
        if (stage != AttackStage.None)
        {
            FigurePosture blow = ZombieTellRules.Posture(Kind, stage);
            return new FigurePosture(posture.Squash * blow.Squash, blow.Lean, Math.Max(posture.Shake, blow.Shake), rate, tint);
        }

        if (State == ZombieState.Wander && sprite.Clip is AnimClip.Idle or AnimClip.Search or AnimClip.Attack && posture.Lean == 0f)
        {
            double seconds = NpcIdleRules.ClockSeconds(world.BaseHour);
            return posture with { Lean = ZombieTellRules.IdleLean(idle, Id, seconds), Rate = rate, Tint = tint };
        }

        return posture with { Rate = rate, Tint = tint };
    }

    // A zombie that runs down its quarry uses the sprint stride when it is faster than a walking player; everything else walks.
    private AnimClip MoveClip()
        => State == ZombieState.Chase && ZombieTellRules.Sprints(Kind) ? AnimClip.Run : AnimClip.Walk;

    // Picks the clip of a zombie that stands still while nothing hunts it, so the dead do different things: sway, face a wall, paw at it, kneel over a body or stand round a fire.
    private AnimClip IdleClip()
    {
        double seconds = NpcIdleRules.ClockSeconds(world.BaseHour);
        double now = Time.GetTicksMsec() / 1000.0;
        if (now >= idleScan)
        {
            idleScan = now + 1.0 + ((Id % 7) * 0.1);
            ScanIdleContext();
        }

        idle = ForcedIdle ?? ZombieTellRules.PickIdle(Id, seconds, idleContext);
        switch (idle)
        {
            case ZombieIdle.Kneel:
                Face(idleFaceX - Position.X);
                return AnimClip.Search;
            case ZombieIdle.Scratch:
                Face(idleFaceX - Position.X);
                if (ZombieTellRules.PawsNow(Id, seconds))
                {
                    sprite.AttackDuration = 1.7f;
                    return AnimClip.Attack;
                }

                return AnimClip.Idle;
            case ZombieIdle.FaceWall or ZombieIdle.Huddle:
                Face(idleFaceX - Position.X);
                return AnimClip.Idle;
            default:
                return AnimClip.Idle;
        }
    }

    private void ScanIdleContext()
    {
        ZoneInfo zone = world.City.Zones[Zone];
        bool corpse = false;
        float faceX = Position.X + (random.Chance(0.5f) ? 20f : -20f);
        foreach (ZombieActor other in world.ZombiesInZone(Zone))
        {
            if (other != this && other.State == ZombieState.Dead && Math.Abs(other.Position.X - Position.X) < 44f && Math.Abs(other.Position.Y - Position.Y) < 14f)
            {
                corpse = true;
                faceX = other.Position.X;
                break;
            }
        }

        bool fire = false;
        if (ZombieBehaviorRules.HuddleAt(Position, world.HuddlePoints(Zone)) is { } point)
        {
            fire = true;
            if (!corpse)
            {
                faceX = point.X;
            }
        }

        if (!zone.IsOutdoors && !corpse && !fire)
        {
            faceX = Position.X < zone.Width / 2f ? 0f : zone.Width;
        }

        idleContext = new IdleContext(corpse, fire, !zone.IsOutdoors);
        idleFaceX = faceX;
    }

    // The way down: a big zombie sags to its knees before it collapses, some are thrown back by the last blow, the rest pitch forward. A body that burned lies charred.
    private void BeginDeath()
    {
        if (State == ZombieState.Dead && !IsPuppet)
        {
            charred = burnLeft > 0f;
        }

        PlayDeath();
    }

    /// <summary>Returns the body as a save keeps it (host only).</summary>
    public CorpseSave ToCorpse()
        => new() { Id = Id, Kind = (int)Kind, Variant = Variant, Zone = Zone, X = Position.X, Y = Position.Y, Right = sprite.FacingRight, Charred = charred, Age = DeadAge };

    /// <summary>Lays a zombie down as the body of a save: already fallen, as old as it was, without the cry and the fall (host only).</summary>
    public void RestoreAsCorpse(CorpseSave save)
    {
        State = ZombieState.Dead;
        Health = 0f;
        DeadAge = save.Age;
        lainBefore = save.Age;
        charred = save.Charred;
        sprite.Face(save.Right);
        ShowWounds();
        PlayDeath();
        sprite.Step(settleSeconds);
        lying.Update(sprite, world.City.Zones[Zone], Position, 0f, true, () => world.LyingSpots(Zone, this));
    }

    private void PlayDeath()
    {
        DeathStyle style = ZombieTellRules.Fitting(ZombieTellRules.DeathOf(Id, Kind), Fall);
        float delay = ZombieTellRules.DeathDelay(style);
        if (delay > 0f)
        {
            sprite.PlayAfter(AnimClip.Die, delay);
        }
        else
        {
            sprite.Play(AnimClip.Die, true);
        }
    }

    /// <summary>Gets how this zombie lands, which its sheet is painted with.</summary>
    public ZombieFall Fall => ZombieTraits.Applies(Kind) ? ZombieTraits.FallOf(Kind, Variant, ZombieOutfits.StyleOf(Id, Kind)) : ZombieFall.Pitch;

    /// <summary>Gets what lies round this body, once it is dead and near enough to be shown.</summary>
    public CorpseDressing? Remains { get; private set; }

    // The pool, the dropped thing and the flies of a body. They are made on this machine from the zombie's id, so every peer shows the same.
    private void UpdateRemains(float dt)
    {
        if (State != ZombieState.Dead || sprite.Waiting)
        {
            return;
        }

        if (Remains == null)
        {
            ZoneInfo zone = world.City.Zones[Zone];
            if (Kind == ZombieKind.Swarmer || ZombieRoster.WaterSpeed(ZombieKind.Drowned, zone.Kind, zone.Access) > 1f)
            {
                return;
            }

            Remains = new CorpseDressing(Id, Kind, ZombieOutfits.OutfitOf(Variant), Fall, sprite.FacingRight, CharredBody);
            AddChild(Remains);
            MoveChild(Remains, 0);
            Remains.Advance(lainBefore);
        }

        // The pool and what fell go along with the body as it is moved off a wall.
        lying.Update(sprite, world.City.Zones[Zone], Position, dt, lainBefore > 0f, () => world.LyingSpots(Zone, this));
        Remains.Position = lying.Shown;
        Remains.Advance(dt);
    }

    private readonly LyingBody lying = new();

    /// <summary>Gets the ground the body covers once it lies, or null while it stands.</summary>
    public Rect2? LyingSpot => State == ZombieState.Dead ? lying.Spot : null;

    // The buried gnawer shows as a heap of rubble with a claw in it until it bursts out; the nest of a hive mother lies under her.
    private void UpdateSetPieces()
    {
        bool buried = Kind == ZombieKind.Gnawer && State == ZombieState.Dormant && Visible;
        if (buried && (mound == null || !IsInstanceValid(mound)))
        {
            mound = new RubbleMound(Id);
            AddChild(mound);
            sprite.Visible = false;
        }
        else if (!buried && mound != null)
        {
            if (IsInstanceValid(mound))
            {
                mound.QueueFree();
            }

            mound = null;
            sprite.Visible = true;
        }

        // The nest stays under her body, also for a machine that first sees her dead.
        if (Kind == ZombieKind.HiveMother && nest == null)
        {
            nest = new NestDressing(Id);
            AddChild(nest);
            MoveChild(nest, 0);
        }
    }
}
