namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<int, LocationBook> remoteLocations = [];

    private float locationTimer;

    private bool quietLearning;

    private float neighbourTimer;

    /// <summary>Gets what the local player knows of the locations that have to be found, the pity of their searches and the location the compass points at.</summary>
    public LocationBook Locations { get; } = new();

    /// <summary>Gets every location of this world that has to be found, with where it is. It comes from the seed, so every peer has the same one.</summary>
    public LocationDirectory LocationIndex { get; private set; } = null!;

    /// <summary>Gets the location the compass points at, or null.</summary>
    public LocationId? Tracked => Locations.Tracked;

    /// <summary>Gets what may be found now: the tier the players have reached.</summary>
    public LocationGate LocationTier => LocationGate.Of(Campaign, Progress.Districts.DefaultIfEmpty(0).Max());

    /// <summary>Returns where a location is when the local player knows of it, or null. The base, outposts and nodes are known from the campaign, everything else from the book.</summary>
    public LocationInfo? KnownInfo(LocationId id)
    {
        switch (id.Kind)
        {
            case LocationKind.Base:
            case LocationKind.Outpost:
                return LocationIndex.Resolve(id, Campaign);
            case LocationKind.Node:
                return City.NodeOf(id.Value) is { } node && (Campaign.Outposts.Contains(id.Value) || Campaign.Lost.Contains(id.Value) || Progress.Districts.Contains((int)City.Zones[node.Zone].District)) ? LocationIndex.Resolve(id, Campaign) : null;
            default:
                return Locations.Has(id) && LocationIndex.Find(id) is { } info && !Gone(info) ? info : null;
        }
    }

    /// <summary>Returns the locations the local player knows, grouped for the list: sources, specialists, places, survivors, then the base, the outposts and the stations.</summary>
    public IEnumerable<LocationInfo> KnownLocations()
    {
        foreach (LocationId id in Locations.Known.OrderBy(i => (int)i.Kind))
        {
            if (KnownInfo(id) is { } info)
            {
                yield return info;
            }
        }

        if (KnownInfo(LocationId.BaseId) is { } home)
        {
            yield return home;
        }

        foreach (int outpost in Campaign.Outposts.Order())
        {
            if (KnownInfo(new LocationId(outpost >= CampaignState.NodeBase ? LocationKind.Node : LocationKind.Outpost, outpost)) is { } info)
            {
                yield return info;
            }
        }

        foreach (RouteNode node in City.Nodes.Where(n => !Campaign.Outposts.Contains(n.Id)))
        {
            if (KnownInfo(new LocationId(LocationKind.Node, node.Id)) is { } info)
            {
                yield return info;
            }
        }
    }

    /// <summary>Returns where a location is in words: the building and its street, or the street or tunnel of a station, and the district.</summary>
    public string LocationWhere(LocationInfo info)
    {
        string district = City.Info(info.District)?.Name ?? info.District.ToString();
        string street = City.Zones[info.Zone].Name;
        return info.Building >= 0 && info.Id.Kind != LocationKind.Base ? $"{City.Buildings[info.Building].Name} on {street}, {district}" : $"{street}, {district}";
    }

    /// <summary>Starts pointing the compass at a known location, or stops with null.</summary>
    public void Track(LocationId? id)
    {
        Locations.Track(id is { } want && KnownInfo(want) != null ? want : null);
        if (Locations.Tracked != null && TrackedErrand != 0)
        {
            TrackedErrand = 0;
            Hud.RefreshJournal();
        }

        profileDirty = true;
        UpdateCompass();
        Hud.RefreshLocations();
    }

    /// <summary>Moves a known location to the archive, which also stops the compass pointing at it when it did. The player's choice, kept in their save; nothing archives a location by itself.</summary>
    public void ArchiveLocation(LocationId id)
    {
        if (Locations.Archive(id))
        {
            profileDirty = true;
            UpdateCompass();
            Hud.RefreshLocations();
        }
    }

    /// <summary>Takes a location out of the archive.</summary>
    public void RestoreLocation(LocationId id)
    {
        if (Locations.Restore(id))
        {
            profileDirty = true;
            Hud.RefreshLocations();
        }
    }

    /// <summary>Learns a location for the local player. It does nothing for a location that is past the tier or known already, so every route of discovery goes through the same gate. Returns whether it was new.</summary>
    public bool Learn(LocationId id)
    {
        LocationInfo? info = LocationIndex.Find(id);
        return info != null && LocationDiscoveryRules.IsEligible(info, LocationTier) && Remember(id);
    }

    /// <summary>Tells the local player a location the host already checked and drew for them.</summary>
    private bool Remember(LocationId id)
    {
        if (!Locations.Discover(id))
        {
            return false;
        }

        if (id.Kind == LocationKind.Place && PlanOf(id.Value) is { } plan)
        {
            NotePlace(plan, RumorCatalog.Told);
        }

        profileDirty = true;
        Discoveries.Mark(MenuTab.Locations);
        Discover(DiscoveryFlag.Locations);
        Hud.RefreshLocations();
        UpdateCompass();
        return true;
    }

    private void InitLocations()
    {
        LocationIndex = new LocationDirectory(City, Encounters, SpecialistEncounters, Places);
        Locations.Discovered -= AnnounceLocation;
        Locations.Discovered += AnnounceLocation;
    }

    // The one place where a location becomes newly known for the local player: the interface says so once. Nothing is said for what is loaded, for automated runs that learn everything, or for what other players find.
    private void AnnounceLocation(LocationId id)
    {
        if (!quietLearning && LocationIndex.Find(id) is { } info)
        {
            Hud.AnnounceLocation(info);
        }
    }

    private void LoadLocations(PlayerSave? saved)
        => Locations.Load(saved == null ? null : saved.Locations ?? MigratedLocations(saved));

    // What a save from before locations had to be found implies, so that no old player loses a source, a place or a tracked source.
    private LocationData MigratedLocations(PlayerSave saved)
        => LocationDiscoveryRules.FromOldSave(LocationIndex, Campaign.Revealed().Select(d => d.Kind).Where(Campaign.Sites.ContainsKey), Campaign.SpecialistsKnown(), Survivors.Members.Where(m => m.Specialist != null).Select(m => m.Specialist!.Value), saved.Heard, saved.Notes.Where(n => n.Building >= 0).Select(n => n.Building), saved.Tracking);

    private bool Gone(LocationInfo info)
        => info.Id.Kind switch
        {
            LocationKind.Survivor => Survivors.IsGone(info.Id.Value),
            LocationKind.Specialist => Survivors.IsGone(SpecialistCatalog.IdOf((Specialist)info.Id.Value)),
            _ => false,
        };

    private LocationBook BookOf(int peer)
    {
        if (peer == Local.PeerId)
        {
            return Locations;
        }

        if (!remoteLocations.TryGetValue(peer, out LocationBook? book))
        {
            book = new LocationBook();
            remoteLocations[peer] = book;
        }

        return book;
    }

    private void HostLocationsJoined(int peer, PlayerSave? saved)
    {
        LocationBook book = new();
        book.Load(saved == null ? null : saved.Locations ?? MigratedLocations(saved));
        remoteLocations[peer] = book;
    }

    private LocationData? SavedLocations(PlayerActor player)
        => player.IsLocal ? Locations.ToData() : remoteLocations.TryGetValue(player.PeerId, out LocationBook? book) ? book.ToData() : savedPlayers.GetValueOrDefault(player.DisplayName)?.Locations;

    /// <summary>Rolls what a search of a container gives away of the locations of the world, on the host, for the player who searched. A desk, a bookcase or a filing cabinet now and then names a place nobody has told them of; the chance rises with every search that finds nothing.</summary>
    private void HostInformationRoll(int peer, ZoneInfo zone, ContainerInfo container, BuildingType building)
    {
        float weight = InformationRules.Weight(container.Kind, building);
        if (weight <= 0f || !Players.ContainsKey(peer))
        {
            return;
        }

        LocationBook book = BookOf(peer);
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(LocationIndex, book.Has, LocationTier);
        InformationResult result = InformationRules.Roll(SeededRandom.From(Seed, 8800 + zone.Id, container.Id), weight, book.Pity, pool, zone.District);
        book.Pity = result.Pity;
        if (result.Found is not { } found)
        {
            return;
        }

        if (peer == Local.PeerId)
        {
            FoundOnPaper(found.Id);
        }
        else if (book.Add(found.Id))
        {
            RpcId(peer, nameof(RpcLocationFound), found.Id.Key);
        }
    }

    // A find on a paper is told by the world only: the sound of paper and the page of the menu. The player says so in passing.
    private void FoundOnPaper(LocationId id)
    {
        if (!Remember(id))
        {
            return;
        }

        PlaySound("rustle", Local.Position, Local.Zone, 0.7f);
        LocalSay(InformationRules.Murmurs[(int)((uint)DialogueText.Mix(Locations.Known.Count, playTime > 0 ? (int)playTime : 1) % (uint)InformationRules.Murmurs.Count)]);
    }

    /// <summary>Lets reading a note give a chance of learning a location, once per note, without touching the pity.</summary>
    private void RollNote(int note)
    {
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(LocationIndex, Locations.Has, LocationTier);
        InformationResult result = InformationRules.Roll(SeededRandom.From(Seed, 8801, note, Locations.Known.Count), InformationRules.NoteWeight, Locations.Pity, pool, City.Zones[Local.Zone].District);
        if (result.Found != null)
        {
            Remember(result.Found.Id);
        }
    }

    // The map fragment names one or two places on the map and is used up; with nothing left to name it is kept. A parchment map names a little more.
    private void ReadMap(int slot, bool parchment)
    {
        List<LocationInfo> pool = LocationDiscoveryRules.Pool(LocationIndex, Locations.Has, LocationTier);
        if (pool.Count == 0)
        {
            return;
        }

        foreach (LocationInfo pick in LocationDiscoveryRules.FragmentPicks(SeededRandom.From(Seed, 8803, Locations.Known.Count, Journal.Read.Count), pool, City.Zones[Local.Zone].District, parchment))
        {
            Remember(pick.Id);
        }

        Local.Bag.TakeOne(slot);
        BagChanged();
        PlayOwn("pickup", 0.6f);
        Local.StartWork(CrewTool.Paper, FieldUseLook.HeldSeconds, false);
    }

    private void UpdateLocations(float dt)
    {
        locationTimer -= dt;
        if (locationTimer > 0f || Local == null || !built || Local.Dead)
        {
            return;
        }

        locationTimer = 0.5f;
        LocationGate gate = LocationTier;
        if (CurrentBuilding >= 0)
        {
            foreach (LocationInfo info in LocationDiscoveryRules.OnEntering(LocationIndex, CurrentBuilding, Locations.Has, gate).Where(i => !Gone(i) && (i.Id.Kind != LocationKind.Specialist || EncounterVisible(SpecialistEncounters.First(e => e.Specialist == (Specialist)i.Id.Value)))).ToList())
            {
                Remember(info.Id);
            }
        }

        SeeEncounters(gate);
        foreach (SourceKind source in Campaign.Sites.Keys.Where(Campaign.IsConnected))
        {
            Learn(LocationId.Of(source));
        }

        neighbourTimer -= 0.5f;
        if (neighbourTimer <= 0f)
        {
            neighbourTimer = 5f;
            foreach (int outpost in Campaign.Outposts.Where(Survivors.IsManned))
            {
                foreach (LocationInfo info in LocationDiscoveryRules.Neighbours(LocationIndex, City.OutpostPoint(outpost), CampaignState.OutpostRange, Locations.Has, gate).ToList())
                {
                    Remember(info.Id);
                }
            }
        }
    }

    // A survivor or specialist the local player stands in sight of is known from then on.
    private void SeeEncounters(LocationGate gate)
    {
        if (!encountersByZone.TryGetValue(Local.Zone, out List<SurvivorEncounter>? here))
        {
            return;
        }

        foreach (SurvivorEncounter encounter in here.Where(e => !Survivors.IsGone(e.Id) && EncounterVisible(e) && Local.Position.DistanceTo(e.Position) < 420f && PointSeen(e.Zone, e.Position)))
        {
            LocationId id = encounter.Specialist is { } specialist ? LocationId.Of(specialist) : LocationId.OfSurvivor(encounter.Id);
            if (LocationIndex.Find(id) is { } info && LocationDiscoveryRules.IsEligible(info, gate))
            {
                Remember(id);
            }
        }
    }

    /// <summary>Learns every location the tier allows for the local player, for automated runs. Nothing past the tier is learned.</summary>
    public void DebugLearnAll()
    {
        quietLearning = true;
        foreach (LocationInfo info in LocationIndex.All.Where(i => i.Id.Kind != LocationKind.Survivor))
        {
            Learn(info.Id);
        }

        quietLearning = false;
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcLocationFound(string key)
    {
        if (built && LocationId.TryParse(key, out LocationId id) && LocationIndex.Find(id) != null)
        {
            FoundOnPaper(id);
        }
    }
}
