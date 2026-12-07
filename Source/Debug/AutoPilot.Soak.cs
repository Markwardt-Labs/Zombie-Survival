namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly string SoakSlot = "soak-test";

    private double frameTotal;

    private double frameMax;

    private int frameCount;

    private ulong processStart;

    private double processTotal;

    private double processMax;

    public override void _Process(double delta)
    {
        processStart = Time.GetTicksUsec();
        frameTotal += delta;
        frameMax = Math.Max(frameMax, delta);
        frameCount++;
    }

    private void ProcessDone()
    {
        double milliseconds = (Time.GetTicksUsec() - processStart) / 1000.0;
        processTotal += milliseconds;
        processMax = Math.Max(processMax, milliseconds);
    }

    /// <summary>Runs a callback after every other node has processed, so the time since the pilot's own process is the script cost of the frame.</summary>
    private sealed partial class ProcessProbe(Action done) : Node
    {
        public override void _Process(double delta)
            => done();
    }

    /// <summary>Runs about two minutes of everything the game does, compressed: every zone, buildings, searches, the campaign, survivors, hostiles, raids, the beacon, events, routes, illness, skills, requests and notes, then saves. Each stage reports its own failures and its average frame time. The log is scanned for errors by the caller.</summary>
    private async Task Soak(GameWorld world)
    {
        world.Hud.Visible = true;
        ProcessPriority = -100000;
        AddChild(new ProcessProbe(ProcessDone) { ProcessPriority = 100000 });
        await Stage("static", () => SoakStatic(world));
        await Stage("tour", () => SoakTour(world));
        await Stage("buildings", () => SoakBuildings(world));

        await Stage("campaign", () => SoakCampaign(world));
        await Stage("survivors", () => SoakSurvivors(world));
        await Stage("projects", () => SoakProjects(world));
        await Stage("skills", () => SoakSkills(world));
        await Stage("panels", () => SoakPanels(world));
        await Stage("hostiles", () => SoakHostiles(world));
        await Stage("events", () => SoakEvents(world));
        await Stage("routes", () => SoakRoutes(world));
        await Stage("illness", () => SoakIllness(world));
        await Stage("hordes", () => SoakHordes(world));
        await Stage("raids", () => SoakRaids(world));
        await Stage("beacon", () => SoakBeacon(world));
        await Stage("save", () => SoakSave(world));
        GD.Print("SOAK finished");
    }

    private async Task Stage(string name, Func<Task> body)
    {
        string[] only = arguments.GetValueOrDefault("stages", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries);
        if (only.Length > 0 && !only.Contains(name) && name != "static")
        {
            return;
        }

        frameTotal = 0;
        frameMax = 0;
        frameCount = 0;
        processTotal = 0;
        processMax = 0;
        ulong started = Time.GetTicksMsec();
        try
        {
            if (boot.GetChildren().OfType<GameWorld>().FirstOrDefault() is { } current)
            {
                await Revive(current);
            }

            await body();
        }
        catch (Exception exception)
        {
            GD.PrintErr($"SOAK stage {name} failed: {exception}");
        }

        if (GodotObject.IsInstanceValid(boot) && boot.GetChildren().OfType<GameWorld>().FirstOrDefault() is { } world && world.Hud.AnyPanelOpen)
        {
            world.Hud.TogglePause();
            if (world.Hud.AnyPanelOpen)
            {
                world.Hud.TogglePause();
            }
        }

        GD.Print($"SOAK stage {name} done in {(Time.GetTicksMsec() - started) / 1000.0:0.0}s frames={frameCount} avg delta={(frameCount == 0 ? 0 : frameTotal / frameCount * 1000.0):0.0}ms max={frameMax * 1000.0:0}ms script avg={(frameCount == 0 ? 0 : processTotal / frameCount):0.0}ms script max={processMax:0.0}ms");
    }

    /// <summary>Waits while healing the player now and then, so the stages that fight do not end in a dead player who can do nothing.</summary>
    private async Task Alive(GameWorld world, double seconds)
    {
        for (double left = seconds; left > 0; left -= 0.5)
        {
            if (!world.Local.Dead)
            {
                world.DebugHeal();
            }

            await Wait(Math.Min(0.5, left));
        }

        await Revive(world);
    }

    /// <summary>Brings a dead local player back the way the death screen does, so that the stages after a fight can still act.</summary>
    private async Task Revive(GameWorld world)
    {
        if (!world.Local.Dead)
        {
            return;
        }

        GD.Print("SOAK the local player died; respawning");
        await Wait(2.5);
        world.RespawnLocal();
        await Wait(1.0);
        if (world.Local.Dead)
        {
            SoakWarn("the local player is dead and stays dead after RespawnLocal");
        }
    }

    private async Task Frames(int count)
    {
        for (int i = 0; i < count; i++)
        {
            await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
        }
    }

    private void SoakPanelShot(GameWorld world, string name)
    {
        Shot(name);
        GD.Print($"SOAK panel {name} overflow={world.Hud.PanelOverflow:0}px shown={world.Hud.PanelRect}");
        Rect2 shown = world.Hud.PanelRect;
        if (shown.Position.Y < -0.5f || shown.End.Y > GetViewport().GetVisibleRect().Size.Y + 0.5f)
        {
            SoakWarn($"panel {name} is drawn outside the screen: {shown}");
        }
    }

    private void SoakWarn(string message)
        => GD.PrintErr($"SOAK problem: {message}");

    /// <summary>Checks the whole map without running it: gates, their arrival points and rooms of each building.</summary>
    private async Task SoakStatic(GameWorld world)
    {
        CityMap city = world.City;
        ulong started = Time.GetTicksUsec();
        CityMap.Generate(world.Seed + 1);
        GD.Print($"SOAK CityMap.Generate = {(Time.GetTicksUsec() - started) / 1000.0:0.0} ms, zones={city.Zones.Count} gates={city.Gates.Count} buildings={city.Buildings.Count}");
        foreach (GateInfo gate in city.Gates)
        {
            GateInfo other = city.Other(gate);
            ZoneInfo zone = city.Zones[other.ZoneId];
            Vector2 arrival = zone.Arrival(other);
            if (!zone.CanStand(arrival, true))
            {
                SoakWarn($"gate {gate.Id} {gate.Kind} arrives at {arrival} in {zone.Name} (zone {zone.Id}) inside a blocker or outside the floor");
            }

            Vector2 standing = zone.Standing(other);
            if (!zone.CanStand(standing, true))
            {
                SoakWarn($"gate {other.Id} {other.Kind} standing point {standing} in {zone.Name} (zone {zone.Id}) is not standable");
            }
        }

        foreach (ZoneInfo tunnel in city.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            GateInfo[] gates = tunnel.Gates.ToArray();
            if (gates.Length < 2)
            {
                SoakWarn($"tunnel {tunnel.Name} (zone {tunnel.Id}) has only {gates.Length} gates: a dead end");
            }

            foreach (GateInfo from in gates)
            {
                foreach (GateInfo to in gates.Where(g => g.Id != from.Id))
                {
                    if (city.Navigation(tunnel.Id).FindPath(tunnel.Arrival(from), tunnel.Standing(to), 200000) == null)
                    {
                        SoakWarn($"tunnel {tunnel.Name} (zone {tunnel.Id}): no walkable route from gate {from.Id} to gate {to.Id}");
                    }
                }
            }
        }

        int unsearchable = 0;
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
        {
            foreach (ContainerInfo container in room.Containers)
            {
                PlacedProp prop = room.Props[container.PropIndex];
                if (!StandableAround(room, container.UsePoint, (prop.Def.Width / 2f) + 10f, 15f))
                {
                    unsearchable++;
                    SoakWarn($"container {container.Name} in room {room.Id} of {city.Buildings[room.BuildingId].Name} has no standable point inside its search window around {container.UsePoint}");
                }
            }
        }

        foreach (BuildingInfo building in city.Buildings.Where(b => !b.IsManor))
        {
            if (building.FrontGate < 0)
            {
                SoakWarn($"building {building.Id} {building.Name} has no front gate");
            }

            if (building.Rooms.Count == 0)
            {
                SoakWarn($"building {building.Id} {building.Name} has no rooms");
            }
        }

        foreach (ItemSlotCheck check in SoakLootIds())
        {
            if (!ItemCatalog.Exists(check.Id))
            {
                SoakWarn($"loot or recipe references unknown item '{check.Id}' ({check.Origin})");
            }
        }

        await Frames(1);
    }

    private static bool StandableAround(ZoneInfo zone, Vector2 center, float halfWidth, float halfHeight)
    {
        for (float y = -halfHeight; y <= halfHeight; y += 3f)
        {
            for (float x = -halfWidth; x <= halfWidth; x += 3f)
            {
                if (zone.CanStand(center + new Vector2(x, y)))
                {
                    return true;
                }
            }
        }

        return false;
    }

    private static Vector2 SoakSearchSpot(ZoneInfo room, ContainerInfo container)
    {
        PlacedProp prop = room.Props[container.PropIndex];
        Vector2 best = container.UsePoint;
        float bestDistance = float.MaxValue;
        for (float y = -12f; y <= 12f; y += 3f)
        {
            for (float x = -((prop.Def.Width / 2f) + 6f); x <= (prop.Def.Width / 2f) + 6f; x += 3f)
            {
                Vector2 point = container.UsePoint + new Vector2(x, y);
                float distance = Math.Abs(x) + Math.Abs(y);
                if (distance < bestDistance && room.CanStand(point))
                {
                    best = point;
                    bestDistance = distance;
                }
            }
        }

        return best;
    }

    private readonly record struct ItemSlotCheck(string Id, string Origin);

    private IEnumerable<ItemSlotCheck> SoakLootIds()
    {
        foreach (BaseProject project in BaseProjects.All)
        {
            foreach (string id in project.Cost.Keys)
            {
                yield return new ItemSlotCheck(id, $"project {project.Id}");
            }
        }
    }

    /// <summary>Teleports to every street, yard and tunnel zone and checks the landing point.</summary>
    private async Task SoakTour(GameWorld world)
    {
        CityMap city = world.City;
        foreach (ZoneInfo zone in city.Zones.Where(z => z.IsOutdoors))
        {
            float x = Math.Clamp(zone.Floor.Position.X + (zone.Floor.Size.X * 0.3f), zone.Floor.Position.X + 20, zone.Floor.End.X - 20);
            Vector2 at = new(x, Math.Clamp(CityMap.LaneY, zone.Floor.Position.Y + 10, zone.Floor.End.Y - 10));
            if (!zone.CanStand(at, true))
            {
                at = zone.Floor.GetCenter();
            }

            world.DebugTeleport(zone.Id, at);
            await Wait(0.12);
            if (world.Local.Zone != zone.Id)
            {
                SoakWarn($"teleport to {zone.Name} (zone {zone.Id}) left the player in zone {world.Local.Zone}");
            }

            if (zone.Kind == ZoneKind.Tunnel || zone.District != District.Suburbs && zone.Kind == ZoneKind.Street)
            {
                Shot($"soak_zone_{zone.Id}");
            }
        }

        foreach (GateInfo gate in city.Gates.Where(g => city.Zones[g.ZoneId].IsOutdoors && city.Zones[city.Other(g).ZoneId].IsOutdoors))
        {
            world.DebugGate(gate.Id);
            await Frames(2);
            ZoneInfo arrived = city.Zones[world.Local.Zone];
            if (!arrived.CanStand(world.Local.Position, true))
            {
                SoakWarn($"after gate {gate.Id} the player stands at {world.Local.Position} inside a blocker of {arrived.Name}");
            }
        }

        GD.Print($"SOAK tour done: {world.DebugSummary()}");
    }

    /// <summary>Enters one building of each district and type, checks every container prompt and searches some.</summary>
    private async Task SoakBuildings(GameWorld world)
    {
        CityMap city = world.City;
        int searched = 0;
        int prompts = 0;
        foreach (IGrouping<(District, BuildingType), BuildingInfo> group in city.Buildings.Where(b => !b.IsManor && b.FrontGate >= 0).GroupBy(b => (city.DistrictOf(b.Street), b.Type)))
        {
            BuildingInfo building = group.First();
            world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.FloorTop + 30));
            await Frames(2);
            world.DebugGate(building.FrontGate);
            await Wait(0.15);
            foreach (int roomId in building.Rooms.Take(3))
            {
                ZoneInfo room = city.Zones[roomId];
                if (world.Local.Zone != room.Id)
                {
                    world.DebugTeleport(room.Id, room.Floor.GetCenter());
                    await Frames(2);
                }

                foreach (ContainerInfo container in room.Containers.Take(4))
                {
                    Vector2 spot = SoakSearchSpot(room, container);
                    world.DebugTeleport(room.Id, spot);
                    await Frames(2);
                    string? prompt = world.PromptText;
                    if (prompt != null && (prompt.StartsWith("Locked", StringComparison.Ordinal) || prompt.StartsWith("Clear the building", StringComparison.Ordinal) || prompt.StartsWith("E  Talk", StringComparison.Ordinal) || prompt.StartsWith("E  Hide", StringComparison.Ordinal)))
                    {
                        continue;
                    }

                    if (prompt == null || !prompt.StartsWith("E  Search", StringComparison.Ordinal))
                    {
                        SoakWarn($"container {container.Name} of {building.Name} room {room.Id} at {container.UsePoint} shows prompt '{prompt}' and not a search");
                        continue;
                    }

                    prompts++;
                    if (searched < 12)
                    {
                        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = true });
                        await Frames(2);
                        Input.ParseInputEvent(new InputEventAction { Action = GameInput.Interact, Pressed = false });
                        await Wait(1.25);
                        searched++;
                    }
                }
            }

            world.DebugGate(world.City.Gates[building.FrontGate].Target);
            await Frames(2);
        }

        GD.Print($"SOAK buildings: searched={searched} prompts={prompts} bag={string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
        Shot("soak_search_bag");
    }

    /// <summary>Claims the base, builds every project with a full stash and claims outposts and nodes.</summary>
    private async Task SoakCampaign(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo home = city.Buildings[city.Sources[SourceKind.Food]];
        ZoneInfo room = city.Zones[home.Rooms[0]];
        world.DebugTeleport(room.Id, room.Floor.GetCenter());
        await Wait(0.4);
        world.CampaignAction("base");
        await Wait(0.3);
        GD.Print($"SOAK base claimed: {world.Campaign.Base} (wanted {home.Id})");
        foreach (ItemDef item in ItemCatalog.All)
        {
            world.DebugStash(item.Id, 400);
        }

        await Wait(0.3);
        GD.Print($"SOAK camps spawned={world.DebugSpawnCamps()}");
        foreach (HostileActor hostile in world.Hostiles.Values.ToList())
        {
            world.DebugKillHostile(hostile);
        }

        world.DebugKillElites();

        int outposts = 0;
        foreach (int site in city.Sources.Values)
        {
            world.DebugClaimToward(city.OutpostPoint(site));
        }

        foreach (int node in city.Nodes.Select(n => n.Id))
        {
            world.DebugClaimToward(city.OutpostPoint(node));
            outposts += world.DebugClaim(node) ? 1 : 0;
        }

        GD.Print($"SOAK claimed {world.Campaign.Outposts.Count} outposts of which {outposts} nodes: {world.DebugRouteSummary()}");
        foreach (int id in world.Campaign.Outposts.ToList().Take(6))
        {
            (int zone, float x) = city.OutpostSpot(id);
            world.DebugTeleport(zone, new Vector2(x, Math.Clamp(CityMap.LaneY, city.Zones[zone].Floor.Position.Y + 10, city.Zones[zone].Floor.End.Y - 10)));
            await Wait(0.3);
            Shot($"soak_outpost_{id}");
        }

        world.DebugKeepers(3);
        await Wait(0.3);
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(0.3);
    }

    /// <summary>Builds every project in dependency order and prints why any are refused.</summary>
    private async Task SoakProjects(GameWorld world)
    {
        BuildingInfo home = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleport(home.Rooms[0], world.City.Zones[home.Rooms[0]].Floor.GetCenter());
        await Wait(0.3);
        for (int pass = 0; pass < 4; pass++)
        {
            foreach (BaseProject project in BaseProjects.All.Where(p => !world.Campaign.HasProject(p.Id)))
            {
                world.CampaignAction($"project:{project.Id}");
                await Frames(2);
            }
        }

        foreach (BaseProject project in BaseProjects.All.Where(p => !world.Campaign.HasProject(p.Id)))
        {
            GD.Print($"SOAK project {project.Id} not built: {world.Campaign.ProjectBlocker(project, world.Manor.Stash, world.HasSpecialist)}");
        }

        GD.Print($"SOAK projects built {world.Campaign.Projects.Count}/{BaseProjects.All.Count}");
        world.Hud.OpenBase();
        await Wait(0.5);
        SoakPanelShot(world, "soak_base_panel");
        world.Hud.TogglePause();
        await Frames(2);
        if (world.Hud.AnyPanelOpen)
        {
            world.Hud.TogglePause();
        }

        world.Hud.ToggleSurvey();
        await Wait(0.4);
        SoakPanelShot(world, "soak_survey_built");
        world.Hud.ToggleSurvey();
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(0.5);
    }

    private async Task SoakSurvivors(GameWorld world)
    {
        GD.Print($"SOAK party recruited={world.DebugRecruitParty(3)} roster recruited={world.DebugRecruit(4)}");
        GD.Print($"SOAK keepers={world.DebugKeepers(world.Campaign.Outposts.Count)} of {world.Campaign.Outposts.Count} {world.DebugRouteSummary()}");
        int specialists = world.DebugRecruitSpecialists();

        GD.Print($"SOAK specialists={specialists} of {world.SpecialistEncounters.Count} roster={world.Survivors.Count} (cap {world.Survivors.Capacity})");
        foreach (Specialist specialist in Enum.GetValues<Specialist>())
        {
            GD.Print($"SOAK has {specialist}={world.HasSpecialist(specialist)}");
        }

        BuildingInfo home = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleportParty(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        world.DebugGate(home.FrontGate);
        await Wait(3.0);
        GD.Print($"SOAK party {world.DebugPartySummary()}");
        Shot("soak_party_room");
        world.DebugGate(world.City.Gates[home.FrontGate].Target);
        await Wait(3.0);
        GD.Print($"SOAK party outside {world.DebugPartySummary()}");
        await Tap(GameInput.Party);
        await Tap(GameInput.Party);
        world.Hud.TogglePeople();
        await Wait(0.5);
        SoakPanelShot(world, "soak_people");
        world.Hud.TogglePeople();
        world.DebugAddRequests();
        await Wait(0.3);
    }

    private async Task SoakSkills(GameWorld world)
    {
        foreach (SkillKind kind in Enum.GetValues<SkillKind>())
        {
            world.DebugGrantXp(kind, 400);
            await Frames(2);
        }

        await Tap(GameInput.Skills);
        SoakPanelShot(world, "soak_skills");
        await Tap(GameInput.Skills);
        world.DebugGive(NoteCatalog.IdOf(29), 1);
        world.DebugGive(NoteCatalog.IdOf(50), 1);
        world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == NoteCatalog.IdOf(50)));
        world.DebugReadNotes(0, 3, 9, 15, 22, 28, 30, 36, 41, 48, 52, 55);
        await Wait(0.3);
        world.Hud.OpenJournalNote(9);
        await Wait(0.4);
        SoakPanelShot(world, "soak_journal_notes");
        world.Hud.OpenJournalRequests();
        await Wait(0.4);
        SoakPanelShot(world, "soak_journal_requests");
        world.Hud.ToggleJournal();
        await Frames(2);
        if (world.Hud.AnyPanelOpen)
        {
            world.Hud.TogglePause();
        }
    }

    private async Task SoakPanels(GameWorld world)
    {
        await Tap(GameInput.Survey);
        await Wait(0.3);
        SoakPanelShot(world, "soak_survey");
        await Tap(GameInput.Survey);
        await Tap(GameInput.Inventory);
        await Wait(0.2);
        SoakPanelShot(world, "soak_inventory");
        await Tap(GameInput.Inventory);
        world.Hud.TogglePause();
        await Wait(0.3);
        SoakPanelShot(world, "soak_pause");
        world.Hud.TogglePause();
    }

    private async Task SoakHostiles(GameWorld world)
    {
        CityMap city = world.City;
        int outpost = world.Campaign.Outposts.FirstOrDefault(id => city.NodeOf(id) == null, world.Campaign.Base);
        world.DebugTeleport(city.OutpostSpot(outpost).Zone, new Vector2(city.OutpostSpot(outpost).X - 300, CityMap.LaneY));
        await Wait(0.3);
        world.DebugHeal();
        GD.Print($"SOAK scouts={(world.DebugScouts(outpost) != null)} caravan={(world.DebugCaravan() != null)} camps={world.DebugSpawnCamps()}");
        world.DebugSpawnHostileRow(300f, 50f);
        await Alive(world, 8.0);
        Shot("soak_hostiles");
        foreach (HostileActor hostile in world.Hostiles.Values.Where(h => h.Alive).Take(6).ToList())
        {
            world.DebugKillHostile(hostile);
        }

        await Wait(2.0);
        GD.Print($"SOAK hostiles {world.DebugHostileSummary()}");
        world.DebugHeal();
    }

    private async Task SoakEvents(GameWorld world)
    {
        foreach (WorldEventKind kind in Enum.GetValues<WorldEventKind>().Where(k => k != WorldEventKind.None))
        {
            world.DebugHeal();
            world.DebugTeleport(2, new Vector2(2600, CityMap.LaneY));
            await Wait(0.3);
            GD.Print($"SOAK event {kind} zone={world.Local.Zone} kind={world.City.Zones[world.Local.Zone].Kind} alive={!world.Local.Dead} began={world.ForceEvent(kind)} sites={world.EventSites.Count}");
            await Wait(2.2);
            EventSite? site = world.EventSites.FirstOrDefault();
            if (site != null)
            {
                world.DebugTeleport(site.Zone, site.Position + new Vector2(-18, 8));
                await Wait(0.5);
                GD.Print($"SOAK event {kind} site {site.Kind} prompt='{world.PromptText}'");
                await Tap(GameInput.Interact);
                await Wait(3.0);
            }

            Shot($"soak_event_{kind}");
        }

        world.ForceEvent(WorldEventKind.None);
    }

    private async Task SoakRoutes(GameWorld world)
    {
        foreach (int outpost in world.Campaign.Outposts.Order().Take(4).ToList())
        {
            foreach (RouteIncident incident in Enum.GetValues<RouteIncident>())
            {
                world.DebugRouteIncident(incident, outpost);
                await Frames(3);
            }
        }

        await Wait(3.0);
        GD.Print($"SOAK routes {world.DebugRouteSummary()}");
        world.Hud.ToggleSurvey();
        await Wait(0.4);
        SoakPanelShot(world, "soak_survey_routes");
        world.Hud.ToggleSurvey();
    }

    private async Task SoakIllness(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1800, CityMap.LaneY));
        world.DebugGive("antiseptic", 1);
        world.DebugGive("water", 4);
        for (int i = 0; i < 25 && !world.Illness.Infected; i++)
        {
            world.HurtPlayer(world.Local, 1f, 1f, ZombieKind.Drowned);
            await Wait(0.6);
        }

        GD.Print($"SOAK infected={world.Illness.Infected}");
        Shot("soak_infected");
        world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "antiseptic"));
        for (int i = 0; i < 20 && !world.Illness.Sick; i++)
        {
            world.DebugGive("water", 1);
            world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "water"));
        }

        await Wait(0.5);
        GD.Print($"SOAK sick={world.Illness.Sick}");
        Shot("soak_sick");
        world.Illness.Load(false, 0f);
        world.DebugHeal();
    }

    private async Task SoakHordes(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1500, CityMap.LaneY));
        world.DebugGive("bat", 1);
        world.DebugPhase(DirectorPhase.Warning);
        await Wait(1.0);
        world.DebugHordeNow(24);
        await Alive(world, 7.0);
        Shot("soak_horde");
        GD.Print($"SOAK horde {world.DebugSummary()}");
        world.DebugEndHorde();
        world.DebugPhase(DirectorPhase.Quiet);
        world.DebugSpawnRow(150f, 40f, true);
        await Alive(world, 4.0);
        Shot("soak_zombie_row");
        world.DebugHeal();
        await Wait(1.0);
    }

    private async Task SoakRaids(GameWorld world)
    {
        BuildingInfo home = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(0.5);
        world.DebugStartRaid();
        await Wait(1.0);
        GD.Print($"SOAK raid active={world.RaidActive} {world.DebugSummary()}");
        Shot("soak_raid");
        await Alive(world, 8.0);
    }

    private async Task SoakBeacon(GameWorld world)
    {
        BuildingInfo home = world.City.Buildings[world.Campaign.Base];
        world.DebugTeleport(home.Rooms[0], world.City.Zones[home.Rooms[0]].Floor.GetCenter());
        await Wait(0.4);
        GD.Print($"SOAK beacon blocker: {world.BeaconBlocker()}");
        world.Campaign.AddProject(BaseProjects.BeaconTower);
        world.Campaign.AddProject(BaseProjects.SirenArray);
        world.Campaign.AddProject(BaseProjects.BeaconLink);
        GD.Print($"SOAK beacon blocker with parts: {world.BeaconBlocker()}");
        world.ActivateBeacon();
        await Frames(3);
        GD.Print($"SOAK beacon right after: {world.Campaign.Beacon} in zone {world.Local.Zone} building {world.CurrentBuilding} base {world.Campaign.Base} projects={string.Join(',', world.Campaign.Projects)}");
        await Wait(1.0);
        world.DebugTeleport(home.Street, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(3.0);
        Shot("soak_beacon");
        GD.Print($"SOAK beacon phase={world.Campaign.Beacon} raiders={world.DebugFinalRaiders}");
        world.DebugFinishFinalRaid();
        await Wait(6.0);
        Shot("soak_beacon_end");
        GD.Print($"SOAK beacon after phase={world.Campaign.Beacon}");
    }

    private async Task SoakSave(GameWorld world)
    {
        world.SaveGame();
        string before = world.DebugFingerprint();
        GD.Print($"SOAK saved {before}");
        File.WriteAllText("/tmp/zs-soak-fingerprint.txt", before);
        await Wait(0.5);
    }

    /// <summary>Loads the save written by the soak, compares it with the saved fingerprint, walks around and takes a screenshot.</summary>
    private async Task SoakLoad(GameWorld world)
    {
        await Wait(1.0);
        string after = world.DebugFingerprint();
        string before = File.Exists("/tmp/zs-soak-fingerprint.txt") ? File.ReadAllText("/tmp/zs-soak-fingerprint.txt") : "?";
        GD.Print($"SOAK loaded {after}");
        if (before != after)
        {
            SoakWarn($"the loaded game differs from the saved one:\n  saved  {before}\n  loaded {after}");
        }

        GD.Print($"SOAK loaded summary {world.DebugSummary()}");
        Shot("soak_loaded");
        await Wait(10.0);
        world.Hud.ToggleSurvey();
        await Wait(0.3);
        Shot("soak_loaded_survey");
        world.Hud.ToggleSurvey();
        world.SaveGame();
        await Wait(1.0);
        GD.Print($"SOAK reloaded again {world.DebugFingerprint()}");
    }
}
