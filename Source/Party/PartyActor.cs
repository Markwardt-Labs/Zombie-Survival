namespace Markwardt.ZombieSurvival;

/// <summary>A survivor travelling in a player's party. On the host it follows the leader, crosses gates after them and fights; on other machines it only follows snapshots.</summary>
public sealed partial class PartyActor : Node2D, IZombieQuarry
{
    private static readonly float escapeSpeed = 130f;

    private readonly ActorSprite sprite = new();

    private readonly GameWorld world;

    private readonly SeededRandom random;

    private readonly RideMount mount;

    private List<Vector2> path = [];

    private float pathTimer;

    private float thinkTimer;

    private float attackTimer;

    private float hurtTimer;

    private float invulnerable;

    private float downTimer;

    private int blows;

    private int missed;

    private int shownHunger;

    private bool foul;

    private readonly AilmentShow ailment;

    private float crossTimer;

    private float strandedTimer;

    private float leaderDeadTimer;

    private float stuckTime;

    private Vector2 detour;

    private float detourTime;

    private Vector2 puppetTarget;

    private bool puppetReady;

    private Vector2 lastPosition;

    private ZombieActor? zombieTarget;

    private HostileActor? hostileTarget;

    private FeralActor? feralTarget;

    public PartyActor(GameWorld world, SurvivorMember member, bool puppet)
    {
        this.world = world;
        Id = member.Id;
        MemberName = member.Name;
        Trade = member.Trade;
        Leader = member.Leader;
        IsPuppet = puppet;
        random = SeededRandom.From(member.Id, 31);
        Health = PartyRules.MaxHealth;
        Name = $"Party{member.Id}";
        AddChild(sprite);
        AddChild(candle);
        AddChild(signs);
        AddChild(signs.Pool);
        MoveChild(signs.Pool, 0);
        mount = new RideMount(sprite);
        AddChild(mount);
        MoveChild(mount, 0);
        Dress(member);
        sprite.Hit += OnHit;
        sprite.StoopsWhenHurt = true;
        sprite.Step(member.Id * 0.31f);
        sprite.FollowWeather(() => world.SkyOver(Zone));
        sprite.ShowBand(SocialVisualRules.BandOf(SurvivorRole.Party));
        sprite.PrepareSwings();
        ailment = new AilmentShow(world, this, sprite, Id, false);
        lastPosition = Position;
    }

    private SurvivorLook? shown;

    /// <summary>Gets the look the member is painted in: their own, with what their trade and loyalty put on them.</summary>
    public SurvivorLook? ShownLook => shown;

    /// <summary>Paints the member as the roster has them now: a soldier wears a helmet and a loyal one a neckerchief.</summary>
    public void Dress(SurvivorMember member)
    {
        missed = member.Missed;
        foul = member.Sick;
        SurvivorLook look = world.WorkLook(member);
        if (look != shown)
        {
            shown = look;
            sprite.ShowSurvivor(look, PartyRules.WeaponFor(member.Trade));
        }
    }

    /// <summary>Gets how many blood marks the figure shows.</summary>
    public int WoundStage => sprite.WoundStage;

    /// <summary>Gets whether the figure wears the armband of the party.</summary>
    public bool HasBand => sprite.HasBand;

    /// <summary>Gets the roster id of the survivor.</summary>
    public int Id { get; }

    public string MemberName { get; }

    public SurvivorTrade Trade { get; }

    /// <summary>Gets the name of the player this survivor follows.</summary>
    public string Leader { get; }

    public bool IsPuppet { get; }

    public int Zone { get; set; }

    public float Health { get; set; }

    /// <summary>Gets whether the member lies downed.</summary>
    public bool Down { get; private set; }

    private bool wasBraced;

    private readonly DownedSigns signs = new();

    private int spokenStage = -1;

    private readonly CarriedCandle candle = new();

    private float candleCheck;


    /// <summary>Gets the seconds a downed member has lain, the same on every machine.</summary>
    public float DownedFor => Down ? downTimer : 0f;


    /// <summary>Gets whether the member stands in the braced stance of one told to hold.</summary>
    public bool Braced => wasBraced;

    /// <summary>Gets or sets whether the member stands its ground instead of following.</summary>
    public bool Holding { get; set; }

    /// <summary>Gets or sets the place in the order of the party, which sets how far behind the leader the member walks.</summary>
    public int Slot { get; set; }

    /// <summary>Gets whether the member was killed: a downed member that a zombie reaches is finished off.</summary>
    public bool Dead { get; private set; }

