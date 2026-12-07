namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private static readonly Color survivorColor = new(0.8f, 0.95f, 0.7f);

    private readonly Dictionary<int, SurvivorActor> survivorActors = [];

    private Dictionary<int, List<SurvivorEncounter>> encountersByZone = [];

    private bool survivorsDirty = true;

    private float farmTimer;

    private float farmCarry;

    private float mealTimer;

    private float medicTimer;

    private float validateTimer;

    /// <summary>Gets every survivor waiting to be recruited in the city, including those already recruited.</summary>
    public IReadOnlyList<SurvivorEncounter> Encounters { get; private set; } = [];

    /// <summary>Gets the four specialists waiting in buildings. They only show once the Communications source is connected.</summary>
    public IReadOnlyList<SurvivorEncounter> SpecialistEncounters { get; private set; } = [];

    /// <summary>Gets the recruited survivors.</summary>
    public SurvivorRoster Survivors { get; private set; } = null!;

    /// <summary>Returns whether a living zombie still holds a building: one that lives there or one inside it now.</summary>
    public bool BuildingHeld(int building)
        => Zombies.Values.Any(z => z.Alive && (z.HomeBuilding == building || (City.Zones[z.Zone].IsRoom && City.Zones[z.Zone].BuildingId == building)));

    /// <summary>Returns whether an encounter can be seen: a specialist only once the Communications source is connected.</summary>
    public bool EncounterVisible(SurvivorEncounter encounter)
        => encounter.Specialist == null || Campaign.SpecialistsKnown();

    /// <summary>Returns why a survivor cannot be recruited now, or null when they can. Specialists do not count against the capacity.</summary>
    public string? RecruitBlocker(SurvivorEncounter encounter)
    {
        if (Survivors.HasRecruited(encounter.Id))
        {
            return "Already with you";
        }

        if (Survivors.IsLost(encounter.Id))
        {
            return "They did not make it";
        }

        if (!EncounterVisible(encounter))
        {
            return "Connect the Communications source to find specialists";
        }

        if (BuildingHeld(encounter.Home))
        {
            return "Clear the building first";
        }

        return encounter.Specialist == null && Survivors.IsFull ? "The base cannot feed more people" : null;
    }

    /// <summary>Asks a survivor in the room to join: pays what they ask for out of the local bag and tells the host.</summary>
    public void Recruit(SurvivorEncounter encounter)
    {
        if (Local.Dead)
        {
            return;
        }

        string? blocker = RecruitBlocker(encounter);
        if (blocker != null)
        {
            Hud.Banner2(blocker, 3f);
            return;
        }

        foreach (SurvivorCost cost in encounter.Cost)
        {
            if (Local.Bag.CountOf(cost.Item) < cost.Count)
            {
                TalkWants(encounter);
                return;
            }
        }

        foreach (SurvivorCost cost in encounter.Cost)
        {
            Local.Bag.Remove(cost.Item, cost.Count);
        }

        if (encounter.Cost.Count > 0)
        {
            BagChanged();
        }

        TalkRecruit(encounter);
        if (IsHost)
        {
            HostRecruit(Local.PeerId, encounter.Id);
        }
        else
        {
            RpcId(1, nameof(RpcRecruit), encounter.Id);
        }
    }

    /// <summary>Gives a survivor another role, or sends them to an outpost.</summary>
    public void SetSurvivorRole(int id, SurvivorRole role, int outpost = -1)
        => SendSurvivorAction("role", id, $"{role}:{outpost}");

    /// <summary>Sends a survivor away for good.</summary>
    public void DismissSurvivor(int id)
        => SendSurvivorAction("dismiss", id, string.Empty);

    /// <summary>Returns the interaction of the survivor the local player stands next to, or null.</summary>
    private Interaction? SurvivorInteraction(ZoneInfo zone, Vector2 position)
    {
        if (!encountersByZone.TryGetValue(zone.Id, out List<SurvivorEncounter>? list))
        {
            return null;
        }

        foreach (SurvivorEncounter encounter in list)
        {
            survivorActors.TryGetValue(encounter.Id, out SurvivorActor? figure);
            Vector2 spot = figure?.Position ?? encounter.Position;
            if (Survivors.IsGone(encounter.Id) || !EncounterVisible(encounter) || figure is { Dead: true } or { Down: true } || Math.Abs(spot.X - position.X) > 30f || Math.Abs(spot.Y - position.Y) > 20f)
            {
                continue;
            }

            SurvivorEncounter chosen = encounter;
            Discover(DiscoveryFlag.People);
            if (BuildingHeld(encounter.Home))
            {
                return new Interaction { Prompt = "Clear the building first", Primary = () => Hud.Banner2($"{chosen.Name} is hiding from the zombies", 3f) };
            }

            if (encounter.Specialist == null && Survivors.IsFull)
            {
                return new Interaction { Prompt = $"{encounter.Name}: the base cannot feed more people", Primary = () => Hud.Banner2("The base cannot feed more people", 3f) };
            }

            string who = encounter.Specialist is { } kind ? $"{encounter.Name}, the {SpecialistCatalog.Noun(kind)}" : encounter.Name;
            string prompt = encounter.Cost.Count == 0 ? $"E  Talk to {who}" : $"E  Recruit {who} ({SurvivorCost.Describe(encounter.Cost)})";
            return new Interaction { Prompt = prompt, Primary = () => Recruit(chosen) };
        }

        return null;
    }

    /// <summary>Removes every zombie that lives in or stands in a building, for automated runs.</summary>
    public void DebugClearZombies(int building)
    {
        foreach (ZombieActor zombie in Zombies.Values.Where(z => z.HomeBuilding == building || City.Buildings[building].Rooms.Contains(z.Zone)).ToList())
        {
            RemoveZombie(zombie);
        }
    }

    private void InitSurvivors()
    {
        Survivors = new SurvivorRoster(Campaign);
        Campaign.IsManned = Survivors.IsManned;
        Encounters = SurvivorPlanner.Plan(City.Buildings, City.Zones, Seed);
        SpecialistEncounters = SpecialistPlanner.Plan(City.Buildings, City.Zones, Seed, City.DistrictOf, Encounters.Select(e => e.Id).ToHashSet());
        encountersByZone = Encounters.Concat(SpecialistEncounters).GroupBy(e => e.Zone).ToDictionary(g => g.Key, g => g.ToList());
    }

    /// <summary>Keeps the figures of the waiting survivors in step with the roster and the players: the local room, and on the host every room with a player. Runs the work and meals of the roster on the host.</summary>
    private void UpdateSurvivors(float dt)
    {
        CollectSurvivorZones();
        if (survivorsDirty || !wantedSurvivorZones.SetEquals(shownSurvivorZones))
        {
            survivorsDirty = false;
            shownSurvivorZones.Clear();
            shownSurvivorZones.UnionWith(wantedSurvivorZones);
            ShowSurvivorFigures();
        }

        foreach (SurvivorActor actor in survivorActors.Values.Where(a => a.Expired).ToList())
        {
            RemoveSurvivorFigure(actor);
        }

        if (IsHost)
        {
            HostSurvivorWork(dt);
        }
    }

    private void ShowSurvivorFigures()
    {
        foreach (SurvivorActor actor in survivorActors.Values.ToList())
        {
            int id = actor.Encounter.Id;
            if (Survivors.HasRecruited(id) || !wantedSurvivorZones.Contains(actor.Encounter.Zone) || !EncounterVisible(actor.Encounter))
            {
                RemoveSurvivorFigure(actor);
            }
            else if (Survivors.IsLost(id))
            {
                actor.Collapse();
            }
        }

        foreach (int zone in wantedSurvivorZones)
        {
            if (!encountersByZone.TryGetValue(zone, out List<SurvivorEncounter>? here))
            {
                continue;
            }

            foreach (SurvivorEncounter encounter in here.Where(e => !Survivors.IsGone(e.Id) && EncounterVisible(e) && !survivorActors.ContainsKey(e.Id)))
            {
                SurvivorActor actor = new(this, encounter, !IsHost);
                survivorActors[encounter.Id] = actor;
                EntityParent(encounter.Zone).AddChild(actor);
            }
        }
    }

    private void RemoveSurvivorFigure(SurvivorActor actor)
    {
        survivorActors.Remove(actor.Encounter.Id);
        actor.Retire();
        actor.GetParent()?.RemoveChild(actor);
        actor.QueueFree();
    }

    private void HostSurvivorWork(float dt)
    {
        validateTimer += dt;
        if (validateTimer >= 1f)
        {
            validateTimer = 0f;
            if (Survivors.Validate())
            {
                BroadcastSurvivors();
            }
        }

        if (Campaign.Base < 0 || Survivors.Count == 0)
        {
            return;
        }

        farmTimer += dt;
        if (farmTimer >= SurvivorRoster.FarmInterval)
        {
            farmTimer = 0f;
            farmCarry += Survivors.FarmYieldExact;
            int yield = (int)farmCarry;
            farmCarry -= yield;
            if (yield > 0)
            {
                Manor.Deposit("beans", yield);
                BroadcastManor();
            }
        }

        medicTimer += dt;
        if (medicTimer >= 1f)
        {
            float heal = Survivors.MedicHealing * medicTimer;
            medicTimer = 0f;
            if (heal > 0f)
            {
                foreach (PlayerActor player in Players.Values.Where(p => !p.Dead && p.Health < MaxHealthNow && City.Zones[p.Zone].IsRoom && City.Zones[p.Zone].BuildingId == Campaign.Base).ToList())
                {
                    SendGrantHeal(player.PeerId, heal);
                }
            }
        }

        mealTimer += dt;
        if (mealTimer >= SurvivorRoster.MealInterval)
        {
            mealTimer = 0f;
            HostMeals();
        }
    }

    private void HostMeals()
    {
        MealResult meals = Survivors.Feed(Manor.Stash, IllnessRules.MealChance(SafeWater), spawnRandom.Float);
        BroadcastManor();
        BroadcastSurvivors();
        foreach (SurvivorMember member in meals.Left)
        {
            BroadcastBanner($"{member.Name} left the base: nothing to eat", survivorColor, 5f);
        }

        if (meals.Sick.Count > 0)
        {
            BroadcastNotice($"{string.Join(", ", meals.Sick.Select(m => m.Name))} fell ill from the water and missed a meal. A purifier and the Water source make it safe.");
        }

        if (meals.Hungry.Count > 0)
        {
            BroadcastNotice($"{string.Join(", ", meals.Hungry.Select(m => m.Name))} went hungry. Stock the stash with food.");
        }
    }

    private void SendSurvivorAction(string action, int id, string argument)
    {
        if (IsHost)
        {
            HostSurvivorAction(action, id, argument, Local.DisplayName);
        }
        else
        {
            RpcId(1, nameof(RpcSurvivorAction), action, id, argument);
        }
    }

    private void HostSurvivorAction(string action, int id, string argument, string leader)
    {
        SurvivorMember? member = Survivors.Find(id);
        if (member == null)
        {
            return;
        }

        switch (action)
        {
            case "role":
                string[] parts = argument.Split(':');
                if (parts.Length == 2 && Enum.TryParse(parts[0], out SurvivorRole role) && int.TryParse(parts[1], System.Globalization.CultureInfo.InvariantCulture, out int outpost) && Survivors.TrySetRole(id, role, outpost, leader))
                {
                    BroadcastSurvivors();
                }
                else if (parts.Length > 0 && parts[0] == nameof(SurvivorRole.Party))
                {
                    NotifyPeerByName(leader, $"A party holds {PartyRules.MaxMembers} survivors");
                }

                break;
            case "dismiss":
                string name = member.Name;
                if (Survivors.Remove(id))
                {
                    BroadcastSurvivors();
                    BroadcastBanner($"{name} left the base", survivorColor, 3f);
                }

                break;
        }
    }

    private void HostRecruit(int peer, int id)
    {
        SurvivorEncounter? encounter = Encounters.Concat(SpecialistEncounters).FirstOrDefault(e => e.Id == id);
        if (encounter == null)
        {
            return;
        }

        string? refusal = null;
        if (!Players.TryGetValue(peer, out PlayerActor? player) || player.Dead || !City.Zones[player.Zone].IsRoom || City.Zones[player.Zone].BuildingId != encounter.Home)
        {
            refusal = "Too far away";
        }
        else
        {
            refusal = RecruitBlocker(encounter);
        }

        if (refusal == null && Survivors.Add(encounter))
        {
            BroadcastSurvivors();
            BroadcastBanner($"{encounter.Name} the {(encounter.Specialist is { } kind ? SpecialistCatalog.Noun(kind) : encounter.Trade.ToString())} joined you", survivorColor, 4f);
            BroadcastCue("recruit", encounter.Specialist != null ? 1f : 0.6f);
            if (encounter.Specialist is { } job)
            {
                BroadcastNotice($"{encounter.Name}: {SpecialistCatalog.Job(job)}. Specialists do not count against the survivor capacity.");
            }

            return;
        }

        foreach (SurvivorCost cost in encounter.Cost)
        {
            SendGrant(peer, cost.Item, cost.Count);
        }

        if (peer == Local.PeerId)
        {
            Hud.Banner2(refusal ?? "Could not recruit", 3f);
        }
        else
        {
            RpcId(peer, nameof(RpcNotice), refusal ?? "Could not recruit");
        }
    }

    private void BroadcastSurvivors()
    {
        OnSurvivorsChanged();
        if (HasPeers)
        {
            Rpc(nameof(RpcSurvivors), JsonSerializer.Serialize(Survivors.ToData()));
        }
    }

    private void OnSurvivorsChanged()
    {
        survivorsDirty = true;
        Hud.RefreshPeople();
        Hud.RefreshSurvey();
        Hud.RefreshBasePanel();
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcRecruit(int id)
    {
        if (IsHost && built)
        {
            HostRecruit(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSurvivorAction(string action, int id, string argument)
    {
        if (IsHost && built)
        {
            HostSurvivorAction(action, id, argument, Players.GetValueOrDefault(Multiplayer.GetRemoteSenderId())?.DisplayName ?? string.Empty);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSurvivors(string json)
    {
        SurvivorData? data = JsonSerializer.Deserialize<SurvivorData>(json);
        if (data != null && built)
        {
            Survivors.Load(data);
            OnSurvivorsChanged();
        }
    }
}
