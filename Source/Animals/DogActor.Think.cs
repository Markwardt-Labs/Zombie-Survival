namespace Markwardt.ZombieSurvival;

public sealed partial class DogActor
{
    private List<Vector2> path = [];

    private float pathTimer;

    private float thinkTimer;

    private float biteCooldown;

    private float barkCooldown;

    private float clearTime;

    private float scratchTimer;

    private float crossTimer;

    private float stuckTime;

    private float idleTime;

    private float alertLeft;

    private int alertSide = 1;

    private float sniffTimer;

    private float ignoreLeft;

    private Vector2? sniffSpot;

    private Vector2? ignoredSpot;

    private Vector2 detour;

    private float detourTime;

    private ZombieActor? target;

    private bool fleeing;

    private DogCommand appliedCommand = DogCommand.Follow;

    private Vector2 holdSpot;

    private Vector2? fetchSpot;

    private float fetchLeft;

    /// <summary>Runs one tick of host side behavior. A companion follows its owner and a guard dog stays at its post.</summary>
    public void HostThink(float dt, PlayerActor? owner, (int Zone, Vector2 Position)? post)
    {
        biteCooldown = Math.Max(0f, biteCooldown - dt);
        barkCooldown = Math.Max(0f, barkCooldown - dt);
        alertLeft = Math.Max(0f, alertLeft - dt);
        ignoreLeft = Math.Max(0f, ignoreLeft - dt);
        pathTimer -= dt;
        thinkTimer -= dt;
        if (AtBase && Command != DogCommand.Follow)
        {
            Command = DogCommand.Follow;
        }

        if (Command != appliedCommand)
        {
            BeginCommand(owner);
        }

        if (Down)
        {
            downTimer += dt;
            if (downTimer >= DogRules.DownSeconds)
            {
                Down = false;
                Health = DogRules.MaxHealth * DogRules.StandFraction;
                SetClip(DogClip.Idle);
            }

            return;
        }

        Health = Math.Min(DogRules.MaxHealth, Health + (DogRules.Regen(AtBase) * dt));
        Scratched(dt);
        if (Health <= 0f)
        {
            Health = 0f;
            Down = true;
            downTimer = 0f;
            Sniffing = false;
            SetClip(DogClip.Down);
            world.DogHurtSound(this);
            return;
        }

        if (world.FireEscape(Zone, Position) is { } way)
        {
            Sniffing = false;
            Slide((way - Position).LimitLength(140f * dt));
            faceRight = way.X > Position.X;
            SetClip(DogClip.Walk);
            return;
        }

        if (clip is DogClip.Bark or DogClip.Bite && clipLeft > 0f)
        {
            return;
        }

        if (Eating)
        {
            SetClip(DogClip.Sit);
            return;
        }

        Vector2 anchor;
        float leash;
        bool holding = !AtBase && DogCommandRules.HoldsSpot(Command);
        if (AtBase)
        {
            if (post == null)
            {
                SetClip(DogClip.Idle);
                return;
            }

            if (Zone != post.Value.Zone || Position.DistanceTo(post.Value.Position) > 300f)
            {
                Teleport(post.Value.Zone, post.Value.Position);
            }

            anchor = post.Value.Position;
            leash = 130f;
        }
        else if (holding)
        {
            anchor = holdSpot;
            leash = DogCommandRules.LeashFor(Command);
        }
        else
        {
            if (owner == null)
            {
                SetClip(DogClip.Idle);
                return;
            }

            if (owner.Zone != Zone)
            {
                Sniffing = false;
                EndFetch();
                crossTimer += dt;
                SetClip(DogClip.Idle);
                if (crossTimer >= 1.3f)
                {
                    crossTimer = 0f;
                    world.DogFollowThrough(this, owner);
                }

                return;
            }

            crossTimer = 0f;
            if (Position.DistanceTo(owner.Position) > DogRules.SnapDistance)
            {
                world.DogFollowThrough(this, owner);
                return;
            }

            anchor = owner.Position;
            leash = DogRules.LeashRadius;
        }

        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.2f + (random.Float() * 0.08f);
            Scan(anchor, leash, holding ? DogCommandRules.LeashFor(Command) : AtBase ? 90f : DogRules.EngageRadius, owner == null ? 0 : world.SkillsOf(owner.PeerId).Level(SkillKind.Stealth));
        }

