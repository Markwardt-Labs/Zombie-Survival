namespace Markwardt.ZombieSurvival;

public partial class GameWorld : INpcWorld
{
    private static readonly float npcAbsentSeconds = 10f;

    private readonly Dictionary<int, NpcBody> npcBodies = [];

    private readonly Dictionary<int, List<NpcBody>> zoneNpcs = [];

    private readonly List<NpcBody> emptyNpcs = [];

    private readonly Dictionary<int, double> npcSeen = [];

    private readonly Dictionary<string, (int Version, IReadOnlyList<EncounterFigure> People)> encounterPeople = [];

    private Dictionary<int, NpcState> npcPuppets = [];

    private readonly Dictionary<int, CrewDownSave> savedCrewDown = [];

    private float npcRefreshTimer;

    private float npcSnapshotTimer;

    /// <summary>Returns whether a zombie that can hunt is within a range of a point in a zone; calm people drop their idle poses for it.</summary>
    public bool ZombieNearPost(int zone, Vector2 position, float range)
        => ZombieList(zone).Any(z => z.Targetable && z.Position.DistanceTo(position) < range);

    IReadOnlyList<IThreatSource> INpcWorld.Threats(int zone)
        => ZombieList(zone);

    bool INpcWorld.CanMove(int zone, Vector2 from, Vector2 to)
        => CanWalkLiving(zone, from, to, false);

    void INpcWorld.Strike(NpcBody body)
        => NpcStrike(body);

    void INpcWorld.Sound(string name, Vector2 position, int zone)
        => PlaySound(name, position, zone);

    /// <summary>Returns the simulated people in a zone that zombies may hunt (host only): traders, strangers, the people of places and encounters and recruits at work, while a player is in the zone.</summary>
    public IReadOnlyList<NpcBody> NpcsInZone(int zone)
        => zoneNpcs.TryGetValue(zone, out List<NpcBody>? list) ? list : emptyNpcs;

    /// <summary>Returns what is known of a person who is fighting, running or dead, or null when they are calm at their post. The host reads its bodies, the other machines the last snapshot.</summary>
    public NpcState? NpcStateOf(int key)
    {
        if (IsHost)
        {
            return npcBodies.TryGetValue(key, out NpcBody? body) && (body.Engaged || body.Dead) ? body : null;
        }

        return npcPuppets.GetValueOrDefault(key) is { } puppet && (puppet.Engaged || puppet.Dead) ? puppet : null;
    }

    /// <summary>Returns the share of health a person has left, one for somebody unhurt or unknown, so their figure can show their wounds even when they are calm again.</summary>
    public float NpcHealthOf(int key)
    {
        if (IsHost)
        {
            return npcBodies.TryGetValue(key, out NpcBody? body) ? body.HealthFraction : 1f;
        }

        return npcPuppets.GetValueOrDefault(key)?.HealthFraction ?? 1f;
    }

    /// <summary>Returns whether a person is dead, so they cannot be talked to and their figure only lies there.</summary>
    public bool NpcDead(int key)
        => Survivors.HasFallen(key) || NpcStateOf(key) is { Dead: true };

    /// <summary>Returns whether a person lies knocked down for a while, so they cannot be talked to.</summary>
    public bool NpcDown(int key)
        => NpcStateOf(key) is { Down: true };

    /// <summary>Returns how much fighting strength the friends of a person add: players, party members, survivors and other people close to the place, each counting less the farther they stand (host only).</summary>
    public float AllyPower(int zone, Vector2 at, int exceptKey)
    {
        float total = 0f;
        foreach (PlayerActor player in Players.Values)
        {
            if (!player.Dead && player.Zone == zone && !player.IsHiding)
            {
                total += NpcRules.PlayerPower * NpcRules.AllyWeight(Math.Abs(player.Position.X - at.X));
            }
        }

        foreach (PartyActor member in PartyInZone(zone))
        {
            if (!member.Down && member.Targetable && member.QuarryKey != exceptKey)
            {
                total += member.Power * NpcRules.AllyWeight(Math.Abs(member.Position.X - at.X));
            }
        }

        foreach (SurvivorActor survivor in SurvivorsInZone(zone))
        {
            if (survivor.QuarryKey != exceptKey)
            {
                total += survivor.Power * NpcRules.AllyWeight(Math.Abs(survivor.Position.X - at.X));
            }
        }

        foreach (NpcBody body in NpcsInZone(zone))
        {
            if (body.Key != exceptKey && !body.Spec.Helpless)
            {
                total += body.Power * NpcRules.AllyWeight(Math.Abs(body.Position.X - at.X));
            }
        }

        return total;
    }

