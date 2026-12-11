namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, float> hurtCooldowns = [];

    private readonly HashSet<int> spawnedBuildings = [];

    private readonly HashSet<int> clearedBuildings = [];

    private readonly HashSet<int> spawnedRoofs = [];

    private readonly SeededRandom spawnRandom = new(System.Environment.TickCount);

    private PacingDirector director = new(1);

    private int nextZombieId = 1;

    private readonly Dictionary<int, int> chasers = [];

    private readonly Dictionary<int, int> chasePeak = [];

    private readonly Dictionary<int, float> chaseIdle = [];

    private float snapshotTimer;

    private float saveTimer = 90f;

    private float despawnTimer;

    /// <summary>Gets the looks along the way that the zombies of one tick share.</summary>
    public CrowdBudget CrowdLooks { get; } = new(CrowdRules.LooksPerTick, 0.5f);

    /// <summary>Gets the route searches that the zombies of one tick share.</summary>
    public CrowdBudget CrowdRoutes { get; } = new(CrowdRules.RoutesPerTick, 1.5f);

    private int kills;

    /// <summary>Gets the current stage of the pacing cycle.</summary>
    public DirectorPhase Phase { get; private set; } = DirectorPhase.Grace;

    /// <summary>Gets how many horde zombies are still alive.</summary>
    public int HordeAlive => Zombies.Values.Count(z => z.Horde && z.Alive);

    private void HostTick(float dt)
    {
        using (StartupTrace.Begin("zombies index"))
        {
            IndexZombies();
            CountChasers(dt);
        }

        using (StartupTrace.Begin("zombies think"))
        {
            CrowdLooks.NewTick();
            CrowdRoutes.NewTick();
            foreach (ZombieActor zombie in Zombies.Values.ToList())
            {
                zombie.HostThink(dt);
                if (zombie.CorpseExpired)
                {
                    RemoveZombie(zombie);
                }
            }
        }

        TickCorpseLimit(dt);
        TickThinOut(dt);
        TickPlaceGuard(dt);
        foreach (int peer in hurtCooldowns.Keys.ToList())
        {
            hurtCooldowns[peer] = Math.Max(0, hurtCooldowns[peer] - dt);
        }

        using (StartupTrace.Begin("zombies director"))
        {
            HandleDirector(dt);
        }

        using (StartupTrace.Begin("zombies hazards and lairs"))
        {
            TickHazards(dt);
            TickLairs(dt);
            TickBricks(dt);
        }

        despawnTimer -= dt;
        if (despawnTimer <= 0f)
        {
            despawnTimer = 3f;
            using (StartupTrace.Begin("zombies despawn far"))
            {
                DespawnFar();
            }
        }

        snapshotTimer -= dt;
        if (snapshotTimer <= 0f && HasPeers)
        {
            snapshotTimer = 1f / 15f;
            SendZombieSnapshot();
        }

        saveTimer -= dt;
        if (saveTimer <= 0f)
        {
            saveTimer = 90f;
            SaveGame();
        }
    }

    private void IndexZombies()
    {
        zoneZombies.Clear();
        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (!zoneZombies.TryGetValue(zombie.Zone, out List<ZombieActor>? list))
            {
                list = [];
                zoneZombies[zombie.Zone] = list;
            }

            list.Add(zombie);
        }
    }

    private void HandleDirector(float dt)
    {
        int outdoors = Players.Values.Count(p => !p.Dead && City.Zones[p.Zone].IsStreetLike);
        List<DirectorEvent> events = director.Update(dt, HordeAlive + hordeEntries.Count(e => e.Active), outdoors, hordeProfile);
        foreach (DirectorEvent directorEvent in events)
        {
            switch (directorEvent.Kind)
            {
                case DirectorEventKind.PhaseChanged:
                    Phase = (DirectorPhase)directorEvent.Count;
                    BroadcastPhase();
                    break;
                case DirectorEventKind.SpawnSkirmish:
                    SpawnSkirmish(Campaign.Beacon == BeaconPhase.Won ? Math.Max(1, directorEvent.Count / 3) : Difficulty.Zombies(ZombieRoster.Scale(directorEvent.Count, ZombieGroup, directorEvent.Count + 4, DeepestDistrict(), Players.Count)));
                    break;
                case DirectorEventKind.Scream when Campaign.Beacon != BeaconPhase.Won:
                    BroadcastScream(NextHorde());
                    break;
                case DirectorEventKind.SpawnHorde when Campaign.Beacon != BeaconPhase.Won:
                    StartHorde(hordeSpec ?? RollHorde());
                    break;
                case DirectorEventKind.HordeEnded:
                    DisperseHorde();
                    BroadcastHordeGone();
                    break;
            }
        }

        TickHorde(dt);
    }

    /// <summary>Asks to let a zombie give up its chase; refused when too few of the group after the same player would be left.</summary>
    public bool TryGiveUp(ZombieActor zombie)
    {
        int peer = zombie.TargetPeer;
        if (!chasers.TryGetValue(peer, out int count) || !PursuitMeter.GroupAllowsGivingUp(count, chasePeak.GetValueOrDefault(peer)))
        {
            return false;
        }

        chasers[peer] = count - 1;
        return true;
    }

    private void CountChasers(float dt)
    {
        chasers.Clear();
        foreach (ZombieActor zombie in Zombies.Values)
        {
            if (zombie.Pursuing)
            {
                chasers[zombie.TargetPeer] = chasers.GetValueOrDefault(zombie.TargetPeer) + 1;
            }
        }

        foreach ((int peer, int count) in chasers)
        {
            chasePeak[peer] = Math.Max(chasePeak.GetValueOrDefault(peer), count);
            chaseIdle[peer] = 0f;
        }

        foreach (int peer in chasePeak.Keys.ToList())
        {
            if (chasers.ContainsKey(peer))
            {
                continue;
            }

            chaseIdle[peer] = chaseIdle.GetValueOrDefault(peer) + dt;
            if (chaseIdle[peer] > 15f)
            {
                chasePeak.Remove(peer);
                chaseIdle.Remove(peer);
            }
        }
    }

    /// <summary>After a horde, a few of its zombies stay in the area and the rest drift away one by one.</summary>
    private void DisperseHorde()
    {
        ClearHordePlan();
        List<ZombieActor> survivors = Zombies.Values.Where(z => z.Horde && z.Alive).ToList();
        int stay = Math.Min(survivors.Count, Math.Clamp(survivors.Count / 6, 2, 6));
        foreach (ZombieActor zombie in survivors)
        {
            zombie.Horde = false;
            zombie.Aggro = false;
        }

        foreach (ZombieActor zombie in survivors.OrderBy(_ => spawnRandom.Float()).Skip(stay))
        {
            zombie.Leaving = true;
            zombie.LeaveDelay = spawnRandom.Range(2f, 60f);
        }
    }

    /// <summary>Returns the district of the player who has come furthest, which sets how many zombies a skirmish or horde brings.</summary>
    private District DeepestDistrict()
        => Players.Values.Where(p => !p.Dead).Select(p => City.Zones[p.Zone].District).DefaultIfEmpty(District.Suburbs).Max();

    private ZombieKind RollKind(ZombieSetting setting, int zone)
        => ZombieRoster.Roll(City.Zones[zone].District, setting, ZombieGroup, spawnRandom.Float());

    private void SpawnSkirmish(int count)
    {
        PlayerActor[] targets = Players.Values.Where(p => !p.Dead && City.Zones[p.Zone].IsStreetLike).ToArray();
        if (targets.Length == 0 || Zombies.Count(z => z.Value.Alive && City.Zones[z.Value.Zone].IsStreetLike) > CoopRules.ScaleCap(70, Players.Count))
        {
            return;
        }

        PlayerActor anchor = spawnRandom.Pick(targets);
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, anchor.Zone, anchor.Position, 340, 520);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(ZombieSetting.Street, anchor.Zone), anchor.Zone, point.Value);
            zombie.Aggro = true;
            SpawnPack(zombie, true);
        }
    }

    // Brings the rest of a pack along with its lead, a few steps apart (host only).
    private void SpawnPack(ZombieActor lead, bool aggro)
    {
        int size = ZombieRoster.PackSize(lead.Kind, spawnRandom.Float());
        for (int i = 1; i < size; i++)
        {
            Vector2 offset = new(spawnRandom.Range(-34f, 34f), 0f);
            // A mate of the pack does not come out of the inside of a wreck.
            Vector2 at = City.Zones[lead.Zone].NearestStandable(lead.Position + offset, 40f) ?? lead.Position;
            ZombieActor mate = SpawnZombie(lead.Kind, lead.Zone, at);
            mate.Aggro = aggro;
            mate.Horde = lead.Horde;
        }
    }

    /// <summary>Creates a zombie on the host.</summary>
    public ZombieActor SpawnZombie(ZombieKind kind, int zone, Vector2 position, int? variant = null)
    {
        position = KeepFrontageClear(zone, position);
        int id = nextZombieId++;
        int look = SeededRandom.From(id, 4).Int(0, 5);
        int outfit = ZombieRoster.OutfitOf(kind) ?? ZombieOutfits.Roll(City.Zones[zone].District, kind, SeededRandom.From(id, 41).Float());
        ZombieActor zombie = new(this, id, kind, variant ?? ZombieOutfits.Variant(outfit, look), zone, false, ZombieGroup) { Position = position };
        Zombies[id] = zombie;
        EntityParent(zone).AddChild(zombie);
        zombie.Position = position;
        if (kind is ZombieKind.Lurker or ZombieKind.Gnawer && City.Zones[zone].IsStreetLike)
        {
            zombie.MakeDormant(false);
        }

        return zombie;
    }

    private void RemoveZombie(ZombieActor zombie)
    {
        Zombies.Remove(zombie.Id);
        // Drawing code reads the zone lists between two indexings, so a freed body may not stay in them. The list is replaced, not changed, for whoever is walking it.
        foreach ((int zone, List<ZombieActor> list) in zoneZombies)
        {
            if (list.Contains(zombie))
            {
                zoneZombies[zone] = [.. list.Where(z => z != zombie)];
                break;
            }
        }

        zombie.QueueFree();
    }

    private void DespawnFar()
    {
        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            // Yards and floors are not swept by distance, so without this a raider let go in the base would stay for good.
            if (zombie is { Withdrawn: true, Leaving: true, Alive: true, Pursuing: false } && !SeenByAnyone(zombie, null))
            {
                RemoveZombie(zombie);
                continue;
            }

            if (!City.Zones[zombie.Zone].IsStreetLike || zombie.Horde || zombie.Aggro || zombie.Elite || migrants.Contains(zombie.Id) || (zombie.State == ZombieState.Dormant && zombie.Kind is not (ZombieKind.Lurker or ZombieKind.Gnawer)) || zombie.State == ZombieState.Dead)
            {
                continue;
            }

            float seen = zombie.Leaving && zombie.LeaveDelay <= 0f ? 560f : 1100f;
            bool near = Players.Values.Any(p => p.Zone == zombie.Zone && p.Position.DistanceTo(zombie.Position) < seen);
            if (!near)
            {
                RemoveZombie(zombie);
            }
        }

        foreach (ZombieActor zombie in Zombies.Values.ToList())
        {
            if (City.Zones[zombie.Zone].IsStreetLike && zombie.Aggro && !zombie.Horde && !zombie.Elite && zombie.State == ZombieState.Wander)
            {
                zombie.Aggro = false;
            }
        }
    }

    /// <summary>Places the zombies of a building the first time someone goes inside.</summary>
    public void HostEnsureSpawned(BuildingInfo building)
    {
        if (building.IsManor || IsPlaceBuilding(building.Id))
        {
            return;
        }

        HostEnsureElite(building);
        if (!spawnedBuildings.Add(building.Id) || clearedBuildings.Contains(building.Id))
        {
            return;
        }

        SeededRandom random = spawnRandom;
        List<ZoneInfo> rooms = building.Rooms.Select(id => City.Zones[id]).ToList();
        int group = ZombieGroup;
        District district = City.Zones[building.Street].District;
        bool startBlock = InfestationRules.IsStartBlock(City, building);
        Infestation infestation = InfestationRules.Effective(building.Infestation, startBlock);
        int count = infestation switch
        {
            Infestation.Few => Difficulty.Zombies(ZombieRoster.Scale(InfestationRules.PlainCount(random.Int(2, 5), rooms, startBlock), group, 7, district, Players.Count)),
            Infestation.Hidden => Difficulty.Zombies(ZombieRoster.Scale(InfestationRules.PlainCount(random.Int(2, 5), rooms, startBlock), group, 7, district, Players.Count)),
            Infestation.Horde => Difficulty.Zombies(ZombieRoster.Scale(InfestationRules.HordeCount(rooms, group), group, 24, district, Players.Count)),
            _ => 0,
        };
        HashSet<(int Zone, int Prop)> hidden = [];
        for (int i = 0; i < count; i++)
        {
            ZoneInfo room = rooms[random.Weighted(rooms.Select(r => r.Width * r.Height).ToList())];
            ZombieKind kind = infestation == Infestation.Horde && i == 0 && random.Chance(0.35f)
                ? ZombieKind.Brute
                : ZombieRoster.Roll(district, ZombieSetting.Building, group, random.Float());
            float clearance = room.Id == rooms[0].Id ? 150f : 90f;
            Vector2? point = null;
            for (int attempt = 0; attempt < 30 && point == null; attempt++)
            {
                Vector2? candidate = room.FreePoint(random, 20, room.Width - 20);
                if (candidate != null && room.Gates.All(g => room.Arrival(g).DistanceTo(candidate.Value) > clearance))
                {
                    point = candidate;
                }
            }

            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(kind, room.Id, point.Value);
            zombie.HomeBuilding = building.Id;
            if (infestation == Infestation.Hidden && i < Math.Max(2, count - 1))
            {
                PlacedProp? prop = room.Props.FirstOrDefault(p => p.Def.Hiding && !hidden.Contains((room.Id, p.Index)));
                if (prop != null)
                {
                    hidden.Add((room.Id, prop.Index));
                    zombie.Position = new Vector2(prop.X, Math.Min(prop.FootY + 6, room.Floor.End.Y - 4));
                    zombie.HidingProp = prop.Index;
                    zombie.MakeDormant(true);
                }
                else
                {
                    zombie.MakeDormant(false);
                }
            }

            if (ZombieRoster.Ambushes(kind) && zombie.State != ZombieState.Dormant)
            {
                zombie.MakeDormant(ZombieRoster.HidesInDark(kind));
            }
        }
    }

    /// <summary>Places the few zombies of a roof the first time someone comes up. They belong to no building, so they never keep it from counting as cleared, and they keep clear of the stair hut and the ladder.</summary>
    public void HostEnsureRoofSpawned(ZoneInfo roof)
    {
        if (!roof.IsRoof || !spawnedRoofs.Add(roof.Id) || clearedBuildings.Contains(roof.BuildingId))
        {
            return;
        }

        SeededRandom random = spawnRandom;
        int group = ZombieGroup;
        int count = RoofPlan.ZombieCount(random.Float(), Players.Count);
        for (int i = 0; i < count; i++)
        {
            ZombieKind kind = group >= 4 && random.Chance(0.25f) ? ZombieKind.Crawler : ZombieKind.Walker;
            for (int attempt = 0; attempt < 30; attempt++)
            {
                Vector2? candidate = roof.FreePoint(random, 30, roof.Width - 30);
                if (candidate != null && roof.Gates.All(g => roof.Arrival(g).DistanceTo(candidate.Value) > 160f))
                {
                    SpawnZombie(kind, roof.Id, candidate.Value);
                    break;
                }
            }
        }
    }

    /// <summary>Called when a zombie springs out at a player.</summary>
    public void OnAmbush(ZombieActor zombie)
        => BroadcastFx(zombie.Zone, zombie.Position, FxKind.Scare);

    /// <summary>Wakes the hidden zombies of a searched piece of furniture.</summary>
    public void HostSearchTriggers(ZoneInfo zone, ContainerInfo container, int peer)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.Zone == zone.Id && z.State == ZombieState.Dormant && z.HidingProp == container.PropIndex).ToList())
        {
            zombie.Wake();
            zombie.AssignTarget(peer);
            BroadcastFx(zombie.Zone, zombie.Position, FxKind.Scare);
        }
    }

    /// <summary>Resolves a melee swing on the host.</summary>
    public int HostResolveAttack(int attacker, int zone, Vector2 position, bool right, string itemId)
    {
        (itemId, string mods) = ModRules.Split(itemId);
        ItemDef? def = itemId.Length > 0 && ItemCatalog.Exists(itemId) ? ItemCatalog.Get(itemId) : null;
        int melee = SkillsOf(attacker).Level(SkillKind.Melee);
        float damage = (def?.Damage ?? Unarmed.Damage) * Campaign.DamageMultiplier * SkillRules.MeleeDamage(melee) * ModRules.MeleeDamage(mods);
        float reach = (def?.Reach ?? Unarmed.Reach) + Campaign.ReachBonus;
        float knock = (def?.Knockback ?? Unarmed.Knockback) * ModRules.Knockback(mods);
        int maxHits = def == null ? Unarmed.MaxHits : def.Style is WeaponStyle.FireAxe or WeaponStyle.Machete or WeaponStyle.Bat or WeaponStyle.HockeyStick ? 3 : 2;
        maxHits += SkillRules.ExtraTargets(melee);
        MeleeEffect? effect = WeaponEffectRules.Of(itemId);
        float facing = right ? 1f : -1f;
        float behind = SkillRules.Whirlwind(melee) ? -(reach + 8f) : -10f;
        int hits = 0;
        int xp = 0;
        foreach (ZombieActor zombie in ZombieList(zone).Where(z => z.Targetable).OrderBy(z => z.Position.DistanceTo(position)).ToList())
        {
            float dx = (zombie.Position.X - position.X) * facing;
            float dy = Math.Abs(zombie.Position.Y - position.Y);
            if (dx < behind || dx > reach + 8f || dy > 18f)
            {
                continue;
            }

            float dealt = damage * spawnRandom.Range(0.85f, 1.2f);
            bool killed = zombie.TakeHit(dealt, new Vector2(facing * knock, 0), attacker);
            hits++;
            xp += SkillRules.HitXp + (killed ? SkillRules.KillXp : 0);
            BroadcastFx(zone, zombie.Position + new Vector2(-facing * 4, -22), zombie.Stats.Armor > 0f && dealt < ZombieStats.HeavyHit ? ZombieRules.Soaked(zombie.Kind) : HitSprayRules.Melee(def?.Style ?? WeaponStyle.None, right));
            if (killed)
            {
                OnZombieKilled(zombie);
            }
            else if (effect is { } edge)
            {
                ApplyWeaponEffect(zombie, edge, attacker, itemId == "stunprod" ? "zap" : itemId == "scythe" ? "scythecut" : "thud");
            }

            if (hits >= maxHits)
            {
                break;
            }
        }

        StrikeHazards(zone, position, right, reach);
        if (hits < maxHits)
        {
            int dogs = HostResolveFeralAttack(attacker, zone, position, right, damage, reach, knock, maxHits - hits);
            hits += dogs;
            xp += dogs * SkillRules.HitXp;
        }

        if (hits < maxHits)
        {
            int hostile = HostResolveHostileAttack(attacker, zone, position, right, damage, reach, knock, maxHits - hits);
            hits += hostile;
            xp += hostile * SkillRules.HitXp;
        }

        if (hits > 0)
        {
            ShareSound(HitSoundRules.Hit(def?.Style ?? WeaponStyle.None), zone, position + new Vector2(facing * reach * 0.5f, 0f), attacker);
        }

        if (xp > 0)
        {
            HostGrantXp(attacker, SkillKind.Melee, xp);
        }

        return hits;
    }

    private void OnZombieKilled(ZombieActor zombie)
    {
        kills++;
        NoteKill(zombie.Kind);
        BroadcastSound(SoundPicks.Death(zombie.Kind), zombie.Zone, zombie.Position);
        if (ZombieTellRules.FallsHeavily(zombie.Kind))
        {
            BroadcastSound("bosscollapse", zombie.Zone, zombie.Position);
        }

        if (zombie.Kind is ZombieKind.Bloater or ZombieKind.Rotter or ZombieKind.Miasma)
        {
            SpawnHazard(HazardKind.Gas, zombie.Zone, zombie.Position);
            if (zombie.Kind == ZombieKind.Rotter)
            {
                BroadcastSound("rotterburst", zombie.Zone, zombie.Position);
            }
        }
        else if (zombie.Kind == ZombieKind.Sludge)
        {
            SpawnHazard(HazardKind.Acid, zombie.Zone, zombie.Position);
            BroadcastSound("sludgesquelch", zombie.Zone, zombie.Position);
        }
        else if (zombie.Kind == ZombieKind.Burned)
        {
            SpawnHazard(HazardKind.Fire, zombie.Zone, zombie.Position);
        }
        else if (zombie.Kind == ZombieKind.Grinder)
        {
            ShockWave(zombie.Zone, zombie.Position);
        }

        HostEliteKilled(zombie);
        HostContractKill(zombie);
        if (zombie.HordeLeader)
        {
            BreakHorde();
        }

        if (zombie.HomeBuilding >= 0 && !Zombies.Values.Any(z => z.HomeBuilding == zombie.HomeBuilding && z.Alive))
        {
            MarkBuildingCleared(zombie.HomeBuilding);
        }
    }

    /// <summary>Called on the swinging machine when the blow of a local attack lands.</summary>
    public void OnLocalAttackHit(PlayerActor player)
    {
        if (player.HeldRanged != null)
        {
            return;
        }

        string item = ModRules.Encode(player.Bag.Equipped);
        ItemDef? def = player.Bag.Equipped?.Def;
        float reach = (def?.Reach ?? Unarmed.Reach) + Campaign.ReachBonus;
        float facing = player.FacingRight ? 1f : -1f;
        bool willHit = Zombies.Values.Any(z => z.Zone == player.Zone && z.Targetable && z.Visible && (z.Position.X - player.Position.X) * facing is > -10f && (z.Position.X - player.Position.X) * facing < reach + 8f && Math.Abs(z.Position.Y - player.Position.Y) < 18f) || HostileInReach(player.Zone, player.Position, facing, reach) || FeralInReach(player.Zone, player.Position, facing, reach);
        if (IsHost)
        {
            HostResolveAttack(player.PeerId, player.Zone, player.Position, player.FacingRight, item);
        }
        else
        {
            RpcId(1, nameof(RpcAttack), player.Zone, player.Position, player.FacingRight, item);
        }

        if (willHit)
        {
            WeaponStyle blow = def?.Style ?? WeaponStyle.None;
            PlaySound(HitSoundRules.Hit(blow), player.Position, player.Zone, HitSoundRules.Volume(blow));
            ItemStack? held = player.Bag.Equipped;
            if (def != null && !RangedRules.IsRanged(def.Id))
            {
                player.Bloody(45f);
            }

            float ownSave = SkillRules.WearSaved(Skills.Level(SkillKind.Melee)) + GearRules.WearSaved(player.Bag.CountOf);
            float benchSave = ProjectGoods.WhetstoneWearSaved(Campaign.HasProject(BaseProjects.WhetstoneBench));
            float wearRoll = GD.Randf();
            if (wearRoll >= ownSave + benchSave && player.Bag.Wear(1))
            {
                PlayOwn("break");
                player.Pulse(TellPulse.Snap);
            }
            else if (held != null && held.Durability > 0 && FigureTellRules.WearStage(held.Durability / (float)Math.Max(1, ModRules.MaxDurability(held))) is int stage and > 0)
            {
                player.Pulse(TellPulse.Chip, stage * 2);
            }

            BagChanged();
        }
    }

    /// <summary>Hurts a player, wherever their machine is.</summary>
    public void HurtPlayer(PlayerActor player, float damage, float directionX)
    {
        if (hurtCooldowns.GetValueOrDefault(player.PeerId) > 0f)
        {
            return;
        }

        hurtCooldowns[player.PeerId] = 0.5f;
        ShareSound("hurt", player.Zone, player.Position, player.PeerId);
        if (!player.Dead && !player.Protected)
        {
            BroadcastFx(player.Zone, player.Position + new Vector2(-directionX * 3f, -22f), FxKind.Blood);
        }
        if (player.IsLocal)
        {
            ApplyLocalHurt(damage, directionX);
        }
        else
        {
            RpcId(player.PeerId, nameof(RpcHurt), damage, directionX);
        }
    }

    private void ApplyLocalHurt(float damage, float directionX)
    {
        if (Local.Dead)
        {
            return;
        }

        Local.Hurt(Difficulty.Damage(damage * (1f - ArmorReduction()) * Vitals.Damage), directionX);
        AbsorbWithArmor(damage);
        Hud.Flash(new Color(0.8f, 0.05f, 0.05f, 0.35f));
        PlaySound("hurt", Local.Position, Local.Zone, 0.8f);
        Shake(2.2f, 0.2f);
    }

    /// <summary>Applies damage to a door on the host.</summary>
    public void BashDoor(int doorId, int zone, float damage, Vector2 position)
    {
        DoorState door = Door(doorId);
        bool broke = door.Hit(damage);
        door.Press(Time.GetTicksMsec() / 1000.0);
        CallFromBash(doorId, zone, position);
        SyncBrace(doorId);
        BroadcastDoor(doorId);
        BroadcastSound(damage >= ZombieRules.SledgeDamage ? "sledge" : "bash", zone, position);
        BroadcastFx(zone, position + new Vector2(0, -16), FxKind.Wood);
        if (broke)
        {
            BroadcastSound("crash", zone, position);
            BroadcastFx(zone, position + new Vector2(-10f, -20f), FxKind.Wood);
            BroadcastFx(zone, position + new Vector2(10f, -20f), FxKind.Wood);
        }
    }

    /// <summary>Applies damage to the manor gate on the host.</summary>
    public void BashGate(int zone, float damage, Vector2 position)
    {
        bool broke = Manor.HitGate(damage);
        gatePress.Press(Time.GetTicksMsec() / 1000.0);
        BroadcastSound("bash", zone, position);
        if (Manor.WallLevel >= 1)
        {
            ZombieActor? nearest = Zombies.Values.Where(z => z.Zone == zone && z.Targetable).OrderBy(z => z.Position.DistanceTo(position)).FirstOrDefault();
            if (nearest != null && nearest.Position.DistanceTo(position) < 20f && nearest.TakeHit(6f, Vector2.Zero, -1))
            {
                OnZombieKilled(nearest);
            }
        }

        gateDirty = true;
        if (broke)
        {
            BroadcastSound("crash", zone, position);
            BroadcastManor();
        }
    }

    private bool gateDirty;

    /// <summary>The bit of the kind byte in a snapshot that marks an elite; the kinds only use the low seven bits.</summary>
    private static readonly int eliteBit = 0x80;

    private static readonly int leaderBit = 0x40;

    private byte[] EncodeZombies()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        ZombieActor[] visible = Zombies.Values.Where(z => !z.InHiding).ToArray();
        writer.Write((short)visible.Length);
        foreach (ZombieActor zombie in visible)
        {
            writer.Write(zombie.Id);
            writer.Write((byte)((byte)zombie.Kind | (zombie.Elite ? eliteBit : 0) | (zombie.HordeLeader ? leaderBit : 0)));
            writer.Write((byte)zombie.Variant);
            writer.Write((short)zombie.Zone);
            writer.Write(zombie.Position.X);
            writer.Write(zombie.Position.Y);
            writer.Write((byte)zombie.State);
            writer.Write(zombie.FacingRight);
            writer.Write((byte)Math.Clamp((int)(zombie.Health / zombie.MaxHealth * 255f), 0, 255));
            writer.Write(zombie.TellBits);
            writer.Write(zombie.ActBits);
        }

        return stream.ToArray();
    }

    private void DecodeZombies(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadInt16();
        HashSet<int> seen = [];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            byte kindByte = reader.ReadByte();
            bool elite = (kindByte & eliteBit) != 0;
            bool leader = (kindByte & leaderBit) != 0;
            ZombieKind kind = (ZombieKind)(kindByte & ~(eliteBit | leaderBit));
            if (!Enum.IsDefined(kind))
            {
                kind = ZombieKind.Walker;
            }

            int variant = reader.ReadByte();
            int zone = reader.ReadInt16();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            ZombieState state = (ZombieState)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;
            ushort tellBits = reader.ReadUInt16();
            byte actBits = reader.ReadByte();
            seen.Add(id);
            if (zone < 0 || zone >= City.Zones.Count)
            {
                continue;
            }

            if (!Zombies.TryGetValue(id, out ZombieActor? zombie))
            {
                zombie = new ZombieActor(this, id, kind, variant, zone, true) { Position = position };
                Zombies[id] = zombie;
                EntityParent(zone).AddChild(zombie);
                zombie.Position = position;
            }

            if (elite)
            {
                zombie.ShowElite();
            }

            zombie.HordeLeader = leader;
            zombie.ApplySnapshot(position, zone, state, right, health);
            zombie.ApplyTellBits(tellBits);
            zombie.ApplyActBits(actBits);
        }

        foreach (ZombieActor gone in Zombies.Values.Where(z => !seen.Contains(z.Id)).ToList())
        {
            RemoveZombie(gone);
        }
    }

    // The same blow shows the same spray of drops and the same stain on every peer.
    private static int FxSeed(int zone, Vector2 position, FxKind kind)
        => unchecked((zone * 73856093) ^ ((int)(position.X * 4f) * 19349663) ^ ((int)(position.Y * 4f) * 83492791) ^ ((int)kind * 2654435));

    private void SpawnFxLocal(int zone, Vector2 position, FxKind kind, bool facingRight = true)
    {
        if (zone != Local.Zone)
        {
            // Every machine keeps the blood of floors it is not watching too, or a joined player finds clean ground where the host sees a fight.
            if (HitSprayRules.IsBlood(kind))
            {
                HoldParent(zone).AddChild(BurstEffect.Landed(kind, new SeededRandom(FxSeed(zone, position, kind)), position, zone));
            }

            return;
        }

        if (kind == FxKind.Scare)
        {
            Shake(3.5f, 0.3f);
            PlaySound("scare", position, zone, 1f);
            Hud.Flash(new Color(1f, 1f, 1f, 0.18f));
            return;
        }

        if (kind == FxKind.AlarmLamp)
        {
            ShowAlarmLamp(zone, position);
            return;
        }

        if (StuckAmmo.Shows(kind, out string? piece, out bool recovers))
        {
            EntityParent(zone).AddChild(new StuckAmmo(position, recovers, (position.X % 3f) - 1f, () => Local != null && Local.Zone == zone ? Local.Position : null, piece));
            return;
        }

        BurstEffect burst = new(kind, new SeededRandom(FxSeed(zone, position, kind))) { Position = position, Zone = zone };
        if (kind == FxKind.Breath && !facingRight)
        {
            burst.Scale = new Vector2(-1f, 1f);
        }

        if (kind == FxKind.Puff)
        {
            float puff = ZombieAlertRules.PuffScale(WeatherRules.NoiseFactor(eventKind));
            burst.Scale = new Vector2(puff, puff);
        }

        EntityParent(zone).AddChild(burst);
    }
}
