namespace Markwardt.ZombieSurvival;

/// <summary>A hostile survivor of the enemy group. On the host it thinks and fights; on other machines it only follows snapshots.</summary>
public sealed partial class HostileActor : Node2D
{
    /// <summary>The seconds before the end of a corpse's life in which it fades out.</summary>
    public static readonly float FadeSeconds = 6f;

    /// <summary>How far from its post a camp member chases a player.</summary>
    public static readonly float Leash = 380f;

    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SeededRandom random;

    private List<Vector2> path = [];

    private float pathTimer;

    private float thinkTimer;

    private float attackTimer;

    private float stunTimer;

    private float stuckTime;

    // Which of the plain swings the last blow was; the host counts and every snapshot carries it, so a late joiner swings alike.
    private int blow = -1;

    private float detourTime;

    private Vector2 detour;

    private float wanderTimer;

    private Vector2 wanderDirection;

    private Vector2 knock;

    private int targetPeer = -1;

    private int pendingBash = -1;

    private float fleeSign;

    private Vector2 lastPosition;

    private Vector2 puppetTarget;

    private bool puppetReady;

    public HostileActor(GameWorld world, int id, HostileKind kind, int variant, int zone, bool puppet, int group = 1)
    {
        this.world = world;
        Id = id;
        Kind = kind;
        Variant = variant;
        Zone = zone;
        IsPuppet = puppet;
        random = SeededRandom.From(id, 17);
        Gang = HostileGangs.Of(variant);
        Stats = HostileGangs.Scale(HostileStats.For(kind, group), Gang);
        Speed = Stats.Speed * random.Range(0.92f, 1.08f) * ZombieRoster.SpeedFactor(group);
        MaxHealth = Stats.Health;
        Health = MaxHealth;
        Weapon = HostileStats.WeaponItem(kind, variant);
        AddChild(sprite);
        sprite.ShowHostile(kind, variant, 22, zone >= 0 && zone < world.City.Zones.Count ? world.City.Zones[zone].District : null, HostileArt.WearTier(world.Status.FreedCamps));
        sprite.Hit += OnAttackHit;
        sprite.StoopsWhenHurt = true;
        sprite.Face(random.Chance(0.5f));
        sprite.PrepareSwings();
        lastPosition = Position;
    }

    public int Id { get; }

    /// <summary>Gets how many blood marks the figure shows.</summary>
    public int WoundStage => sprite.WoundStage;

    public HostileKind Kind { get; }

    public int Variant { get; }

    /// <summary>Gets the gang the hostile belongs to.</summary>
    public HostileGang Gang { get; }

    /// <summary>Gets or sets whether the hostile holds the ground around <see cref="Post"/> like a camp guard, as toll crews and wardens do.</summary>
    public bool HoldsPost { get; set; }

    private bool Guarding => HoldsPost || Band?.Kind == HostileBandKind.Camp;

    public int Zone { get; set; }

    public HostileStats Stats { get; }

    public float Speed { get; }

    public float MaxHealth { get; }

    public float Health { get; set; }

    public HostileState State { get; private set; } = HostileState.Idle;

    public bool IsPuppet { get; }

    /// <summary>Gets the item id of the weapon the figure carries.</summary>
    public string Weapon { get; }

    /// <summary>Gets or sets the band the hostile belongs to.</summary>
    public HostileBand? Band { get; set; }

    /// <summary>Gets or sets the stable camp id of a camp member, or minus one.</summary>
    public int CampId { get; set; } = -1;

    /// <summary>Gets or sets the place a camp member guards.</summary>
    public Vector2 Post { get; set; }

    /// <summary>Gets the peer the hostile is after, or minus one.</summary>
    public int TargetPeer => targetPeer;

    /// <summary>Gets how many seconds the body has lain there.</summary>
    public float DeadAge { get; private set; }

    /// <summary>Gets which of the three plain swings the last blow was.</summary>
    public int Blow => Math.Max(0, blow);