    /// <summary>Gets whether zombies may go after the member. A downed member can still be hunted and finished off.</summary>
    public bool Targetable => !Dead && (Down || Health > 0f);

    /// <inheritdoc />
    public int QuarryKey => NpcKeys.OfParty(Id);

    /// <inheritdoc />
    public float Power => NpcRules.PowerOf(PartyRules.MaxHealth, 1f, (PartyRules.DamageMin + PartyRules.DamageMax) / 2f, PartyRules.AttackCooldown);

    public bool FacingRight => sprite.FacingRight;

    public AnimClip Clip => sprite.Clip;

    /// <summary>Gets what the snapshot tells the other machines: the clip, with the way of striking of a swing.</summary>
    public AnimClip WireClip => SwingRules.ToWire(sprite.Clip, sprite.AskedSwing);

    /// <summary>Gets the way of striking of the swing now playing.</summary>
    public FigureSwing Swing => sprite.AskedSwing;

    /// <summary>Gets how far the member's noise carries, like a player's.</summary>
    public float Noise => Down ? 20f : sprite.Clip == AnimClip.Attack ? 240f : sprite.Clip == AnimClip.Walk ? 80f : 36f;

    public override void _Process(double delta)
    {
        float dt = (float)delta;
        sprite.Step(dt);
        sprite.SetWounds(Health / PartyRules.MaxHealth, Id);
        ZIndex = world.ActorLayer(Zone, Position);
        if (IsPuppet)
        {
            UpdatePuppet(dt);
        }

        UpdateDowned(dt);
        UpdateCandle(dt);
        sprite.ShowAlight(dt, !Dead && world.InBurningFuel(Zone, Position));

        sprite.SetCarry(!Down && !Dead && shown != null && world.HelpsPush(Zone, Position, sprite.FacingRight) ? PushArt.Frames(sprite.Worn(shown)) : null);
        bool braced = PartyRules.Braced(Holding, Down, Dead, sprite.Clip is AnimClip.Idle);
        int hunger = Down || Dead ? 0 : missed;
        PersonAilment ailing = Down || Dead ? PersonAilment.None : AilmentRules.Of(missed, foul, Health / PartyRules.MaxHealth);
        bool changed = ailment.Update(dt, Zone, ailing, missed, sprite.Clip is AnimClip.Idle);
        if (Down || Dead)
        {
            ailment.Hide();
        }

        if (changed || braced != wasBraced || hunger != shownHunger)
        {
            wasBraced = braced;
            shownHunger = hunger;
            sprite.SetPosture(AilmentRules.Posture(PartyRules.Posture(braced, hunger), ailing));
        }
    }

    /// <summary>Gets what shows of what ails the member.</summary>
    public AilmentShow Ailment => ailment;

    // A request does not stop for a walk: the candle goes along on the hip, and is set down beside them while they lie.
    private void UpdateCandle(float dt)
    {
        candleCheck -= dt;
        if (candleCheck <= 0f)
        {
            candleCheck = 0.4f;
            SurvivorRequest? request = world.Requests.Active.FirstOrDefault(r => r.Member == Id);
            candle.Set(request == null ? -1 : AmountShowRules.CandleStage(RequestRules.TimeFraction(request)), request?.Kind == RequestKind.Medicine);
        }

        float side = sprite.FacingRight ? -1f : 1f;
        candle.Position = Dead ? Vector2.Zero : Down ? new Vector2(side * 24f, -5f) : sprite.Position + new Vector2(side * 6f, -17f);
        candle.Visible = !Dead && candle.Stage >= 0;
    }

    // Poses a downed member for the time they have lain. The host counts the seconds; a puppet runs its own count between snapshots.
    private void UpdateDowned(float dt)
    {
        bool lying = Down && !Dead;
        if (lying && IsPuppet)
        {
            downTimer += dt;
        }

        signs.Show(lying, downTimer, sprite.FacingRight, PartyRules.DownSeconds);
        if (!lying)
        {
            if (Dead)
            {
                sprite.Sprawl(0, 0);
            }

            spokenStage = -1;
            return;
        }

        int stage = PartyRules.DownStage(downTimer);
        (int up, int breath) = PartyRules.DownPosture(downTimer, PartyRules.DownSeconds);
        sprite.Sprawl(up, breath);
        if (stage != spokenStage && world.Local.Zone == Zone && world.Local.Position.DistanceTo(Position) < 340f && world.CallOut(Id, this, PartyRules.DownLine(stage)))
        {
            spokenStage = stage;
        }
    }

    /// <summary>Turns the member toward a point on the x axis, as when the player talks to them.</summary>
    public void FaceToward(float x)
        => sprite.Face(x >= Position.X);

