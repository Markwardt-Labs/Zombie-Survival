namespace Markwardt.ZombieSurvival;

/// <summary>A zombie. On the host it thinks and fights; on other machines it only follows snapshots.</summary>
public partial class ZombieActor : Node2D
{
    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SeededRandom random;

    private List<Vector2> path = [];

    private float pathTimer;

    private float thinkTimer;

    private float stateTime;

    private float attackTimer;

    private float stunTimer;

    private float wanderTimer;

    private Vector2 wanderDirection;

    private Vector2 knock;

    private int targetPeer = -1;

    private int pendingBash = -1;

    private Vector2 lastPosition;

    private Vector2 puppetTarget;

    private bool puppetReady;

    public ZombieActor(GameWorld world, int id, ZombieKind kind, int variant, int zone, bool puppet)
    {
        this.world = world;
        Id = id;
        Kind = kind;
        Variant = variant;
        Zone = zone;
        IsPuppet = puppet;
        random = SeededRandom.From(id, 9);
        Stats = ZombieStats.For(kind);
        float scale = kind == ZombieKind.Brute ? 1f : random.Range(0.85f, 1.18f);
        Speed = Stats.Speed * scale;
        MaxHealth = Stats.Health;
        Health = MaxHealth;
        AddChild(sprite);
        sprite.SetFrames(ArtLibrary.Zombie(kind, variant), kind == ZombieKind.Brute ? 30 : 22);
        sprite.Hit += OnAttackHit;
        sprite.Face(random.Chance(0.5f));
        wanderDirection = Vector2.Zero;
        lastPosition = Position;
    }

    public int Id { get; }

    public ZombieKind Kind { get; }

    public int Variant { get; }

    public int Zone { get; set; }

    public ZombieStats Stats { get; }

    public float Speed { get; }

    public float MaxHealth { get; }

    public float Health { get; set; }

    public ZombieState State { get; set; } = ZombieState.Wander;

    public bool Aggro { get; set; }

    public bool Horde { get; set; }

    public bool IsPuppet { get; }

    public bool InHiding { get; set; }

    public int HomeBuilding { get; set; } = -1;

    public int HidingProp { get; set; } = -1;

    public float DeadAge { get; private set; }

    public bool FacingRight => sprite.FacingRight;

    public bool Alive => State != ZombieState.Dead;

    public bool Targetable => State is not ZombieState.Dead and not ZombieState.Dormant;

