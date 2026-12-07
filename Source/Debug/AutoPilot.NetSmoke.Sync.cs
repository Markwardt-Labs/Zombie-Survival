namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private readonly HashSet<int> netKeep = [];

    private bool netQuiet;

    private bool netFinished;

    private double netStart;

    private void NetCheck(string name, bool ok, string detail)
        => GD.Print($"NETCHECK {name} {(ok ? "PASS" : "FAIL")} t={NetElapsed():0} {detail}");

    private void NetDig(GameWorld world, string role, string label)
        => GD.Print($"NETDIG {label} {role} {NetState(world)} {world.DebugNetDigest()} [local t={NetElapsed():0} {world.DebugNetLocal()}]");

    // The host prints a mark several times, so that a client digest taken a moment earlier or later still finds its match.
    private async Task NetDigWindow(GameWorld world, string label)
    {
        for (int i = 0; i < 4; i++)
        {
            await Wait(1.5);
            NetDig(world, "host", label);
        }
    }

    private double NetElapsed()
        => (Time.GetTicksMsec() / 1000.0) - netStart;

    private async Task NetAt(double seconds)
    {
        double left = seconds - NetElapsed();
        if (left > 0.0)
        {
            await Wait(left);
        }
    }

    // The host keeps every remote player's zone free of stray zombies except the ones a step put there, and stays healthy itself.
    private async Task NetQuietLoop(GameWorld world)
    {
        while (!netFinished)
        {
            world.Local.Health = 100f;
            if (!netQuiet)
            {
                foreach (int zone in world.Players.Values.Where(p => !p.IsLocal).Select(p => p.Zone).Append(world.Local.Zone).Distinct().ToList())
                {
                    world.DebugClearZoneExcept(zone, netKeep);
                }
            }

            await Wait(1.2);
        }
    }

    private async Task<bool> NetUntil(Func<bool> condition, double seconds)
    {
        for (double waited = 0.0; waited < seconds; waited += 0.2)
        {
            if (condition())
            {
                return true;
            }

            await Wait(0.2);
        }

        return condition();
    }

    private async Task NetHealLoop(GameWorld world)
    {
        while (!netFinished)
        {
            world.Local.Health = 100f;
            await Wait(1.0);
        }
    }

    private static (ZoneInfo Zone, ContainerInfo Container) NetStreetContainer(GameWorld world)
    {
        ZoneInfo start = world.City.Zones[world.City.StartZone];
        ContainerInfo container = start.Containers.First(c => world.LockOf(start, c) == LockKind.None && c.Kind != ContainerKind.Vending);
        return (start, container);
    }

    private static (BuildingInfo Shop, List<ContainerInfo> Containers) NetShop(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo shop = city.Buildings.First(b => !b.IsManor && b.FrontGate >= 0 && city.Zones[b.Rooms[0]].Containers.Count > 2 && b.Street == 2);
        return (shop, city.Zones[shop.Rooms[0]].Containers.Where(c => world.LockOf(city.Zones[shop.Rooms[0]], c) == LockKind.None).Take(2).ToList());
    }

    private async Task NetCampaignSetup(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.5);
        world.CampaignAction("base");
        foreach (ItemDef item in ItemCatalog.All)
        {
            world.DebugStash(item.Id, 300);
        }

        await Wait(0.5);
        world.DebugSpawnCamps();
        foreach (HostileActor hostile in world.Hostiles.Values.ToList())
        {
            world.DebugKillHostile(hostile);
        }

        world.DebugKillElites();
        foreach (int site in city.Sources.Values)
        {
            world.DebugClaimToward(city.OutpostPoint(site));
        }

        world.DebugRecruitParty(2);
        world.DebugKeepers(world.Campaign.Outposts.Count);
        world.DebugRecruitSpecialists();
        await Wait(1);
        for (int pass = 0; pass < 3; pass++)
        {
            foreach (BaseProject project in BaseProjects.All.Where(p => !world.Campaign.HasProject(p.Id)))
            {
                world.CampaignAction($"project:{project.Id}");
                await Wait(0.1);
            }
        }

        world.DebugAddRequests();
        world.DebugSetupDefense(4, true, true);
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
    }

    /// <summary>Host side of the two peer sync scenario: progresses the campaign while a client plays, runs the host half of every check and prints a state digest at fixed marks. The client prints its digest at mark T and the host at T plus 3 seconds in a window, and the next change starts after both.</summary>
    private async Task NetSyncHost(GameWorld world)
    {
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        // The client's first state message arrives once its world is built, which is when its own clock starts.
        for (int i = 0; i < 1800 && !world.Players.Values.Any(p => !p.IsLocal && p.Position != Vector2.Zero); i++)
        {
            await Wait(0.1);
        }

        netStart = Time.GetTicksMsec() / 1000.0;
        GD.Print("NETSYNC host t=0");
        _ = NetQuietLoop(world);
        await NetCampaignSetup(world);

        // The client searches a street box, two room boxes and finds a stash (done by about 30).
        await NetAt(32);
        (ZoneInfo streetZone, ContainerInfo streetBox) = NetStreetContainer(world);
        (BuildingInfo shop, List<ContainerInfo> shopBoxes) = NetShop(world);
        SecretPlan clientSecret = world.Secrets[0];
        NetCheck("host-sees-client-street-search", world.IsSearched(streetZone.Id, streetBox.Id), $"zone={streetZone.Id} container={streetBox.Id}");
        NetCheck("host-sees-client-room-search", shopBoxes.All(c => world.IsSearched(shop.Rooms[0], c.Id)), $"shop={shop.Id} containers={shopBoxes.Count}");
        NetCheck("host-sees-client-secret", world.IsSecretFound(clientSecret.Building), $"building={clientSecret.Building}");
        await NetDigWindow(world, "A");

        // Secrets and a room container found by the host while the client watches.
        SecretPlan hostSecret = world.Secrets[1];
        world.DebugFindSecret(world.Local.PeerId, hostSecret.Building);
        BuildingInfo hostShop = city.Buildings.First(b => !b.IsManor && b.FrontGate >= 0 && b.Id != shop.Id && city.Zones[b.Rooms[0]].Containers.Count > 0);
        world.DebugSearchFor(world.Local.PeerId, hostShop.Rooms[0], 0);
        await NetAt(46);
        await NetDigWindow(world, "B");

        // Ranged: a rooted brute 140 px in front of the client takes the client's three pistol shots exactly once.
        await NetAt(56);
        await NetUntil(() => world.Players.Values.Any(p => !p.IsLocal && p.Zone == city.StartZone && Math.Abs(p.Position.X - 1500f) < 30f), 25.0);
        ZombieActor brute = world.SpawnZombie(ZombieKind.Brute, city.StartZone, new Vector2(1640f, lane));
        brute.Root(90f);
        netKeep.Add(brute.Id);
        float hp0 = brute.Health;
        int ammoBefore = world.Local.Bag.CountOf("ammo_9mm");
        await NetUntil(() => !GodotObject.IsInstanceValid(brute) || brute.Health < hp0, 25.0);
        await Wait(5.0);
        bool bruteAlive = GodotObject.IsInstanceValid(brute);
        float delta = bruteAlive ? hp0 - brute.Health : -1f;
        NetCheck("ranged-damage-once", delta is > 45f and < 80f, $"delta={delta:0.0} for three shots of about 22 alive={bruteAlive}");
        NetCheck("ranged-host-ammo-untouched", world.Local.Bag.CountOf("ammo_9mm") == ammoBefore, $"ammo={ammoBefore}");
        if (bruteAlive)
        {
            world.DebugKill(brute);
        }

        // Traps: the client sets three, the bear trap holds a zombie on the host, the tripwire is picked up again.
        await NetAt(76);
        await NetUntil(() => world.Traps.All.Count >= 3, 20.0);
        TrapState? bear = world.Traps.All.FirstOrDefault(t => t.Kind == TrapKind.Bear);
        NetCheck("host-sees-client-traps", world.Traps.All.Count == 3 && world.Traps.All.All(t => t.Owner != world.Local.PeerId), $"traps={world.Traps.All.Count}");
        if (bear != null)
        {
            ZombieActor walker = world.SpawnZombie(ZombieKind.Walker, bear.Zone, bear.Position);
            netKeep.Add(walker.Id);
            float walkerHp = walker.Health;
            await Wait(3.5);
            bool walkerAlive = GodotObject.IsInstanceValid(walker);
            NetCheck("bear-trap-bites-once", walkerAlive && walkerHp - walker.Health is > 20f and < 30f && walker.Rooted, $"alive={walkerAlive} hp {walkerHp:0} -> {(walkerAlive ? walker.Health : -1f):0} rooted={walkerAlive && walker.Rooted}");
            if (walkerAlive)
            {
                world.DebugKill(walker);
            }
        }

        await NetAt(100);
        await NetUntil(() => world.Traps.All.All(t => t.Kind != TrapKind.Tripwire && t.Kind != TrapKind.Bear), 15.0);
        NetCheck("tripwire-picked-up", world.Traps.All.All(t => t.Kind != TrapKind.Tripwire) && world.Traps.All.All(t => t.Kind != TrapKind.Bear), $"left={string.Join(",", world.Traps.All.Select(t => t.Kind))}");
        await NetDigWindow(world, "C");

        // Trader.
        await NetAt(110);
        world.DebugTrader(city.StartZone, 1900f);
        await NetAt(124);
        await NetDigWindow(world, "D");

        // Campfire: the client needs night, and the hour reaches it with the next time message.
        world.Lighting.Cycle.Set(21f);
        await NetAt(142);
        await NetDigWindow(world, "E");
        world.Lighting.Cycle.Set(12f);

        // World event while the client is there.
        await NetAt(150);
        world.ForceEvent(WorldEventKind.SupplyDrop);
        await NetAt(168);
        NetCheck("host-sees-site-opened", world.EventSites.Count > 0 && world.EventSites.All(s => s.Opened), $"sites={world.EventSites.Count}");
        await NetDigWindow(world, "F");

        // Safehouse rest and cache refill.
        await NetAt(188);
        SafehousePlan house = world.Safehouses[0];
        NetCheck("respawn-stored-for-client", world.DebugRespawnOf("Other") == house.Building, $"building={house.Building} stored={world.DebugRespawnOf("Other")}");
        world.DebugCacheClock(1.5f);
        await NetAt(196);
        await NetDigWindow(world, "G");

        // Raid with guards, a turret and a fence, and a storm on top of it.
        await NetAt(204);
        netQuiet = true;
        world.DebugBeginRaid();
        await NetAt(210);
        world.ForceEvent(WorldEventKind.Storm);
        await NetAt(244);
        GD.Print($"NETSYNC host defense {world.DebugDefenseSummary()}");
        netQuiet = false;
        await NetAt(252);
        await NetDigWindow(world, "H");
        await NetAt(272);
        GD.Print($"NETSYNC host profile Other={world.DebugSavedProfile("Other")} players={world.Players.Count}");
        GD.Print("NETSYNC host t=272");

        // Quiet window for the late joiner and the rejoining client.
        for (int mark = 0; mark < 8; mark++)
        {
            await NetAt(290 + (mark * 6));
            NetDig(world, "host", "LATE");
        }

        await NetAt(345);
        GD.Print($"NETSYNC host profile after rejoin Other={world.DebugSavedProfile("Other")} Late={world.DebugSavedProfile("Late")}");

        // The final raid with a joined client, the win and the ending on both machines.
        netQuiet = true;
        BuildingInfo baseHome = city.Buildings[world.Campaign.Base];
        ZoneInfo baseRoom = city.Zones[baseHome.Rooms[0]];
        world.DebugTeleport(baseRoom.Id, baseRoom.Floor.GetCenter());
        await Wait(1);
        GD.Print($"NETSYNC host finale ready blocker={world.BeaconBlocker()}");
        await NetUntil(() => world.Players.Values.Any(p => !p.IsLocal && p.Position != Vector2.Zero), 120.0);
        await Wait(4);
        world.ActivateBeacon();
        await Wait(12);
        NetCheck("host-final-raid", world.FinalRaidActive && world.DebugFinalRaiders > 0, $"phase={world.Campaign.Beacon} raiders={world.DebugFinalRaiders} defenders={world.Defenders.Count}");
        world.DebugFinishFinalRaid();
        await NetUntil(() => world.Hud.EndingOpen, 40.0);
        NetCheck("host-ending-open", world.Hud.EndingOpen && world.Campaign.Beacon == BeaconPhase.Won, $"phase={world.Campaign.Beacon} ending={world.Hud.EndingOpen} story={world.StoryDone.Count}");
        await Wait(22);
        NetDig(world, "host", "FINALE");
        await Wait(14);
        netFinished = true;
        GD.Print("NETSYNC host done");
        await Wait(2);
    }

    private async Task NetPress(string action, double seconds)
    {
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = true });
        await Wait(seconds);
        Input.ParseInputEvent(new InputEventAction { Action = action, Pressed = false });
    }

    /// <summary>Client side of the two peer sync scenario: searches, finds a stash, shoots, sets traps, buys, lights a fire, opens a crate, rests and stands through a raid, then leaves.</summary>
    private async Task NetSyncClient(GameWorld world)
    {
        CityMap city = world.City;
        float lane = CityMap.LaneY;
        netStart = Time.GetTicksMsec() / 1000.0;
        GD.Print($"NETSYNC client t=0 peer={world.Local.PeerId} base={world.Campaign.Base}");
        _ = NetHealLoop(world);
        await NetAt(3);

        // Street container and two room containers, host authoritative loot.
        (ZoneInfo streetZone, ContainerInfo streetBox) = NetStreetContainer(world);
        world.DebugTeleport(streetZone.Id, streetBox.UsePoint);
        await Wait(0.8);
        int before = world.Local.Bag.Slots.Count(s => s != null);
        GD.Print($"NETCLIENT street prompt='{world.PromptText}' container={streetBox.Kind}");
        await Tap(GameInput.Interact);
        await Wait(StreetContainers.Seconds(streetZone, streetBox) + 1.5);
        NetCheck("client-street-search", world.IsSearched(streetZone.Id, streetBox.Id) && world.Local.Bag.Slots.Count(s => s != null) > before, $"slots {before} -> {world.Local.Bag.Slots.Count(s => s != null)}");

        (BuildingInfo shop, List<ContainerInfo> shopBoxes) = NetShop(world);
        ZoneInfo room = city.Zones[shop.Rooms[0]];
        foreach (ContainerInfo container in shopBoxes)
        {
            world.DebugTeleport(room.Id, SoakSearchSpot(room, container));
            await Wait(0.4);
            await NetPress(GameInput.Interact, 0.2);
            await Wait(1.6);
        }

        NetCheck("client-room-search", shopBoxes.All(c => world.IsSearched(room.Id, c.Id)), $"shop={shop.Id}");

        // A hidden stash.
        SecretPlan secret = world.Secrets[0];
        int slotsBefore = world.Local.Bag.Slots.Count(s => s != null);
        world.DebugTeleport(secret.Zone, secret.Use);
        await Wait(0.7);
        GD.Print($"NETCLIENT secret prompt='{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(SecretRooms.SearchSeconds + 1.5);
        NetCheck("client-secret-found", world.IsSecretFound(secret.Building) && world.Local.Bag.Slots.Count(s => s != null) > slotsBefore, $"building={secret.Building}");
        await NetAt(32);
        NetDig(world, "client", "A");
        await NetAt(44);
        NetDig(world, "client", "B");

        // Ranged weapon: ammo goes on the client, the zombie damage is applied by the host.
        await NetAt(54);
        world.DebugClearBag();
        world.DebugGive("pistol", 1);
        world.DebugGive("ammo_9mm", 30);
        world.DebugTeleport(city.StartZone, new Vector2(1500f, lane));
        await Wait(0.5);
        world.UseSlot(SlotOf(world, "pistol"));
        await NetPress(GameInput.Right, 0.1);
        await Tap(GameInput.Reload);
        await Wait(RangedRules.Of("pistol")!.Reload + 0.6);
        int loaded0 = world.Local.Bag.Equipped?.Loaded ?? -1;
        int reserve0 = world.Local.Bag.CountOf("ammo_9mm");
        await NetAt(62);
        for (int shot = 0; shot < 3; shot++)
        {
            await NetPress(GameInput.Attack, 0.15);
            await Wait(0.8);
        }

        int loaded1 = world.Local.Bag.Equipped?.Loaded ?? -1;
        NetCheck("client-ammo-spent", loaded0 == 10 && reserve0 == 20 && loaded1 == 7, $"loaded {loaded0} -> {loaded1} reserve {reserve0} facing={world.Local.FacingRight}");

        // Traps.
        await NetAt(70);
        world.DebugClearBag();
        foreach (string id in new[] { "beartrap", "noisetrap", "tripwire" })
        {
            world.DebugGive(id, 1);
        }

        float x = 900f;
        foreach (string id in new[] { "beartrap", "noisetrap", "tripwire" })
        {
            world.DebugTeleport(city.StartZone, new Vector2(x, lane));
            await Wait(0.3);
            world.UseSlot(SlotOf(world, id));
            await Wait(0.6);
            x += 70f;
        }

        world.DebugTeleport(city.StartZone, new Vector2(x + 200f, lane));
        await NetAt(76);
        NetCheck("client-traps-mirrored", world.Traps.All.Count == 3 && world.Traps.All.All(t => t.Owner == world.Local.PeerId), $"traps={world.Traps.All.Count} bag={Bag(world)}");
        bool sawSprung = false;
        while (NetElapsed() < 88.0)
        {
            sawSprung |= world.Traps.All.Any(t => t.Kind == TrapKind.Bear && t.Sprung);
            await Wait(0.2);
        }

        NetCheck("client-sees-bear-sprung", sawSprung, $"bearsLeft={world.Traps.All.Count(t => t.Kind == TrapKind.Bear)}");
        TrapState? wire = world.Traps.All.FirstOrDefault(t => t.Kind == TrapKind.Tripwire);
        if (wire != null)
        {
            world.DebugTeleport(wire.Zone, wire.Position);
            await Wait(0.5);
            GD.Print($"NETCLIENT trap prompt='{world.PromptText}'");
            await Tap(GameInput.Interact);
            await Wait(1.5);
        }

        NetCheck("client-picked-tripwire", world.Local.Bag.CountOf("tripwire") == 1, $"bag={Bag(world)}");
        await NetAt(98);
        NetDig(world, "client", "C");

        // Trader: the client pays out of its bag and the host hands over the goods.
        await NetAt(112);
        world.DebugClearBag();
        TradeVisit? visit = world.Trader;
        NetCheck("client-sees-trader", visit != null, $"trader={visit?.Name}");
        if (visit != null)
        {
            TradeOffer offer = visit.Offers[0];
            foreach (TradeStack stack in offer.Ask)
            {
                world.DebugGive(stack.Item, stack.Count);
            }

            world.DebugTeleport(visit.Zone, visit.Position);
            await Wait(1.0);
            int have = world.Local.Bag.CountOf(offer.Give.Item);
            string? blocker = world.TradeBlocker(offer);
            int stockBefore = offer.Stock;
            world.BuyOffer(0);
            await Wait(2.0);
            NetCheck("client-bought", blocker == null && world.Local.Bag.CountOf(offer.Give.Item) >= have + offer.Give.Count && world.Trader!.Offers[0].Stock == stockBefore - 1, $"blocker={blocker} give={offer.Give.Item}x{offer.Give.Count} have {have} -> {world.Local.Bag.CountOf(offer.Give.Item)} stock {stockBefore} -> {world.Trader!.Offers[0].Stock}");
        }

        await NetAt(120);
        NetDig(world, "client", "D");

        // Campfire at night.
        await NetAt(138);
        world.DebugClearBag();
        world.DebugGive(ItemCatalogTrade.CampfireKit, 1);
        world.DebugTeleport(city.StartZone, new Vector2(2300f, lane));
        await Wait(0.6);
        world.UseSlot(SlotOf(world, ItemCatalogTrade.CampfireKit));
        await Wait(2.0);
        NetCheck("client-lit-campfire", world.Campfires.Count == 1 && world.Local.Bag.CountOf(ItemCatalogTrade.CampfireKit) == 0, $"fires={world.Campfires.Count} hour={world.DebugHour:0.0}");
        await NetAt(146);
        NetDig(world, "client", "E");

        // Supply drop opened by the client.
        await NetAt(152);
        EventSite? site = world.EventSites.FirstOrDefault(s => s.CanOpen);
        NetCheck("client-sees-site", site != null, $"sites={world.EventSites.Count}");
        if (site != null)
        {
            int slots = world.Local.Bag.Slots.Count(s => s != null);
            world.DebugTeleport(site.Zone, site.Position);
            await Wait(0.7);
            GD.Print($"NETCLIENT site prompt='{world.PromptText}'");
            await Tap(GameInput.Interact);
            await Wait(4.5);
            NetCheck("client-opened-site", site.Opened && world.Local.Bag.Slots.Count(s => s != null) > slots, $"slots {slots} -> {world.Local.Bag.Slots.Count(s => s != null)}");
        }

        await NetAt(166);
        NetDig(world, "client", "F");

        // Safehouse bed, then its cache.
        await NetAt(178);
        SafehousePlan house = world.Safehouses[0];
        ZoneInfo houseRoom = city.Zones[house.Zone];
        world.DebugTeleport(house.Zone, house.SpawnPoint);
        await Wait(0.7);
        GD.Print($"NETCLIENT bed prompt='{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(1.0);
        NetCheck("client-rested", world.RespawnBuilding == house.Building, $"respawn={world.RespawnBuilding}");
        ContainerInfo cache = houseRoom.Containers[house.Container];
        world.DebugTeleport(house.Zone, SoakSearchSpot(houseRoom, cache));
        await Wait(0.7);
        GD.Print($"NETCLIENT cache prompt='{world.PromptText}'");
        await NetPress(GameInput.Interact, 0.2);
        await Wait(1.8);
        NetCheck("client-cache-searched", world.IsSearched(house.Zone, cache.Id), $"zone={house.Zone} container={cache.Id}");
        await NetAt(194);
        NetCheck("client-cache-refilled", !world.IsSearched(house.Zone, cache.Id), $"searched={world.IsSearched(house.Zone, cache.Id)}");
        await NetAt(196);
        NetDig(world, "client", "G");

        // Raid: the client stands in front of the base while guards, turret and fence work.
        await NetAt(208);
        BuildingInfo baseBuilding = city.Buildings[world.Campaign.Base];
        world.DebugTeleport(baseBuilding.Street, new Vector2(baseBuilding.DoorX - 170f, lane));
        await NetAt(222);
        NetCheck("client-sees-raid", world.RaidVisible && world.Defenders.Count > 0, $"raid={world.RaidVisible} defenders={world.Defenders.Count} strikes={world.DebugStrikesShown}");
        await NetAt(240);
        NetCheck("client-saw-strikes", world.DebugStrikesShown > 0, $"strikes={world.DebugStrikesShown} summary={world.DebugDefenseSummary()}");
        await NetAt(250);
        NetDig(world, "client", "H");
        await NetAt(262);
        string quit = $"bag={world.DebugBagDigest()} scav={world.Skills.Xp(SkillKind.Scavenging)} melee={world.Skills.Xp(SkillKind.Melee)}";
        GD.Print($"NETCLIENT quit {quit}");
        await Wait(2);
        netFinished = true;
    }

    /// <summary>A client that joins after the host has progressed (name Late) or comes back under a saved name (--rejoin): prints the digest of what the welcome carried.</summary>
    private async Task NetSyncLate(GameWorld world)
    {
        netStart = Time.GetTicksMsec() / 1000.0;
        GD.Print($"NETSYNC late t=0 name={world.Local.DisplayName}");
        await NetAt(3);
        GD.Print($"NETREJOIN {world.Local.DisplayName} bag={world.DebugBagDigest()} scav={world.Skills.Xp(SkillKind.Scavenging)} melee={world.Skills.Xp(SkillKind.Melee)} zone={world.Local.Zone}");
        await NetAt(14);
        NetDig(world, "late", arguments.ContainsKey("rejoin") ? "REJOIN" : "LATE");
        GD.Print($"NETLATE {world.Local.DisplayName} sites={world.EventSites.Count} trader={world.Trader?.Name} fires={world.Campfires.Count} flares={world.Flares.Count} traps={world.Traps.All.Count} story={world.StoryDone.Count} secrets={world.Secrets.Count(s => world.IsSecretFound(s.Building))}");
        await Wait(1);
    }

    /// <summary>A client that joins while the host starts the final raid and wins it: checks that the raid, the win and the ending reach it.</summary>
    private async Task NetSyncFinale(GameWorld world)
    {
        netStart = Time.GetTicksMsec() / 1000.0;
        GD.Print($"NETSYNC finale t=0 phase={world.Campaign.Beacon}");
        _ = NetHealLoop(world);
        BuildingInfo baseBuilding = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleport(baseBuilding.Street, new Vector2(baseBuilding.DoorX - 170f, CityMap.LaneY));
        bool raid = await NetUntil(() => world.FinalRaidActive, 60.0);
        await Wait(6);
        NetCheck("finale-client-sees-raid", raid && world.RaidVisible && world.Defenders.Count > 0, $"phase={world.Campaign.Beacon} defenders={world.Defenders.Count} strikes={world.DebugStrikesShown}");
        bool won = await NetUntil(() => world.Campaign.Beacon == BeaconPhase.Won, 60.0);
        bool ending = await NetUntil(() => world.Hud.EndingOpen, 30.0);
        NetCheck("finale-client-won-and-ending", won && ending, $"phase={world.Campaign.Beacon} ending={world.Hud.EndingOpen} story={world.StoryDone.Count}");
        await NetAt(48);
        NetDig(world, "late", "FINALE");
        await Wait(1);
    }
}