    /// <summary>Gets the swing the figure is striking with.</summary>
    public FigureSwing Swing => sprite.AskedSwing;

    public bool Alive => State != HostileState.Dead;

    public bool Fleeing => State == HostileState.Flee;

    public bool FacingRight => sprite.FacingRight;

    /// <summary>Gets whether the body has lain long enough to be removed.</summary>
    public bool CorpseExpired => State == HostileState.Dead && DeadAge > ZombieActor.CorpseLifetime;

    /// <summary>Gets how visible a corpse still is, from one down to zero in its last seconds.</summary>
    public float CorpseAlpha => State == HostileState.Dead ? Math.Clamp((ZombieActor.CorpseLifetime - DeadAge) / FadeSeconds, 0f, 1f) : 1f;

    /// <summary>Returns the body as a save keeps it (host only).</summary>
    public CorpseSave ToCorpse()
        => new() { Hostile = true, Id = Id, Kind = (int)Kind, Variant = Variant, Zone = Zone, X = Position.X, Y = Position.Y, Right = sprite.FacingRight, Age = DeadAge };

    /// <summary>Lays a hostile down as the body of a save: already fallen and as old as it was (host only).</summary>
    public void RestoreAsCorpse(CorpseSave save)
    {
        State = HostileState.Dead;
        Health = 0f;
        DeadAge = save.Age;
        sprite.Face(save.Right);
        sprite.Play(AnimClip.Die, true);
        sprite.Step(10f);
        lying.Update(sprite, world.City.Zones[Zone], Position, 0f, true, () => world.LyingSpots(Zone, this));
    }

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        sprite.SetWounds(Health / MaxHealth, Id);
        sprite.ShowAlight(dt, Alive && world.InBurningFuel(Zone, Position));
        ShowMood();
        ZIndex = world.ActorLayer(Zone, Position);
        if (IsPuppet)
        {
            UpdatePuppet(dt);
        }