    /// <summary>Shows a handcar or boat under the member, or nothing.</summary>
    public void SetRide(RideKind ride, RideLook look = default)
        => mount.Set(ride, look);

    /// <summary>Shows the fuel of the car under the member, which shares the tank of the leader.</summary>
    public void SetFuel(int stage, bool spare)
        => mount.SetFuel(stage, spare);

    /// <summary>Switches the lamp of the ride under the member: lit in the dark, and always underground.</summary>
    public void LightRide(LightRig rig, bool underground)
        => mount.Light(rig, underground);

    /// <summary>Runs one tick of host side behavior.</summary>
    public void HostThink(float dt)
    {
        attackTimer = Math.Max(0f, attackTimer - dt);
        invulnerable = Math.Max(0f, invulnerable - dt);
        thinkTimer -= dt;
        pathTimer -= dt;
        PlayerActor? leader = world.PartyLeader(Leader);
        if (Down)
        {
            TickDown(dt, leader);
            return;
        }

        Mend(dt);
        if (world.FireEscape(Zone, Position) is { } way)
        {
            Slide((way - Position).LimitLength(escapeSpeed * dt));
            Face(way.X - Position.X);
            sprite.Play(AnimClip.Walk);
            return;
        }

        if (hurtTimer > 0f)
        {
            hurtTimer -= dt;
            return;
        }

        if (sprite.Clip == AnimClip.Attack && !sprite.Finished)
        {
            return;
        }

        if (sprite.Clip == AnimClip.Rise && !sprite.Finished)
        {
            return;
        }

        if (leader == null)
        {
            return;
        }

        leaderDeadTimer = leader.Dead ? leaderDeadTimer + dt : 0f;
        if (PartyRules.GivesUp(true, leaderDeadTimer))
        {
            world.PartyLeave(this);
            return;
        }

        if (thinkTimer <= 0f)
        {
            thinkTimer = 0.25f + (random.Float() * 0.1f);
            ChooseTarget(leader);
        }

        if (leader.Zone != Zone)
        {
            TravelToLeader(leader, dt);
            return;
        }

        strandedTimer = 0f;
        crossTimer = 0f;
        DropGoneTargets();
        if (zombieTarget != null || hostileTarget != null || feralTarget != null)
        {
            Fight(dt);
            Separate(dt);
            return;
        }

        Follow(leader, dt);
    }

    /// <summary>Takes damage; returns true when the blow put the member down. A blow that lands on a downed member kills them.</summary>
    public bool Hurt(float damage, float directionX)
    {
        if (Dead || invulnerable > 0f)
        {
            return false;
        }

        if (Down)
        {
            Dead = true;
            sprite.Play(AnimClip.Die, true);
            return false;
        }

        Health -= damage;
        invulnerable = 0.5f;
        hurtTimer = 0.28f;
        sprite.Play(AnimClip.Hurt, true);
        Slide(new Vector2(directionX * 6f, 0f));
        if (Health > 0f)
        {
            return false;
        }

        Health = 0f;
        Down = true;
        downTimer = 0f;
        invulnerable = 2f;
        sprite.Play(AnimClip.Die, true);
        return true;
    }

    /// <summary>Takes a bite of fire, which does not stagger them so they can get out; returns true when it put the member down.</summary>
    public bool Scorch(float damage)
    {
        if (Dead || Down)
        {
            return false;
        }

        Health -= damage;
        if (Health > 0f)
        {
            return false;
        }

        Health = 0f;
        Down = true;
        downTimer = 0f;
        invulnerable = 2f;
        sprite.Play(AnimClip.Die, true);
        return true;
    }

    /// <summary>Returns how the member stands, for the save.</summary>
    public PartySave ToSave()
        => new() { Member = Id, Health = Health, Down = Down, DownFor = DownedFor, Zone = Zone, X = Position.X, Y = Position.Y };

    /// <summary>Takes over the health and downed state of a save, after the figure is made and before it is placed.</summary>
    public void Restore(PartySave save)
    {
        Health = Math.Clamp(save.Health, 1f, PartyRules.MaxHealth);
        if (!save.Down)
        {
            return;
        }

        Health = 0f;
        Down = true;
        downTimer = Math.Clamp(save.DownFor, 0f, PartyRules.DownSeconds);
        sprite.Play(AnimClip.Die, true);
    }

