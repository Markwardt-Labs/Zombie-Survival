namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly List<EventSite> eventSites = [];

    private readonly HashSet<string> eventCaches = [];

    private readonly Dictionary<string, int> distressSignals = [];

    private readonly HashSet<int> migrants = [];

    private WorldEventKind eventKind;

    private WorldEventKind shownWeather;

    private float eventLeft;

    private float eventCooldown = WorldEventPlan.FirstDelay;

    private float eventBlend;

    private float migrationTimer;

    private float migrationSign = 1f;

    private int nextSiteId = 1;

    private RainOverlay? rain;

    private WeatherOverlay? skyOverlay;

    private float lightningFlash;

    private int lightningCount;

    private int boltVariant;

    private float boltPlace;

    private float rainbowLeft;

    private bool wasRaining;

    /// <summary>Gets the timed world event that is running, or none.</summary>
    public WorldEventKind ActiveEvent => eventKind;

    /// <summary>Gets the sites the world events left in the streets.</summary>
    public IReadOnlyList<EventSite> EventSites => eventSites;

    /// <summary>Gets whether the electric fence of the base has power: a power outage kills it unless the base has a generator.</summary>
    public bool FenceHasPower => WorldEventPlan.FencePowered(eventKind, Campaign.HasProject(BaseProjects.Generator));

    /// <summary>Gets how far the detect range of zombies is scaled by the weather.</summary>
    public float EventDetect => WorldEventPlan.DetectMultiplier(eventKind);

    /// <summary>Gets how fast stamina comes back with the weather.</summary>
    public float EventStamina => WorldEventPlan.StaminaMultiplier(eventKind) * VitalRules.Relief(eventKind, GearRules.WeatherRelief(eventKind, Local.Bag.CountOf), Vitals.Cold, ClothingRules.WeatherFactor(eventKind, Local.Bag.Worn, Local.Bag.CountOf) * (eventKind is WorldEventKind.ColdSnap or WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail ? ProjectGoods.DressFactor(Campaign.HasProject(BaseProjects.DryingRack)) : 1f));

    /// <summary>Starts an event now on the host, ending a running one first; returns whether it began.</summary>
    public bool ForceEvent(WorldEventKind kind)
    {
        if (!IsHost || !built)
        {
            return false;
        }

        if (eventKind != WorldEventKind.None)
        {
            EndWorldEvent();
        }

        return StartWorldEvent(kind);
    }

    /// <summary>Returns the saved part of the events.</summary>
    public WorldEventData EventsToData()
        => new()
        {
            Active = eventKind == WorldEventKind.Migration ? string.Empty : WorldEventPlan.Id(eventKind),
            Left = eventLeft,
            Cooldown = eventCooldown,
        };

    /// <summary>Restores the saved part of the events.</summary>
    public void LoadEvents(WorldEventData data)
    {
        eventKind = WorldEventPlan.FromId(data.Active);
        if (eventKind == WorldEventKind.Migration)
        {
            eventKind = WorldEventKind.None;
        }

        eventLeft = eventKind == WorldEventKind.None ? 0f : Math.Clamp(data.Left, 1f, WorldEventPlan.Duration(eventKind));
        eventCooldown = Math.Clamp(data.Cooldown, 0f, WorldEventPlan.MaxCooldown);

        // Weather that was already running is up at once: it did not start because the game was loaded or joined.
        shownWeather = WorldEventPlan.IsWeather(eventKind) ? eventKind : WorldEventKind.None;
        eventBlend = shownWeather == WorldEventKind.None ? 0f : 1f;
        groundSnow = WeatherRules.SnowCover(eventKind);
        for (int i = 0; i < groundMarks.Length; i++)
        {
            groundMarks[i] = WeatherMarkRules.Target((WeatherMark)i, eventKind);
        }
    }

    // The sites that are out, for a client who joins and for the save (host side).
    private List<EventSiteSync> EventSitesToSync()
        => eventSites.Select(s => new EventSiteSync { Id = s.Id, Kind = (int)s.Kind, Zone = s.Zone, X = s.Position.X, Y = s.Position.Y, Prop = s.Prop, Seed = s.Seed, Age = s.Age, Opened = s.Opened }).ToList();

    // Draws the sites that were out when this client joined or when the game was saved, with their age and whether they were opened.
    private void LoadEventSites(IEnumerable<EventSiteSync> sites)
    {
        foreach (EventSiteSync sync in sites.Where(s => s.Zone >= 0 && s.Zone < City.Zones.Count && eventSites.All(e => e.Id != s.Id) && StreetPropCatalog.All.Any(d => d.Id == s.Prop)))
        {
            EventSite site = CreateSite(sync.Id, (EventSiteKind)sync.Kind, sync.Zone, new Vector2(sync.X, sync.Y), sync.Prop, sync.Seed);
            site.Age = sync.Age;
            nextSiteId = Math.Max(nextSiteId, sync.Id + 1);
            // Set here and not through MarkSiteOpened, which makes the noise of a crate being opened.
            site.Opened = sync.Opened;
            if (!site.Falling)
            {
                BlockSite(site);
            }
        }
    }

    private void TickWorldEvents(float dt)
    {
        for (int i = eventSites.Count - 1; i >= 0; i--)
        {
            EventSite site = eventSites[i];
            bool falling = site.Falling;
            site.Age += dt;
            if (falling && !site.Falling)
            {
                BlockSite(site);
                if (IsHost)
                {
                    HostLandCrate(site);
                }
            }

            if (site.Age > EventSite.Lifetime)
            {
                RemoveSite(site);
            }
        }

        UpdateWeather(dt);
        UpdateStrangers(dt);
        if (IsHost)
        {
            TickDogPack();
            TickStrangers();
            TickCarAlarm(dt);
            TickBeacon(dt);
            HostEventTick(dt);
            TickGuards(dt);
        }
    }

    private void UpdateWeather(float dt)
    {
        bool weather = WorldEventPlan.IsWeather(eventKind);
        if (weather)
        {
            shownWeather = eventKind;
        }

        eventBlend = Mathf.MoveToward(eventBlend, weather ? 1f : 0f, dt * 0.25f);
        if (!weather && eventBlend <= 0f)
        {
            shownWeather = WorldEventKind.None;
        }

        float gloom = WorldEventPlan.Gloom(shownWeather) * eventBlend;
        if (shownWeather == WorldEventKind.Blackout)
        {
            gloom *= 1f - lighting.Cycle.Daylight;
        }

        lightningFlash = Math.Max(0f, lightningFlash - dt);
        gloom *= Accessibility.Lightning(lightningFlash, 0.2f, GameSettings.Current.ReduceFlashing);

        lighting.SetWeather(Colors.White.Lerp(WorldEventPlan.Tint(shownWeather), eventBlend), gloom);
        UpdateSkyEffects(dt);
        lighting.SetMoon(shownWeather == WorldEventKind.BrightMoon ? eventBlend : 0f);
        bool first = skyOverlay == null;
        if (rain == null)
        {
            rain = new RainOverlay();
            Hud.AddToPicture(rain);
        }

        if (skyOverlay == null)
        {
            skyOverlay = new WeatherOverlay();
            Hud.AddToPicture(skyOverlay);
        }

        SetWeatherView();
        ShowWeatherIn(City.Zones[Local.Zone]);
        if (first)
        {
            skyOverlay.Snap();
            rain.Snap();
        }
    }

    // What of the weather shows over the picture in a zone.
    private void ShowWeatherIn(ZoneInfo zone)
    {
        if (skyOverlay != null)
        {
            skyOverlay.FogScale = WeatherRules.FogDensity(zone.District);
            skyOverlay.SetLight((lighting.Cycle.Ambient.R + lighting.Cycle.Ambient.G + lighting.Cycle.Ambient.B) / 3f);
            skyOverlay.Set(shownWeather, zone.Kind is ZoneKind.Street or ZoneKind.Yard or ZoneKind.Roof ? eventBlend : 0f);
        }

        if (rain == null)
        {
            return;
        }

        rain.Target = WorldEventPlan.Rains(eventKind) && zone.Kind is ZoneKind.Street or ZoneKind.Yard ? 1f : 0f;
        if (WorldEventPlan.Rains(eventKind))
        {
            rain.Weather = eventKind;
        }
    }

    private void HostEventTick(float dt)
    {
        if (eventKind != WorldEventKind.None)
        {
            eventLeft -= dt;
            if (eventKind == WorldEventKind.Migration)
            {
                TickMigration(dt);
            }

            if (eventLeft <= 0f)
            {
                EndWorldEvent();
            }

            return;
        }

        if (WorldEventPlan.Blocked(RaidActive, FinalRaidActive, Phase) || Players.Values.All(p => p.Dead))
        {
            return;
        }

        eventCooldown -= dt;
        if (eventCooldown <= 0f)
        {
            StartWorldEvent(WorldEventKind.None);
        }
    }

    private bool StartWorldEvent(WorldEventKind forced)
    {
        PlayerActor[] targets = Players.Values.Where(p => !p.Dead).ToArray();
        if (targets.Length == 0)
        {
            return false;
        }

        PlayerActor anchor = spawnRandom.Pick(targets);
        (int street, Vector2 around) = SpawnAnchor(anchor);
        if (City.Zones[street].Kind != ZoneKind.Street)
        {
            eventCooldown = 30f;
            return false;
        }

        District district = City.Zones[street].District;
        int firstZombie = nextZombieId;
        int firstHostile = nextHostileId;
        int firstSite = nextSiteId;
        HashSet<string> cachesBefore = [.. eventCaches];
        WorldEventKind kind = forced != WorldEventKind.None ? forced : WorldEventPlan.Pick(WithVisitors(WorldEventPlan.Weights(ZombieGroup, district, lighting.Cycle.Daylight < 0.2f, district is District.Suburbs or District.Industrial)), spawnRandom.Float());
        bool began = kind switch
        {
            WorldEventKind.SupplyDrop => DropSupplies(street, around, district),
            WorldEventKind.Distress => CallDistress(street, around, district) || DropSupplies(street, around, district),
            WorldEventKind.Convoy => WreckConvoy(street, around, district),
            WorldEventKind.Migration => StartMigration(street, around, district),
            WorldEventKind.Airdrop => DropAirdrop(street, around, district),
            WorldEventKind.Refugees => LeaveRefugeeTrail(street, around, district),
            WorldEventKind.DogPack => LeaveDogPack(street, around),
            WorldEventKind.TradersCaravan => ParkCaravan(street, around, district),
            WorldEventKind.LightningStrike => StrikeLightning(street, around),
            WorldEventKind.LooterBand => LeaveLooterBand(street, around, district),
            WorldEventKind.Strangers => LeaveStrangers(street, around),
            WorldEventKind.CarAlarm => StartCarAlarm(street, around),
            WorldEventKind.GunfireAfar => HearGunfire(street, around, district),
            WorldEventKind.RoadsideStash => LeaveRoadsideStash(street, around, district),
            WorldEventKind.HowlerCall => LeaveHowler(street, around, district),
            WorldEventKind.BellsToll => StartBeacon("bell", WorldEventPlan.BellSeconds, 5f, 800f, street, around),
            WorldEventKind.GeneratorHum => StartBeacon("genhum", WorldEventPlan.HumSeconds, 4f, 700f, street, around),
            WorldEventKind.WallCollapse => CollapseWall(street, around, district),
            WorldEventKind.CarrionCrows => LeaveCrows(street, around, district),
            _ when WorldCues.Of(kind) is { } cue => HearCue(cue, street, around, district),
            _ when WorldEventPlan.IsTimed(kind) => true,
            _ => false,
        };
        if (!began)
        {
            eventCooldown = 45f;
            return false;
        }

        TagGuards(firstZombie, firstHostile, firstSite, cachesBefore);

        if (kind is WorldEventKind.SmokePall or WorldEventKind.Windstorm or WorldEventKind.BellsToll or WorldEventKind.WallCollapse or WorldEventKind.GeneratorHum or WorldEventKind.CarrionCrows)
        {
            CountLiving("newcues");
        }

        if (WorldCues.IsSixth(kind))
        {
            CountLiving("newcues");
            CountLiving("sixthcues");
        }

        if (WorldCues.IsSeventh(kind))
        {
            CountLiving("newcues");
            CountLiving("seventhcues");
        }

        if (WorldCues.IsNinth(kind))
        {
            CountLiving("newcues");
            CountLiving("ninthcues");
        }

        if (WorldCues.IsTenth(kind))
        {
            CountLiving("newcues");
            CountLiving("tenthcues");
        }

        if (WorldCues.IsTwelfth(kind) || WorldCues.IsRound17(kind))
        {
            CountLiving("newcues");
        }

        if (WorldEventPlan.IsTimed(kind))
        {
            if (kind is WorldEventKind.Windstorm or WorldEventKind.DustStorm)
            {
                BroadcastSound("wind", street, around);
            }

            dressedCounted = Local != null && ClothingRules.Suits(kind, Local.Bag.Worn, Local.Bag.CountOf);
            if (dressedCounted)
            {
                CountLiving(FeatShareRules.Dressed);
            }

            eventKind = kind;
            eventLeft = WorldEventPlan.Duration(kind);
            BroadcastEvent();
        }
        else
        {
            eventCooldown = Difficulty.EventCooldown(WorldEventPlan.Cooldown(spawnRandom.Float()));
        }

        return true;
    }

    private void EndWorldEvent()
    {
        eventKind = WorldEventKind.None;
        eventLeft = 0f;
        eventCooldown = Difficulty.EventCooldown(WorldEventPlan.Cooldown(spawnRandom.Float()));
        migrants.Clear();
        BroadcastEvent();
    }

    private void BroadcastEvent()
    {
        if (HasPeers)
        {
            Rpc(nameof(RpcWorldEvent), (int)eventKind, eventLeft);
        }
    }

    private bool DropSupplies(int street, Vector2 around, District district)
    {
        Vector2? point = City.FindStreetPoint(spawnRandom, street, around, 200f, 420f);
        if (point == null)
        {
            return false;
        }

        AddSite(EventSiteKind.Crate, street, point.Value, "supply_crate");
        SpawnAround(street, point.Value, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(2, 5), ZombieGroup, 6, district, Players.Count)), 60f, 200f, false);
        BroadcastSound("flare", street, point.Value);
        BroadcastSound("crash", street, point.Value);
        return true;
    }

    private bool CallDistress(int street, Vector2 around, District district)
    {
        List<BuildingInfo> options = City.Buildings
            .Where(b => !b.IsManor && b.Id != Campaign.Base && !IsPlaceBuilding(b.Id) && b.Street == street && b.Rooms.Count > 0 && !clearedBuildings.Contains(b.Id) && Math.Abs(b.DoorX - around.X) > 220f)
            .ToList();
        if (options.Count == 0)
        {
            return false;
        }

        BuildingInfo building = spawnRandom.Pick(options);
        List<(ZoneInfo Room, ContainerInfo Container)> containers = building.Rooms
            .Select(id => City.Zones[id])
            .SelectMany(room => room.Containers.Select(c => (room, c)))
            .Where(p => !searchedSet.Contains(ContainerKey(p.room.Id, p.c.Id)))
            .ToList();
        if (containers.Count == 0)
        {
            return false;
        }

        (ZoneInfo cacheRoom, ContainerInfo cache) = spawnRandom.Pick(containers);
        eventCaches.Add(ContainerKey(cacheRoom.Id, cache.Id));
        int count = Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(3, 6), ZombieGroup, 8, district, Players.Count));
        for (int i = 0; i < count; i++)
        {
            Vector2? point = null;
            for (int attempt = 0; attempt < 30 && point == null; attempt++)
            {
                Vector2? candidate = cacheRoom.FreePoint(spawnRandom, 20, cacheRoom.Width - 20);
                if (candidate != null && cacheRoom.Gates.All(g => cacheRoom.Arrival(g).DistanceTo(candidate.Value) > 90f))
                {
                    point = candidate;
                }
            }

            if (point != null)
            {
                SpawnZombie(RollKind(ZombieSetting.Building, cacheRoom.Id), cacheRoom.Id, point.Value).HomeBuilding = building.Id;
            }
        }

        ZoneInfo zone = City.Zones[street];
        distressSignals[ContainerKey(cacheRoom.Id, cache.Id)] = AddSite(EventSiteKind.Signal, street, new Vector2(building.DoorX + 34f, zone.Floor.Position.Y + 26f), "flare_plume").Id;
        BroadcastSound("click", street, new Vector2(building.DoorX, CityMap.LaneY));
        return true;
    }

    private bool WreckConvoy(int street, Vector2 around, District district)
    {
        Vector2? start = City.FindStreetPoint(spawnRandom, street, around, 380f, 700f);
        if (start == null)
        {
            return false;
        }

        ZoneInfo zone = City.Zones[street];
        float dir = start.Value.X > around.X ? 1f : -1f;
        float y = zone.Floor.End.Y - 8f;
        IReadOnlyList<string> props = WorldEventPlan.ConvoyProps(district);
        float x = Math.Clamp(start.Value.X, zone.Floor.Position.X + 260f, zone.Floor.End.X - 260f);
        for (int i = 0; i < props.Count; i++)
        {
            AddSite(EventSiteKind.Wreck, street, new Vector2(x + (dir * 150f * i), y), props[i]);
        }

        for (int i = 0; i < 2; i++)
        {
            AddSite(EventSiteKind.Cargo, street, new Vector2(x + (dir * (75f + (150f * i))), zone.Floor.End.Y - 6f), "supply_crate");
        }

        Vector2 middle = new(x + (dir * 150f), y);
        SpawnAround(street, middle, Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(4, 7), ZombieGroup, 9, district, Players.Count)), 20f, 170f, false);
        BroadcastSound("break", street, middle);
        return true;
    }

    private bool StartMigration(int street, Vector2 around, District district)
    {
        ZoneInfo zone = City.Zones[street];
        BuildingInfo? home = Campaign.Base >= 0 ? City.Buildings[Campaign.Base] : null;
        migrationSign = home == null ? (spawnRandom.Chance(0.5f) ? 1f : -1f) : home.Street == street ? (home.DoorX >= around.X ? 1f : -1f) : (home.Street > street ? 1f : -1f);
        float head = around.X - (migrationSign * 360f);
        if (head < zone.Floor.Position.X + 200f || head > zone.Floor.End.X - 200f)
        {
            migrationSign = -migrationSign;
            head = around.X - (migrationSign * 360f);
        }

        int count = Difficulty.Zombies(ZombieRoster.Scale(spawnRandom.Int(8, 13), ZombieGroup, 18, district, Players.Count));
        migrants.Clear();
        for (int i = 0; i < count; i++)
        {
            Vector2 point = new(head - (migrationSign * i * spawnRandom.Range(30f, 44f)), spawnRandom.Range(zone.Floor.Position.Y + 18f, zone.Floor.End.Y - 12f));
            if (!zone.CanStand(point))
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(ZombieSetting.Street, street), street, point);
            zombie.March(migrationSign);
            migrants.Add(zombie.Id);
        }

        if (migrants.Count == 0)
        {
            return false;
        }

        migrationTimer = 0f;
        BroadcastSound("groan", street, new Vector2(head, CityMap.LaneY));
        return true;
    }

    private void TickMigration(float dt)
    {
        migrationTimer -= dt;
        if (migrationTimer > 0f)
        {
            return;
        }

        migrationTimer = 1.5f;
        BuildingInfo? home = Campaign.Base >= 0 ? City.Buildings[Campaign.Base] : null;
        foreach (int id in migrants.ToList())
        {
            if (!Zombies.TryGetValue(id, out ZombieActor? zombie) || !zombie.Alive)
            {
                migrants.Remove(id);
                continue;
            }

            float sign = migrationSign;
            if (home != null && home.Street == zombie.Zone)
            {
                float gap = home.DoorX - zombie.Position.X;
                sign = Math.Abs(gap) < 90f ? 0f : Math.Sign(gap);
            }

            if (sign != 0f)
            {
                zombie.March(sign);
            }
        }
    }

    private void SpawnAround(int street, Vector2 center, int count, float min, float max, bool aggro)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2? point = City.FindStreetPoint(spawnRandom, street, center, min, max);
            if (point == null)
            {
                continue;
            }

            ZombieActor zombie = SpawnZombie(RollKind(ZombieSetting.Street, street), street, point.Value);
            zombie.Aggro = aggro;
        }
    }

    private EventSite AddSite(EventSiteKind kind, int zone, Vector2 position, string prop, int? fixedSeed = null)
    {
        int id = nextSiteId++;
        int seed = fixedSeed ?? SeededRandom.From(Seed, 901, id).Int(0, 1000);
        EventSite site = CreateSite(id, kind, zone, position, prop, seed);
        if (HasPeers)
        {
            Rpc(nameof(RpcEventSite), id, (int)kind, zone, position.X, position.Y, prop, seed);
        }

        return site;
    }

    private EventSite CreateSite(int id, EventSiteKind kind, int zone, Vector2 position, string prop, int seed)
    {
        EventSite site = new() { Id = id, Kind = kind, Zone = zone, Position = position, Prop = prop, Seed = seed };
        EventSiteView view = new(site);
        EntityParent(zone).AddChild(view);
        view.Position = position;
        site.View = view;
        eventSites.Add(site);
        // A crate still in the air is in nobody's way yet.
        if (!site.Falling)
        {
            BlockSite(site);
        }

        return site;
    }

    private void BlockSite(EventSite site)
    {
        if (site.Kind != EventSiteKind.Signal && StreetPropCatalog.TryGet(site.Prop, out StreetPropDef? def) && ColliderRule.MustBlock(def))
        {
            SetWorldBlocks($"site:{site.Id}", site.Zone, [Colliders.Of(def, site.Position)]);
        }
    }

    private void RemoveSite(EventSite site)
    {
        site.View?.QueueFree();
        eventSites.Remove(site);
        SetWorldBlocks($"site:{site.Id}", site.Zone, []);
    }

    private void MarkSiteOpened(int id)
    {
        EventSite? site = eventSites.Find(s => s.Id == id);
        if (site == null)
        {
            return;
        }

        site.Opened = true;
        if (site.Kind != EventSiteKind.Signal)
        {
            PlaySound("pickup", site.Position, site.Zone, 0.8f);
        }
    }

    private Interaction? EventInteraction(ZoneInfo zone, Vector2 position)
    {
        foreach (EventSite site in eventSites)
        {
            if (!site.CanOpen || site.Zone != zone.Id || Math.Abs(site.Position.X - position.X) > 34f || Math.Abs(site.Position.Y - position.Y) > 22f)
            {
                continue;
            }

            bool crate = site.Kind == EventSiteKind.Crate;
            bool picks = !crate && Local.Bag.CountOf("lockpick") > 0;
            bool bags = crate && site.Seed >= EventSite.BagSeed;
            string prompt = bags ? "E  Search the dropped bags" : crate ? "E  Open supply crate" : picks ? "E  Pick the cargo lock" : "E  Pry open locked cargo";
            float seconds = bags ? 1.8f : crate ? 2.4f : picks ? 3f : 6f;
            int id = site.Id;
            return new Interaction { Prompt = prompt, Primary = () => BeginHold(() => RequestOpenSite(id), seconds, bags ? CrewTool.Hand : crate ? CrewTool.Crowbar : picks ? CrewTool.Lockpick : CrewTool.Crowbar), Icon = crate ? ActionIcon.Search : picks ? ActionIcon.Unlock : ActionIcon.Smash, Anchor = new ActionAnchor(site.Position, 26f) };
        }

        return null;
    }

    private void RequestOpenSite(int id)
    {
        if (IsHost)
        {
            HostOpenSite(Local.PeerId, id);
        }
        else
        {
            RpcId(1, nameof(RpcOpenSite), id);
        }
    }

    private void HostOpenSite(int peer, int id)
    {
        EventSite? site = eventSites.Find(s => s.Id == id);
        if (site == null || !site.CanOpen)
        {
            return;
        }

        MarkSiteOpened(id);
        if (HasPeers)
        {
            Rpc(nameof(RpcSiteOpened), id);
        }

        SeededRandom random = SeededRandom.From(Seed, 900, id);
        District district = City.Zones[site.Zone].District;
        List<(string Id, int Count)> loot = site.Seed >= EventSite.BagSeed
            ? LootTable.Belongings(random, district)
            : site.Seed >= EventSite.AirdropSeed
                ? LootTable.Airdrop(random, district, site.Seed - EventSite.AirdropSeed)
                : LootTable.Event(random, district, site.Kind == EventSiteKind.Crate ? random.Int(8, 11) : random.Int(5, 8));
        SendLoot(peer, loot);
    }

    /// <summary>Swaps the loot of a container for a better stack when a distress call marked it.</summary>
    private List<(string Id, int Count)> EventCacheLoot(int zoneId, int containerId, SeededRandom random, List<(string Id, int Count)> loot)
    {
        if (!eventCaches.Remove(ContainerKey(zoneId, containerId)))
        {
            return loot;
        }

        // The call was answered: its flare in the street goes out on every machine.
        if (distressSignals.Remove(ContainerKey(zoneId, containerId), out int signal))
        {
            MarkSiteOpened(signal);
            if (HasPeers)
            {
                Rpc(nameof(RpcSiteOpened), signal);
            }
        }

        return LootTable.Event(random, City.Zones[zoneId].District, random.Int(7, 10));
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcWorldEvent(int kind, float left)
    {
        bool began = eventKind != (WorldEventKind)kind;
        eventKind = (WorldEventKind)kind;
        eventLeft = left;
        if (began && left > 0f && WorldEventPlan.IsTimed(eventKind) && Local != null && ClothingRules.Suits(eventKind, Local.Bag.Worn, Local.Bag.CountOf))
        {
            NoteFeat(FeatShareRules.Dressed);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcEventSite(int id, int kind, int zone, float x, float y, string prop, int seed)
    {
        if (built && zone >= 0 && zone < City.Zones.Count && StreetPropCatalog.All.Any(d => d.Id == prop))
        {
            CreateSite(id, (EventSiteKind)kind, zone, new Vector2(x, y), prop, seed);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.AnyPeer, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcOpenSite(int id)
    {
        if (IsHost && built)
        {
            HostOpenSite(Multiplayer.GetRemoteSenderId(), id);
        }
    }

    [Rpc(MultiplayerApi.RpcMode.Authority, TransferMode = MultiplayerPeer.TransferModeEnum.Reliable)]
    private void RpcSiteOpened(int id)
    {
        if (built)
        {
            MarkSiteOpened(id);
        }
    }

    // The bolt shape and place come from the strike count and the seed, not a random stream, so no other draw moves. The rainbow rises after a rain of the day hours on some days and fades out over a minute.
    private void UpdateSkyEffects(float dt)
    {
        bool raining = shownWeather is WorldEventKind.Storm or WorldEventKind.Thunderstorm or WorldEventKind.Hail && eventBlend > 0.5f;
        if (wasRaining && !raining && lighting.Cycle.Daylight > 0.55f && FigureMath.Hash(Seed, lightningCount + 3, 9) < 0.45f)
        {
            rainbowLeft = 70f;
        }

        wasRaining = raining;
        FireLight.Damp = WorldEventPlan.Rains(shownWeather) && Local != null && City.Zones[Local.Zone].IsOutdoors ? eventBlend : 0f;
        rainbowLeft = raining ? 0f : Math.Max(0f, rainbowLeft - dt);
        float rainbow = Math.Clamp(Math.Min(rainbowLeft / 12f, (70f - rainbowLeft) / 8f), 0f, 1f) * (rainbowLeft > 0f ? 1f : 0f);
        lighting.SetSkyEffects(lightningFlash / 0.2f, boltVariant, boltPlace, rainbow);
    }
}
