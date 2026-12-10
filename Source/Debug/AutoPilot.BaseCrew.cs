namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private int baseCrewFailures;

    private void CrewCheck(bool ok, string text)
    {
        if (!ok)
        {
            baseCrewFailures++;
            GD.Print($"BASECREW FAIL {text}");
        }
    }

    /// <summary>Builds the manor base with its stations and a crew, then shoots the base at morning, noon, the meals, dusk and night, the harvest, the quiet and inspection days, the stock and spoilage tells, the vehicles and the fortified outposts. `--part=crew|harvest|days|stock|transport|fortify` runs one; prints `BASECREW FAIL` lines.</summary>
    private async Task BaseCrewTour(GameWorld world)
    {
        CityMap city = world.City;
        string part = arguments.GetValueOrDefault("part", "all");
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(8f);
        world.DebugMuteStory();
        world.Manor.Deposit("beans", 40);
        world.Manor.Deposit("planks", 30);
        world.Manor.Deposit("scrap", 20);
        world.DebugCampaign(c => c.SetBase(manor.Id));
        string[] projects =
        [
            BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.FarmExpansion, BaseProjects.Workbench, BaseProjects.Forge,
            BaseProjects.Infirmary, BaseProjects.DressingStation, BaseProjects.WatchPost, BaseProjects.Lookout, BaseProjects.FeastTable, BaseProjects.HearthRoom,
            BaseProjects.BunkRoom, BaseProjects.RestCots, BaseProjects.VehicleBay, BaseProjects.VehicleUpgrade, BaseProjects.Boatyard,
            BaseProjects.Handcar, BaseProjects.LanternRack, BaseProjects.Gatehouse, BaseProjects.Foundry, BaseProjects.Palisade,
        ];
        world.DebugCampaign(c =>
        {
            foreach (string id in projects)
            {
                c.AddProject(id);
            }
        });
        int joined = world.DebugRecruit(8);
        world.DebugForceRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer, SurvivorRole.Engineer, SurvivorRole.Farmer, SurvivorRole.Guard, SurvivorRole.Crafter);
        await Wait(1.5);
        GD.Print($"BASECREW setup: {joined} recruited, {world.BaseSpots.Count} props, skipped {string.Join(",", world.BaseSkipped.Select(s => s.Prop))}");
        List<int> zones = [.. manor.Rooms.OrderBy(r => r), city.Manor.YardZone];
        if (part is "all" or "crew")
        {
            // Entering the base the first time: the props were painted on workers, so no frame may stall on painting them.
            float worst = 0f;
            foreach (int zone in zones)
            {
                world.DebugTeleport(zone, city.Zones[zone].Floor.GetCenter());
                ulong last = Time.GetTicksUsec();
                for (int frame = 0; frame < 45; frame++)
                {
                    await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);
                    ulong now = Time.GetTicksUsec();
                    worst = Math.Max(worst, (now - last) / 1000f);
                    last = now;
                }
            }

            GD.Print($"BASECREW entry: worst frame {worst:0} ms over {zones.Count} zones");
            CrewCheck(worst < 120f, $"entry: a frame took {worst:0} ms");
        }

        if (part is "all" or "crew")
        {
            foreach ((float hour, string label) in new[] { (8f, "morning"), (14f, "noon"), (12.5f, "meal"), (18.5f, "dusk"), (22.5f, "night") })
            {
                world.Lighting.Cycle.Set(hour);
                await Wait(1.6);
                int figures = 0;
                foreach (int zone in zones)
                {
                    BaseSpot? focus = world.BaseSpots.Where(s => s.Zone == zone && s.Info.Stand == BaseStand.Floor && s.Prop is BaseProp.Planters or BaseProp.FarmField or BaseProp.WatchPost or BaseProp.FeastTable or BaseProp.Workbench or BaseProp.Stove or BaseProp.DressingTable).Cast<BaseSpot?>().FirstOrDefault();
                    Vector2 at = zone == city.Manor.YardZone && focus is { } yard ? yard.Foot + new Vector2(0f, 40f) : city.Zones[zone].Floor.GetCenter();
                    world.DebugTeleport(zone, at);
                    await Wait(1.6);
                    world.EndTalk(null);
                    List<CrewActor> here = [.. world.DebugCrew.Where(c => c.Zone == zone)];
                    figures += here.Count;
                    GD.Print($"BASECREW {label} zone {zone}: {string.Join(" ", here.Select(c => $"{c.MemberId}:{c.Pose}/{c.Tool}{(c.Armed ? "/rifle" : string.Empty)}"))}");
                    if (here.Count > 0)
                    {
                        Shot($"basecrew_{label}_z{zone}");
                        foreach (CrewActor crew in here.Where(c => c.Pose != CrewPose.Stand).Take(2))
                        {
                            world.DebugTeleport(zone, crew.Position + new Vector2(70f, 8f));
                            await Wait(0.7);
                            Crop(world, $"basecrew_{label}_{crew.Pose}_{crew.MemberId}", crew.Position + new Vector2(0f, -22f), 55f, 45f, 5);
                        }
                    }

                    CrewCheck(here.All(c => c.Pose == BaseCrewRules.PoseOf(c.Activity, hour) || (c.Pose == CrewPose.Stand && BaseCrewRules.NeedsStation(BaseCrewRules.PoseOf(c.Activity, hour)))), $"{label}: a pose does not follow the activity in zone {zone}");
                    CrewCheck(here.All(c => c.HoldsTool == (c.Tool != CrewTool.None)), $"{label}: a tool is missing in zone {zone}");
                    CrewCheck(here.Where(c => c.Pose == CrewPose.Patrol).All(c => c.Anchor == null || Math.Abs(c.Position.X - c.Anchor.Value.X) <= BaseCrewRules.PatrolRange + 1f), $"{label}: a guard left the beat");
                }

                GD.Print($"BASECREW {label}: {figures} figures drawn");
                CrewCheck(figures > 0 || hour >= 21f, $"{label}: nobody is drawn in the base");
            }
        }

        if (part is "all" or "harvest")
        {
            await BaseCrewHarvest(world, city);
        }

        if (part is "all" or "days")
        {
            await BaseCrewDays(world, city, manor);
        }

        if (part is "all" or "stock")
        {
            await BaseCrewStock(world, city, manor);
        }

        if (part is "all" or "transport")
        {
            await BaseCrewTransport(world, city);
        }

        if (part is "all" or "fortify")
        {
            await BaseCrewFortify(world, city);
        }

        GD.Print(baseCrewFailures == 0 ? "basecrew: ok" : $"basecrew: {baseCrewFailures} FAIL");
    }

    private async Task BaseCrewHarvest(GameWorld world, CityMap city)
    {
        BaseSpot? beds = world.BaseSpots.Where(s => s.Prop is BaseProp.Planters or BaseProp.FarmField or BaseProp.PotatoBed).Cast<BaseSpot?>().FirstOrDefault();
        if (beds is not { } bed)
        {
            CrewCheck(false, "harvest: the garden has no beds");
            return;
        }

        world.Lighting.Cycle.Set(5.9f);
        world.DebugTeleport(bed.Zone, bed.Foot + new Vector2(0f, 46f));
        await Wait(1.2);
        Shot("basecrew_harvest_ripe");
        world.Lighting.Cycle.Set(6.1f);
        await Wait(0.45);
        Shot("basecrew_harvest_pop");
        Crop(world, "basecrew_harvest_pop_zoom", bed.Foot + new Vector2(0f, -14f), 70f, 45f, 4);
        await Wait(1.6);
        Shot("basecrew_harvest_after");
    }

    private async Task BaseCrewDays(GameWorld world, CityMap city, BuildingInfo manor)
    {
        world.Lighting.Cycle.Set(10f);
        world.SetBaseDayLook(BaseDayLook.Quiet);
        int first = manor.Rooms.OrderBy(r => r).First();
        world.DebugTeleport(first, city.Zones[first].Floor.GetCenter());
        await Wait(1.2);
        Shot("basecrew_quiet_room");
        world.DebugTeleport(city.Manor.YardZone, new Vector2(500f, city.Manor.HouseBaseY + 130f));
        await Wait(1.2);
        Shot("basecrew_quiet_yard");
        world.Lighting.Cycle.Set(21f);
        world.DebugTeleport(first, city.Zones[first].Floor.GetCenter());
        await Wait(1.2);
        Shot("basecrew_quiet_room_night");
        world.SetBaseDayLook(BaseDayLook.None);
        world.Lighting.Cycle.Set(10f);
        world.DebugStatus(s => s with { Day = BaseDayKind.Inspection });
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY));
        await Wait(2.2);
        Shot("basecrew_inspection_gate");
        CrewCheck(world.WardenFigures >= 2, $"inspection: {world.WardenFigures} wardens at the gate");
        CrewCheck(world.DebugWardenBoards() >= 1, "inspection: no warden holds a clipboard");
        world.DebugStatus(s => s with { Day = BaseDayKind.Ordinary });
        await Wait(1.2);
    }

    private async Task BaseCrewStock(GameWorld world, CityMap city, BuildingInfo manor)
    {
        world.Lighting.Cycle.Set(12f);
        world.Manor.Deposit("eggs", 20);
        world.Manor.Deposit("rawbacon", 10);
        BaseSpot stash = world.BaseSpots.First(s => s.Prop == BaseProp.Stash);
        world.DebugTeleport(stash.Zone, stash.Foot + new Vector2(0f, 40f));
        await Wait(1.8);
        Shot("basecrew_stash_spoiled");
        CrewCheck(world.BaseSpoilOf(BaseProp.Stash) >= 2, "stock: food left out shows no flies");
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.ColdLarder);
        });
        await Wait(1.8);
        BaseSpot? larder = world.BaseSpots.Where(s => s.Prop == BaseProp.ColdLarder).Cast<BaseSpot?>().FirstOrDefault();
        CrewCheck(larder != null, "stock: the cold larder found no place");
        CrewCheck(world.BaseSpoilOf(BaseProp.Stash) == 1, $"stock: kept food reads {world.BaseSpoilOf(BaseProp.Stash)}");
        world.DebugTeleport(stash.Zone, stash.Foot + new Vector2(0f, 40f));
        await Wait(1.2);
        Shot("basecrew_stash_kept");
        if (larder is { } box)
        {
            world.DebugTeleport(box.Zone, box.Foot + new Vector2(0f, 40f));
            await Wait(0.8);
            world.DebugHoldEvent(WorldEventKind.PowerOutage);
            await Wait(0.4);
            Shot("basecrew_larder_outage");
            CrewCheck(world.BaseSpoilOf(BaseProp.ColdLarder) >= 2, "stock: the dead cold box shows no flies");
        }

        world.DebugHoldEvent(WorldEventKind.None);
        world.DebugCampaign(c => c.AddProject(BaseProjects.Generator));
        await Wait(1.8);
        if (larder is { } frost)
        {
            world.DebugTeleport(frost.Zone, frost.Foot + new Vector2(0f, 40f));
            await Wait(1.2);
            Shot("basecrew_larder_frost");
            CrewCheck(world.BaseSpoilOf(BaseProp.ColdLarder) == 1, "stock: the cold box still shows flies");
        }

        int barracks = manor.Rooms.OrderBy(r => r).Last();
        world.DebugTeleport(barracks, city.Zones[barracks].Floor.GetCenter());
        await Wait(1.2);
        GD.Print($"BASECREW beds: capacity {world.Survivors.Capacity}, bedrolls {world.BaseSpots.Count(s => s.Prop == BaseProp.Bedroll)}, bunks {world.BaseSpots.Count(s => s.Prop == BaseProp.Bunk)}");
        Shot("basecrew_barracks");
    }

    private async Task BaseCrewTransport(GameWorld world, CityMap city)
    {
        world.Lighting.Cycle.Set(12f);
        foreach (BaseProp prop in new[] { BaseProp.Vehicle, BaseProp.BoatStand, BaseProp.HandcarCradle })
        {
            BaseSpot? spot = world.BaseSpots.Where(s => s.Prop == prop).Cast<BaseSpot?>().FirstOrDefault();
            CrewCheck(spot != null, $"transport: {prop} found no place");
            if (spot is { } at)
            {
                world.DebugTeleport(at.Zone, at.Foot + new Vector2(0f, 46f));
                await Wait(1.2);
                Shot($"basecrew_{prop}");
            }
        }

        RouteNode station = city.Nodes.First(n => n.Kind == RouteNodeKind.Station);
        world.DebugTeleport(station.Zone, new Vector2(station.X - 40f, city.Zones[station.Zone].Floor.GetCenter().Y));
        await Wait(1.4);
        Shot("basecrew_handcar_station");
        RouteNode? junction = city.Nodes.Where(n => n.Kind == RouteNodeKind.Junction && city.Zones[n.Zone].Access == AccessType.LargeSewer).Cast<RouteNode?>().FirstOrDefault();
        if (junction is { } sewer)
        {
            world.DebugTeleport(sewer.Zone, new Vector2(sewer.X - 40f, city.Zones[sewer.Zone].Floor.GetCenter().Y));
            await Wait(1.4);
            Shot("basecrew_boat_sewer");
        }
    }

    private async Task BaseCrewFortify(GameWorld world, CityMap city)
    {
        world.Lighting.Cycle.Set(12f);
        RouteNode station = city.Nodes.First(n => n.Kind == RouteNodeKind.Station);
        world.DebugCampaign(c => c.AddOutpost(station.Id));
        world.DebugTeleport(station.Zone, new Vector2(station.X, city.Zones[station.Zone].Floor.GetCenter().Y));
        await Wait(1.4);
        Shot("basecrew_fortify_2");
        GD.Print($"BASECREW fortified level {world.FortifiedLevel}");
        CrewCheck(world.FortifiedLevel >= 2, "fortify: the station outpost is under level 2");
    }
}