    /// <summary>Sets the snapshot state on a puppet.</summary>
    public void ApplySnapshot(Vector2 position, int zone, AnimClip clip, bool faceRight, float healthFraction, bool down, bool holding, float downSeconds = 0f)
    {
        if (down && (!Down || Math.Abs(downTimer - downSeconds) > 1.5f))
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

        sprite.Face(faceRight);
        Health = healthFraction * PartyRules.MaxHealth;
        Down = down;
        Holding = holding;
        (clip, FigureSwing swing) = SwingRules.FromWire(clip);
        if (clip == AnimClip.Attack && sprite.Clip != AnimClip.Attack)
        {
            sprite.AttackDuration = 0.45f;
        }

        if (clip is AnimClip.Walk or AnimClip.Idle)
        {
            // A blow, a flinch or a rise that has played out is over once the host says so, or the figure would slide about in its last frame.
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
        if (!puppetReady)
        {
            return;
        }

        Position = Position.DistanceTo(puppetTarget) > 140f ? puppetTarget : Position.Lerp(puppetTarget, Math.Min(1f, dt * 12f));
        if (!Down && sprite.Clip is not (AnimClip.Attack or AnimClip.Hurt or AnimClip.Rise))
        {
            sprite.Play(Position.DistanceTo(lastPosition) > 0.15f ? AnimClip.Walk : AnimClip.Idle);
        }

        lastPosition = Position;
    }

    private void Mend(float dt)
    {
        if (Health >= PartyRules.MaxHealth)
        {
            return;
        }

        float rate = world.AtBase(Zone) ? 3f : 0.3f;
        Health = Math.Min(PartyRules.MaxHealth, Health + (rate * dt));
    }

    private void TickDown(float dt, PlayerActor? leader)
    {
        downTimer += dt;
        bool alive = leader is { Dead: false };
        bool same = leader != null && leader.Zone == Zone;
        float distance = same ? Position.DistanceTo(leader!.Position) : float.MaxValue;
        switch (PartyRules.Downed(downTimer, alive, same, distance))
        {
            case DownOutcome.Stand:
                Down = false;
                Health = PartyRules.StandHealth;
                invulnerable = 1.5f;
                sprite.Play(AnimClip.Rise, true);
                break;
            case DownOutcome.Leave:
                world.PartyLeave(this);
                break;
        }
    }

    private void ChooseTarget(PlayerActor leader)
    {
        zombieTarget = null;
        hostileTarget = null;
        feralTarget = null;
        float radius = Holding ? PartyRules.HoldRadius : PartyRules.EngageRadius;
        float best = float.MaxValue;
        foreach (ZombieActor zombie in world.ZombiesInZone(Zone))
        {
            if (!zombie.Targetable || zombie.InHiding || !world.Zombies.ContainsKey(zombie.Id))
            {
                continue;
            }

            float distance = Reach(zombie.Position);
            if (distance <= radius && Near(leader, zombie.Position) && distance < best)
            {
                best = distance;
                zombieTarget = zombie;
                hostileTarget = null;
            }
        }

        foreach (HostileActor hostile in world.HostilesInZone(Zone))
        {
            if (!hostile.Alive || hostile.Fleeing || !world.Hostiles.ContainsKey(hostile.Id))
            {
                continue;
            }

            float distance = Reach(hostile.Position);
            if (distance <= radius && Near(leader, hostile.Position) && distance < best)
            {
                best = distance;
                hostileTarget = hostile;
                zombieTarget = null;
            }
        }

        // Only dogs that are squaring up are worth a swing; a pack minding its own business is left alone.
        foreach (FeralActor dog in world.FeralDogs.Values)
        {
            if (!IsInstanceValid(dog) || dog.Zone != Zone || !dog.Threatening)
            {
                continue;
            }

            float distance = Reach(dog.Position);
            if (distance <= radius && Near(leader, dog.Position) && distance < best)
            {
                best = distance;
                feralTarget = dog;
                hostileTarget = null;
                zombieTarget = null;
            }
        }
    }

    /// <summary>Forgets a target that was removed from the world since it was chosen, such as a raider the defenders took down, before it can be touched after it is freed.</summary>
    private void DropGoneTargets()
    {
        if (zombieTarget != null && (!IsInstanceValid(zombieTarget) || !world.Zombies.ContainsKey(zombieTarget.Id) || !zombieTarget.Targetable))
        {
            zombieTarget = null;
        }

        if (hostileTarget != null && (!IsInstanceValid(hostileTarget) || !world.Hostiles.ContainsKey(hostileTarget.Id) || !hostileTarget.Alive))
        {
            hostileTarget = null;
        }

        if (feralTarget != null && (!IsInstanceValid(feralTarget) || !world.FeralDogs.ContainsKey(feralTarget.Dog.Id) || !feralTarget.Alive))
        {
            feralTarget = null;
        }
    }

    private float Reach(Vector2 point)
        => MathF.Sqrt(((point.X - Position.X) * (point.X - Position.X)) + ((point.Y - Position.Y) * (point.Y - Position.Y) * 4f));

    private static bool Near(PlayerActor leader, Vector2 point)
        => Math.Abs(leader.Position.X - point.X) <= PartyRules.LeashRadius;

    private void Fight(float dt)
    {
        Vector2 goal = zombieTarget?.Position ?? hostileTarget?.Position ?? feralTarget!.Position;
        float dx = Math.Abs(goal.X - Position.X);
        float dy = Math.Abs(goal.Y - Position.Y);
        if (dx <= PartyRules.Reach && dy <= 12f)
        {
            Face(goal.X - Position.X);
            if (attackTimer <= 0f)
            {
                attackTimer = PartyRules.AttackCooldown + random.Range(0f, 0.25f);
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

        if (Holding && dx > PartyRules.Reach + 10f)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        WalkTo(goal, 110f * world.RideFactor(Zone), dt);
    }

    private void Follow(PlayerActor leader, float dt)
    {
        if (Holding)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        float gap = Math.Abs(Position.X - leader.Position.X);
        if (Zone == leader.Zone && Position.DistanceTo(leader.Position) > PartyRules.SnapDistance)
        {
            Teleport(leader.Zone, PartyRules.FollowGoal(leader.Position, Position, leader.FacingRight, Slot));
            return;
        }

        if (!PartyRules.NeedsToMove(leader.Position, Position, Slot))
        {
            // While the leader goes through something their back is turned, so the party watches the other way.
            Face(PartyRules.Watching(leader.Clip) ? Position.X - leader.Position.X : leader.Position.X - Position.X);
            sprite.Play(AnimClip.Idle);
            return;
        }

        Vector2 goal = PartyRules.FollowGoal(leader.Position, Position, leader.FacingRight, Slot);
        if (!world.City.Zones[Zone].CanStand(goal))
        {
            goal = leader.Position;
        }

        WalkTo(goal, PartyRules.FollowSpeed(gap) * world.RideFactor(Zone), dt);
    }

    private void TravelToLeader(PlayerActor leader, float dt)
    {
        if (Holding)
        {
            sprite.Play(AnimClip.Idle);
            return;
        }

        GateInfo? gate = world.City.NextGate(Zone, leader.Zone);
        if (gate == null)
        {
            strandedTimer += dt;
            sprite.Play(AnimClip.Idle);
            if (strandedTimer > 5f)
            {
                Teleport(leader.Zone, leader.Position);
            }

            return;
        }

        ZoneInfo zone = world.City.Zones[Zone];
        Vector2 spot = zone.Standing(gate) + (gate.Side.Inward * 6f);
        if (Position.DistanceTo(spot) > 12f)
        {
            crossTimer = 0f;
            WalkTo(spot, 140f * world.RideFactor(Zone), dt);
            return;
        }

        crossTimer += dt;
        sprite.Play(AnimClip.Idle);
        if (crossTimer >= 1.1f + (Slot * 0.7f))
        {
            crossTimer = 0f;
            world.PartyCross(this, gate);
        }
    }

    /// <summary>Puts the member in a place of a zone at once, for crossing a gate or catching up.</summary>
    public void Teleport(int zone, Vector2 position)
    {
        Zone = zone;
        world.OnActorZoneChanged(this, zone);
        Position = position;
        path.Clear();
        strandedTimer = 0f;
    }

    // Members going for the same target would end up inside one another, so they shoulder apart.
    private void Separate(float dt)
    {
        foreach (PartyActor other in world.PartyInZone(Zone))
        {
            if (other == this || other.Down || other.Dead)
            {
                continue;
            }

            Vector2 away = Position - other.Position;
            if (PartyRules.Crowded(away))
            {
                Slide(PartyRules.ShoulderApart(away, Slot < other.Slot) * PartyRules.ShoulderSpeed * dt);
            }
        }
    }

    private void OnHit()
    {
        if (IsPuppet || Down)
        {
            return;
        }

        world.PartyStrike(this);
    }

    private void Face(float dx)
    {
        if (Math.Abs(dx) > 0.5f)
        {
            sprite.Face(dx > 0f);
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
            sprite.Play(AnimClip.Idle);
            return;
        }

        direction = direction.Normalized();
        Vector2 before = Position;
        Slide(direction * speed * dt);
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