        if (target != null && (!IsInstanceValid(target) || !target.Targetable || !world.Zombies.ContainsKey(target.Id)))
        {
            target = null;
        }

        fleeing = DogRules.ShouldFlee(Health) || (fleeing && Health < DogRules.MaxHealth * 0.55f);
        if (fleeing)
        {
            Flee(anchor, dt);
            return;
        }

        if (target != null && !Hungry)
        {
            Sniffing = false;
            Fight(dt);
            return;
        }

        if (AtBase)
        {
            SitAt(anchor + new Vector2((Id % 3) * 24f, 0f), dt, true);
            return;
        }

        if (holding)
        {
            Sniffing = false;
            SitAt(anchor, dt, Command == DogCommand.Guard);
            return;
        }

        if (Command == DogCommand.Fetch && Fetching(owner!, dt))
        {
            return;
        }

        if (SniffAround(owner!, dt))
        {
            return;
        }

        Follow(owner!, dt);
    }

    /// <summary>Snaps at something that is not a zombie when the teeth are ready; returns whether the dog bit (host).</summary>
    public bool TrySnap(float x)
    {
        if (biteCooldown > 0f || Down || Hungry || Eating)
        {
            return false;
        }

        biteCooldown = DogRules.BiteCooldown;
        Face(x - Position.X);
        SetClip(DogClip.Bite);
        clipLeft = 0.35f;
        return true;
    }

    /// <summary>Barks a warning toward something that is not a zombie when the dog may bark; returns whether it did (host).</summary>
    public bool TryWarn(float x)
    {
        if (!DogRules.MayBark(barkCooldown, Hungry, Down, fleeing))
        {
            return false;
        }

        barkCooldown = DogRules.BarkCooldown;
        alertLeft = DogRules.AlertSeconds;
        alertSide = x >= Position.X ? 1 : -1;
        faceRight = alertSide > 0;
        SetClip(DogClip.Bark);
        clipLeft = 0.55f;
        return true;
    }

    private void BeginCommand(PlayerActor? owner)
    {
        appliedCommand = Command;
        holdSpot = Position;
        fetchSpot = null;
        fetchLeft = 0f;
        ignoredSpot = null;
        sniffSpot = null;
        if (Command == DogCommand.Fetch && owner != null && owner.Zone == Zone)
        {
            fetchSpot = world.DogFetchTarget(this, owner.Position);
            fetchLeft = DogCommandRules.FetchSeconds;
        }

        if (Command == DogCommand.Fetch && fetchSpot == null)
        {
            world.DogCommandDone(this, false);
        }
    }

    private void EndFetch()
    {
        if (Command == DogCommand.Fetch)
        {
            fetchSpot = null;
            world.DogCommandDone(this, false);
        }
    }

    // Runs to the container the owner has not searched and sits there marking it; the dog follows again when the owner arrives, the time is up or someone else searched it.
    private bool Fetching(PlayerActor owner, float dt)
    {
        if (fetchSpot == null)
        {
            return false;
        }

        fetchLeft -= dt;
        if (DogCommandRules.FetchDone(fetchLeft, owner.Position.DistanceTo(fetchSpot.Value), world.DogFetchWanted(this, fetchSpot.Value)))
        {
            Sniffing = false;
            fetchSpot = null;
            world.DogCommandDone(this, true);
            return false;
        }

        if (Position.DistanceTo(fetchSpot.Value) > 16f)
        {
            Sniffing = false;
            WalkTo(fetchSpot.Value, 175f * world.RideFactor(Zone), dt);
            return true;
        }

        Sniffing = true;
        Face(fetchSpot.Value.X - Position.X);
        SetClip(DogClip.Sit);
        return true;
    }

    private void Scratched(float dt)
    {
        scratchTimer -= dt;
        if (scratchTimer > 0f)
        {
            return;
        }

        foreach (ZombieActor zombie in world.ZombiesInZone(Zone))
        {
            if (zombie.Targetable && zombie.Pursuing && Math.Abs(zombie.Position.X - Position.X) < 24f && Math.Abs(zombie.Position.Y - Position.Y) < 14f)
            {
                scratchTimer = 1.5f;
                Health -= 3f + (random.Float() * 3f);
                world.DogHurtSound(this);
                return;
            }
        }

        scratchTimer = 0.2f;
    }

    private void Scan(Vector2 anchor, float leash, float engageRange, int stealth)
    {
        ZombieActor? nearest = null;
        float best = float.MaxValue;
        ZombieActor? engage = null;
        float bestEngage = float.MaxValue;
        bool warned = false;
        foreach (ZombieActor zombie in world.ZombiesInZone(Zone))
        {
            if (zombie.State == ZombieState.Dormant && zombie.Kind == ZombieKind.Lurker && !zombie.InHiding && DogTricks.WarnsOfLurkers(stealth) && world.Zombies.ContainsKey(zombie.Id))
            {
                float lying = Math.Abs(zombie.Position.X - Position.X) + (Math.Abs(zombie.Position.Y - Position.Y) * 2f);
                if (lying <= DogTricks.LurkerWarnRadius(stealth) && lying < best)
                {
                    best = lying;
                    nearest = zombie;
                    warned = true;
                }

                continue;
            }

            if (!zombie.Targetable || zombie.InHiding || !world.Zombies.ContainsKey(zombie.Id))
            {
                continue;
            }

            float distance = Math.Abs(zombie.Position.X - Position.X) + (Math.Abs(zombie.Position.Y - Position.Y) * 2f);
            if (distance <= DogTricks.BarkRadius(stealth) && distance < best)
            {
                best = distance;
                nearest = zombie;
            }

            if (distance <= engageRange && Math.Abs(zombie.Position.X - anchor.X) <= leash && distance < bestEngage)
            {
                bestEngage = distance;
                engage = zombie;
            }
        }

        target = engage;
        if (nearest == null)
        {
            clearTime += 0.2f;
            if (clearTime > 6f)
            {
                barkCooldown = Math.Min(barkCooldown, 2f);
            }

            return;
        }

        clearTime = 0f;
        if (DogRules.MayBark(barkCooldown, Hungry, Down, fleeing))
        {
            barkCooldown = DogRules.BarkCooldown;
            alertLeft = DogRules.AlertSeconds;
            alertSide = nearest.Position.X >= Position.X ? 1 : -1;
            faceRight = alertSide > 0;
            Sniffing = false;
            SetClip(DogClip.Bark);
            clipLeft = 0.55f;
            world.DogBarked(this);
            if (warned && nearest.State == ZombieState.Dormant)
            {
                world.DogTrick(this, "dogyip");
            }
        }
    }

    private void Fight(float dt)
    {
        ZombieActor zombie = target!;
        float dx = zombie.Position.X - Position.X;
        float dy = zombie.Position.Y - Position.Y;
        if (Math.Abs(dx) <= DogRules.BiteReach && Math.Abs(dy) <= 14f)
        {
            Face(dx);
            if (biteCooldown <= 0f)
            {
                biteCooldown = DogRules.BiteCooldown;
                SetClip(DogClip.Bite);
                clipLeft = 0.35f;
                world.DogBite(this, zombie);
            }
            else if (clip != DogClip.Bite)
            {
                SetClip(DogClip.Idle);
            }

            return;
        }

        WalkTo(zombie.Position + new Vector2(dx > 0f ? -DogRules.BiteReach + 6f : DogRules.BiteReach - 6f, 0f), 135f * world.RideFactor(Zone), dt);
    }

    private void Flee(Vector2 anchor, float dt)
    {
        Sniffing = false;
        Vector2 away = target != null ? Position - target.Position : Vector2.Zero;
        Vector2 goal = anchor + new Vector2(away.X >= 0f ? 30f : -30f, 0f);
        if (Position.DistanceTo(goal) > 24f)
        {
            WalkTo(goal, 150f, dt);
        }
        else
        {
            SitAt(Position, dt);
        }
    }

    private bool SniffAround(PlayerActor owner, float dt)
    {
        sniffTimer -= dt;
        if (sniffTimer <= 0f)
        {
            sniffTimer = 0.4f;
            Vector2? spot = world.DogSniffTarget(this, owner);
            if (spot != null && ignoredSpot != null && ignoreLeft > 0f && ignoredSpot.Value.DistanceTo(spot.Value) < 6f)
            {
                spot = null;
            }

            if (sniffSpot != null && (spot == null || sniffSpot.Value.DistanceTo(spot.Value) > 6f || !DogSniff.Keeps(owner.Position, sniffSpot.Value)))
            {
                sniffSpot = null;
            }

            if (sniffSpot == null && spot != null)
            {
                world.DogTrick(this, "dogsniffs");
            }

            sniffSpot ??= spot;
            if (sniffSpot != null && Position.DistanceTo(owner.Position) > 130f)
            {
                ignoredSpot = sniffSpot;
                ignoreLeft = 20f;
                sniffSpot = null;
            }
        }

        Sniffing = sniffSpot != null;
        if (sniffSpot == null)
        {
            return false;
        }

        Face(sniffSpot.Value.X - Position.X);
        SetClip(DogClip.Sit);
        return true;
    }

    // A dog told to stay sits at its spot; a dog on guard (at the gate or on a spot) stands with its head up instead, so the two orders look different.
    private void SitAt(Vector2 spot, float dt, bool stands = false)
    {
        if (Position.DistanceTo(spot) > 12f)
        {
            WalkTo(spot, 110f, dt);
            return;
        }

        SetClip(stands ? DogClip.Idle : DogClip.Sit);
    }

    private void Follow(PlayerActor owner, float dt)
    {
        float gap = Math.Abs(Position.X - owner.Position.X);
        float lane = Math.Abs(Position.Y - owner.Position.Y);
        bool near = gap < 44f && lane < 22f;
        if (near || (gap < 78f && clip is DogClip.Idle or DogClip.Sit && lane < 30f))
        {
            idleTime += dt;
            Face(owner.Position.X - Position.X);
            SetClip(idleTime > 4f ? DogClip.Sit : DogClip.Idle);
            return;
        }

        idleTime = 0f;
        float side = owner.FacingRight ? -1f : 1f;
        Vector2 goal = owner.Position + new Vector2(side * (46f + ((Id % 3) * 8f)), (Id % 2 == 0 ? 8f : -8f));
        if (!world.City.Zones[Zone].CanStand(goal))
        {
            goal = owner.Position;
        }

        WalkTo(goal, (110f + Math.Min(70f, gap * 0.25f)) * world.RideFactor(Zone), dt);
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            faceRight = dx > 0f;
        }
    }

    private void WalkTo(Vector2 goal, float speed, float dt)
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

        aim = world.RoundSoftFloor(Zone, Position, aim);
        if (detourTime > 0f)
        {
            detourTime -= dt;
            aim = Position + (detour * 40f);
        }

        Vector2 direction = aim - Position;
        if (direction.LengthSquared() < 1f)
        {
            SetClip(DogClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * speed * dt);
        Face(direction.X);
        bool moved = Position.DistanceTo(before) > 0.01f;
        SetClip(moved ? DogClip.Walk : DogClip.Idle);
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

    private void Slide(Vector2 step)
    {
        Vector2 target2 = Position + step;
        if (world.CanWalkLiving(Zone, Position, target2, false))
        {
            Position = target2;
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