    /// <summary>Gets the snapshot code of the current animation.</summary>
    public AnimClip Clip => sprite.Clip;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        if (IsPuppet)
        {
            UpdatePuppet(dt);
        }
    }

    /// <summary>Runs one tick of host side behavior.</summary>
    public void HostThink(float dt)
    {
        stateTime += dt;
        attackTimer = Math.Max(0, attackTimer - dt);
        thinkTimer -= dt;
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
                    SetState(ZombieState.Chase);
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
            AcquireTarget();
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (target == null || target.Dead)
        {
            if (State == ZombieState.Chase)
            {
                SetState(ZombieState.Wander);
            }

            targetPeer = -1;
        }

        if (State == ZombieState.Chase && target != null)
        {
            Chase(target, dt);
        }
        else
        {
            Wander(dt);
        }

        Separate(dt);
    }

    /// <summary>Applies a hit; returns true if it killed the zombie.</summary>
    public bool TakeHit(float damage, Vector2 impulse, int attackerPeer)
    {
        if (!Alive || State == ZombieState.Dormant)
        {
            return false;
        }

        Health -= damage;
        knock = impulse * (1f - Stats.Resist);
        if (targetPeer < 0 || State == ZombieState.Wander)
        {
            targetPeer = attackerPeer;
            SetState(ZombieState.Chase);
        }

        if (Health <= 0f)
        {
            Health = 0f;
            SetState(ZombieState.Dead);
            return true;
        }

        if (random.Float() > Stats.Resist)
        {
            stunTimer = 0.32f;
            SetState(ZombieState.Hurt);
        }

        return false;
    }

    /// <summary>Makes the zombie go for a player.</summary>
    public void AssignTarget(int peer)
        => targetPeer = peer;

    /// <summary>Wakes a hidden or lying zombie.</summary>
    public void Wake()
    {
        if (State != ZombieState.Dormant)
        {
            return;
        }

        InHiding = false;
        Visible = true;
        SetState(ZombieState.Rising);
        world.PlaySound("groan", Position, Zone);
    }

    /// <summary>Puts a zombie to rest in a place, either hidden in furniture or lying on the floor.</summary>
    public void MakeDormant(bool hidden)
    {
        InHiding = hidden;
        Visible = !hidden;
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
        if (!puppetReady)
        {
            Position = position;
            lastPosition = position;
            puppetReady = true;
        }

        sprite.Face(faceRight);
        Health = healthFraction * MaxHealth;
        if (state != State)
        {
            State = state;
            switch (state)
            {
                case ZombieState.Attack:
                    sprite.AttackDuration = 0.6f;
                    sprite.Play(AnimClip.Attack, true);
                    break;
                case ZombieState.Hurt:
                    sprite.Play(AnimClip.Hurt, true);
                    break;
                case ZombieState.Dead:
                    sprite.Play(AnimClip.Die, true);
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
            sprite.Play(moved ? AnimClip.Walk : AnimClip.Idle);
        }

        lastPosition = Position;
    }

    private void SetState(ZombieState state)
    {
        State = state;
        stateTime = 0;
        switch (state)
        {
            case ZombieState.Attack:
                sprite.AttackDuration = 0.6f;
                sprite.Play(AnimClip.Attack, true);
                break;
            case ZombieState.Hurt:
                sprite.Play(AnimClip.Hurt, true);
                break;
            case ZombieState.Dead:
                sprite.Play(AnimClip.Die, true);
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

            float radius = InHiding ? 40f : 48f;
            if (Math.Abs(player.Position.X - Position.X) < radius && Math.Abs(player.Position.Y - Position.Y) < 26f)
            {
                targetPeer = player.PeerId;
                Wake();
                world.OnAmbush(this, player);
                return;
            }
        }
    }

    private void AcquireTarget()
    {
        float best = float.MaxValue;
        int bestPeer = -1;
        foreach (PlayerActor player in world.AllPlayers)
        {
            if (player.Dead)
            {
                continue;
            }

            float distance;
            if (player.Zone == Zone)
            {
                Vector2 delta = player.Position - Position;
                distance = MathF.Sqrt((delta.X * delta.X) + (delta.Y * delta.Y * 5.5f));
                float noise = Math.Clamp(world.NoiseOf(player) / 70f, 0.55f, 2.8f);
                float range = Stats.Detect * noise * (Zone == 0 ? 1f : 0.8f);
                if (world.Floodlit(player, this))
                {
                    range *= 0.3f;
                }

                bool already = player.PeerId == targetPeer && State == ZombieState.Chase;
                if (already)
                {
                    range *= 1.7f;
                }

                if (!Aggro && distance > range)
                {
                    continue;
                }
            }
            else if (Aggro && Zone == 0)
            {
                distance = Position.DistanceTo(player.Position) + 5000f;
            }
            else
            {
                continue;
            }

            if (distance < best)
            {
                best = distance;
                bestPeer = player.PeerId;
            }
        }

        if (bestPeer >= 0)
        {
            if (bestPeer != targetPeer || State == ZombieState.Wander)
            {
                if (State == ZombieState.Wander && random.Chance(0.5f))
                {
                    world.PlaySound("groan", Position, Zone);
                }

                path.Clear();
                pathTimer = 0;
            }

            targetPeer = bestPeer;
            if (State == ZombieState.Wander)
            {
                SetState(ZombieState.Chase);
            }
        }
    }

    private void Chase(PlayerActor target, float dt)
    {
        if (target.Zone == Zone)
        {
            ChaseSameZone(target, dt);
            return;
        }

        if (Zone == 0)
        {
            ApproachDoor(target, dt);
            return;
        }

        LeaveBuilding(target, dt);
    }

    private void ChaseSameZone(PlayerActor target, float dt)
    {
        Vector2 goal = target.Position;
        if (Zone == 0 && world.Manor.Reached && !world.Manor.GateBroken && world.InYard(goal) && !world.InYard(Position))
        {
            ApproachGate(dt);
            return;
        }

        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        if (dx <= Stats.Reach && dy <= 9f)
        {
            Face(goal.X - Position.X);
            if (attackTimer <= 0f)
            {
                pendingBash = -1;
                attackTimer = Stats.Cooldown;
                SetState(ZombieState.Attack);
            }
            else
            {
                sprite.Play(AnimClip.Idle);
            }

            return;
        }

        WalkTo(goal, dt, 1f);
    }

    private void ApproachDoor(PlayerActor target, float dt)
    {
        BuildingInfo building = world.City.Buildings[target.Zone - 1];
        world.EnsureFacade(building);
        Vector2 door = building.DoorPosition + new Vector2(0, 10);
        if (Position.DistanceTo(door) > 14f)
        {
            WalkTo(door, dt, 1f);
            return;
        }

        DoorState state = world.Door(building.Id);
        Face(door.X - Position.X);
        if (state.Broken)
        {
            InteriorLayout interior = world.Interior(building);
            world.ZombieEnter(this, building.Zone, interior.DoorSpawn + new Vector2(random.Range(-10, 10), random.Range(0, 12)));
            return;
        }

        if (attackTimer <= 0f)
        {
            pendingBash = building.Id;
            attackTimer = Stats.Cooldown * 0.85f;
            SetState(ZombieState.Attack);
        }
        else
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void ApproachGate(float dt)
    {
        ManorGrounds manor = world.City.Manor;
        Vector2 spot = new(manor.GateX + random.Range(-30, 30), manor.FenceY + 16);
        if (MathF.Abs(Position.X - manor.GateX) > 44f || Position.Y > manor.FenceY + 26f)
        {
            WalkTo(new Vector2(manor.GateX + ((Position.X - manor.GateX) * 0.3f), manor.FenceY + 16), dt, 1f);
            return;
        }

        _ = spot;
        Face(manor.GateX - Position.X);
        if (attackTimer <= 0f)
        {
            pendingBash = -2;
            attackTimer = Stats.Cooldown * 0.85f;
            SetState(ZombieState.Attack);
        }
        else
        {
            sprite.Play(AnimClip.Idle);
        }
    }

    private void LeaveBuilding(PlayerActor target, float dt)
    {
        if (target.Zone != 0)
        {
            Wander(dt);
            return;
        }

        BuildingInfo building = world.City.Buildings[Zone - 1];
        InteriorLayout interior = world.Interior(building);
        Vector2 door = interior.DoorSpawn;
        if (Position.DistanceTo(door) > 12f)
        {
            WalkTo(door, dt, 1f);
            return;
        }

        DoorState state = world.Door(building.Id);
        if (state.Broken || state.Barricade == 0)
        {
            world.ZombieEnter(this, 0, building.DoorPosition + new Vector2(random.Range(-8, 8), random.Range(4, 16)));
        }
        else
        {
            SetState(ZombieState.Wander);
        }
    }

    private void Wander(float dt)
    {
        wanderTimer -= dt;
        if (wanderTimer <= 0f)
        {
            wanderTimer = random.Range(1.2f, 4f);
            wanderDirection = random.Chance(0.4f) ? Vector2.Zero : new Vector2(random.Range(-1, 1), random.Range(-0.5f, 0.5f)).Normalized();
        }

        if (wanderDirection == Vector2.Zero)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        Vector2 before = Position;
        Slide(wanderDirection * Speed * 0.3f * dt);
        if (Position.DistanceTo(before) < 0.01f)
        {
            wanderTimer = 0;
        }

        Face(wanderDirection.X);
        sprite.Play(AnimClip.Walk);
    }

    private void WalkTo(Vector2 goal, float dt, float factor)
    {
        Vector2 aim = goal;
        if (Zone == 0 && !world.City.LineClear(Position, goal, true, world.Manor.GateBroken))
        {
            if (pathTimer <= 0f || path.Count == 0)
            {
                path = world.City.FindPath(Position, goal, true, world.Manor.GateBroken);
                pathTimer = random.Range(0.8f, 1.5f);
            }

            while (path.Count > 1 && Position.DistanceTo(path[0]) < 8f)
            {
                path.RemoveAt(0);
            }

            aim = path.Count > 0 ? path[0] : goal;
        }

        Vector2 direction = aim - Position;
        if (direction.LengthSquared() < 1f)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 step = new Vector2(direction.X, direction.Y * 0.8f) * Speed * factor * dt;
        Vector2 before = Position;
        Slide(step);
        Face(direction.X);
        sprite.Play(Position.DistanceTo(before) > 0.01f ? AnimClip.Walk : AnimClip.Idle);
    }

    private void Separate(float dt)
    {
        foreach (ZombieActor other in world.ZombiesInZone(Zone))
        {
            if (other == this || !other.Targetable)
            {
                continue;
            }

            Vector2 delta = Position - other.Position;
            float distance = delta.Length();
            if (distance < 15f)
            {
                Vector2 push = distance < 0.01f ? new Vector2(random.Range(-1, 1), random.Range(-1, 1)) : delta / distance;
                Slide(push * 38f * dt);
            }
        }
    }

    private void Slide(Vector2 step)
    {
        Vector2 target = Position + step;
        if (world.CanStand(Zone, target, true))
        {
            Position = target;
            return;
        }

        Vector2 xOnly = new(Position.X + step.X, Position.Y);
        if (step.X != 0 && world.CanStand(Zone, xOnly, true))
        {
            Position = xOnly;
            return;
        }

        Vector2 yOnly = new(Position.X, Position.Y + step.Y);
        if (step.Y != 0 && world.CanStand(Zone, yOnly, true))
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

    private void OnAttackHit()
    {
        if (IsPuppet || State != ZombieState.Attack)
        {
            return;
        }

        float damage = Stats.Damage * random.Range(0.85f, 1.2f);
        if (pendingBash >= 0)
        {
            world.BashDoor(pendingBash, Stats.DoorDamage, Position);
            return;
        }

        if (pendingBash == -2)
        {
            world.BashGate(Stats.DoorDamage, Position);
            return;
        }

        PlayerActor? target = targetPeer >= 0 ? world.GetPlayer(targetPeer) : null;
        if (target != null && !target.Dead && target.Zone == Zone && Math.Abs(target.Position.X - Position.X) < Stats.Reach + 12f && Math.Abs(target.Position.Y - Position.Y) < 16f)
        {
            world.HurtPlayer(target, damage, target.Position.X > Position.X ? 1f : -1f);
        }
    }
}
