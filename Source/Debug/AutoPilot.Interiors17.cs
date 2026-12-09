namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int interiorFails;

    private void InteriorCheck(bool ok, string text)
    {
        if (!ok)
        {
            interiorFails++;
            GD.Print($"INTERIORS17 FAIL {text}");
        }
    }

    /// <summary>The lights, window spill and search litter of round 17. `--part=lights,spill,search`; `--only=Candle,Tube` for kinds of light; contact sheets `i17_*.png` and full shots.</summary>
    private async Task Interiors17(GameWorld world)
    {
        HashSet<string> parts = [.. arguments.GetValueOrDefault("part", "lights,spill,search,traces,sounds").Split(',')];
        world.Lighting.DebugFreezeClock = true;
        world.DebugMuteStory();
        world.DebugFreezeWeather(true);
        world.DebugHeal();
        world.Hud.Visible = false;
        await Wait(0.4);
        if (parts.Contains("lights"))
        {
            await InteriorLights(world);
        }

        if (parts.Contains("spill"))
        {
            await InteriorSpill(world);
        }

        if (parts.Contains("search"))
        {
            await InteriorSearch(world);
        }

        if (parts.Contains("traces"))
        {
            await InteriorTraces(world);
        }

        if (parts.Contains("sounds"))
        {
            InteriorSounds(world);
        }

        GD.Print($"interiors17: {(interiorFails == 0 ? "ok" : $"{interiorFails} FAIL")}");
    }

    // One floor for every kind of light, lit at night without a flashlight, and one of them again by day and in a blackout.
    private async Task InteriorLights(GameWorld world)
    {
        CityMap city = world.City;
        string[] only = arguments.GetValueOrDefault("only", string.Join(',', Enum.GetNames<RoomLightKind>())).Split(',');
        List<Image> crops = [];
        foreach (string name in only)
        {
            RoomLightKind kind = Enum.Parse<RoomLightKind>(name);
            (ZoneInfo Floor, RoomFixture Light)? pick = null;
            foreach (ZoneInfo floor in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
            {
                BuildingInfo building = city.Buildings[floor.BuildingId];
                IReadOnlyList<RoomFixture> fixtures = RoomLights.Plan(floor, building.District ?? floor.District, world.IsPlaceBuilding(building.Id), building.Ruin);
                RoomFixture[] match = [.. fixtures.Where(f => f.Kind == kind)];
                if (match.Length > 0 && (pick == null || match[0].PropIndex >= 0))
                {
                    pick = (floor, match[0]);
                    if (match[0].PropIndex >= 0)
                    {
                        break;
                    }
                }
            }

            InteriorCheck(pick != null, $"no floor has a {kind} light");
            if (pick == null)
            {
                continue;
            }

            (ZoneInfo zone, RoomFixture light) = pick.Value;
            world.DebugClearZombies(zone.BuildingId);
            world.Lighting.Cycle.Set(23f);
            RoomSection section = zone.Sections[light.Section];
            Vector2 stand = OpenSpot(zone, new Vector2(light.X + (light.X < (section.X0 + section.X1) / 2f ? 70f : -70f), Math.Clamp(light.Y + 40f, section.Y0 + 24f, section.Y1 - 12f)));
            world.DebugTeleport(zone.Id, stand);
            await Wait(1.2);
            Shot($"i17_light_{kind}");
            ZoneView view = world.DebugLocalView;
            RoomLamp? lamp = view.RoomLampNodes.FirstOrDefault(l => l.Kind == kind);
            InteriorCheck(lamp != null && lamp.Strength > (kind == RoomLightKind.Emergency ? 0.05f : 0.3f), $"{kind} does not burn at night ({lamp?.Strength})");
            GD.Print($"interiors17: {kind} in {zone.Name} room {section.Type} prop {(light.PropIndex >= 0 ? zone.Props[light.PropIndex].Def.Id : "own")} wall {light.Wall} lamps {view.RoomLampNodes.Count}");
            crops.Add(CropImage(world, new Vector2(light.X, light.Y - 34f), 64f, 52f, 4));
            if (kind is RoomLightKind.Tube or RoomLightKind.Candle)
            {
                world.DebugHoldEvent(WorldEventKind.Blackout);
                await Wait(0.8);
                Shot($"i17_light_{kind}_blackout");
                InteriorCheck(lamp != null && (kind == RoomLightKind.Tube ? lamp.Strength == 0f : lamp.Strength > 0.3f), $"{kind} in a blackout burns {lamp?.Strength}");
                world.DebugHoldEvent(WorldEventKind.None);
                world.Lighting.Cycle.Set(12f);
                await Wait(0.8);
                Shot($"i17_light_{kind}_day");
            }
        }

        WorldSheet("i17_lights", crops, 4);
    }

    // Street fronts at night with lit windows on the ground floor, and the same in a blackout.
    private async Task InteriorSpill(GameWorld world)
    {
        CityMap city = world.City;
        HashSet<District> done = [];
        world.Lighting.Cycle.Set(23f);
        IEnumerable<IGrouping<District, BuildingInfo>> byDistrict = city.Buildings.Where(b => !b.IsManor && b.Street > 0).GroupBy(b => b.District ?? city.Zones[b.Street].District).OrderBy(g => (int)g.Key);
        foreach (IGrouping<District, BuildingInfo> group in byDistrict)
        {
            // The front that throws the most light on its pavement, with how many fronts of the district throw any.
            (BuildingInfo Building, int Spills)[] fronts = [.. group.Select(b => (Building: b, Spills: SpillCount(world, b, group.Key))).OrderByDescending(f => f.Spills)];
            GD.Print($"interiors17: spill {group.Key} fronts={fronts.Length} lit={fronts.Count(f => f.Spills > 0)} best={fronts[0].Spills}");
            if (fronts[0].Spills == 0)
            {
                continue;
            }

            BuildingInfo building = fronts[0].Building;
            done.Add(group.Key);
            ZoneInfo street = city.Zones[building.Street];
            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(building.CenterX, CityMap.LaneY + 6f));
            await Wait(1.2);
            Shot($"i17_spill_{group.Key}");
            if (done.Count == 1)
            {
                world.DebugHoldEvent(WorldEventKind.Blackout);
                await Wait(0.8);
                Shot($"i17_spill_{group.Key}_blackout");
                world.DebugHoldEvent(WorldEventKind.None);
            }
        }

        InteriorCheck(done.Count >= 6, $"only {done.Count} districts have a front with lit ground windows");
    }

    private static int SpillCount(GameWorld world, BuildingInfo building, District district)
    {
        FacadeInfo facade = ArtLibrary.Facade(building);
        IReadOnlyList<LitWindow> lit = WindowLights.Plan(building.Seed, building.Type, district, building.Ruin, facade.Openings, world.IsPlaceBuilding(building.Id));
        return lit.Count(w => WindowLights.Spills(w, new Vector2I(facade.Width, facade.Height)));
    }

    // A bedroll, a cooking pot and a blood trail, each in a room of the city, by day.
    private async Task InteriorTraces(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugBrightInteriors = true;
        List<Image> crops = [];
        foreach (RoomTraceKind kind in Enum.GetValues<RoomTraceKind>())
        {
            int shown = 0;
            foreach (ZoneInfo floor in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor))
            {
                RoomTrace[] match = [.. RoomTraces.Plan(floor, world.IsPlaceBuilding(floor.BuildingId)).Where(t => t.Kind == kind)];
                if (match.Length == 0 || shown >= 3)
                {
                    continue;
                }

                RoomTrace trace = match[0];
                shown++;
                world.DebugClearZombies(floor.BuildingId);
                Vector2 middle = (trace.At + trace.To) / 2f;
                RoomSection section = floor.Sections[trace.Section];
                Vector2 beside = new(middle.X + (middle.X < (section.X0 + section.X1) / 2f ? 60f : -60f), Math.Clamp(middle.Y + 30f, section.Y0 + 24f, section.Y1 - 12f));
                world.DebugTeleport(floor.Id, OpenSpot(floor, beside));
                await Wait(0.8);
                if (shown == 1)
                {
                    Shot($"i17_trace_{kind}");
                }

                InteriorCheck(world.DebugLocalView.Traces.Contains(trace), $"{kind} is not painted in {floor.Name}");
                crops.Add(CropImage(world, middle, 56f, 36f, 4));
            }

            InteriorCheck(shown > 0, $"no room of the city has a {kind}");
        }

        WorldSheet("i17_traces", crops, 3);
    }

    // The sounds made for what is there are all synthesized, and rooms echo while the street does not.
    private void InteriorSounds(GameWorld world)
    {
        foreach (string name in SoundBank.Interiors)
        {
            InteriorCheck(SoundBank.Samples(name).Length > 1000, $"sound {name} is empty");
        }

        ZoneInfo floor = world.City.Zones.First(z => z.IsRoom && !world.City.Buildings[z.BuildingId].IsManor);
        world.DebugTeleport(floor.Id, OpenSpot(floor, floor.Floor.GetCenter()));
        GD.Print($"interiors17: {SoundBank.Interiors.Count} sounds synthesized, echo in a room {world.Echo}");
    }

    // A room before and after every container in it was searched.
    private async Task InteriorSearch(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugBrightInteriors = true;
        List<Image> crops = [];
        HashSet<RoomType> done = [];
        foreach (ZoneInfo floor in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && !world.IsPlaceBuilding(z.BuildingId)))
        {
            foreach (RoomSection section in floor.Sections)
            {
                ContainerInfo[] boxes = [.. floor.Containers.Where(c => floor.Props[c.PropIndex].X > section.X0 && floor.Props[c.PropIndex].X < section.X1 && floor.Props[c.PropIndex].FootY >= section.Y0 && floor.Props[c.PropIndex].FootY <= section.Y1 + 4f)];
                if (boxes.Length < 2 || done.Count >= 6 || !done.Add(section.Type))
                {
                    continue;
                }

                world.DebugClearZombies(floor.BuildingId);
                world.DebugTeleport(floor.Id, OpenSpot(floor, new Vector2((section.X0 + section.X1) / 2f, section.Y0 + (section.Depth * 0.65f))));
                await Wait(0.8);
                Shot($"i17_search_{section.Type}_a");
                int before = world.DebugLocalView.LitterCount;
                foreach (ContainerInfo box in boxes)
                {
                    world.DebugSearchFor(world.Local.PeerId, floor.Id, box.Id);
                }

                world.RefreshContainerLooks();
                await Wait(0.5);
                Shot($"i17_search_{section.Type}_b");
                int after = world.DebugLocalView.LitterCount;
                int pieces = boxes.Where(b => floor.Props[b.PropIndex].Def.Id != SafehouseRules.CacheProp).Select(b => b.PropIndex).Distinct().Count();
                InteriorCheck(after - before == pieces, $"{section.Type}: {after - before} litter marks for {pieces} searched pieces ({string.Join(",", boxes.Select(b => $"{b.Kind} {floor.Props[b.PropIndex].Def.Id} {floor.Props[b.PropIndex].Def.Placement} {b.Id}"))})");
                PlacedProp first = floor.Props[boxes[0].PropIndex];
                crops.Add(CropImage(world, new Vector2(first.X, first.FootY - 12f), 44f, 32f, 4));
            }
        }

        InteriorCheck(done.Count >= 4, $"only {done.Count} room types searched");
        WorldSheet("i17_litter", crops, 3);
    }
}