        if (State == HostileState.Dead)
        {
            Modulate = new Color(1f, 1f, 1f, IsPuppet ? puppetAlpha : CorpseAlpha);
            lying.Update(sprite, world.City.Zones[Zone], Position, dt, others: () => world.LyingSpots(Zone, this));
        }
    }

    private float puppetAlpha = 1f;

    private readonly LyingBody lying = new();

    /// <summary>Gets the ground the body covers once it lies, or null while they stand.</summary>
    public Rect2? LyingSpot => State == HostileState.Dead ? lying.Spot : null;

    private FigureTell posed;

    private FigureTells? tells;

    /// <summary>Gets the tells that sit on this hostile, once it has had any.</summary>
    public FigureTells? Tells => tells;

    // Struck or dazed, they sway back and shake as the dead do; what the fall of a leader did to them shows on top.
    private void ShowMood()
    {
        FigureTell shown = ShownTells;
        if (shown != FigureTell.None && tells == null)
        {
            tells = new FigureTells(unchecked((Id * 19) + 5));
            AddChild(tells);
        }

        if (tells != null)
        {
            tells.Height = sprite.BodyHeight;
            tells.Facing = sprite.FacingRight ? 1f : -1f;
            tells.Set(shown);
        }

        FigureTell all = shown | (State == HostileState.Hurt ? FigureTell.Stunned : FigureTell.None);
        if (all != posed)
        {
            posed = all;
            sprite.SetPosture(FigureTellRules.Posture(all));
        }
    }

    private float Pace => Speed * HostileGangs.PaceFactor(Mood);

    /// <summary>Runs one tick of host side behavior.</summary>
    public void HostThink(float dt)
    {
        attackTimer = Math.Max(0f, attackTimer - dt);
        thinkTimer -= dt;
        pathTimer -= dt;
        if (Alive && world.FireEscape(Zone, Position) is { } way)
        {
            // Out of the fire comes before anything else, a swing or a flinch included.
            if (State is HostileState.Attack or HostileState.Hurt)
            {
                pendingBash = -1;
                SetState(HostileState.Chase);
            }

            Slide((way - Position).LimitLength(Math.Max(Speed, 100f) * dt));
            Face(way.X - Position.X);
            sprite.Play(AnimClip.Walk);
            return;
        }

        if (knock.LengthSquared() > 1f)
        {
            // A blow can throw them into a fire, which they would not walk into.
            Slide(knock * dt, true);
            knock *= Math.Max(0f, 1f - (dt * 7f));
        }

        switch (State)
        {
            case HostileState.Dead:
                DeadAge += dt;
                return;
            case HostileState.Hurt:
                stunTimer -= dt;
                if (stunTimer <= 0f)
                {
                    SetState(HostileState.Idle);
                }

                return;
            case HostileState.Attack:
                if (sprite.Finished)
                {
                    SetState(HostileState.Idle);
                }

                return;
        }

        if (State == HostileState.Flee || (Band?.Leaving ?? false))
        {
            RunAway(dt);
            return;
        }

        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.2f + (random.Float() * 0.1f);
            AcquireTarget();
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (target == null || target.Dead || target.IsHiding || target.Zone != Zone || (Guarding && target.Position.DistanceTo(Post) > Leash * 1.3f))
        {
            targetPeer = -1;
            target = null;
            if (State == HostileState.Chase)
            {
                SetState(HostileState.Idle);
            }
        }

        if (target != null)
        {
            if (State == HostileState.Idle)
            {
                SetState(HostileState.Chase);
            }

            ChaseSameZone(target, dt);
        }
        else
        {
            Routine(dt);
        }

        Separate(dt);
    }

    private bool flashed;

    /// <summary>Gets whether a flash is why they reel: they shield their eyes until they are over it.</summary>
    public bool Flashed => flashed && State == HostileState.Hurt;

    /// <summary>Sets what the host said about a flash in the eyes.</summary>
    public void SetFlashed(bool value)
        => flashed = value;

    /// <summary>Leaves the hostile reeling for some seconds, as a flashbang does when <paramref name="flash"/> is set; one already running away keeps running.</summary>
    public void Daze(float seconds, bool flash = false)
    {
        if (!Alive || State == HostileState.Flee || seconds <= 0f)
        {
            return;
        }

        stunTimer = Math.Max(State == HostileState.Hurt ? stunTimer : 0f, seconds);
        SetState(HostileState.Hurt);
        flashed |= flash;
    }

    /// <summary>Applies a hit; returns true if it killed the hostile.</summary>
    public bool TakeHit(float damage, Vector2 impulse, int attackerPeer)
    {
        if (!Alive)
        {
            return false;
        }

        Health -= damage;
        knock = impulse * (1f - Stats.Resist);
        pendingBash = -1;
        if (Health <= 0f)
        {
            Health = 0f;
            SetState(HostileState.Dead);
            return true;
        }

        if (State != HostileState.Flee)
        {
            targetPeer = attackerPeer;
            world.AlertBand(this, attackerPeer);
        }

        if (Kind != HostileKind.Leader && !Guarding && State != HostileState.Flee && HostileGangs.ShouldFlee(Gang, Health, MaxHealth) && random.Chance(0.75f))
        {
            targetPeer = -1;
            SetState(HostileState.Flee);
        }
        else if (State != HostileState.Flee && random.Float() > Stats.Resist)
        {
            stunTimer = Math.Max(State == HostileState.Hurt ? stunTimer : 0f, 0.28f);
            SetState(HostileState.Hurt);
        }

        return false;
    }

    /// <summary>Takes a bite of fire, which does not stagger them so they can get out; returns true if it killed the hostile.</summary>
    public bool Scorch(float damage)
    {
        if (!Alive)
        {
            return false;
        }

        Health -= damage;
        if (Health > 0f)
        {
            return false;
        }

        Health = 0f;
        SetState(HostileState.Dead);
        return true;
    }

    /// <summary>Makes the hostile break and run.</summary>
    public void LoseHeart()
    {
        if (!Alive || State == HostileState.Flee)
        {
            return;
        }

        targetPeer = -1;
        pendingBash = -1;
        SetState(HostileState.Flee);
    }

    /// <summary>Gets how the loss of a leader has left the hostile.</summary>
    public HostileMood Mood { get; private set; }

    /// <summary>Gets what shows on the figure for its mood.</summary>
    public FigureTell ShownTells => !Alive ? FigureTell.None : (Flashed ? FigureTell.Blinded : FigureTell.None) | Mood switch
    {
        HostileMood.Raging => FigureTell.Enraged,
        HostileMood.Faltering => FigureTell.Sweat | FigureTell.Doubt,
        _ => FigureTell.None,
    };

    /// <summary>Takes the loss of the leader of the band as the crew would (<see cref="HostileGangs.OnLeaderLost"/>); one already running keeps running. Returns what was done, or null for none (host only).</summary>
    public LeaderLoss? LoseLeader(int killer)
    {
        if (!Alive || Kind == HostileKind.Leader || State == HostileState.Flee)
        {
            return null;
        }

        LeaderLoss loss = HostileGangs.OnLeaderLost(Gang, Guarding);
        switch (loss)
        {
            case LeaderLoss.Flee:
                LoseHeart();
                break;
            case LeaderLoss.Falter:
                SetMood(HostileMood.Faltering);
                Daze(HostileGangs.ShakenSeconds);
                break;
            default:
                SetMood(HostileMood.Raging);
                AssignTarget(killer);
                break;
        }

        return loss;
    }

    /// <summary>Takes the mood the host sent on a machine that only follows snapshots.</summary>
    public void SetMood(HostileMood mood)
        => Mood = mood;

    /// <summary>Makes the hostile go for a player.</summary>
    public void AssignTarget(int peer)
    {
        if (State == HostileState.Flee || !Alive)
        {
            return;
        }

        targetPeer = peer;
        path.Clear();
    }

    /// <summary>Sets the snapshot state on a puppet.</summary>
    public void ApplySnapshot(Vector2 position, int zone, HostileState state, bool faceRight, float healthFraction, int hostBlow = 0)
    {
        blow = hostBlow;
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
        if (state == HostileState.Dead)
        {
            puppetAlpha = healthFraction;
            Health = 0f;
        }
        else
        {
            Health = healthFraction * MaxHealth;
        }

        if (state != State)
        {
            State = state;
            PlayFor(state);
        }

        // Someone already down when this machine first heard of them does not fall again.
        if (first && state == HostileState.Dead)
        {
            sprite.Step(10f);
        }
    }

    private void UpdatePuppet(float dt)
    {
        if (!puppetReady)
        {
            return;
        }

        Position = Position.DistanceTo(puppetTarget) > 140f ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        if (State is HostileState.Idle or HostileState.Chase or HostileState.Flee)
        {
            bool moved = Position.DistanceTo(lastPosition) > 0.15f;
            sprite.Play(moved ? AnimClip.Walk : AnimClip.Idle);
        }

        lastPosition = Position;
    }

    private void PlayFor(HostileState state)
    {
        switch (state)
        {
            case HostileState.Attack:
                sprite.AttackDuration = 0.55f;
                if (!IsPuppet)
                {
                    blow = (blow + 1) % 3;
                }

                sprite.Strike(Math.Max(0, blow));
                break;
            case HostileState.Hurt:
                sprite.Play(AnimClip.Hurt, true);
                break;
            case HostileState.Dead:
                sprite.Play(AnimClip.Die, true);
                break;
            default:
                sprite.Play(AnimClip.Idle);
                break;
        }
    }

    private void SetState(HostileState state)
    {
        if (state is HostileState.Hurt or HostileState.Dead)
        {
            pendingBash = -1;
        }

        State = state;
        flashed &= state == HostileState.Hurt;
        PlayFor(state);
    }

    private void AcquireTarget()
    {
        if (Band?.Leaving ?? false)
        {
            return;
        }

        float best = float.MaxValue;
        int bestPeer = -1;
        foreach (PlayerActor player in world.PlayersInZone(Zone))
        {
            if (player.Dead || player.IsHiding)
            {
                continue;
            }

            Vector2 delta = player.Position - Position;
            float distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 5.5f));
            float noise = Math.Clamp(world.NoiseOf(player) / 70f, 0.7f, 1.8f);
            float range = Stats.Detect * noise * (player.PeerId == targetPeer ? 1.5f : 1f);
            if (Band?.Kind == HostileBandKind.Caravan)
            {
                range = Math.Max(range, 700f);
            }

            if (Guarding && player.Position.DistanceTo(Post) > Leash)
            {
                continue;
            }

            if (distance <= range && distance < best)
            {
                best = distance;
                bestPeer = player.PeerId;
            }
        }

        if (bestPeer >= 0 && bestPeer != targetPeer)
        {
            targetPeer = bestPeer;
            path.Clear();
            pathTimer = 0f;
            world.AlertBand(this, bestPeer);
        }
    }

    private void Routine(float dt)
    {
        HostileBand? band = Band;
        if (band?.Kind == HostileBandKind.Scouts && band.Outpost >= 0)
        {
            ApproachOutpost(band, dt);
            return;
        }

        if (band?.Kind == HostileBandKind.Caravan)
        {
            PlayerActor? near = world.PlayersInZone(Zone).Where(p => !p.Dead && !p.IsHiding).OrderBy(p => p.Position.DistanceTo(Position)).FirstOrDefault();
            if (near != null)
            {
                WalkTo(near.Position, dt, 0.8f);
                return;
            }
        }

        if (Guarding && Position.DistanceTo(Post) > 28f)
        {
            WalkTo(Post, dt, 0.7f);
            return;
        }

        Wander(dt);
    }

    private void ApproachOutpost(HostileBand band, float dt)
    {
        if (CampaignState.IsRouteNode(band.Outpost))
        {
            Vector2 node = new(world.City.OutpostSpot(band.Outpost).X + (((Id % 3) - 1) * 14f), CityMap.LaneY);
            if (Position.DistanceTo(node) > 12f)
            {
                WalkTo(node, dt, 1f);
                return;
            }

            world.OnScoutAtDoor(this, band);
            sprite.Play(AnimClip.Idle);
            return;
        }

        BuildingInfo building = world.City.Buildings[band.Outpost];
        GateInfo gate = world.City.Gates[building.FrontGate];
        ZoneInfo zone = world.City.Zones[Zone];
        Vector2 spot = zone.Standing(gate) + (gate.Side.Inward * 6f) + new Vector2(((Id % 3) - 1) * 14f, 0f);
        if (Position.DistanceTo(spot) > 12f)
        {
            WalkTo(spot, dt, 1f);
            return;
        }

        world.OnScoutAtDoor(this, band);
        if (!gate.HasDoor || world.Door(gate.DoorId).Passable)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        Face(gate.Position - Position.X);
        if (attackTimer <= 0f)
        {
            pendingBash = gate.DoorId;
            attackTimer = Stats.Cooldown * 0.85f * HostileGangs.CooldownFactor(Mood);
            SetState(HostileState.Attack);
        }
        else
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void ChaseSameZone(PlayerActor target, float dt)
    {
        Vector2 goal = target.Position;
        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        if (dx <= Stats.Reach && dy <= 9f)
        {
            Face(goal.X - Position.X);
            if (attackTimer <= 0f)
            {
                pendingBash = -1;
                attackTimer = Stats.Cooldown * HostileGangs.CooldownFactor(Mood);
                SetState(HostileState.Attack);
            }
            else
            {
                sprite.Play(AnimClip.Idle);
            }

            return;
        }

        WalkTo(goal, dt, 1f);
    }

    private void RunAway(float dt)
    {
        if (fleeSign == 0f)
        {
            PlayerActor? nearest = world.PlayersInZone(Zone).Where(p => !p.Dead).OrderBy(p => p.Position.DistanceTo(Position)).FirstOrDefault();
            fleeSign = nearest == null ? (random.Chance(0.5f) ? 1f : -1f) : (Position.X >= nearest.Position.X ? 1f : -1f);
        }

        Vector2 before = Position;
        Slide(new Vector2(fleeSign, MathF.Sin(Position.X * 0.05f) * 0.12f) * Speed * 1.1f * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            fleeSign = -fleeSign;
        }

        Face(fleeSign);
        sprite.Play(AnimClip.Walk);
    }

    private void Wander(float dt)
    {
        wanderTimer -= dt;
        if (wanderTimer <= 0f)
        {
            wanderTimer = random.Range(1.5f, 4.5f);
            wanderDirection = random.Chance(0.6f) ? Vector2.Zero : new Vector2(random.Range(-1f, 1f), random.Range(-0.4f, 0.4f)).Normalized();
        }

        if (wanderDirection == Vector2.Zero)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        Vector2 before = Position;
        Slide(wanderDirection * Pace * 0.3f * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            wanderTimer = 0f;
        }

        Face(wanderDirection.X);
        sprite.Play(AnimClip.Walk);
    }

    private void WalkTo(Vector2 goal, float dt, float factor)
    {
        Vector2 aim = goal;
        ZoneInfo zone = world.City.Zones[Zone];
        if (zone.BodyLineClear(Position, goal))
        {
            path.Clear();
        }
        else
        {
            bool goalMoved = path.Count > 0 && path[^1].DistanceTo(goal) > 24f;
            if (pathTimer <= 0f || path.Count == 0 || goalMoved)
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
            sprite.Play(AnimClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * Pace * factor * dt);
        Face(direction.X);
        bool moved = Position.DistanceTo(before) > 0.01f;
        sprite.Play(moved ? AnimClip.Walk : AnimClip.Idle);
        if (moved)
        {
            stuckTime = 0f;
            return;
        }

        stuckTime += dt;
        if (stuckTime > 0.45f && detourTime <= 0f)
        {
            stuckTime = 0f;
            detourTime = 0.7f;
            float sign = random.Chance(0.5f) ? 1f : -1f;
            detour = Math.Abs(direction.X) > Math.Abs(direction.Y) ? new Vector2(0f, sign) : new Vector2(sign, 0f);
        }
    }

    private void Separate(float dt)
    {
        foreach (HostileActor other in world.HostilesInZone(Zone))
        {
            if (other == this || !other.Alive)
            {
                continue;
            }

            Vector2 delta = Position - other.Position;
            float distance = delta.Length();
            if (distance < 14f)
            {
                Vector2 push = distance < 0.01f ? new Vector2(random.Range(-1f, 1f), random.Range(-1f, 1f)) : delta / distance;
                Slide(push * 38f * dt);
            }
        }
    }

    private void Slide(Vector2 step, bool thrown = false)
    {
        bool CanGo(Vector2 to)
            => thrown ? world.CanMove(Zone, Position, to, true) : world.CanWalkLiving(Zone, Position, to, true);

        Vector2 target = Position + step;
        if (CanGo(target))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0f && CanGo(xOnly))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0f && CanGo(yOnly))
        {
            Position = yOnly;
        }
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            sprite.Face(dx > 0f);
        }
    }

    private void OnAttackHit()
    {
        if (IsPuppet || State != HostileState.Attack)
        {
            return;
        }

        if (pendingBash >= 0)
        {
            int door = pendingBash;
            pendingBash = -1;
            world.BashDoor(door, Zone, Stats.DoorDamage, Position);
            return;
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (target != null && !target.Dead && !target.IsHiding && target.Zone == Zone && Math.Abs(target.Position.X - Position.X) < Stats.Reach + 12f && Math.Abs(target.Position.Y - Position.Y) < 16f)
        {
            world.HurtPlayer(target, Stats.Damage * random.Range(0.85f, 1.2f), target.Position.X > Position.X ? 1f : -1f);
            world.EmitSound("hostilehit", Zone, target.Position);
        }
    }
}
