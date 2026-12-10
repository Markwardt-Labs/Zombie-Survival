namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, SurvivorActor> survivorActors = [];

    // The specialists who lie knocked down in a room no player is in, so their figure is gone (host only).
    private readonly Dictionary<int, CrewDownSave> savedWaitingDown = [];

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
        => RecruitBlock(encounter) switch
        {
            DialogueBlock.Gone => Survivors.IsLost(encounter.Id) ? "They did not make it" : "Already with you",
            DialogueBlock.Locked => "Connect the Communications source to find specialists",
            DialogueBlock.Held => "Clear the building first",
            DialogueBlock.Full => "The base cannot feed more people",
            _ => null,
        };

    /// <summary>Returns what keeps a survivor from joining now, which the dialogue says in their own words.</summary>
    public DialogueBlock RecruitBlock(SurvivorEncounter encounter)
    {
        if (Survivors.IsGone(encounter.Id))
        {
            return DialogueBlock.Gone;
        }

        if (!EncounterVisible(encounter))
        {
            return DialogueBlock.Locked;
        }

        if (BuildingHeld(encounter.Home))
        {
            return DialogueBlock.Held;
        }

        return encounter.Specialist == null && Survivors.IsFull ? DialogueBlock.Full : DialogueBlock.None;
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
            return;
        }

        IReadOnlyList<SurvivorCost> asked = RecruitCost(encounter);
        foreach (SurvivorCost cost in asked)
        {
            if (Local.Bag.CountOf(cost.Item) < cost.Count)
            {
                return;
            }
        }

        foreach (SurvivorCost cost in asked)
        {
            Local.Bag.Remove(cost.Item, cost.Count);
        }

        if (asked.Count > 0)
        {
            BagChanged();
            Local.FaceRight(encounter.Position.X >= Local.Position.X);
            Local.HandOver(asked[0].Item);
        }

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
            if (Survivors.IsGone(encounter.Id) || !EncounterVisible(encounter) || figure is { Dead: true } or { Down: true } || !PointSeen(zone.Id, spot) || Math.Abs(spot.X - position.X) > 30f || Math.Abs(spot.Y - position.Y) > 20f)
            {
                continue;
            }

            SurvivorEncounter chosen = encounter;
            Discover(DiscoveryFlag.People);
            if (BuildingHeld(encounter.Home))
            {
                return Interaction.Refused($"{chosen.Name} is hiding: clear the building first", ActionIcon.Talk, ActionAnchor.Person(spot));
            }

            string who = encounter.Specialist is { } kind ? $"{encounter.Name}, the {SpecialistCatalog.Noun(kind)}" : encounter.Name;
            return new Interaction { Prompt = $"E  Talk to {who}", Primary = () => StartTalk(SpeakerOf(chosen), spot, figure), Icon = ActionIcon.Talk, Anchor = ActionAnchor.Person(spot) };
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
        stories = SurvivorStories.Assign(Seed, Encounters.Concat(SpecialistEncounters).Select(e => (e.Id, e.Trade)));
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
                if (savedWaitingDown.Remove(encounter.Id, out CrewDownSave? lain) && lain.Zone == encounter.Zone)
                {
                    actor.LieAgain(new Vector2(lain.X, lain.Y), lain.DownFor);
                }
                BelongingView belonging = ShowBelonging(StoryOf(encounter.Id, encounter.Trade), encounter.Id, encounter.Zone, encounter.Position);
                survivorBelongings[encounter.Id] = belonging;
                actor.Glance(belonging.Position.X);
            }
        }
    }

    private List<CrewDownSave> WaitingDownToSave()
        => survivorActors.Values.Where(a => a.Down && !a.Dead).Select(Lain)
            .Concat(savedWaitingDown.Values.Where(s => !survivorActors.ContainsKey(s.Key)))
            .Where(s => !Survivors.IsGone(s.Key))
            .OrderBy(s => s.Key).ToList();

    private void LoadWaitingDown(IEnumerable<CrewDownSave> waiting)
    {
        foreach (CrewDownSave lain in waiting.Where(w => SpecialistEncounters.Any(e => e.Id == w.Key)))
        {
            savedWaitingDown[lain.Key] = lain;
        }
    }

    private static CrewDownSave Lain(SurvivorActor actor)
        => new() { Key = actor.Encounter.Id, Zone = actor.Zone, X = actor.Position.X, Y = actor.Position.Y, DownFor = actor.DownedFor };

    private void RemoveSurvivorFigure(SurvivorActor actor)
    {
        if (IsHost && actor.Down && !actor.Dead && !Survivors.IsGone(actor.Encounter.Id))
        {
            savedWaitingDown[actor.Encounter.Id] = Lain(actor);
        }

        survivorActors.Remove(actor.Encounter.Id);
        RemoveBelonging(survivorBelongings, actor.Encounter.Id);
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
            bool stored = false;
            if (yield > 0)
            {
                Manor.Deposit("beans", yield);
                stored = true;
            }

            stored |= DepositProjectGoods();
            if (stored)
            {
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
        MealResult meal = Survivors.Feed(Manor.Stash, IllnessRules.MealChance(SafeWater), spawnRandom.Float);
        BroadcastManor();
        BroadcastSurvivors();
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

                break;
            case "dismiss":
                if (Survivors.Remove(id))
                {
                    BroadcastSurvivors();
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
            BroadcastCue("recruit", encounter.Specialist != null ? 1f : 0.6f);
            return;
        }

        foreach (SurvivorCost cost in RecruitCost(encounter))
        {
            SendGrant(peer, cost.Item, cost.Count);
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
        Hud.RefreshLocations();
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
