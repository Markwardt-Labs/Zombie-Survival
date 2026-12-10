namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, PetActor> petActors = [];

    private readonly Dictionary<int, PetActor> wildPets = [];

    private readonly Dictionary<string, PetOwnerState> petOwners = [];

    private readonly Dictionary<int, IReadOnlyList<PetSpot>> petSpots = [];

    private readonly Dictionary<int, (int Zone, Vector2 Position)?> petBaseSpots = [];

    private int petBaseOf = -2;

    private int petVersionSeen = -1;

    private int petZoneSeen = -1;

    private float petSyncTimer;

    private float petDangerTimer;

    private double petCalledAt = -100.0;

    private int petLabelId = -1;

    private ulong petLabelFrame;

    /// <summary>Gets the befriended pets of the game: cosmetic company that follows a player or lives at the base. It is separate from the dogs.</summary>
    public PetRoster Pets { get; } = new();

    /// <summary>Gets whether a fight is near the local player, which makes every pet near them hide until it is over.</summary>
    public bool PetLocalDanger { get; private set; }

    /// <summary>Gets the id of the pet whose name is shown because the action marker is on it, or minus one.</summary>
    public int PetLabelId => Engine.GetProcessFrames() - petLabelFrame <= 2 ? petLabelId : -1;

    /// <summary>Gets the figures of the pets that follow someone or live at the base, in the zone of the local player.</summary>
    public IReadOnlyDictionary<int, PetActor> PetFigures => petActors;

    /// <summary>Returns the strays of a zone, planned the first time they are asked for.</summary>
    public IReadOnlyList<PetSpot> StraysIn(int zoneId)
    {
        if (!petSpots.TryGetValue(zoneId, out IReadOnlyList<PetSpot>? spots))
        {
            spots = PetPlanner.ForZone(City, Seed, City.Zones[zoneId], DogSpots.Where(d => d.Zone == zoneId).Select(d => d.Position));
            petSpots[zoneId] = spots;
        }

        return spots;
    }

    /// <summary>Returns the stray with an id, or null. The id says which zone it lives in.</summary>
    public PetSpot? FindStray(int id)
    {
        int zone = id / PetPlanner.IdsPerZone;
        return id >= 0 && zone < City.Zones.Count ? StraysIn(zone).FirstOrDefault(s => s.Id == id) : null;
    }

    /// <summary>Lets a pet make its soft idle sound, when nothing is going on: no fight near, no horde, the player is close and the last call was a while ago. Pets make no noise zombies can hear.</summary>
    public void PetCall(PetActor pet)
    {
        if (Local == null || pet.Zone != Local.Zone || pet.Position.DistanceTo(Local.Position) > 260f || Phase is DirectorPhase.Warning or DirectorPhase.Horde || !PetRules.MayCall(PetLocalDanger, (float)(playTime - petCalledAt)))
        {
            return;
        }

        petCalledAt = playTime;
        PlaySound(PetRules.Voice(pet.Species), pet.Position, pet.Zone, PetRules.CallVolume);
    }

    private void UpdatePets(float dt)
    {
        if (Local == null)
        {
            return;
        }

        foreach (PetOwnerState owner in petOwners.Values)
        {
            owner.Update(dt);
        }

        petSyncTimer -= dt;
        if (petSyncTimer <= 0f || Pets.Version != petVersionSeen || Local.Zone != petZoneSeen)
        {
            SyncPets();
        }

        petDangerTimer -= dt;
        if (petDangerTimer <= 0f)
        {
            petDangerTimer = 0.3f;
            UpdatePetDanger();
        }
    }

    private void UpdatePetDanger()
    {
        IReadOnlyList<ZombieActor> zombies = ZombiesInZone(Local.Zone);
        List<FeralActor> ferals = LivingFerals(Local.Zone).Where(d => d.Threatening).ToList();
        bool Near(Vector2 at)
            => zombies.Any(z => z.State is ZombieState.Chase or ZombieState.Attack && z.Position.DistanceTo(at) <= PetRules.DangerRadius)
                || ferals.Any(d => d.Position.DistanceTo(at) <= PetRules.DangerRadius);

        bool any = zombies.Count > 0 || ferals.Count > 0;
        PetLocalDanger = any && Near(Local.Position);
        foreach (PetOwnerState owner in petOwners.Values)
        {
            owner.Danger = owner.Player.Zone == Local.Zone && any && Near(owner.Player.Position);
        }
    }

    // Brings the figures of the pets in step with the roster: a figure for each pet that belongs in the zone of the local player, none for the rest.
    private void SyncPets()
    {
        petSyncTimer = 0.4f;
        petVersionSeen = Pets.Version;
        petZoneSeen = Local.Zone;
        if (petBaseOf != Campaign.Base)
        {
            petBaseOf = Campaign.Base;
            petBaseSpots.Clear();
        }

        SyncOwners();
        HashSet<int> wanted = [];
        Dictionary<string, int> indexes = [];
        int slot = 0;
        foreach (PetMember member in Pets.Members)
        {
            int zone;
            Vector2 at;
            PetOwnerState? owner = null;
            if (member.AtBase)
            {
                (int Zone, Vector2 Position)? post = PetBaseSpot(slot++);
                if (post == null)
                {
                    continue;
                }

                (zone, at) = post.Value;
            }
            else
            {
                if (!petOwners.TryGetValue(member.Owner, out owner))
                {
                    continue;
                }

                zone = owner.Player.Zone;
                at = owner.Player.Position;
            }

            if (zone != Local.Zone)
            {
                continue;
            }

            wanted.Add(member.Id);
            int index = owner == null ? 0 : indexes.GetValueOrDefault(member.Owner);
            if (!petActors.TryGetValue(member.Id, out PetActor? actor))
            {
                actor = new PetActor(this, member.Id, member.Species, member.Variant, member.Name, false);
                petActors[member.Id] = actor;
                EntityParent(zone).AddChild(actor);
                actor.Walker = owner;
                actor.Index = index;
                actor.Home = at;
                if (wildPets.Remove(member.Id, out PetActor? stray))
                {
                    // The stray that was just befriended trots over to its new owner from where it sat.
                    actor.Arrive(zone, stray.Position, 0f, true);
                    stray.QueueFree();
                    PlaySound(PetRules.Voice(member.Species), actor.Position, zone, 0.5f);
                }
                else
                {
                    actor.Arrive(zone, BehindOwner(owner, at, index), owner == null ? 0f : 0.2f + (index * 0.15f), false);
                }
            }
            else if (actor.Zone != zone)
            {
                actor.GetParent()?.RemoveChild(actor);
                EntityParent(zone).AddChild(actor);
                actor.Walker = owner;
                actor.Arrive(zone, BehindOwner(owner, at, index), owner == null ? 0f : 0.2f + (index * 0.15f), false);
            }

            actor.Walker = owner;
            actor.Index = index;
            actor.Home = at;
            if (owner != null && !actor.Perched)
            {
                indexes[member.Owner] = index + 1;
            }
        }

        foreach (int id in petActors.Keys.Where(id => !wanted.Contains(id)).ToList())
        {
            petActors.Remove(id, out PetActor? gone);
            gone?.GetParent()?.RemoveChild(gone);
            gone?.QueueFree();
        }

        SyncStrays();
    }

    // The players that have pets, each with the path they walk.
    private void SyncOwners()
    {
        HashSet<string> names = [];
        foreach (PetMember member in Pets.Members.Where(m => !m.AtBase))
        {
            names.Add(member.Owner);
            PlayerActor? player = PartyLeader(member.Owner);
            if (player == null)
            {
                petOwners.Remove(member.Owner);
            }
            else if (!petOwners.TryGetValue(member.Owner, out PetOwnerState? state) || state.Player != player)
            {
                petOwners[member.Owner] = new PetOwnerState(player);
            }
        }

        foreach (string name in petOwners.Keys.Where(n => !names.Contains(n)).ToList())
        {
            petOwners.Remove(name);
        }
    }

    private Vector2 BehindOwner(PetOwnerState? owner, Vector2 fallback, int index)
    {
        if (owner == null)
        {
            return fallback;
        }

        float side = owner.Player.FacingRight ? -1f : 1f;
        Vector2 spot = owner.Player.Position + new Vector2(side * PetRules.TrailDistance(index), 0f);
        return City.Zones[owner.Player.Zone].CanStandBody(spot) ? spot : owner.Player.Position;
    }

    private (int Zone, Vector2 Position)? PetBaseSpot(int slot)
    {
        if (!petBaseSpots.TryGetValue(slot, out (int Zone, Vector2 Position)? spot))
        {
            spot = PetPlanner.BaseSpot(City, Campaign.Base, slot);
            petBaseSpots[slot] = spot;
        }

        return spot;
    }

    // The strays of the zone of the local player: a figure for each that is still waiting, none for the rest.
    private void SyncStrays()
    {
        foreach (int id in wildPets.Keys.ToList())
        {
            PetSpot? spot = FindStray(id);
            if (spot == null || spot.Zone != Local.Zone || Pets.HasBefriended(id))
            {
                if (wildPets.Remove(id, out PetActor? gone) && !petActors.ContainsKey(id))
                {
                    gone.GetParent()?.RemoveChild(gone);
                    gone.QueueFree();
                }
            }
        }

        foreach (PetSpot spot in StraysIn(Local.Zone).Where(s => !Pets.HasBefriended(s.Id) && !wildPets.ContainsKey(s.Id)))
        {
            PetActor stray = new(this, spot.Id, spot.Species, spot.Variant, spot.Name, true) { Zone = spot.Zone, Home = spot.Position };
            wildPets[spot.Id] = stray;
            EntityParent(spot.Zone).AddChild(stray);
            stray.Position = spot.Position;
        }
    }

    private void SetPetLabel(int id)
    {
        petLabelId = id;
        petLabelFrame = Engine.GetProcessFrames();
    }

    // A stray in reach: a hold of E wins its trust. It competes with the other open ground targets at the lowest importance.
    private Interaction? PetStrayInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (PetActor stray in wildPets.Values)
        {
            if (stray.Zone != zone.Id || stray.Unseen || Math.Abs(stray.Position.X - position.X) > PetRules.TameReachX || Math.Abs(stray.Position.Y - position.Y) > PetRules.TameReachY)
            {
                continue;
            }

            SetPetLabel(stray.Id);
            ActionAnchor anchor = new(stray.Position, stray.MarkerHeight);
            if (!PetRules.CanBefriend(Pets.FollowingCount(Local.DisplayName), Pets.BaseCount, Campaign.Base >= 0))
            {
                return Interaction.Refused("Too many friends in tow already", ActionIcon.Pet, anchor);
            }

            string? food = PetRules.LikedFood(stray.Species, id => Local.Bag.CountOf(id));
            int id = stray.Id;
            return new Interaction { Prompt = $"E  Hold out a hand to the {PetCatalog.Info(stray.Species).Name}", Primary = () => BeginHold(() => SendPetAction("tame", id), PetRules.TameTime(food != null), CrewTool.Hand), Icon = ActionIcon.Pet, Anchor = anchor };
        }

        return null;
    }

    // A pet of the player or of the base within reach. Followers only offer it when they are settled around a player who stands still, so walking never flashes a marker.
    private Interaction? PetInteraction(ZoneInfo zone, Vector2 position)
    {
        PetActor? best = null;
        float bestDistance = float.MaxValue;
        foreach (PetActor pet in petActors.Values)
        {
            if (pet.Zone != zone.Id || pet.Unseen || pet.Perched || Math.Abs(pet.Position.X - position.X) > 34f || Math.Abs(pet.Position.Y - position.Y) > 24f || Pets.Find(pet.Id) is not { } member)
            {
                continue;
            }

            bool settled = member.AtBase || (pet.Walker != null && pet.Walker.StillSeconds > 0.8f && pet.State is PetState.Idle or PetState.Nap or PetState.Wander);
            float distance = pet.Position.DistanceTo(position);
            if (settled && distance < bestDistance)
            {
                best = pet;
                bestDistance = distance;
            }
        }

        if (best == null || Pets.Find(best.Id) is not { } pet2)
        {
            return null;
        }

        SetPetLabel(best.Id);
        ActionAnchor anchor = new(best.Position, best.MarkerHeight);
        int id = best.Id;
        string name = pet2.Name;
        bool inBase = AtBase(zone.Id);
        Action pat = () =>
        {
            Local.StartWork(CrewTool.Hand, 0.9f);
            PlaySound(PetCatalog.Info(best.Species).Kind == PetKind.Feline && best.Id % 2 == 0 ? "pet_purr" : PetRules.Voice(best.Species), best.Position, zone.Id, 0.45f);
        };
        bool mine = pet2.Owner == Local.DisplayName;
        if (pet2.AtBase && inBase && PetRules.CanTakeAlong(Pets.FollowingCount(Local.DisplayName)))
        {
            return new Interaction { Prompt = $"E  Take {name} along", Primary = () => SendPetAction("along", id), SecondaryPrompt = $"R  Pet {name}", Secondary = pat, Icon = ActionIcon.Take, SecondaryIcon = ActionIcon.Pet, Anchor = anchor };
        }

        if (mine && inBase && PetRules.CanSendHome(Pets.BaseCount, Campaign.Base >= 0))
        {
            return new Interaction { Prompt = $"E  Let {name} stay at the base", Primary = () => SendPetAction("home", id), SecondaryPrompt = $"R  Pet {name}", Secondary = pat, Icon = ActionIcon.Rest, SecondaryIcon = ActionIcon.Pet, Anchor = anchor };
        }

        return new Interaction { Prompt = $"E  Pet {name}", Primary = pat, Icon = ActionIcon.Pet, Anchor = anchor };
    }

    private void SendPetAction(string action, int id)
    {
        if (IsHost)
        {
            HostPetAction(Local.PeerId, action, id);
        }
        else
        {
            RpcId(1, nameof(RpcPetAction), action, id);
        }
    }

    private void HostPetAction(int peer, string action, int id)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || player.Dead)
        {
            return;
        }

        bool hasBase = Campaign.Base >= 0;
        switch (action)
        {
            case "tame":
                PetSpot? spot = FindStray(id);
                if (spot == null || spot.Zone != player.Zone || Math.Abs(spot.Position.X - player.Position.X) > PetRules.HostReach || Math.Abs(spot.Position.Y - player.Position.Y) > PetRules.HostReach || Pets.Add(spot.Id, spot.Species, spot.Variant, spot.Name, player.DisplayName, hasBase) == null)
                {
                    return;
                }

                break;
            case "home" when AtBase(player.Zone):
                if (!Pets.SendHome(id, player.DisplayName, hasBase))
                {
                    return;
                }

                break;
            case "along" when AtBase(player.Zone):
                if (!Pets.TakeAlong(id, player.DisplayName))
                {
                    return;
                }

                break;
            default:
                return;
        }

        BroadcastPets();
    }

    private void BroadcastPets()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcPetRoster), JsonSerializer.Serialize(Pets.ToData()));
        }

        petSyncTimer = 0f;
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPetAction(string action, int id)
    {
        if (IsHost && built)
        {
            HostPetAction(Multiplayer.GetRemoteSenderId(), action, id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcPetRoster(string json)
    {
        if (!built || IsHost)
        {
            return;
        }

        PetData? data = JsonSerializer.Deserialize<PetData>(json);
        if (data != null)
        {
            Pets.Load(data);
        }
    }
}
