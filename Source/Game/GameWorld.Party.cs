namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, PartyActor> partyActors = [];

    private readonly Dictionary<int, List<PartyActor>> zoneParty = [];

    private readonly List<PartyActor> emptyParty = [];

    private readonly Dictionary<string, bool> partyHold = [];

    private readonly Dictionary<int, PartySave> partyStates = [];

    private float partySyncTimer;

    private float partySnapshotTimer;

    private float partyClientTimer;

    /// <summary>Gets the survivors travelling with players, by roster id.</summary>
    public IReadOnlyDictionary<int, PartyActor> PartyActors => partyActors;

    /// <summary>Returns the party members in a zone (host only).</summary>
    public IReadOnlyList<PartyActor> PartyInZone(int zone)
        => zoneParty.TryGetValue(zone, out List<PartyActor>? list) ? list : emptyParty;

    /// <summary>Returns the player a party follows, or null when they are not in the game.</summary>
    public PlayerActor? PartyLeader(string name)
        => Players.Values.FirstOrDefault(p => p.DisplayName == name);

    /// <summary>Returns whether a zone is a room of the base building.</summary>
    public bool AtBase(int zone)
        => Campaign.Base >= 0 && City.Zones[zone].IsRoom && City.Zones[zone].BuildingId == Campaign.Base;

    /// <summary>Returns the party of the local player as name, health fraction, whether downed and whether holding.</summary>
    public List<(string Name, float Fraction, bool Down, bool Holding)> LocalParty()
        => partyActors.Values.Where(a => a.Leader == Local.DisplayName).OrderBy(a => a.Id).Select(a => (a.MemberName, a.Health / PartyRules.MaxHealth, a.Down, a.Holding)).ToList();

    /// <summary>Returns the share of the ambush chance left for players walking together: each member of a party standing with the leader halves it.</summary>
    public float AmbushFactor(IReadOnlyList<PlayerActor> players)
    {
        float guard = 0f;
        foreach (PartyActor member in partyActors.Values)
        {
            PlayerActor? leader = players.FirstOrDefault(p => p.DisplayName == member.Leader);
            if (!member.Down && member.Targetable && leader != null && leader.Zone == member.Zone && Math.Abs(leader.Position.X - member.Position.X) <= 500f)
            {
                guard += PartyRules.GuardValue(member.Trade);
            }
        }

        return PartyRules.AmbushFactor(guard);
    }

    /// <summary>Tells the local player's party to hold its ground or follow again.</summary>
    public void TogglePartyHold()
    {
        List<(string Name, float Fraction, bool Down, bool Holding)> party = LocalParty();
        if (party.Count == 0)
        {
            return;
        }

        SetPartyHold(!party.Any(m => m.Holding));
    }

    /// <summary>Tells the local player's party to hold its ground (true) or follow (false).</summary>
    public void SetPartyHold(bool hold)
    {
        if (LocalParty().Count == 0)
        {
            return;
        }

        PlayCue("call", 0.6f);
        if (IsHost)
        {
            partyHold[Local.DisplayName] = hold;
        }
        else
        {
            RpcId(1, nameof(RpcPartyHold), hold);
        }
    }

    /// <summary>Runs the party on the host: makes the figures match the roster, thinks for each and sends their state.</summary>
    private void HostPartyTick(float dt)
    {
        zoneParty.Clear();
        foreach (PartyActor member in partyActors.Values)
        {
            if (!zoneParty.TryGetValue(member.Zone, out List<PartyActor>? list))
            {
                list = [];
                zoneParty[member.Zone] = list;
            }

            list.Add(member);
        }

        partySyncTimer -= dt;
        if (partySyncTimer <= 0f)
        {
            partySyncTimer = 0.5f;
            SyncPartyActors();
        }

        foreach (PartyActor member in partyActors.Values.ToList())
        {
            if (partyActors.ContainsKey(member.Id))
            {
                member.Holding = partyHold.GetValueOrDefault(member.Leader);
                member.HostThink(dt);
            }
        }

        partySnapshotTimer -= dt;
        if (partySnapshotTimer <= 0f && HasPeers && partyActors.Count > 0)
        {
            partySnapshotTimer = 0.1f;
            Rpc(nameof(RpcParty), EncodeParty());
        }
    }

    /// <summary>Keeps the host's figures in step with the roster: members with the party role whose leader is in the game stand beside the leader.</summary>
    private void SyncPartyActors()
    {
        HashSet<int> wanted = [];
        foreach (IGrouping<string, SurvivorMember> group in Survivors.Members.Where(m => m.Role == SurvivorRole.Party && m.Leader.Length > 0).OrderBy(m => m.Id).GroupBy(m => m.Leader))
        {
            PlayerActor? leader = PartyLeader(group.Key);
            if (leader == null)
            {
                continue;
            }

            int slot = 0;
            foreach (SurvivorMember member in group.Take(PartyRules.MaxMembers))
            {
                wanted.Add(member.Id);
                if (partyActors.TryGetValue(member.Id, out PartyActor? existing))
                {
                    existing.Slot = slot;
                    existing.Dress(member);
                }
                else
                {
                    SpawnPartyActor(member, leader, slot);
                }

                slot++;
            }
        }

        foreach (int id in partyActors.Keys.Where(id => !wanted.Contains(id)).ToList())
        {
            // One whose leader has left the game comes back as they were; one sent home does not.
            if (Survivors.Find(id) is { Role: SurvivorRole.Party } gone && PartyLeader(gone.Leader) == null)
            {
                partyStates[id] = partyActors[id].ToSave();
            }

            RemovePartyActor(id);
        }

        foreach (int id in partyStates.Keys.Where(id => Survivors.Find(id) is not { Role: SurvivorRole.Party }).ToList())
        {
            partyStates.Remove(id);
        }
    }

    private List<PartySave> PartyToSave()
        => partyActors.Values.Where(a => !a.Dead).Select(a => a.ToSave())
            .Concat(partyStates.Values.Where(s => !partyActors.ContainsKey(s.Member) && Survivors.Find(s.Member) is { Role: SurvivorRole.Party }))
            .OrderBy(s => s.Member).ToList();

    private List<string> HoldingToSave()
        => partyHold.Where(h => h.Value && Survivors.Members.Any(m => m.Role == SurvivorRole.Party && m.Leader == h.Key)).Select(h => h.Key).Order(StringComparer.Ordinal).ToList();

    private void LoadPartyState(IEnumerable<PartySave> members, IEnumerable<string> holding)
    {
        foreach (PartySave save in members)
        {
            partyStates[save.Member] = save;
        }

        foreach (string leader in holding)
        {
            partyHold[leader] = true;
        }
    }

    private void SpawnPartyActor(SurvivorMember member, PlayerActor leader, int slot)
    {
        PartyActor actor = new(this, member, false) { Zone = leader.Zone, Slot = slot };
        Vector2 spot = PartyRules.FollowGoal(leader.Position, leader.Position + new Vector2(-1f, 0f), leader.FacingRight, slot);
        if (!City.Zones[leader.Zone].CanStand(spot))
        {
            spot = leader.Position;
        }

        if (partyStates.Remove(member.Id, out PartySave? saved))
        {
            actor.Restore(saved);
            // Only one who lies or holds stays where they were; the others come along beside the leader.
            Vector2 left = new(saved.X, saved.Y);
            if ((saved.Down || partyHold.GetValueOrDefault(member.Leader)) && saved.Zone >= 0 && saved.Zone < City.Zones.Count && City.Zones[saved.Zone].CanStand(left))
            {
                EnsureView(saved.Zone);
                actor.Zone = saved.Zone;
                spot = left;
            }
        }

        partyActors[member.Id] = actor;
        EntityParent(actor.Zone).AddChild(actor);
        actor.Position = spot;
    }

    private void RemovePartyActor(int id)
    {
        if (partyActors.Remove(id, out PartyActor? actor))
        {
            // Zombies read the zone lists before the next party tick rebuilds them, so a freed figure may not stay in them. The list is replaced, not changed, for whoever is walking it.
            foreach ((int zone, List<PartyActor> list) in zoneParty)
            {
                if (list.Contains(actor))
                {
                    zoneParty[zone] = [.. list.Where(a => a != actor)];
                    break;
                }
            }

            actor.GetParent()?.RemoveChild(actor);
            actor.QueueFree();
        }
    }

    /// <summary>Takes a member out of the party and sends them back to the base idle (host only).</summary>
    public void PartyLeave(PartyActor actor)
    {
        if (!IsHost)
        {
            return;
        }

        RemovePartyActor(actor.Id);
        if (Survivors.TrySetRole(actor.Id, SurvivorRole.Idle))
        {
            BroadcastSurvivors();
        }
    }

    /// <summary>Moves a member through a gate to the paired gate in the next zone, a little apart from the others.</summary>
    public void PartyCross(PartyActor actor, GateInfo gate)
    {
        GateInfo target = City.Other(gate);
        ZoneInfo zone = City.Zones[target.ZoneId];
        EnsureView(zone.Id);
        float side = actor.Slot % 2 == 0 ? -8f : 8f;
        Vector2 arrival = zone.Arrival(target) + (target.Side.Inward * (actor.Slot * 10f)) + new Vector2(side * Math.Abs(target.Side.Inward.Y), side * Math.Abs(target.Side.Inward.X));
        if (!zone.CanStand(arrival))
        {
            arrival = zone.Arrival(target);
        }

        actor.Teleport(zone.Id, arrival);
        BroadcastSound("door", zone.Id, arrival);
    }

    /// <summary>Resolves a swing of a party member on the host: zombies and hostile survivors in front of them take 8 to 14 damage.</summary>
    public void PartyStrike(PartyActor actor)
    {
        if (!IsHost)
        {
            return;
        }

        float facing = actor.FacingRight ? 1f : -1f;
        int leaderPeer = PartyLeader(actor.Leader)?.PeerId ?? -1;
        int hits = 0;
        int maxHits = 2;
        foreach (ZombieActor zombie in ZombieList(actor.Zone).Where(z => z.Targetable && Zombies.ContainsKey(z.Id)).OrderBy(z => z.Position.DistanceTo(actor.Position)).ToList())
        {
            float dx = (zombie.Position.X - actor.Position.X) * facing;
            if (dx < -10f || dx > PartyRules.Reach + 8f || Math.Abs(zombie.Position.Y - actor.Position.Y) > 16f)
            {
                continue;
            }

            bool killed = zombie.TakeHit(PartyRules.Damage(spawnRandom.Float()), new Vector2(facing * 40f, 0f), -1);
            hits++;
            BroadcastFx(actor.Zone, zombie.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
            if (killed)
            {
                OnZombieKilled(zombie);
            }

            if (hits >= maxHits)
            {
                break;
            }
        }

        foreach (HostileActor hostile in HostilesInZone(actor.Zone).Where(h => h.Alive && Hostiles.ContainsKey(h.Id)).OrderBy(h => h.Position.DistanceTo(actor.Position)).ToList())
        {
            if (hits >= maxHits)
            {
                break;
            }

            float dx = (hostile.Position.X - actor.Position.X) * facing;
            if (dx < -10f || dx > PartyRules.Reach + 8f || Math.Abs(hostile.Position.Y - actor.Position.Y) > 16f)
            {
                continue;
            }

            bool killed = hostile.TakeHit(PartyRules.Damage(spawnRandom.Float()), new Vector2(facing * 40f, 0f), leaderPeer);
            hits++;
            BroadcastFx(actor.Zone, hostile.Position + new Vector2(-facing * 4f, -22f), FxKind.Blood);
            if (killed)
            {
                OnHostileKilled(hostile, leaderPeer);
            }
        }

        if (hits < maxHits)
        {
            hits += HostResolveFeralAttack(-1, actor.Zone, actor.Position, actor.FacingRight, PartyRules.Damage(spawnRandom.Float()), PartyRules.Reach, 40f, maxHits - hits);
        }

        if (hits > 0)
        {
            BroadcastSound("hit", actor.Zone, actor.Position);
        }
    }

    /// <summary>Applies a zombie's blow to a party member on the host.</summary>
    public void HurtParty(PartyActor actor, float damage, float directionX)
    {
        bool downed = actor.Hurt(damage, directionX);
        BroadcastFx(actor.Zone, actor.Position + new Vector2(0f, -22f), FxKind.Blood);
        BroadcastSound("hurt", actor.Zone, actor.Position);
        if (actor.Dead)
        {
            PartyDied(actor);
        }
        else if (downed)
        {
            BroadcastSound("call", actor.Zone, actor.Position);
        }
    }

    /// <summary>Keeps the party figures matching the roster on clients and shows the party on the HUD.</summary>
    private void UpdateParty(float dt)
    {
        if (!IsHost)
        {
            partyClientTimer -= dt;
            if (partyClientTimer <= 0f)
            {
                partyClientTimer = 0.5f;
                foreach (int id in partyActors.Keys.ToList())
                {
                    if (Survivors.Find(id) is not { Role: SurvivorRole.Party })
                    {
                        RemovePartyActor(id);
                    }
                }
            }
        }

        Hud.SetParty(LocalParty());
    }

    private byte[] EncodeParty()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.Write((byte)partyActors.Count);
        foreach (PartyActor member in partyActors.Values)
        {
            writer.Write(member.Id);
            writer.Write((short)member.Zone);
            writer.Write(member.Position.X);
            writer.Write(member.Position.Y);
            writer.Write((byte)member.WireClip);
            writer.Write(member.FacingRight);
            writer.Write((byte)Math.Clamp((int)(member.Health / PartyRules.MaxHealth * 255f), 0, 255));
            writer.Write((byte)((member.Down ? 1 : 0) | (member.Holding ? 2 : 0)));
            writer.Write((byte)Math.Clamp((int)member.DownedFor, 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeParty(byte[] data)
    {
        using MemoryStream stream = new(data);
        using BinaryReader reader = new(stream);
        int count = reader.ReadByte();
        HashSet<int> seen = [];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadInt32();
            int zone = reader.ReadInt16();
            Vector2 position = new(reader.ReadSingle(), reader.ReadSingle());
            AnimClip clip = (AnimClip)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f;
            int flags = reader.ReadByte();
            float lain = reader.ReadByte();
            if (zone < 0 || zone >= City.Zones.Count || Survivors.Find(id) is not { Role: SurvivorRole.Party } member)
            {
                continue;
            }

            seen.Add(id);
            if (!partyActors.TryGetValue(id, out PartyActor? actor))
            {
                actor = new PartyActor(this, member, true) { Zone = zone };
                partyActors[id] = actor;
                EntityParent(zone).AddChild(actor);
                actor.Position = position;
            }

            actor.Dress(member);
            actor.ApplySnapshot(position, zone, clip, right, health, (flags & 1) != 0, (flags & 2) != 0, lain);
        }

        foreach (int id in partyActors.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            RemovePartyActor(id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPartyHold(bool hold)
    {
        if (IsHost && built && Players.TryGetValue(Multiplayer.GetRemoteSenderId(), out PlayerActor? player))
        {
            partyHold[player.DisplayName] = hold;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcParty(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeParty(data);
        }
    }
}