    /// <summary>Returns how many zombies in a zone other than one go after a human now, so a pack can spread over the people around a player.</summary>
    public int CountHunters(int zone, int key, ZombieActor except)
    {
        int count = 0;
        foreach (ZombieActor zombie in ZombieList(zone))
        {
            if (zombie != except && zombie.HuntKey == key && zombie.Targetable)
            {
                count++;
            }
        }

        return count;
    }

    /// <summary>Applies a zombie's blow to a simulated person on the host.</summary>
    public void HurtNpc(NpcBody body, float damage, float directionX)
    {
        if (!IsHost || !body.Targetable)
        {
            return;
        }

        bool killed = body.Hurt(damage, directionX);
        BroadcastFx(body.Zone, body.Position + new Vector2(0f, -22f), FxKind.Blood);
        BroadcastSound("hurt", body.Zone, body.Position);
        if (killed)
        {
            NpcDied(body);
        }
    }

    /// <summary>Resolves a swing of a simulated person on the host: the nearest zombie in front of them takes the damage of their weapon.</summary>
    public void NpcStrike(NpcBody body)
    {
        if (!IsHost || body.Dead)
        {
            return;
        }

        float facing = body.FacingRight ? 1f : -1f;
        ZombieActor? hit = null;
        float nearest = float.MaxValue;
        foreach (ZombieActor zombie in ZombieList(body.Zone))
        {
            float dx = (zombie.Position.X - body.Position.X) * facing;
            if (!zombie.Targetable || dx < -10f || dx > SurvivorDefenseRules.Reach + 8f || Math.Abs(zombie.Position.Y - body.Position.Y) > 16f || !Zombies.ContainsKey(zombie.Id))
            {
                continue;
            }

            if (Math.Abs(dx) < nearest)
            {
                nearest = Math.Abs(dx);
                hit = zombie;
            }
        }

        if (hit == null)
        {
            return;
        }

        bool killed = hit.TakeHit(body.Spec.Profile.Damage(spawnRandom.Float()), new Vector2(facing * 40f, 0f), -1);
        BroadcastFx(body.Zone, hit.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
        BroadcastSound("hit", body.Zone, body.Position);
        if (killed)
        {
            OnZombieKilled(hit);
        }
    }

    /// <summary>Records the death of a simulated person and what depends on them (host only): a recruit leaves the roster with their job, a trader's stall packs up soon, and everyone is told.</summary>
    private void NpcDied(NpcBody body)
    {
        if (!Survivors.Fall(body.Key))
        {
            return;
        }

        switch (body.Spec.Kind)
        {
            case NpcKind.Crew:
                RememberFallen(body.Zone, body.Position, Survivors.Find(body.Spec.Member)?.Name ?? string.Empty);
                Survivors.Remove(body.Spec.Member);
                break;
            case NpcKind.Trader:
                if (trader != null && trader.Id == NpcKeys.IdOf(body.Key))
                {
                    trader.Left = Math.Min(trader.Left, NpcRules.BodySeconds);
                }

                break;
        }

        BroadcastSurvivors();
        BroadcastSound("die", body.Zone, body.Position);
    }

    /// <summary>Records that a party member was killed: they leave the roster for good (host only).</summary>
    private void PartyDied(PartyActor actor)
    {
        if (!IsHost)
        {
            return;
        }

        Survivors.Fall(NpcKeys.Of(NpcKind.Crew, actor.Id));
        RememberFallen(actor.Zone, actor.Position, actor.MemberName);
        Survivors.Remove(actor.Id);
        BroadcastFx(actor.Zone, actor.Position + new Vector2(0f, -22f), FxKind.Blood);
        BroadcastSound("die", actor.Zone, actor.Position);
        RemovePartyActor(actor.Id);
        BroadcastSurvivors();
    }

    /// <summary>Keeps a body for every simulated person in the zones players are in, thinks for each and sends the ones that are fighting, running or dead (host only).</summary>
    private void HostNpcTick(float dt)
    {
        npcRefreshTimer -= dt;
        if (npcRefreshTimer <= 0f)
        {
            npcRefreshTimer = 1f;
            RefreshNpcs();
        }

        zoneNpcs.Clear();
        foreach (NpcBody body in npcBodies.Values.ToList())
        {
            if (!npcSeen.TryGetValue(body.Zone, out double seen) || PlayedSeconds - seen > npcAbsentSeconds)
            {
                if (body.Dead || !body.Engaged)
                {
                    npcBodies.Remove(body.Key);
                }

                continue;
            }

            body.Tick(dt);
            if (body.Dead && body.DeadAge > NpcRules.BodySeconds)
            {
                body.Retired = true;
                npcBodies.Remove(body.Key);
                continue;
            }

            if (!body.Targetable)
            {
                continue;
            }

            if (!zoneNpcs.TryGetValue(body.Zone, out List<NpcBody>? list))
            {
                list = [];
                zoneNpcs[body.Zone] = list;
            }

            list.Add(body);
        }

        npcSnapshotTimer -= dt;
        if (npcSnapshotTimer <= 0f && HasPeers)
        {
            npcSnapshotTimer = 0.1f;
            Rpc(nameof(RpcNpcFigures), EncodeNpcs());
        }
    }

    private List<CrewDownSave> CrewDownToSave()
        => npcBodies.Values.Where(b => b.Spec.Kind == NpcKind.Crew && b.Down)
            .Select(b => new CrewDownSave { Key = b.Key, Zone = b.Zone, X = b.Position.X, Y = b.Position.Y, DownFor = b.DownFor })
            .Concat(savedCrewDown.Values.Where(s => !npcBodies.ContainsKey(s.Key)))
            .OrderBy(s => s.Key).ToList();

    private void LoadCrewDown(IEnumerable<CrewDownSave> crew)
    {
        foreach (CrewDownSave lain in crew)
        {
            savedCrewDown[lain.Key] = lain;
        }
    }

    private void RefreshNpcs()
    {
        foreach (int zone in Players.Values.Select(p => p.Zone).Distinct().ToList())
        {
            npcSeen[zone] = PlayedSeconds;
            foreach (NpcSpec spec in NpcSpecsIn(zone))
            {
                if (npcBodies.TryGetValue(spec.Key, out NpcBody? existing))
                {
                    existing.Rehome(spec);
                }
                else if (!Survivors.HasFallen(spec.Key))
                {
                    NpcBody body = new(this, spec);
                    if (savedCrewDown.Remove(spec.Key, out CrewDownSave? lain))
                    {
                        body.LieDown(lain.Zone == spec.Zone ? new Vector2(lain.X, lain.Y) : spec.Home, lain.DownFor);
                    }

                    npcBodies[spec.Key] = body;
                }
            }
        }
    }

    /// <summary>Returns the simulated people who belong in a zone now: the person of each special location, the trader at the stall, strangers, the people of street encounters and the recruits at work in the base.</summary>
    private IEnumerable<NpcSpec> NpcSpecsIn(int zone)
    {
        if (placesByZone.TryGetValue(zone, out List<SpecialPlan>? places))
        {
            foreach (SpecialPlan plan in places)
            {
                yield return new NpcSpec(NpcKeys.Of(NpcKind.Resident, plan.Location.Id), NpcKind.Resident, zone, plan.Position, NpcRules.ProfileOf(NpcKind.Resident));
                foreach (HandPlan hand in plan.Hands)
                {
                    yield return new NpcSpec(hand.Hand.NpcKey, NpcKind.Hand, zone, hand.Position, NpcRules.ProfileOf(NpcKind.Hand));
                }
            }
        }

        if (trader != null && trader.Zone == zone)
        {
            yield return new NpcSpec(NpcKeys.Of(NpcKind.Trader, trader.Id), NpcKind.Trader, zone, trader.Position, NpcRules.ProfileOf(NpcKind.Trader));
        }

        foreach ((StrangerSpot spot, _) in strangers.Where(s => s.Spot.Zone == zone))
        {
            yield return new NpcSpec(NpcKeys.Of(NpcKind.Stranger, spot.Id), NpcKind.Stranger, zone, spot.Position, NpcRules.ProfileOf(NpcKind.Stranger));
        }

        if (StreetEncounters != null && City.Zones[zone].Kind == ZoneKind.Street)
        {
            foreach (EncounterPlan plan in StreetEncounters.InZone(zone))
            {
                IReadOnlyList<EncounterFigure> people = EncounterPeople(plan);
                for (int i = 0; i < people.Count; i++)
                {
                    yield return new NpcSpec(NpcKeys.OfEncounter(zone, plan.Index, i), NpcKind.Encounter, zone, people[i].Foot, NpcRules.ProfileOf(NpcKind.Encounter), -1, people[i].Clip == AnimClip.Hurt);
                }
            }
        }

        ZoneInfo info = City.Zones[zone];
        List<SurvivorMember> crew = CrewWanted(info);
        Dictionary<int, Vector2> spots = CrewSpots(info, crew, lighting.Cycle.Hour);
        foreach (SurvivorMember member in crew)
        {
            yield return new NpcSpec(NpcKeys.Of(NpcKind.Crew, member.Id), NpcKind.Crew, zone, spots[member.Id], NpcRules.ProfileOf(NpcKind.Crew, member.Trade), member.Id, false, member.Specialist != null);
        }
    }

    /// <summary>Returns the people an encounter shows now, drawn once for each state of it.</summary>
    private IReadOnlyList<EncounterFigure> EncounterPeople(EncounterPlan plan)
    {
        EncounterState state = StreetEncounters.State(plan);
        if (encounterPeople.TryGetValue(plan.Key, out (int Version, IReadOnlyList<EncounterFigure> People) cached) && cached.Version == state.Version)
        {
            return cached.People;
        }

        IReadOnlyList<EncounterFigure> people = EncounterRegistry.Of(plan.Kind).Draw(plan, state).Figures;
        encounterPeople[plan.Key] = (state.Version, people);
        return people;
    }

    /// <summary>Returns whether a street encounter has a person who died, which closes whatever the person was doing for the players.</summary>
    private bool EncounterHasFallen(EncounterPlan plan)
    {
        IReadOnlyList<EncounterFigure> people = EncounterPeople(plan);
        for (int i = 0; i < people.Count; i++)
        {
            if (NpcDead(NpcKeys.OfEncounter(plan.Zone, plan.Index, i)))
            {
                return true;
            }
        }

        return false;
    }

    private byte[] EncodeNpcs()
    {
        // The calm but hurt go along too, so their wounds show on every machine.
        List<NpcBody> shown = npcBodies.Values.Where(b => b.Engaged || b.Dead || WoundArt.Stage(b.HealthFraction) > 0).OrderByDescending(b => b.Engaged || b.Dead).Take(byte.MaxValue).ToList();
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.Write((byte)shown.Count);
        foreach (NpcBody body in shown)
        {
            writer.Write(body.Key);
            writer.Write((short)body.Zone);
            writer.Write(body.Position.X);
            writer.Write(body.Position.Y);
            writer.Write((byte)body.Clip);
            writer.Write(body.FacingRight);
            writer.Write(body.Serial);
            writer.Write((byte)Math.Clamp((int)(body.HealthFraction * 255f), 0, 255));
            writer.Write(body.Dead);
            writer.Write(body.Engaged);
            writer.Write(body.Down);
            writer.Write((byte)Math.Clamp((int)body.DownFor, 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeNpcs(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadByte();
        Dictionary<int, NpcState> next = [];
        for (int i = 0; i < count; i++)
        {
            NpcState state = new()
            {
                Key = reader.ReadInt32(),
                Zone = reader.ReadInt16(),
                Position = new Vector2(reader.ReadSingle(), reader.ReadSingle()),
                Clip = (AnimClip)reader.ReadByte(),
                FacingRight = reader.ReadBoolean(),
                Serial = reader.ReadByte(),
                HealthFraction = reader.ReadByte() / 255f,
            };
            state.Dead = reader.ReadBoolean();
            state.Engaged = reader.ReadBoolean();
            state.Down = reader.ReadBoolean();
            state.DownFor = reader.ReadByte();
            next[state.Key] = state;
        }

        npcPuppets = next;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcNpcFigures(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeNpcs(data);
        }
    }
}
