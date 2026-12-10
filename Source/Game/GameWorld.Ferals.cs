namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    // The top bit of the state byte in a snapshot: the dog is lame.
    private static readonly int limpBit = 0x80;

    private static readonly float feralMuster = 900f;

    private static readonly float feralForget = 1500f;

    // A pack stays out a while after the last player leaves, so stepping into a building and out again finds it where it was.
    private static readonly float feralLinger = 90f;

    private static readonly float feralMusterEvery = 0.4f;

    // Dogs that join later (the night's extra one, a pack come back) only appear out of sight.
    private static readonly float feralUnseen = 420f;

    private readonly Dictionary<int, FeralActor> feralActors = [];

    private readonly Dictionary<int, PackState> packStates = [];

    private readonly Dictionary<int, FeralDenNode> denNodes = [];

    private readonly SnapshotTail feralTail = new();

    private IReadOnlyList<FeralPack>? feralPacks;

    private Dictionary<int, (FeralDog Dog, FeralPack Pack)>? feralById;

    private float feralMusterClock;

    private float feralSnapshotClock;

    private float feralFireClock;

    private int denZone = -1;

    /// <summary>Gets the wild dog packs of the city, the same on every machine.</summary>
    public IReadOnlyList<FeralPack> FeralPacks => feralPacks ??= FeralPlanner.Plan(City);

    /// <summary>Gets which wild dogs are dead and which dens are empty.</summary>
    public FeralRoster Ferals { get; } = new();

    /// <summary>Gets the wild dogs out in the world by id.</summary>
    public IReadOnlyDictionary<int, FeralActor> FeralDogs => feralActors;

    // What the host remembers of one pack.
    private sealed class PackState
    {
        public PackMood Mood { get; set; } = PackMood.Calm;

        public float InMood { get; set; }

        public int Target { get; set; } = -1;

        public float Unseen { get; set; }

        public Vector2 ScareFrom { get; set; }

        public float Left { get; set; }

        public float Broken { get; set; }

        public Vector2 Bait { get; set; }

        public float Voice { get; set; }

        public float Howl { get; set; } = 12f;

        public bool Mustered { get; set; }

        public float Away { get; set; }

        public void Become(PackMood mood)
        {
            if (Mood != mood)
            {
                Mood = mood;
                InMood = 0f;
                Voice = 0f;
            }
        }
    }

    private FeralPack? PackOf(int zone)
        => FeralPacks.FirstOrDefault(p => p.Zone == zone);

    private IEnumerable<FeralActor> DogsOf(FeralPack pack)
        => pack.Dogs.Select(d => feralActors.GetValueOrDefault(d.Id)).OfType<FeralActor>().Where(IsInstanceValid);

    private IEnumerable<FeralActor> LivingFerals(int zone)
        => feralActors.Values.Where(d => IsInstanceValid(d) && d.Zone == zone && d.Alive);

    private static float Apart(Vector2 a, Vector2 b)
        => MathF.Sqrt(((a.X - b.X) * (a.X - b.X)) + ((a.Y - b.Y) * (a.Y - b.Y) * 4f));

    /// <summary>Runs on every machine: the dens of the street in view and the first sight of a pack.</summary>
    private void UpdateFerals()
    {
        SyncFeralDens();
        if (Local.Dead || Local.IsHiding || !load.IsDone || Discoveries.Has(DiscoveryFlag.FeralDogs))
        {
            return;
        }

        if (LivingFerals(Local.Zone).Any(d => d.Position.DistanceTo(Local.Position) < 260f))
        {
            Remark(DiscoveryFlag.FeralDogs, "Wild dogs. Back off before they make up their minds.");
        }
    }

    private void SyncFeralDens()
    {
        int zone = Local.Zone;
        if (zone == denZone && denNodes.Values.All(IsInstanceValid))
        {
            return;
        }

        foreach (FeralDenNode node in denNodes.Values.Where(IsInstanceValid))
        {
            node.GetParent()?.RemoveChild(node);
            node.QueueFree();
        }

        denNodes.Clear();
        denZone = zone;
        if (PackOf(zone) is { } pack)
        {
            EntityParent(zone).AddChild(denNodes[zone] = new FeralDenNode(this, pack));
        }
    }

    private void HostFeralTick(float dt)
    {
        bool night = IsNightNow;
        feralMusterClock -= dt;
        if (feralMusterClock <= 0f)
        {
            feralMusterClock = feralMusterEvery;
            foreach (FeralPack pack in FeralPacks)
            {
                Muster(pack, night);
            }
        }

        feralFireClock -= dt;
        bool lookForFire = feralFireClock <= 0f;
        if (lookForFire)
        {
            feralFireClock = 0.25f;
        }

        foreach ((int zone, PackState state) in packStates)
        {
            state.Broken = Math.Max(0f, state.Broken - dt);
            if (PackOf(zone) is { } pack)
            {
                PackTick(pack, state, dt, night, lookForFire);
            }
        }

        feralSnapshotClock -= dt;
        if (feralSnapshotClock <= 0f && HasPeers)
        {
            feralSnapshotClock = 0.1f;
            if (feralTail.Due(feralActors.Count))
            {
                Rpc(nameof(RpcFerals), EncodeFerals());
            }
        }
    }

    // Puts a pack out where someone is near enough to meet it, and takes it away again when nobody is.
    private void Muster(FeralPack pack, bool night)
    {
        foreach (FeralDog stale in pack.Dogs.Where(d => feralActors.TryGetValue(d.Id, out FeralActor? old) && !IsInstanceValid(old)))
        {
            feralActors.Remove(stale.Id);
        }

        List<FeralActor> present = DogsOf(pack).ToList();
        float nearest = float.MaxValue;
        foreach (PlayerActor player in Players.Values.Where(p => p.Zone == pack.Zone))
        {
            nearest = Math.Min(nearest, Math.Abs(player.Position.X - pack.Den.X));
            foreach (FeralActor dog in present)
            {
                nearest = Math.Min(nearest, Math.Abs(player.Position.X - dog.Position.X));
            }
        }

        if (nearest > feralForget)
        {
            if (packStates.TryGetValue(pack.Zone, out PackState? waiting) && present.Count > 0 && (waiting.Away += feralMusterEvery) < feralLinger)
            {
                return;
            }

            foreach (FeralActor dog in present)
            {
                RemoveFeral(dog);
            }

            if (packStates.TryGetValue(pack.Zone, out PackState? gone))
            {
                gone.Mustered = false;
                gone.Target = -1;
                gone.Become(gone.Mood == PackMood.Sated ? PackMood.Sated : PackMood.Calm);
            }

            return;
        }

        if (!packStates.TryGetValue(pack.Zone, out PackState? state))
        {
            if (nearest > feralMuster)
            {
                return;
            }

            packStates[pack.Zone] = state = new PackState();
        }

        state.Away = 0f;
        foreach (FeralActor dog in present)
        {
            bool gone = state.Broken > 0f ? dog.Alive && SeenByNobody(dog, feralUnseen) : dog.Alive && dog.Dog.NightOnly && !night && SeenByNobody(dog, feralUnseen);
            if (gone)
            {
                RemoveFeral(dog);
            }
        }

        if (nearest > feralMuster || state.Broken > 0f || (state.Mustered && nearest < feralUnseen))
        {
            return;
        }

        for (int i = 0; i < pack.Dogs.Count; i++)
        {
            FeralDog dog = pack.Dogs[i];
            if (Ferals.IsDead(dog.Id) || feralActors.ContainsKey(dog.Id) || (dog.NightOnly && !night))
            {
                continue;
            }

            Vector2 spot = RestSpot(pack, i);

            FeralActor actor = new(this, dog, pack.Zone, spot, false) { RoamWait = 1f + (i * 1.7f), Roam = spot };
            actor.SetState(i % 3 == 0 ? FeralState.Stand : FeralState.Lie);
            actor.Face(i % 2 == 0 ? -1f : 1f);
            feralActors[dog.Id] = actor;
            EntityParent(pack.Zone).AddChild(actor);
        }

        state.Mustered = true;
    }

    private bool SeenByNobody(FeralActor dog, float range)
        => !Players.Values.Any(p => p.Zone == dog.Zone && Math.Abs(p.Position.X - dog.Position.X) < range);

    private void RemoveFeral(FeralActor dog)
    {
        feralActors.Remove(dog.Dog.Id);
        if (IsInstanceValid(dog))
        {
            dog.GetParent()?.RemoveChild(dog);
            dog.QueueFree();
        }
    }

    private void PackTick(FeralPack pack, PackState state, float dt, bool night, bool lookForFire)
    {
        List<FeralActor> dogs = DogsOf(pack).ToList();
        List<FeralActor> living = dogs.Where(d => d.Alive).ToList();
        state.InMood += dt;
        if (living.Count > 0)
        {
            if (lookForFire && FlameBy(living) is { } flame)
            {
                Scare(state, living, flame, FeralRules.FireSeconds);
            }

            Decide(pack, state, living, dt, night);
            Voice(state, living, dt, night);
        }

        foreach (FeralActor dog in dogs)
        {
            DogTick(pack, state, dog, dt, night);
        }
    }

    // Who the pack is minding and what it does about them.
    private void Decide(FeralPack pack, PackState state, List<FeralActor> living, float dt, bool night)
    {
        List<PlayerActor> here = Players.Values.Where(p => !p.Dead && p.Zone == pack.Zone).ToList();
        switch (state.Mood)
        {
            case PackMood.Calm:
            case PackMood.Warning:
                PlayerActor? closest = null;
                float distance = float.PositiveInfinity;
                float notice = FeralRules.Notice(night, false);
                float margin = float.PositiveInfinity;
                foreach (PlayerActor player in here.Where(p => !p.IsHiding))
                {
                    float apart = living.Min(d => Apart(d.Position, player.Position));
                    float own = FeralRules.Notice(night, player.Crouched);
                    if (apart - own < margin)
                    {
                        (closest, distance, notice, margin) = (player, apart, own, apart - own);
                    }
                }

                PackMood next = FeralRules.Next(state.Mood, state.InMood, distance, notice);
                if (next != PackMood.Calm && closest != null)
                {
                    state.Target = closest.PeerId;
                }

                if (next == PackMood.Hunting)
                {
                    Charge(state, living);
                }

                state.Become(next);
                break;
            case PackMood.Hunting:
                PlayerActor? quarry = GetPlayer(state.Target);
                bool present = quarry is { Dead: false } && quarry.Zone == pack.Zone;
                state.Unseen = quarry is { IsHiding: true } ? state.Unseen + dt : 0f;
                if (FeralRules.GivesUp(present, state.Unseen, present ? Math.Abs(quarry!.Position.X - pack.Den.X) : 0f))
                {
                    state.Target = -1;
                    state.Become(PackMood.Calm);
                }

                break;
            case PackMood.Scattered:
                state.Left -= dt;
                if (state.Left <= 0f && state.Broken <= 0f)
                {
                    state.Become(PackMood.Calm);
                }

                break;
            case PackMood.Feeding:
                state.Left -= dt;
                if (state.Left <= 0f)
                {
                    state.Left = FeralRules.SatedSeconds;
                    state.Become(PackMood.Sated);
                }

                break;
            case PackMood.Sated:
                state.Left -= dt;
                if (state.Left <= 0f)
                {
                    state.Become(PackMood.Calm);
                }

                break;
        }
    }

    // The pack goes for someone: its barking carries to the dead as well.
    private void Charge(PackState state, List<FeralActor> living)
    {
        FeralActor first = living[0];
        state.Unseen = 0f;
        BroadcastSound("feralbark", first.Zone, first.Position);
        LureZombies(first.Zone, first.Position, FeralRules.BarkLure, first.Position, 5f);
    }

    private void Voice(PackState state, List<FeralActor> living, float dt, bool night)
    {
        state.Voice -= dt;
        if (state.Voice <= 0f && state.Mood is PackMood.Warning or PackMood.Hunting or PackMood.Feeding && living.FirstOrDefault(d => d.State != FeralState.Dead) is { } speaker)
        {
            (string sound, float wait) = state.Mood switch
            {
                PackMood.Warning => ("feralgrowl", 1.1f),
                PackMood.Hunting => ("feralbark", 2.6f),
                _ => ("feralchew", 1.4f),
            };
            state.Voice = wait;
            if (state.Mood != PackMood.Feeding || living.Any(d => d.State == FeralState.Eat))
            {
                BroadcastSound(sound, speaker.Zone, speaker.Position);
            }
        }

        state.Howl -= dt;
        if (night && state.Mood == PackMood.Calm && state.Howl <= 0f)
        {
            state.Howl = spawnRandom.Range(28f, 55f);
            BroadcastSound("feralhowl", living[0].Zone, living[0].Position);
        }
    }

    // The nearest open flame within reach of any dog: a flare, burning ground or fuel, a campfire or a fire patch.
    private Vector2? FlameBy(List<FeralActor> living)
    {
        int zone = living[0].Zone;
        IEnumerable<Vector2> flames = HuddlePoints(zone)
            .Concat(flares.Where(f => f.Zone == zone).Select(f => f.Position))
            .Concat(HazardPlan.Spills.Where(s => s.Zone == zone && StreetHazards.Burning.ContainsKey(s.Id)).Select(s => s.Position))
            .Concat(hazards.Where(h => IsInstanceValid(h) && h.Active && h.Kind == HazardKind.Fire && h.Zone == zone).Select(h => h.Position));
        foreach (Vector2 flame in flames)
        {
            if (living.Any(d => d.Position.DistanceTo(flame) < FeralRules.FireReach))
            {
                return flame;
            }
        }

        return null;
    }

    private void Scare(PackState state, List<FeralActor> living, Vector2 from, float seconds)
    {
        if (state.Broken > 0f)
        {
            return;
        }

        if (state.Mood != PackMood.Scattered && living.Count > 0)
        {
            BroadcastSound("feralyelp", living[0].Zone, living[0].Position);
        }

        state.Become(PackMood.Scattered);
        state.ScareFrom = from;
        state.Left = Math.Max(state.Left, seconds);
        state.Target = -1;
    }

    /// <summary>A loud noise in a street frightens the packs near it (host only): gunfire, firecrackers, whistles and alarms.</summary>
    public void ScareFerals(int zone, Vector2 at, float noise)
    {
        float reach = FeralRules.ScareReach(noise);
        if (!IsHost || reach <= 0f || !packStates.TryGetValue(zone, out PackState? state))
        {
            return;
        }

        List<FeralActor> living = LivingFerals(zone).ToList();
        if (living.Any(d => d.Position.DistanceTo(at) < reach))
        {
            Scare(state, living, at, FeralRules.NoiseSeconds);
        }
    }

    private void DogTick(FeralPack pack, PackState state, FeralActor dog, float dt, bool night)
    {
        if (!dog.Alive)
        {
            if (dog.StateAge > FeralRules.CorpseSeconds)
            {
                RemoveFeral(dog);
            }

            return;
        }

        dog.BiteWait = Math.Max(0f, dog.BiteWait - dt);
        if (!Clawed(pack, state, dog, dt))
        {
            return;
        }

        if (dog.State == FeralState.Hurt && dog.StateAge < 0.3f)
        {
            return;
        }

        if (dog.HoldLeft > 0f)
        {
            dog.HoldLeft -= dt;
            dog.Prey = null;
            dog.SetState(dog.HoldLeft > 0f ? FeralState.Held : FeralState.Stand);
            return;
        }

        dog.LimpLeft = Math.Max(0f, dog.LimpLeft - dt);

        if (dog.State == FeralState.Bite)
        {
            Snap(state, dog);
            return;
        }

        if (FireEscape(dog.Zone, dog.Position) is { } clear)
        {
            dog.MoveToward(clear, FeralRules.FleeSpeed, dt, FeralState.Flee);
            return;
        }

        Spread(dog, dt);
        int index = dog.Dog.Id % 10;
        PlayerActor? target = state.Target >= 0 ? GetPlayer(state.Target) : null;
        if (state.Mood is PackMood.Calm or PackMood.Warning or PackMood.Sated || (state.Mood == PackMood.Hunting && (target == null || Apart(dog.Position, target.Position) > 90f)))
        {
            if (FightsZombie(dog, dt))
            {
                return;
            }
        }

        switch (state.Mood)
        {
            case PackMood.Warning when target != null:
                float gap = target.Position.X - dog.Position.X;
                if (Math.Abs(gap) > 260f)
                {
                    dog.SetState(FeralState.Stand);
                }
                else if (Math.Abs(gap) > 92f + (index * 24f))
                {
                    // Each takes its own place in a loose half ring, so every set of teeth can be seen.
                    dog.MoveToward(new Vector2(target.Position.X - (MathF.Sign(gap) * (86f + (index * 24f))), target.Position.Y + (((index % 3) - 1) * 15f)), FeralRules.ProwlSpeed * 1.3f, dt, FeralState.Growl);
                }
                else
                {
                    dog.SetState(FeralState.Growl);
                }

                dog.Face(gap);
                break;
            case PackMood.Hunting when target != null:
                Hunt(dog, target, index, dt);
                break;
            case PackMood.Scattered:
                float away = MathF.Sign(dog.Position.X - state.ScareFrom.X);
                if (away == 0f)
                {
                    away = index % 2 == 0 ? 1f : -1f;
                }

                Vector2 goal = new(Math.Clamp(state.ScareFrom.X + (away * (330f + (index * 18f))), CityMap.Margin + 8f, City.Zones[pack.Zone].Width - CityMap.Margin - 8f), CityMap.LaneY - 20f + (index * 9f));
                if (dog.MoveToward(goal, FeralRules.FleeSpeed, dt, FeralState.Flee))
                {
                    dog.SetState(FeralState.Stand);
                    dog.Face(-away);
                }

                break;
            case PackMood.Feeding:
                Vector2 dish = state.Bait + new Vector2((index % 2 == 0 ? -1f : 1f) * (16f + (index / 2 * 14f)), (index % 3 - 1) * 5f);
                if (!City.Zones[pack.Zone].CanStandBody(dish))
                {
                    dish = state.Bait;
                }

                if (dog.MoveToward(dish, FeralRules.RunSpeed * 0.8f, dt, FeralState.Flee) || (dog.State == FeralState.Eat))
                {
                    dog.SetState(FeralState.Eat);
                    dog.Face(state.Bait.X - dog.Position.X);
                }

                break;
            default:
                Roam(pack, state, dog, dt, night && state.Mood == PackMood.Calm);
                break;
        }
    }

    // Two dogs never stand in the same spot: the later one gives way.
    private void Spread(FeralActor dog, float dt)
    {
        foreach (FeralActor other in LivingFerals(dog.Zone))
        {
            Vector2 between = dog.Position - other.Position;
            if (other.Dog.Id < dog.Dog.Id && Math.Abs(between.X) < 26f && Math.Abs(between.Y) < 12f)
            {
                dog.Slide(new Vector2(between.X >= 0f ? 1f : -1f, between.Y >= 0f ? 0.6f : -0.6f) * 30f * dt);
            }
        }
    }

    private void Hunt(FeralActor dog, PlayerActor target, int index, float dt)
    {
        float dx = target.Position.X - dog.Position.X;
        float dy = target.Position.Y - dog.Position.Y;
        bool inReach = Math.Abs(dx) <= FeralRules.BiteReach && Math.Abs(dy) <= FeralRules.BiteDepth;
        if (inReach && dog.BiteWait <= 0f && !target.IsHiding)
        {
            dog.Face(dx);
            StartSnap(dog, null);
            return;
        }

        // They come from both sides and spread across the street, so a pack surrounds instead of queueing.
        Vector2 goal = target.Position + new Vector2((index % 2 == 0 ? -1f : 1f) * 20f, ((index % 3) - 1) * 10f);
        if (!City.Zones[dog.Zone].CanStandBody(goal))
        {
            goal = target.Position + new Vector2((index % 2 == 0 ? -1f : 1f) * 20f, 0f);
        }

        if (dog.MoveToward(goal, FeralRules.RunSpeed - (index * 3f), dt, FeralState.Run) || (inReach && Math.Abs(goal.X - dog.Position.X) < 10f))
        {
            dog.SetState(FeralState.Growl);
            dog.Face(dx);
        }
    }

    private void StartSnap(FeralActor dog, ZombieActor? prey)
    {
        dog.Prey = prey;
        dog.Landed = false;
        dog.BiteWait = FeralRules.BiteCooldown + spawnRandom.Range(0f, 0.6f);
        dog.SetState(FeralState.Bite);
        BroadcastSound("feralsnarl", dog.Zone, dog.Position);
    }

    private void Snap(PackState state, FeralActor dog)
    {
        if (!dog.Landed && dog.StateAge >= FeralRules.BiteLands)
        {
            dog.Landed = true;
            float face = dog.FacingRight ? 1f : -1f;
            if (dog.Prey is { } prey)
            {
                if (IsInstanceValid(prey) && prey.Targetable && Zombies.ContainsKey(prey.Id) && Math.Abs(prey.Position.X - dog.Position.X) < FeralRules.BiteReach + 10f)
                {
                    BroadcastFx(dog.Zone, prey.Position + new Vector2(-face * 3f, -10f), FxKind.Blood);
                    if (prey.TakeHit(FeralRules.BiteDamage(dog.Dog.Alpha, spawnRandom.Float()), new Vector2(face * 20f, 0f), -1))
                    {
                        OnZombieKilled(prey);
                    }
                }
            }
            else if (GetPlayer(state.Target) is { Dead: false, IsHiding: false } target && target.Zone == dog.Zone
                && Math.Abs(target.Position.X - dog.Position.X) < FeralRules.BiteReach + 10f && Math.Abs(target.Position.Y - dog.Position.Y) < FeralRules.BiteDepth + 4f)
            {
                HurtPlayer(target, FeralRules.BiteDamage(dog.Dog.Alpha, spawnRandom.Float()), face);
            }
        }

        if (dog.StateAge >= FeralRules.BiteSeconds)
        {
            dog.Prey = null;
            dog.SetState(FeralState.Stand);
        }
    }

    private bool FightsZombie(FeralActor dog, float dt)
    {
        ZombieActor? prey = null;
        float best = FeralRules.ZombieReach;
        foreach (ZombieActor zombie in ZombiesInZone(dog.Zone))
        {
            if (!zombie.Targetable || zombie.InHiding || !Zombies.ContainsKey(zombie.Id))
            {
                continue;
            }

            float apart = Apart(zombie.Position, dog.Position);
            if (apart < best)
            {
                (prey, best) = (zombie, apart);
            }
        }

        if (prey == null)
        {
            return false;
        }

        float dx = prey.Position.X - dog.Position.X;
        if (Math.Abs(dx) <= FeralRules.BiteReach && Math.Abs(prey.Position.Y - dog.Position.Y) <= FeralRules.BiteDepth)
        {
            dog.Face(dx);
            if (dog.BiteWait <= 0f)
            {
                StartSnap(dog, prey);
            }
            else
            {
                dog.SetState(FeralState.Growl);
            }
        }
        else
        {
            dog.MoveToward(prey.Position - new Vector2(MathF.Sign(dx) * (FeralRules.BiteReach - 6f), 0f), FeralRules.RunSpeed, dt, FeralState.Run);
        }

        return true;
    }

    // The dead claw at a dog that stands in their way; false when that killed it.
    private bool Clawed(FeralPack pack, PackState state, FeralActor dog, float dt)
    {
        dog.ScratchWait -= dt;
        if (dog.ScratchWait > 0f)
        {
            return true;
        }

        dog.ScratchWait = 0.2f;
        foreach (ZombieActor zombie in ZombiesInZone(dog.Zone))
        {
            if (zombie.Targetable && Math.Abs(zombie.Position.X - dog.Position.X) < 24f && Math.Abs(zombie.Position.Y - dog.Position.Y) < 14f)
            {
                dog.ScratchWait = 1.5f;
                zombie.Swat(dog.Position.X);
                HurtFeral(pack, state, dog, spawnRandom.Range(4f, 8f), 0f, -1);
                return dog.Alive;
            }
        }

        return true;
    }

    // Where a dog of a pack is first found: its own place beside the den, or the next free one when that is walled off or another dog lies there.
    private Vector2 RestSpot(FeralPack pack, int index)
    {
        for (int step = index; step < index + 12; step++)
        {
            Vector2 spot = pack.Den + new Vector2((step % 2 == 0 ? 1f : -1f) * (24f + (step * 20f)), 6f + ((step % 3) * 15f));
            if (City.Zones[pack.Zone].CanStandBody(spot) && !DogsOf(pack).Any(d => FeralRules.Crowds(d.Position, spot)))
            {
                return spot;
            }
        }

        return pack.Den;
    }

    // A dog going about the den: lying, standing and nosing along the pavement, busier by night.
    private void Roam(FeralPack pack, PackState state, FeralActor dog, float dt, bool night)
    {
        bool home = state.Mood == PackMood.Sated;
        dog.RoamWait -= dt;
        if (dog.RoamWait <= 0f)
        {
            dog.RoamWait = spawnRandom.Range(2.5f, 6f);
            float roll = spawnRandom.Float();
            float range = home ? 40f : night ? 190f : 90f;
            Vector2 spot = pack.Den + new Vector2(spawnRandom.Range(-range, range), spawnRandom.Range(4f, night ? 70f : 34f));
            bool prowls = roll < (home ? 0f : night ? 0.7f : 0.35f);
            if (!City.Zones[pack.Zone].CanStandBody(spot) || DogsOf(pack).Any(d => d != dog && FeralRules.Crowds(d.State == FeralState.Prowl ? d.Roam : d.Position, spot)))
            {
                spot = dog.Position;
                prowls = false;
            }

            dog.Roam = prowls ? spot : dog.Position;
            dog.SetState(prowls ? FeralState.Prowl : roll < (home ? 0.15f : night ? 0.9f : 0.6f) ? FeralState.Stand : FeralState.Lie);
        }

        float far = Math.Abs(dog.Position.X - pack.Den.X);
        if (far > 220f || (home && far > 60f))
        {
            dog.MoveToward(pack.Den + new Vector2(0f, 14f), FeralRules.ProwlSpeed * 1.6f, dt, FeralState.Prowl);
        }
        else if (dog.State == FeralState.Prowl)
        {
            if (dog.MoveToward(dog.Roam, FeralRules.ProwlSpeed, dt, FeralState.Prowl))
            {
                dog.SetState(FeralState.Stand);
            }
        }
        else if (dog.State != FeralState.Lie)
        {
            dog.SetState(FeralState.Stand);
        }
    }

    /// <summary>Hurts a wild dog (host only); an attacker of minus one is not a person.</summary>
    private void HurtFeral(FeralPack pack, PackState state, FeralActor dog, float damage, float knock, int attacker)
    {
        if (!dog.Alive)
        {
            return;
        }

        dog.Health -= damage;
        if (knock != 0f && dog.HoldLeft <= 0f)
        {
            dog.Slide(new Vector2(knock * 0.1f, 0f));
        }

        if (dog.Health > 0f)
        {
            dog.Prey = null;
            dog.SetState(FeralState.Hurt);
            BroadcastSound("feralyelp", dog.Zone, dog.Position);
            // Struck while it only watched or fed, the pack takes it as a fight.
            if (attacker >= 0 && state.Broken <= 0f && state.Mood is PackMood.Calm or PackMood.Warning or PackMood.Sated or PackMood.Feeding)
            {
                state.Target = attacker;
                Charge(state, LivingFerals(pack.Zone).ToList());
                state.Become(PackMood.Hunting);
            }

            return;
        }

        dog.Health = 0f;
        dog.SetState(FeralState.Dead);
        Ferals.Kill(dog.Dog.Id);
        BroadcastSound("feralyelp", dog.Zone, dog.Position);
        bool night = IsNightNow;
        List<FeralDog> outNow = pack.Dogs.Where(d => night || !d.NightOnly || feralActors.ContainsKey(d.Id)).ToList();
        int alive = outNow.Count(d => !Ferals.IsDead(d.Id));
        if (FeralRules.Thinned(outNow.Count, alive))
        {
            List<FeralActor> rest = LivingFerals(pack.Zone).ToList();
            Scare(state, rest, GetPlayer(attacker)?.Position ?? dog.Position, FeralRules.NoiseSeconds);
            state.Broken = FeralRules.BrokenSeconds;
            if (!Ferals.Routed(pack.Zone))
            {
                Ferals.Rout(pack.Zone);
                CountLiving("packsrouted");
            }
        }

        BroadcastFeralData();
    }

    /// <summary>Returns whether a wild dog stands within a swing of a place, for the swinger's hit feedback.</summary>
    public bool FeralInReach(int zone, Vector2 position, float facing, float reach)
        => LivingFerals(zone).Any(d => (d.Position.X - position.X) * facing is > -10f && (d.Position.X - position.X) * facing < reach + 8f && Math.Abs(d.Position.Y - position.Y) < 18f);

    // A dog that steps in a trap: jaws hold it with its fore paws in them, spikes and glass lame it, and the blow may be the end of it.
    private void TrapFeral(FeralActor dog, TrapState trap, float damage, float holdFactor)
    {
        float hold = FeralRules.TrapHold(trap.Kind) * holdFactor;
        if (hold > 0f)
        {
            dog.HoldLeft = hold;
            dog.Position = trap.Position + new Vector2(dog.FacingRight ? -8f : 8f, -1f);
        }

        dog.LimpLeft = Math.Max(dog.LimpLeft, FeralRules.TrapLimp(trap.Kind));
        StrikeFeral(dog, damage, 0f, -1);
        if (dog.Alive && hold > 0f)
        {
            dog.SetState(FeralState.Held);
        }
    }

    private void StrikeFeral(FeralActor dog, float damage, float knock, int attacker)
    {
        if (PackOf(dog.Zone) is { } pack && packStates.TryGetValue(dog.Zone, out PackState? state))
        {
            HurtFeral(pack, state, dog, damage, knock, attacker);
        }
    }

    // A melee swing at the dogs; returns how many it hit.
    private int HostResolveFeralAttack(int attacker, int zone, Vector2 position, bool right, float damage, float reach, float knock, int maxHits)
    {
        float facing = right ? 1f : -1f;
        int hits = 0;
        foreach (FeralActor dog in LivingFerals(zone).OrderBy(d => d.Position.DistanceTo(position)).ToList())
        {
            if (hits >= maxHits)
            {
                break;
            }

            float dx = (dog.Position.X - position.X) * facing;
            if (dx < -10f || dx > reach + 8f || Math.Abs(dog.Position.Y - position.Y) > 18f)
            {
                continue;
            }

            BroadcastFx(zone, dog.Position + new Vector2(-facing * 4f, -10f), FxKind.Blood);
            StrikeFeral(dog, damage * spawnRandom.Range(0.85f, 1.2f), facing * knock, attacker);
            hits++;
        }

        return hits;
    }

    // Burning ground bites the dogs as it does everything else.
    private void BurnFerals(int zone, Func<Vector2, bool> inside, float damage, int attacker)
    {
        foreach (FeralActor dog in LivingFerals(zone).Where(d => inside(d.Position)).ToList())
        {
            StrikeFeral(dog, damage, 0f, attacker);
        }
    }

    // A friendly dog stands up for its owner: it barks when a pack squares up and snaps at one that comes close.
    private void CompanionsAgainstFerals()
    {
        foreach (DogActor friend in dogActors.Values.Where(d => IsInstanceValid(d) && !d.AtBase && !d.Wild))
        {
            FeralActor? foe = LivingFerals(friend.Zone).Where(d => d.Threatening).MinBy(d => d.Position.DistanceTo(friend.Position));
            if (foe == null)
            {
                continue;
            }

            float apart = Apart(foe.Position, friend.Position);
            if (apart <= DogRules.BiteReach)
            {
                if (friend.TrySnap(foe.Position.X))
                {
                    BroadcastFx(foe.Zone, foe.Position + new Vector2(0f, -10f), FxKind.Blood);
                    StrikeFeral(foe, spawnRandom.Range(DogRules.BiteMin, DogRules.BiteMax), 0f, -1);
                }
            }
            else if (apart < 220f && friend.TryWarn(foe.Position.X))
            {
                DogBarked(friend);
            }
        }
    }

    private Interaction? FeralInteraction(ZoneInfo zone, Vector2 position)
    {
        if (zone.Kind != ZoneKind.Street)
        {
            return null;
        }

        if (MealToThrow() is { } meal && LivingFerals(zone.Id).Where(d => d.Threatening && d.Position.DistanceTo(position) < FeralRules.FeedRange).MinBy(d => d.Position.DistanceTo(position)) is { } dog)
        {
            return new Interaction { Prompt = $"E  Throw the dogs your {ItemCatalog.Get(meal).Name.ToLowerInvariant()}", Primary = TossFood, Icon = ActionIcon.Eat, Anchor = new ActionAnchor(dog.Position, 30f) };
        }

        if (PackOf(zone.Id) is { } pack && !Ferals.Searched(zone.Id) && DenInReach(pack, position) && !DenGuarded(pack))
        {
            return new Interaction { Prompt = "E  Search the dogs' den", Primary = () => SearchDen(pack.Zone), Icon = ActionIcon.Search, Anchor = new ActionAnchor(pack.Den, 18f) };
        }

        return null;
    }

    private static bool DenInReach(FeralPack pack, Vector2 position)
        => Math.Abs(position.X - pack.Den.X) < FeralRules.DenReach && Math.Abs(position.Y - pack.Den.Y) < 22f;

    // A pack on its feet by its den lets nobody rummage; one that is away eating or dead does.
    private bool DenGuarded(FeralPack pack)
        => LivingFerals(pack.Zone).Any(d => d.State is not (FeralState.Eat or FeralState.Flee) && Math.Abs(d.Position.X - pack.Den.X) < FeralRules.DenGuard);

    private string? MealToThrow()
        => DogRules.Food.FirstOrDefault(id => Local.Bag.CountOf(id) > 0);

    private void TossFood()
    {
        if (Local.Dead || Local.Busy || MealToThrow() is not { } meal)
        {
            return;
        }

        for (int slot = 0; slot < Inventory.SlotCount; slot++)
        {
            if (Local.Bag.Slots[slot]?.Id == meal)
            {
                Local.Bag.TakeOne(slot);
                break;
            }
        }

        BagChanged();
        Local.Throw();
        PlayOwn("swing", 0.5f);
        if (IsHost)
        {
            HostFeedFerals(Local.PeerId, meal);
        }
        else
        {
            RpcId(1, nameof(RpcFeedFerals), meal);
        }
    }

    private void HostFeedFerals(int peer, string meal)
    {
        if (!DogRules.IsDogFood(meal) || GetPlayer(peer) is not { } player)
        {
            return;
        }

        if (player.Dead)
        {
            // They fell before the word of the throw arrived, so the food goes back to them.
            SendGrant(peer, meal, 1);
            return;
        }

        FeralActor? dog = LivingFerals(player.Zone).Where(d => d.State != FeralState.Flee && d.Position.DistanceTo(player.Position) < FeralRules.FeedRange + 30f).MinBy(d => d.Position.DistanceTo(player.Position));
        if (dog == null || !packStates.TryGetValue(player.Zone, out PackState? state) || state.Broken > 0f)
        {
            // The dogs left before the throw landed with the host: the food goes back.
            SendGrant(peer, meal, 1);
            return;
        }

        ZoneInfo zone = City.Zones[player.Zone];
        Vector2 landing = GadgetRules.Landing(player.Position, dog.Position.X >= player.Position.X, FeralRules.FeedThrow, point => zone.CanStand(point));
        state.Bait = landing;
        state.Left = FeralRules.FeedSeconds;
        state.Target = -1;
        state.Become(PackMood.Feeding);
        CountLiving("feralsfed");
        ShowFeralBait(player.Zone, player.Position, landing, FeralRules.FeedSeconds, 0f);
        if (HasPeers)
        {
            Rpc(nameof(RpcFeralBait), player.Zone, player.Position, landing, FeralRules.FeedSeconds, 0f);
        }
    }

    private void ShowFeralBait(int zone, Vector2 from, Vector2 to, float lasts, float age)
    {
        // Laid on its street even when that is out of view, so whoever walks in while the pack still eats finds it there.
        EntityParent(zone).AddChild(new FeralBaitNode(() => PlayedSeconds, from, to, lasts, age));
    }

    private void SearchDen(int zone)
    {
        Local.StartWork(FieldUseLook.Gadget("lockpick"), FieldUseLook.BriefSeconds, false);
        if (IsHost)
        {
            HostSearchDen(Local.PeerId, zone);
        }
        else
        {
            RpcId(1, nameof(RpcSearchDen), zone);
        }
    }

    private void HostSearchDen(int peer, int zone)
    {
        if (GetPlayer(peer) is not { Dead: false } player || player.Zone != zone || PackOf(zone) is not { } pack
            || Ferals.Searched(zone) || !DenInReach(pack, player.Position) || DenGuarded(pack))
        {
            return;
        }

        Ferals.Search(zone);
        SendLoot(peer, FeralLoot.Roll(Seed, zone));
        CountLiving("denssearched");
        BroadcastSound("search", zone, pack.Den);
        BroadcastFeralData();
    }

    private FeralData FeralsToSave()
        => Ferals.ToData() with { Broken = packStates.Where(p => p.Value.Broken > 0f).ToDictionary(p => p.Key, p => p.Value.Broken) };

    private void LoadFerals(FeralData? data)
    {
        Ferals.Load(data);
        foreach ((int zone, float left) in data?.Broken ?? [])
        {
            if (left > 0f && PackOf(zone) != null)
            {
                packStates[zone] = new PackState { Broken = Math.Min(left, FeralRules.BrokenSeconds) };
            }
        }
    }

    private void BroadcastFeralData()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcFeralData), JsonSerializer.Serialize(Ferals.ToData()));
        }
    }

    // What a player who has just joined needs that the snapshot does not carry: the dead, the emptied dens and food still lying.
    private void HostSendFerals(int peer)
    {
        RpcId(peer, nameof(RpcFeralData), JsonSerializer.Serialize(Ferals.ToData()));
        foreach ((int zone, PackState state) in packStates)
        {
            if (state.Mood == PackMood.Feeding)
            {
                // Aged past its flight, so it lies there, and lasting that much longer to be eaten up when the host's is.
                RpcId(peer, nameof(RpcFeralBait), zone, state.Bait, state.Bait, state.Left + 1f, 1f);
            }
        }
    }

    private byte[] EncodeFerals()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        FeralActor[] all = feralActors.Values.Where(IsInstanceValid).ToArray();
        writer.Write((short)all.Length);
        foreach (FeralActor dog in all)
        {
            writer.Write(dog.Dog.Id);
            writer.Write(dog.Position.X);
            writer.Write(dog.Position.Y);
            writer.Write((byte)((byte)dog.State | (dog.Limping ? limpBit : 0)));
            writer.Write(dog.FacingRight);
            writer.Write((byte)Math.Clamp((int)(dog.Health / dog.MaxHealth * 255f), 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeFerals(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        feralById ??= FeralPacks.SelectMany(p => p.Dogs.Select(d => (Dog: d, Pack: p))).ToDictionary(e => e.Dog.Id);
        int count = reader.ReadInt16();
        HashSet<int> seen = [];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            byte told = reader.ReadByte();
            FeralState state = (FeralState)(told & ~limpBit);
            bool limps = (told & limpBit) != 0;
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;

            // Only the street in view needs figures; others would be built for nobody to see.
            if (!feralById.TryGetValue(id, out (FeralDog Dog, FeralPack Pack) entry) || entry.Pack.Zone != Local.Zone || !Enum.IsDefined(state))
            {
                continue;
            }

            seen.Add(id);
            if (!feralActors.TryGetValue(id, out FeralActor? dog) || !IsInstanceValid(dog))
            {
                dog = new FeralActor(this, entry.Dog, entry.Pack.Zone, position, true);
                feralActors[id] = dog;
                EntityParent(entry.Pack.Zone).AddChild(dog);
            }

            dog.ApplySnapshot(position, state, right, health * dog.MaxHealth, limps);
        }

        foreach (FeralActor gone in feralActors.Values.Where(d => !seen.Contains(d.Dog.Id)).ToList())
        {
            RemoveFeral(gone);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcFerals(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeFerals(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFeralData(string json)
    {
        if (built && JsonSerializer.Deserialize<FeralData>(json) is { } data)
        {
            Ferals.Load(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFeralBait(int zone, Vector2 from, Vector2 to, float lasts, float age)
    {
        if (built && zone >= 0 && zone < City.Zones.Count)
        {
            ShowFeralBait(zone, from, to, lasts, age);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcFeedFerals(string meal)
    {
        if (IsHost && built)
        {
            HostFeedFerals(Multiplayer.GetRemoteSenderId(), meal);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSearchDen(int zone)
    {
        if (IsHost && built)
        {
            HostSearchDen(Multiplayer.GetRemoteSenderId(), zone);
        }
    }
}
