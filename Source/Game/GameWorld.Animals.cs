namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly string[] dogBarks = ["Woof! Woof!", "Arf arf!", "Ruff!", "Grrr... woof!"];

    private readonly Dictionary<int, DogActor> dogActors = [];

    private readonly Dictionary<int, DogActor> wildDogs = [];

    private float dogSyncTimer;

    private float dogSnapshotTimer;

    private float dogClientTimer;

    private int wildDogZone = -1;

    private int dogBarkCount;

    /// <summary>Gets the befriended dogs of the game.</summary>
    public DogRoster Dogs { get; } = new();

    /// <summary>Gets the strays of the city, one in each district after the suburbs, including those already befriended.</summary>
    public IReadOnlyList<DogSpot> DogSpots { get; private set; } = [];

    /// <summary>Gets the figures of the befriended dogs by id.</summary>
    public IReadOnlyDictionary<int, DogActor> DogFigures => dogActors;

    /// <summary>Gets the defense the dogs at the base add to the raid defense: one for each fed dog on its feet.</summary>
    public int DogDefense => DogRules.Defense(Dogs.Guards, Campaign.HasProject(BaseProjects.Kennel));

    /// <summary>Returns the dog food in the bag of the local player, or null.</summary>
    public string? DogFoodInBag()
        => DogRules.Food.FirstOrDefault(id => Local.Bag.CountOf(id) > 0);

    private void InitAnimals()
        => DogSpots = DogPlanner.Plan(City, Seed);

    /// <summary>Returns where the guard dog of a slot sits in the base building, just inside its front door, or null when there is no base.</summary>
    public (int Zone, Vector2 Position)? DogPost(int slot)
    {
        if (Campaign.Base < 0 || Campaign.Base >= City.Buildings.Count || City.Buildings[Campaign.Base].FrontGate < 0)
        {
            return null;
        }

        GateInfo inner = City.Other(City.Gates[City.Buildings[Campaign.Base].FrontGate]);
        ZoneInfo zone = City.Zones[inner.ZoneId];
        Vector2 arrival = zone.Arrival(inner);
        Vector2 across = new(Math.Abs(inner.Side.Inward.Y), Math.Abs(inner.Side.Inward.X));
        foreach (float depth in new[] { 26f, 14f, 0f })
        {
            Vector2 spot = arrival + (inner.Side.Inward * depth) + (across * ((slot - 1) * 26f));
            if (zone.CanStand(spot))
            {
                return (zone.Id, spot);
            }
        }

        return (zone.Id, arrival);
    }

    /// <summary>Returns the nearest unfound stash or unsearched container within a dog's sniffing radius, or null (host only).</summary>
    public Vector2? DogSniffTarget(DogActor dog, PlayerActor? owner = null)
        => DogSniff.Nearest(dog.Position, UnfoundSpots(dog.Zone), DogTricks.SniffRadius(owner == null ? 0 : SkillsOf(owner.PeerId).Level(SkillKind.Scavenging), ProjectGoods.DogReach(Campaign.HasProject(BaseProjects.DogRun))));

    /// <summary>Counts a trick of a dog for the feats and plays its sound (host only).</summary>
    public void DogTrick(DogActor dog, string sound)
    {
        CountLiving("dogtricks");
        BroadcastSound(sound, dog.Zone, dog.Position);
    }

    /// <summary>Returns the spot a dog sent to fetch runs to: the nearest unfound stash or unsearched container to its owner, or null (host only).</summary>
    public Vector2? DogFetchTarget(DogActor dog, Vector2 owner)
        => DogCommandRules.FetchTarget(owner, UnfoundSpots(dog.Zone));

    /// <summary>Returns whether a spot a dog was sent to is still unsearched (host only).</summary>
    public bool DogFetchWanted(DogActor dog, Vector2 spot)
        => UnfoundSpots(dog.Zone).Any(s => s.DistanceTo(spot) < 2f);

    /// <summary>Ends the command of a dog that is done or could not do it and has it follow again (host only). A dog that finished says so with a bark.</summary>
    public void DogCommandDone(DogActor dog, bool found)
    {
        if (Dogs.Find(dog.Id) is not { } member || member.Command == DogCommand.Follow)
        {
            return;
        }

        member.Command = DogCommand.Follow;
        dog.Command = DogCommand.Follow;
        BroadcastSound(found ? "yip" : "whine", dog.Zone, dog.Position);
        BroadcastDogs();
    }

    private List<Vector2> UnfoundSpots(int zoneId)
    {
        ZoneInfo zone = City.Zones[zoneId];
        List<Vector2> spots = [];
        if (zone.IsRoom && secretsByZone.TryGetValue(zone.Id, out SecretPlan? plan) && !IsSecretFound(plan.Building))
        {
            spots.Add(plan.Use);
        }

        foreach (ContainerInfo container in zone.Containers)
        {
            if (!IsSearched(zone.Id, container.Id))
            {
                spots.Add(container.UsePoint);
            }
        }

        return spots;
    }

    /// <summary>Makes a dog's warning heard and seen on every machine (host only).</summary>
    public void DogBarked(DogActor dog)
    {
        BroadcastSound("bark", dog.Zone, dog.Position);
        ShowDogBark(dog);
    }

    /// <summary>Shows a short bark above a dog, unless barks are turned off or one is up already.</summary>
    public void ShowDogBark(DogActor dog)
    {
        if (!GameSettings.Current.Barks || dog.HasBubble || !GodotObject.IsInstanceValid(dog))
        {
            return;
        }

        dogBarkCount++;
        SpeechBubble bubble = new(dogBarks[(dog.Id + dogBarkCount) % dogBarks.Length], 38f);
        dog.HasBubble = true;
        dog.AddChild(bubble);
        bubble.TreeExited += () => dog.HasBubble = false;
    }

    /// <summary>Plays the yelp of a dog that was scratched.</summary>
    public void DogHurtSound(DogActor dog)
        => BroadcastSound("whine", dog.Zone, dog.Position);

    /// <summary>Resolves a bite of a dog (host only). It never finishes an elite.</summary>
    public void DogBite(DogActor dog, ZombieActor zombie)
    {
        float damage = DogRules.BiteDamage(DogRules.Bite(spawnRandom.Float()), zombie.Health, zombie.Elite);
        if (damage <= 0f)
        {
            return;
        }

        float facing = dog.FacingRight ? 1f : -1f;
        int peer = PartyLeader(dog.OwnerName)?.PeerId ?? -1;
        bool killed = zombie.TakeHit(damage, new Vector2(facing * 20f, 0f), peer);
        BroadcastFx(dog.Zone, zombie.Position + new Vector2(-facing * 4f, -16f), FxKind.Blood);
        BroadcastSound("bite", dog.Zone, dog.Position);
        if (killed)
        {
            OnZombieKilled(zombie);
        }
    }

    /// <summary>Brings a dog through the gates after its owner: it arrives beside them a moment later (host only).</summary>
    public void DogFollowThrough(DogActor dog, PlayerActor owner)
    {
        EnsureView(owner.Zone);
        Vector2 spot = owner.Position + new Vector2(owner.FacingRight ? -38f : 38f, 0f);
        if (!City.Zones[owner.Zone].CanStand(spot))
        {
            spot = owner.Position;
        }

        dog.Teleport(owner.Zone, spot);
    }

    /// <summary>Runs the dogs on the host: feeds them from the stash, keeps their figures in step with the roster, thinks for each and sends their state.</summary>
    private void HostAnimalTick(float dt)
    {
        if (Dogs.Members.Count == 0)
        {
            return;
        }

        Dogs.TickHunger(dt, Campaign.HasProject(BaseProjects.Kitchen), TakeDogMeal);

        dogSyncTimer -= dt;
        if (dogSyncTimer <= 0f)
        {
            dogSyncTimer = 0.5f;
            SyncDogActors();
        }

        int slot = 0;
        foreach (DogMember member in Dogs.Members.OrderBy(m => m.Id))
        {
            if (!dogActors.TryGetValue(member.Id, out DogActor? actor))
            {
                continue;
            }

            if (dogFed.TryGetValue(member.Id, out float lastFed) && member.FedLeft > lastFed + 30f)
            {
                actor.Eat();
            }

            dogFed[member.Id] = member.FedLeft;
            actor.Hungry = member.Hungry;
            actor.OwnerName = member.Owner;
            actor.AtBase = member.AtBase;
            actor.Command = member.Command;
            actor.HostThink(dt, member.AtBase ? null : PartyLeader(member.Owner), member.AtBase ? DogPost(slot) : null);
            member.Health = Math.Max(1f, actor.Health);
            member.DownFor = actor.Down ? actor.DownedFor : -1f;
            if (member.AtBase)
            {
                slot++;
            }
        }

        dogSnapshotTimer -= dt;
        if (dogSnapshotTimer <= 0f && HasPeers && dogActors.Count > 0)
        {
            dogSnapshotTimer = 0.1f;
            Rpc(nameof(RpcDogs), EncodeDogs());
        }
    }

    private readonly Dictionary<int, float> dogFed = [];

    private bool TakeDogMeal()
    {
        foreach (string id in DogRules.Food)
        {
            if (Manor.Take(id, 1) > 0)
            {
                BroadcastManor();
                return true;
            }
        }

        return false;
    }

    private void SyncDogActors()
    {
        HashSet<int> wanted = [];
        int slot = 0;
        foreach (DogMember member in Dogs.Members.OrderBy(m => m.Id))
        {
            PlayerActor? owner = member.AtBase ? null : PartyLeader(member.Owner);
            (int Zone, Vector2 Position)? post = member.AtBase ? DogPost(slot) : null;
            if (member.AtBase)
            {
                slot++;
            }

            if (owner == null && post == null)
            {
                continue;
            }

            wanted.Add(member.Id);
            if (dogActors.ContainsKey(member.Id))
            {
                continue;
            }

            int zone = owner?.Zone ?? post!.Value.Zone;
            Vector2 spot = owner != null ? owner.Position + new Vector2(owner.FacingRight ? -40f : 40f, 0f) : post!.Value.Position;
            if (!City.Zones[zone].CanStand(spot))
            {
                spot = owner?.Position ?? spot;
            }

            DogActor actor = new(this, member.Id, member.Breed, member.Name, false, false) { Zone = zone, OwnerName = member.Owner, AtBase = member.AtBase, Health = member.Health };
            dogActors[member.Id] = actor;
            EntityParent(zone).AddChild(actor);
            actor.Position = spot;
            if (member.DownFor >= 0f)
            {
                actor.LieDown(member.DownFor);
            }
        }

        foreach (int id in dogActors.Keys.Where(id => !wanted.Contains(id)).ToList())
        {
            RemoveDogActor(id);
        }
    }

    private void RemoveDogActor(int id)
    {
        if (dogActors.Remove(id, out DogActor? actor))
        {
            actor.GetParent()?.RemoveChild(actor);
            actor.QueueFree();
        }
    }

    /// <summary>Keeps the strays shown in the zone of the local player, drops the figures of dogs that were befriended and clears dog puppets that left the roster.</summary>
    private void UpdateAnimals(float dt)
    {
        dogClientTimer -= dt;
        if (dogClientTimer > 0f && wildDogZone == Local.Zone)
        {
            return;
        }

        dogClientTimer = 0.5f;
        wildDogZone = Local.Zone;
        foreach (int id in wildDogs.Keys.ToList())
        {
            DogSpot? spot = DogSpots.FirstOrDefault(s => s.Id == id);
            if (spot == null || spot.Zone != Local.Zone || Dogs.HasAdopted(id))
            {
                wildDogs.Remove(id, out DogActor? gone);
                gone?.QueueFree();
            }
        }

        foreach (DogSpot spot in DogSpots.Where(s => s.Zone == Local.Zone && !Dogs.HasAdopted(s.Id) && !wildDogs.ContainsKey(s.Id)))
        {
            DogActor stray = new(this, spot.Id, spot.Breed, spot.Name, true, true) { Zone = spot.Zone };
            wildDogs[spot.Id] = stray;
            EntityParent(spot.Zone).AddChild(stray);
            stray.Position = spot.Position;
        }

        if (!IsHost)
        {
            foreach (int id in dogActors.Keys.ToList())
            {
                if (Dogs.Find(id) == null)
                {
                    RemoveDogActor(id);
                }
            }
        }
    }

    // The hungry stray waiting to be fed: a place of its own, so it competes like any other target.
    private Interaction? StrayInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (DogActor stray in wildDogs.Values)
        {
            if (stray.Zone != zone.Id || Math.Abs(stray.Position.X - position.X) > DogRules.FoodReach || Math.Abs(stray.Position.Y - position.Y) > 34f)
            {
                continue;
            }

            string? food = DogFoodInBag();
            if (food == null)
            {
                return new Interaction { Prompt = $"A hungry stray. It would take a can or cooked food", Primary = () => PlaySound("whine", stray.Position, zone.Id, 0.6f), Icon = ActionIcon.Pet, Anchor = new ActionAnchor(stray.Position, 24f), IsRefused = true };
            }

            return new Interaction { Prompt = $"E  Hold out {ItemCatalog.Get(food).Name} to the hungry dog", Primary = () => BeginHold(() => OfferFood(stray, food), DogRules.BefriendSeconds, CrewTool.Hand), Icon = ActionIcon.Pet, Anchor = new ActionAnchor(stray.Position, 24f) };
        }

        return null;
    }

    // A befriended dog trails the player, so it is always in reach: it only gets the marker when nothing else is (see InteractionPriority).
    private Interaction? CompanionInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (DogActor dog in dogActors.Values)
        {
            if (dog.Zone != zone.Id || Math.Abs(dog.Position.X - position.X) > 46f || Math.Abs(dog.Position.Y - position.Y) > 30f || Dogs.Find(dog.Id) is not { } member)
            {
                continue;
            }

            string? food = DogFoodInBag();
            bool mine = member.Owner == Local.DisplayName;
            bool inBase = AtBase(zone.Id);
            string? feed = food != null ? $"R  Feed {member.Name} ({ItemCatalog.Get(food).Name})" : null;
            Action? feedAction = food != null ? () => FeedDog(member.Id, food) : null;
            if (mine && inBase && DogRules.CanGuard(Dogs.BaseCount, Campaign.Base >= 0))
            {
                return new Interaction { Prompt = $"E  Send {member.Name} to guard the gate", Primary = () => SendDogAction("guard", member.Id, string.Empty), SecondaryPrompt = feed, Secondary = feedAction, Icon = ActionIcon.Talk, SecondaryIcon = ActionIcon.Pet, Anchor = new ActionAnchor(dog.Position, 24f) };
            }

            if (member.AtBase && inBase && DogRules.CanTakeAlong(Dogs.CountFor(Local.DisplayName)))
            {
                return new Interaction { Prompt = $"E  Take {member.Name} along", Primary = () => SendDogAction("along", member.Id, string.Empty), SecondaryPrompt = feed, Secondary = feedAction, Icon = ActionIcon.Talk, SecondaryIcon = ActionIcon.Pet, Anchor = new ActionAnchor(dog.Position, 24f) };
            }

            if (mine && !member.AtBase)
            {
                DogCommand next = DogCommandRules.Next(member.Command);
                Action command = () => SendDogAction("command", member.Id, next.ToString());
                if (feedAction != null && member.Hungry)
                {
                    return new Interaction { Prompt = $"E  Feed {member.Name} ({ItemCatalog.Get(food!).Name})", Primary = feedAction, SecondaryPrompt = DogCommandRules.SecondPrompt(member.Name, next), Secondary = command, Icon = ActionIcon.Pet, SecondaryIcon = ActionIcon.Talk, Anchor = new ActionAnchor(dog.Position, 24f) };
                }

                return new Interaction { Prompt = DogCommandRules.Prompt(member.Name, next), Primary = command, SecondaryPrompt = feed, Secondary = feedAction, Icon = ActionIcon.Talk, SecondaryIcon = ActionIcon.Pet, Anchor = new ActionAnchor(dog.Position, 24f) };
            }

            if (feedAction != null)
            {
                return new Interaction { Prompt = $"E  Feed {member.Name} ({ItemCatalog.Get(food!).Name})", Primary = feedAction, Icon = ActionIcon.Pet, Anchor = new ActionAnchor(dog.Position, 24f) };
            }

            return new Interaction { Prompt = $"{member.Name}{(member.Hungry ? " is hungry" : mine ? " wags its tail" : string.Empty)}", Primary = () => PlaySound("whine", dog.Position, zone.Id, 0.4f), Icon = ActionIcon.Pet, Anchor = new ActionAnchor(dog.Position, 24f) };
        }

        return null;
    }

    private void OfferFood(DogActor stray, string food)
    {
        if (!Local.Bag.Remove(food, 1) || Dogs.HasAdopted(stray.Id))
        {
            return;
        }

        BagChanged();
        PlayOwn("pickup", 0.6f);
        Local.FaceRight(stray.Position.X >= Local.Position.X);
        Local.HandOver(food);
        SendDogAction("befriend", stray.Id, food);
    }

    private void FeedDog(int id, string food)
    {
        if (!Local.Bag.Remove(food, 1))
        {
            return;
        }

        BagChanged();
        Local.StartWork(CrewTool.Bowl, 1f);
        SendDogAction("feed", id, food);
    }

    private void SendDogAction(string action, int id, string argument)
    {
        if (IsHost)
        {
            HostDogAction(Local.PeerId, action, id, argument);
        }
        else
        {
            RpcId(1, nameof(RpcDogAction), action, id, argument);
        }
    }

    private void HostDogAction(int peer, string action, int id, string argument)
    {
        PlayerActor? player = GetPlayer(peer);
        if (player == null || player.Dead)
        {
            return;
        }

        bool kitchen = Campaign.HasProject(BaseProjects.Kitchen);
        switch (action)
        {
            case "befriend":
                DogSpot? spot = DogSpots.FirstOrDefault(s => s.Id == id);
                bool near = spot != null && spot.Zone == player.Zone && player.Position.DistanceTo(spot.Position) <= DogRules.FoodReach + 90f;
                DogMember? dog = near && DogRules.IsDogFood(argument) ? Dogs.Adopt(id, spot!.Breed, spot.Name, player.DisplayName, Campaign.Base >= 0) : null;
                if (dog == null)
                {
                    SendGrant(peer, argument, 1);
                    return;
                }

                dog.FedLeft = DogRules.MealInterval(kitchen);
                dog.Health = DogRules.MaxHealth;
                break;
            case "feed":
                if (!DogRules.IsDogFood(argument) || !Dogs.Feed(id, kitchen))
                {
                    SendGrant(peer, argument, 1);
                    return;
                }

                break;
            case "care" when Dogs.Find(id) is { } patient && patient.Owner == player.DisplayName && !patient.AtBase && PlaceOfPlayer(player)?.Location.Service == SpecialService.Vet:
                patient.Health = DogRules.MaxHealth;
                patient.FedLeft = DogRules.MealInterval(kitchen);
                patient.Retry = 0f;
                if (dogActors.TryGetValue(id, out DogActor? treated))
                {
                    treated.Treat();
                }

                break;
            case "guard" when Dogs.Find(id) is { } mine && mine.Owner == player.DisplayName && AtBase(player.Zone):
                Dogs.SendToBase(id, Campaign.Base >= 0);
                break;
            case "command" when Dogs.Find(id) is { } told && dogActors.TryGetValue(id, out DogActor? figure) && figure.Zone == player.Zone && Math.Abs(figure.Position.X - player.Position.X) <= DogCommandRules.Reach + 40f && Math.Abs(figure.Position.Y - player.Position.Y) <= 70f:
                DogCommand order = DogCommandRules.Parse(argument);
                if (!Dogs.Command(id, player.DisplayName, order))
                {
                    return;
                }

                figure.Command = order;
                BroadcastSound(DogCommandRules.Cue(order), figure.Zone, figure.Position);
                break;
            case "along" when AtBase(player.Zone):
                Dogs.TakeAlong(id, player.DisplayName);
                break;
            default:
                return;
        }

        SyncDogActors();
        BroadcastDogs();
    }

    private void BroadcastDogs()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcDogRoster), JsonSerializer.Serialize(Dogs.ToData()));
        }

        dogClientTimer = 0f;
    }

    private byte[] EncodeDogs()
    {
        using MemoryStream stream = new();
        using BinaryWriter writer = new(stream);
        writer.Write((byte)dogActors.Count);
        foreach (DogActor dog in dogActors.Values)
        {
            writer.Write(dog.Id);
            writer.Write((short)dog.Zone);
            writer.Write(dog.Position.X);
            writer.Write(dog.Position.Y);
            writer.Write((byte)dog.Clip);
            writer.Write(dog.FacingRight);
            writer.Write((byte)Math.Clamp((int)(dog.Health / DogRules.MaxHealth * 255f), 0, 255));
            writer.Write((byte)dog.Flags());
            writer.Write((byte)Math.Clamp((int)dog.DownedFor, 0, 255));
        }

        return stream.ToArray();
    }

    private void DecodeDogs(byte[] data)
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
            DogClip clip = (DogClip)reader.ReadByte();
            bool right = reader.ReadBoolean();
            float health = reader.ReadByte() / 255f * DogRules.MaxHealth;
            int flags = reader.ReadByte();
            float downSeconds = reader.ReadByte();
            if (zone < 0 || zone >= City.Zones.Count || Dogs.Find(id) is not { } member)
            {
                continue;
            }

            seen.Add(id);
            if (!dogActors.TryGetValue(id, out DogActor? actor))
            {
                actor = new DogActor(this, id, member.Breed, member.Name, true, false) { Zone = zone, OwnerName = member.Owner, AtBase = member.AtBase };
                dogActors[id] = actor;
                EntityParent(zone).AddChild(actor);
                actor.Position = position;
            }

            actor.OwnerName = member.Owner;
            actor.AtBase = member.AtBase;
            actor.ApplySnapshot(position, zone, clip, right, health, flags, downSeconds);
        }

        foreach (int id in dogActors.Keys.Where(id => !seen.Contains(id)).ToList())
        {
            RemoveDogActor(id);
        }
    }

    private void HostSendNatureState(int peer)
    {
        RpcId(peer, nameof(RpcDogRoster), JsonSerializer.Serialize(Dogs.ToData()));
        RpcId(peer, nameof(RpcPetRoster), JsonSerializer.Serialize(Pets.ToData()));
        RpcId(peer, nameof(RpcDogPack), PackToSync());
        RpcId(peer, nameof(RpcStrangers), StrangerPlan.Encode(strangers.Select(s => s.Spot)));
        RpcId(peer, nameof(RpcForageState), JsonSerializer.Serialize(Forage.ToData()));
        foreach (int angler in luredPeers)
        {
            RpcId(peer, nameof(RpcForageLure), angler, true);
        }
        RpcId(peer, nameof(RpcGardenState), JsonSerializer.Serialize(Garden.ToData()));
        RpcId(peer, nameof(RpcHaulState), JsonSerializer.Serialize(Haul.ToData()));
        RpcId(peer, nameof(RpcOutpostWorks), JsonSerializer.Serialize(OutpostWorks.ToData()));
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDogAction(string action, int id, string argument)
    {
        if (IsHost && built)
        {
            HostDogAction(Multiplayer.GetRemoteSenderId(), action, id, argument);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcDogRoster(string json)
    {
        if (!built || IsHost)
        {
            return;
        }

        DogData? data = JsonSerializer.Deserialize<DogData>(json);
        if (data != null)
        {
            Dogs.Load(data);
            dogClientTimer = 0f;
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.UnreliableOrdered, TransferChannel = 2)]
    private void RpcDogs(byte[] data)
    {
        if (built && !IsHost)
        {
            DecodeDogs(data);
        }
    }
}
