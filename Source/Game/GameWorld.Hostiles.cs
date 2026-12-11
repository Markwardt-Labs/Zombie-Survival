namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, List<HostileActor>> zoneHostiles = [];

    private readonly List<HostileActor> emptyHostiles = [];

    private readonly List<HostileBand> bands = [];

    private readonly Dictionary<District, HostileBand> campBands = [];

    private int nextHostileId = 1;

    private int nextBandId = 1;

    private float scoutTimer = -1f;

    private float caravanTimer = 300f;

    private float partyCheckTimer;

    private float campTimer;

    private float bandTimer;

    private float hostileSnapshotTimer;

    private bool hostilesSent;

    /// <summary>Gets all hostile survivors by id.</summary>
    public Dictionary<int, HostileActor> Hostiles { get; } = [];

    /// <summary>Gets the camps of the enemy survivors and which of their members were killed.</summary>
    public HostileRoster HostileCamps { get; private set; } = null!;

    /// <summary>Returns the hostile survivors currently in a zone (host only).</summary>
    public IReadOnlyList<HostileActor> HostilesInZone(int zone)
        => zoneHostiles.TryGetValue(zone, out List<HostileActor>? list) ? list : emptyHostiles;

    /// <summary>Returns whether a hostile survivor stands within a swing of a place, for the swinger's hit feedback.</summary>
    public bool HostileInReach(int zone, Vector2 position, float facing, float reach)
        => Hostiles.Values.Any(h => h.Zone == zone && h.Alive && (h.Position.X - position.X) * facing is > -10f && (h.Position.X - position.X) * facing < reach + 8f && Math.Abs(h.Position.Y - position.Y) < 18f);

    private void InitHostiles()
    {
        HostileCamps = new HostileRoster(HostilePlanner.Plan(City.Buildings, City.Sources, Seed, City.DistrictOf, City.Zones));
        Campaign.HeldByHostiles = HostileCamps.Control;
    }

    /// <summary>Runs the enemy survivors: scouts, ambushes, camps and every hostile's own thinking (host only).</summary>
    private void HostHostileTick(float dt)
    {
        zoneHostiles.Clear();
        foreach (HostileActor hostile in Hostiles.Values)
        {
            if (!zoneHostiles.TryGetValue(hostile.Zone, out List<HostileActor>? list))
            {
                list = [];
                zoneHostiles[hostile.Zone] = list;
            }

            list.Add(hostile);
        }

        foreach (HostileActor hostile in Hostiles.Values.ToList())
        {
            hostile.HostThink(dt);
            if (hostile.CorpseExpired)
            {
                RemoveHostile(hostile);
            }
        }

        TickScoutSchedule(dt);
        TickCaravans(dt);
        campTimer -= dt;
        if (campTimer <= 0f)
        {
            campTimer = 1.5f;
            TickCamps();
        }

        bandTimer -= dt;
        if (bandTimer <= 0f)
        {
            bandTimer = 0.5f;
            TickBands(0.5f);
        }

        hostileSnapshotTimer -= dt;
        if (hostileSnapshotTimer <= 0f && HasPeers)
        {
            hostileSnapshotTimer = 1f / 15f;
            if (Hostiles.Count > 0 || hostilesSent)
            {
                hostilesSent = Hostiles.Count > 0;
                Rpc(nameof(RpcHostiles), EncodeHostiles());
            }
        }
    }

    /// <summary>Creates a hostile survivor on the host.</summary>
    public HostileActor SpawnHostile(HostileKind kind, int zone, Vector2 position, HostileBand? band, int? joinedVariant = null)
    {
        int id = nextHostileId++;
        int variant = spawnRandom.Int(0, HostileArt.Variants);
        HostileGang gang = band == null ? HostileGang.None : HostileGangs.Pick(City.Zones[zone].District, band.Kind, Seed, band.Id);
        HostileActor hostile = new(this, id, kind, joinedVariant ?? HostileGangs.Join(variant, gang), zone, false, ZombieGroup) { Position = position, Band = band };
        if (HostileGangs.HoldsPost(gang))
        {
            hostile.HoldsPost = true;
            hostile.Post = position;
        }

        Hostiles[id] = hostile;
        band?.Members.Add(id);
        EntityParent(zone).AddChild(hostile);
        hostile.Position = position;
        return hostile;
    }

    private void RemoveHostile(HostileActor hostile)
    {
        Hostiles.Remove(hostile.Id);
        hostile.Band?.Members.Remove(hostile.Id);
        hostile.QueueFree();
    }

    private IEnumerable<HostileActor> LivingMembers(HostileBand band)
        => band.Members.Select(id => Hostiles.GetValueOrDefault(id)).OfType<HostileActor>().Where(h => h.Alive);

    /// <summary>Sends every close member of a hostile's band after a player.</summary>
    public void AlertBand(HostileActor source, int peer)
    {
        if (source.Band == null)
        {
            return;
        }

        foreach (HostileActor member in LivingMembers(source.Band))
        {
            if (member != source && member.Zone == source.Zone && member.Position.DistanceTo(source.Position) < HostileGangs.AlertRadius(source.Gang) && member.TargetPeer < 0)
            {
                member.AssignTarget(peer);
            }
        }
    }

    /// <summary>Notes that a scout stands at the door of the outpost its band is after.</summary>
    public void OnScoutAtDoor(HostileActor scout, HostileBand band)
    {
        _ = scout;
        band.Arrived = true;
    }

    /// <summary>Resolves a swing of a player at the hostile survivors on the host; returns how many it hit.</summary>
    private int HostResolveHostileAttack(int attacker, int zone, Vector2 position, bool right, float damage, float reach, float knock, int maxHits)
    {
        float facing = right ? 1f : -1f;
        int hits = 0;
        foreach (HostileActor hostile in HostilesInZone(zone).Where(h => h.Alive && Hostiles.ContainsKey(h.Id)).OrderBy(h => h.Position.DistanceTo(position)).ToList())
        {
            if (hits >= maxHits)
            {
                break;
            }

            float dx = (hostile.Position.X - position.X) * facing;
            float dy = Math.Abs(hostile.Position.Y - position.Y);
            if (dx < -10f || dx > reach + 8f || dy > 18f)
            {
                continue;
            }

            bool killed = hostile.TakeHit(damage * spawnRandom.Range(0.85f, 1.2f), new Vector2(facing * knock, 0f), attacker);
            hits++;
            if (!killed)
            {
                BroadcastSound("hostilegrunt", zone, hostile.Position);
            }

            BroadcastFx(zone, hostile.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
            if (killed)
            {
                OnHostileKilled(hostile, attacker);
            }
        }

        return hits;
    }

    /// <summary>Handles a hostile survivor dying: sound, the loot for whoever killed it and, for a camp member, the district being freed.</summary>
    public void OnHostileKilled(HostileActor hostile, int killer)
    {
        NoteProgress(ProgressEvent.HostileKill);
        BroadcastSound("die", hostile.Zone, hostile.Position);
        if (Players.ContainsKey(killer))
        {
            BroadcastScene(WorldSceneKind.LootBag, hostile.Zone, hostile.Position, Players[killer].Position);
            List<(string Id, int Count)> drops = HostileDrops.Roll(SeededRandom.From(Seed, 213, hostile.Id), hostile.Kind, hostile.Weapon, hostile.Gang);
            SendLoot(killer, drops);
        }

        if (hostile.Kind == HostileKind.Leader && hostile.Band is { } band)
        {
            BreakBand(band, killer);
        }

        if (hostile.CampId < 0 || !HostileCamps.Kill(hostile.CampId))
        {
            return;
        }

        BroadcastHostileData();
    }

    // Without its leader a free band runs, one on a post wavers and the wildest crews turn on whoever did it.
    private void BreakBand(HostileBand band, int killer)
    {
        HostileActor? voice = null;
        bool rage = false;
        foreach (int id in band.Members)
        {
            if (Hostiles.TryGetValue(id, out HostileActor? member) && member.LoseLeader(killer) is { } loss)
            {
                voice ??= member;
                rage |= loss == LeaderLoss.Rage;
            }
        }

        if (voice != null)
        {
            BroadcastSound(rage ? "rageyell" : "hostilegrunt", voice.Zone, voice.Position);
        }
    }

    private void TickScoutSchedule(float dt)
    {
        int group = ZombieGroup;
        if (group < HostilePlan.ScoutGroup || Campaign.Outposts.Count == 0 || Players.Count == 0)
        {
            scoutTimer = -1f;
            return;
        }

        if (scoutTimer < 0f)
        {
            scoutTimer = Difficulty.ScoutInterval(HostilePlan.ScoutInterval(group, spawnRandom.Float()));
        }

        scoutTimer -= dt;
        if (scoutTimer > 0f)
        {
            return;
        }

        scoutTimer = -1f;
        List<int> targets = Campaign.Outposts.Where(o => (CampaignState.IsRouteNode(o) || City.Buildings[o].FrontGate >= 0) && !bands.Any(b => b.Kind == HostileBandKind.Scouts && b.Outpost == o)).Order().ToList();
        if (targets.Count > 0)
        {
            SpawnScouts(targets[spawnRandom.Int(0, targets.Count)]);
        }
    }

    /// <summary>Sends two or three scouts at an outpost, spawning in its street a few hundred pixels from the door.</summary>
    public HostileBand? SpawnScouts(int outpost)
    {
        (int street, float doorX) = City.OutpostSpot(outpost);
        HostileBand band = new(nextBandId++, HostileBandKind.Scouts) { Outpost = outpost };
        int count = HostilePlan.ScoutCount(ZombieGroup, spawnRandom.Float());
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, street, new Vector2(doorX, CityMap.LaneY), 420f, 800f);
            if (point != null)
            {
                SpawnHostile(HostileKind.Scout, street, point.Value, band);
            }
        }

        if (band.Members.Count == 0)
        {
            return null;
        }

        bands.Add(band);
        BroadcastCue("drum", 0.6f);
        return band;
    }

    private void TickCaravans(float dt)
    {
        caravanTimer -= dt;
        partyCheckTimer -= dt;
        if (partyCheckTimer > 0f || caravanTimer > 0f || ZombieGroup < HostilePlan.ScoutGroup || bands.Any(b => b.Kind == HostileBandKind.Caravan))
        {
            return;
        }

        partyCheckTimer = 5f;
        foreach (IGrouping<int, PlayerActor> group in Players.Values.Where(p => !p.Dead && !p.IsHiding && City.Zones[p.Zone].Kind == ZoneKind.Street).GroupBy(p => p.Zone))
        {
            List<PlayerActor> party = group.ToList();
            if (HostilePlan.IsParty(party.Select(p => p.Position.X).ToList()) && spawnRandom.Chance(0.3f * AmbushFactor(party)))
            {
                caravanTimer = HostilePlan.CaravanCooldown;
                SpawnCaravan(party);
                return;
            }
        }
    }

    /// <summary>Puts three or four hostile survivors and their leader ahead of a party walking a street.</summary>
    public HostileBand? SpawnCaravan(IReadOnlyList<PlayerActor> party)
    {
        PlayerActor anchor = party[0];
        ZoneInfo zone = City.Zones[anchor.Zone];
        float direction = anchor.FacingRight ? 1f : -1f;
        float center = party.Average(p => p.Position.X);
        float x = center + (direction * spawnRandom.Range(400f, 520f));
        if (x < zone.Floor.Position.X + 40f || x > zone.Floor.End.X - 40f)
        {
            x = center - (direction * spawnRandom.Range(400f, 520f));
        }

        HostileBand band = new(nextBandId++, HostileBandKind.Caravan);
        int count = 1 + HostilePlan.CaravanSize(spawnRandom.Float());
        for (int i = 0; i < count; i++)
        {
            Vector2 point = new(Math.Clamp(x + (i * 22f * direction), CityMap.Margin, zone.Width - CityMap.Margin), CityMap.LaneY + (((i % 3) - 1) * 18f));
            if (!zone.CanStand(point))
            {
                point = new Vector2(point.X, CityMap.LaneY);
            }

            HostileActor hostile = SpawnHostile(i == 0 ? HostileKind.Leader : HostileKind.Raider, anchor.Zone, point, band);
            hostile.AssignTarget(anchor.PeerId);
        }

        bands.Add(band);
        BroadcastCue("drum", 0.8f);
        BroadcastFx(anchor.Zone, anchor.Position, FxKind.Scare);
        return band;
    }

    private void TickCamps()
    {
        int group = ZombieGroup;
        foreach (HostileSpawn spawn in HostileCamps.Camps)
        {
            if (HostileCamps.IsKilled(spawn.CampId) || !HostilePlan.CampActive(spawn.District, group))
            {
                continue;
            }

            HostileActor? existing = Hostiles.Values.FirstOrDefault(h => h.CampId == spawn.CampId);
            bool near = Players.Values.Any(p => !p.Dead && p.Zone == spawn.Street && Math.Abs(p.Position.X - spawn.Position.X) < 1100f);
            if (existing == null && near)
            {
                if (!campBands.TryGetValue(spawn.District, out HostileBand? band))
                {
                    band = new HostileBand(nextBandId++, HostileBandKind.Camp);
                    campBands[spawn.District] = band;
                }

                Vector2 at = spawn.Position;
                // Something may have been set down there since the plan was made, such as an encounter or a barricade.
                ZoneInfo street = City.Zones[spawn.Street];
                if (!street.CanStandBody(at, true))
                {
                    at = street.NearestStandable(at) ?? new Vector2(at.X, CityMap.LaneY);
                }

                HostileActor member = SpawnHostile(spawn.Kind, spawn.Street, at, band);
                member.CampId = spawn.CampId;
                member.Post = at;
            }
            else if (existing != null && existing.Alive && !Players.Values.Any(p => p.Zone == spawn.Street && Math.Abs(p.Position.X - spawn.Position.X) < 1800f))
            {
                RemoveHostile(existing);
            }
        }
    }

    private void TickBands(float dt)
    {
        foreach (HostileBand band in bands.ToList())
        {
            band.Age += dt;
            List<HostileActor> living = LivingMembers(band).ToList();
            if (living.Count == 0)
            {
                bands.Remove(band);
                continue;
            }

            if (band.Leaving)
            {
                foreach (HostileActor member in living.Where(m => !Players.Values.Any(p => !p.Dead && p.Zone == m.Zone && p.Position.DistanceTo(m.Position) < 600f)).ToList())
                {
                    RemoveHostile(member);
                }

                continue;
            }

            if (band.Kind == HostileBandKind.Scouts)
            {
                TickScouts(band, living, dt);
            }
            else if (band.Kind == HostileBandKind.Caravan && (band.Age > 150f || !Players.Values.Any(p => !p.Dead && p.Zone == living[0].Zone && p.Position.DistanceTo(living[0].Position) < 900f)))
            {
                band.Leaving = true;
            }
        }
    }

    private void TickScouts(HostileBand band, List<HostileActor> living, float dt)
    {
        if (!Campaign.Outposts.Contains(band.Outpost))
        {
            band.Leaving = true;
            return;
        }

        if (band.Settled || !band.Arrived)
        {
            band.Arrived = false;
            return;
        }

        band.Arrived = false;
        bool first = band.AtGoal <= 0f;
        band.AtGoal += dt;
        if (CampaignState.IsRouteNode(band.Outpost))
        {
            bool unwatched = first && !PlayerNearNode(band.Outpost);
            if (unwatched || band.AtGoal > HostilePlan.BreakInSeconds)
            {
                ResolveScouts(band, living.Count, broken: !unwatched && !Survivors.IsManned(band.Outpost));
            }

            return;
        }

        BuildingInfo building = City.Buildings[band.Outpost];
        GateInfo gate = City.Gates[building.FrontGate];
        if (first && !PlayerNearOutpost(building))
        {
            ResolveScouts(band, living.Count, broken: false);
            return;
        }

        bool broken = gate.HasDoor && Door(gate.DoorId).Passable;
        if (broken || (!Survivors.IsManned(band.Outpost) && band.AtGoal > HostilePlan.BreakInSeconds))
        {
            ResolveScouts(band, living.Count, broken: true);
        }
    }

    private bool PlayerNearNode(int node)
    {
        (int zone, float x) = City.OutpostSpot(node);
        return Players.Values.Any(p => !p.Dead && p.Zone == zone && Math.Abs(p.Position.X - x) < HostilePlan.PresenceRadius);
    }

    private bool PlayerNearOutpost(BuildingInfo building)
    {
        foreach (PlayerActor player in Players.Values)
        {
            if (player.Dead)
            {
                continue;
            }

            ZoneInfo zone = City.Zones[player.Zone];
            if (zone.IsRoom || zone.IsRoof ? zone.BuildingId == building.Id : zone.Id == building.Street && Math.Abs(player.Position.X - building.DoorX) < HostilePlan.PresenceRadius)
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>Decides a fight at an outpost door: it holds by chance when a keeper watches it, and is lost otherwise.</summary>
    private void ResolveScouts(HostileBand band, int scouts, bool broken)
    {
        band.Settled = true;
        int barricade;
        if (CampaignState.IsRouteNode(band.Outpost))
        {
            barricade = broken ? 0 : FortifiedLevel;
        }
        else
        {
            GateInfo gate = City.Gates[City.Buildings[band.Outpost].FrontGate];
            barricade = broken || !gate.HasDoor ? 0 : Door(gate.DoorId).Barricade;
        }

        float chance = Survivors.IsManned(band.Outpost) ? HostilePlan.HoldChance(Survivors.OutpostWatch(band.Outpost), barricade, scouts) : 0f;
        if (spawnRandom.Chance(chance))
        {
            List<HostileActor> beaten = LivingMembers(band).ToList();
            KeeperVolley(band.Outpost, beaten);
            foreach (HostileActor scout in beaten)
            {
                BroadcastSound("die", scout.Zone, scout.Position);
            }

            BroadcastCue("repelled", 0.6f);
            return;
        }

        TakeOutpost(band.Outpost);
        band.Leaving = true;
        float share = HostilePlan.StealShare(spawnRandom.Float());
        if (share > 0f)
        {
            StealFromBase(share);
        }
    }

    private void StealFromBase(float share)
    {
        int lost = 0;
        foreach (string id in Manor.Stash.Where(s => s.Value > 0).Select(s => s.Key).ToList())
        {
            lost += Manor.Take(id, (int)MathF.Ceiling(Manor.Stash[id] * share));
        }

        if (lost > 0)
        {
            BroadcastManor();
        }
    }

    /// <summary>Makes the enemy take an outpost: the campaign gives it up.</summary>
    private void TakeOutpost(int building)
    {
        LoseOutpost(building);
        if (Campaign.Outposts.Contains(building))
        {
            return;
        }

        HostileCamps.Lost++;
        BroadcastHostileData();
        BroadcastCue("lost");
    }

    private void BroadcastHostileData()
    {
        OnCampaignChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcHostileData), JsonSerializer.Serialize(HostileCamps.ToData()));
        }
    }

    private byte[] EncodeHostiles()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        HostileActor[] all = Hostiles.Values.ToArray();
        writer.Write((short)all.Length);
        foreach (HostileActor hostile in all)
        {
            writer.Write(hostile.Id);
            writer.Write((byte)hostile.Kind);
            writer.Write((byte)hostile.Variant);
            writer.Write((short)hostile.Zone);
            writer.Write(hostile.Position.X);
            writer.Write(hostile.Position.Y);
            writer.Write((byte)hostile.State);
            writer.Write(hostile.FacingRight);
            float fraction = hostile.Alive ? hostile.Health / hostile.MaxHealth : hostile.CorpseAlpha;
            writer.Write((byte)Math.Clamp((int)(fraction * 255f), 0, 255));
            writer.Write((byte)hostile.Blow);
            writer.Write((byte)hostile.Mood);
            writer.Write(hostile.Flashed);
        }

        return stream.ToArray();
    }

    private void DecodeHostiles(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadInt16();
        HashSet<int> seen = [];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            HostileKind kind = (HostileKind)reader.ReadByte();
            if (!Enum.IsDefined(kind))
            {
                kind = HostileKind.Scout;
            }

            int variant = reader.ReadByte();
            int zone = reader.ReadInt16();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            HostileState state = (HostileState)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;
            int blow = reader.ReadByte();
            HostileMood mood = (HostileMood)reader.ReadByte();
            bool flashed = reader.ReadBoolean();
            seen.Add(id);
            if (zone < 0 || zone >= City.Zones.Count || !Enum.IsDefined(state))
            {
                continue;
            }

            if (!Hostiles.TryGetValue(id, out HostileActor? hostile))
            {
                hostile = new HostileActor(this, id, kind, variant, zone, true, ZombieGroup) { Position = position };
                Hostiles[id] = hostile;
                EntityParent(zone).AddChild(hostile);
                hostile.Position = position;
            }

            hostile.SetMood(Enum.IsDefined(mood) ? mood : HostileMood.Steady);
            hostile.ApplySnapshot(position, zone, state, right, health, blow);
            hostile.SetFlashed(flashed);
        }

        foreach (HostileActor gone in Hostiles.Values.Where(h => !seen.Contains(h.Id)).ToList())
        {
            Hostiles.Remove(gone.Id);
            gone.QueueFree();
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcHostiles(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeHostiles(data);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcHostileData(string json)
    {
        HostileData? data = JsonSerializer.Deserialize<HostileData>(json);
        if (data != null && built)
        {
            HostileCamps.Load(data);
            OnCampaignChanged();
        }
    }
}
