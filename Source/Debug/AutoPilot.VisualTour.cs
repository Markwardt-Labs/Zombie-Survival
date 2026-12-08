namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Teleports the player to many places and shoots named screenshots for a visual audit. `--only=streets,tunnels,yard,rooms,partitions,stairs,actors,light,facades,ui,lists,marker,aspect,dialogue,night,effects,weather,seams,animations,weapons`; the opt in groups `loops,skysmoke,nightfigures,buildings,dogs,places` run only when named picks groups (default all).</summary>
    private async Task VisualTour(GameWorld world)
    {
        HashSet<string> only = arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries).ToHashSet();
        bool Wants(string group) => only.Count == 0 || only.Contains(group);
        CityMap city = world.City;
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        if (only.Count > 0 && only.Contains("loops"))
        {
            await TourLoops(world);
        }

        if (only.Count > 0 && only.Contains("buildings"))
        {
            await TourBuildings(world);
        }

        if (only.Count > 0 && only.Contains("dogs"))
        {
            await TourDogs(world);
        }

        if (only.Count > 0 && only.Contains("pets"))
        {
            await TourPets(world);
        }

        if (only.Count > 0 && only.Contains("places"))
        {
            await TourPlaces(world);
        }

        if (only.Count > 0 && only.Contains("skysmoke"))
        {
            await TourSkySmoke(world);
        }

        if (only.Count > 0 && only.Contains("nightfigures"))
        {
            await TourNightFigures(world);
        }

        if (Wants("streets"))
        {
            await TourStreets(world);
        }

        if (Wants("tunnels"))
        {
            await TourTunnels(world);
        }

        if (Wants("yard"))
        {
            await TourYard(world);
        }

        if (Wants("rooms"))
        {
            await TourRoomTypes(world);
        }

        if (Wants("partitions"))
        {
            await TourPartitions(world);
        }

        if (Wants("stairs"))
        {
            await TourStairs(world);
        }

        if (Wants("actors"))
        {
            await TourActors(world);
        }

        if (Wants("light"))
        {
            await TourLight(world);
        }

        if (Wants("facades"))
        {
            await TourFacades(world);
        }

        world.Hud.Visible = true;
        if (Wants("ui"))
        {
            await TourUi(world);
        }

        if (Wants("lists"))
        {
            await TourLists(world);
        }

        if (Wants("marker"))
        {
            await TourMarker(world);
        }

        if (Wants("aspect"))
        {
            await TourAspect(world);
        }

        if (Wants("dialogue"))
        {
            await TourDialogue(world);
        }

        world.Hud.Visible = false;
        if (Wants("night"))
        {
            await TourNight(world);
        }

        if (Wants("effects"))
        {
            await TourEffects(world);
        }

        if (Wants("seams"))
        {
            await TourSeams(world);
        }

        if (Wants("weather"))
        {
            await TourWeather(world);
        }

        if (Wants("animations"))
        {
            TourAnimations();
        }

        if (Wants("weapons"))
        {
            TourWeapons();
        }

        GD.Print($"visualtour done in {city.Zones.Count} zones");
    }

    private async Task TourShot(GameWorld world, int zone, Vector2 position, string name, double wait = 0.9)
    {
        world.DebugTeleport(zone, position);
        await Wait(wait);
        Shot(name);
    }

    private async Task TourStreets(GameWorld world)
    {
        CityMap city = world.City;
        foreach (District district in Enum.GetValues<District>())
        {
            ZoneInfo? street = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Street && z.District == district && z.Id != 0 && z.StreetIndex >= 0);
            if (street == null)
            {
                continue;
            }

            world.DebugClearZone(street.Id);
            float y = CityMap.LaneY + 6f;
            float[] xs = [CityMap.Margin + 40f, street.Width * 0.3f, street.Width * 0.55f, street.Width * 0.8f, street.Width - CityMap.Margin - 40f];
            for (int i = 0; i < xs.Length; i++)
            {
                await TourShot(world, street.Id, new Vector2(xs[i], y), $"street_{district}_{i}");
            }

            await TourShot(world, street.Id, new Vector2(street.Width * 0.45f, CityMap.FloorTop + 14f), $"street_{district}_walk");
            GateInfo? alley = street.Gates.FirstOrDefault(g => g.Kind == GateKind.Alley && g.Side == GateSide.North);
            if (alley != null && district is District.Suburbs or District.Midtown)
            {
                await TourShot(world, street.Id, new Vector2(alley.Position, CityMap.FloorTop + 14f), $"alley_{district}_north");
                GateInfo? south = street.Gates.FirstOrDefault(g => g.Kind == GateKind.Alley && g.Side == GateSide.South);
                if (south != null)
                {
                    await TourShot(world, street.Id, new Vector2(south.Position, CityMap.FloorBottom - 20f), $"alley_{district}_south");
                }
            }
        }
    }

    private async Task TourTunnels(GameWorld world)
    {
        CityMap city = world.City;
        foreach (AccessType access in new[] { AccessType.Subway, AccessType.Sewer, AccessType.LargeSewer, AccessType.Catacomb })
        {
            ZoneInfo? tunnel = city.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Tunnel && z.Access == access);
            if (tunnel == null)
            {
                continue;
            }

            world.DebugClearZone(tunnel.Id);
            await TourShot(world, tunnel.Id, new Vector2(tunnel.Floor.Position.X + 60f, tunnel.Floor.GetCenter().Y + 10f), $"tunnel_{access}_0");
            await TourShot(world, tunnel.Id, new Vector2(tunnel.Width * 0.5f, tunnel.Floor.GetCenter().Y + 10f), $"tunnel_{access}_1");
            GateInfo? gate = tunnel.Gates.FirstOrDefault();
            if (gate != null)
            {
                await TourShot(world, tunnel.Id, new Vector2(Math.Clamp(gate.Position - 40f, tunnel.Floor.Position.X + 20f, tunnel.Floor.End.X - 20f), tunnel.Floor.GetCenter().Y + 10f), $"tunnel_{access}_gate");
            }
        }
    }

    private async Task TourYard(GameWorld world)
    {
        ManorGrounds manor = world.City.Manor;
        await TourShot(world, manor.StreetZone, new Vector2(manor.StreetGateX - 120f, CityMap.LaneY), "manor_street");
        await TourShot(world, manor.StreetZone, new Vector2(manor.StreetGateX, CityMap.FloorTop + 30f), "manor_gate");
        ZoneInfo yard = world.City.Zones[manor.YardZone];
        float[] xs = [yard.Floor.Position.X + 60f, yard.Width * 0.3f, yard.Width * 0.5f, yard.Width * 0.7f, yard.Floor.End.X - 60f];
        for (int i = 0; i < xs.Length; i++)
        {
            await TourShot(world, yard.Id, new Vector2(xs[i], yard.Floor.End.Y - 80f), $"yard_{i}");
        }

        await TourShot(world, yard.Id, new Vector2(manor.YardGateX, manor.HouseBaseY + 40f), "yard_house");
        await TourShot(world, yard.Id, new Vector2(yard.Width * 0.5f, yard.Floor.Position.Y + 60f), "yard_back");
        BuildingInfo house = world.City.Buildings[manor.BuildingId];
        for (int i = 0; i < house.Rooms.Count; i++)
        {
            ZoneInfo room = world.City.Zones[house.Rooms[i]];
            world.DebugClearZombies(house.Id);
            await TourShot(world, room.Id, new Vector2(room.Width / 2f, room.Floor.End.Y - 40f), $"manor_room{i}_{room.RoomType}");
        }
    }

    private async Task TourRoomTypes(GameWorld world)
    {
        CityMap city = world.City;
        foreach (RoomType type in Enum.GetValues<RoomType>())
        {
            ZoneInfo? floor = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Sections.Any(s => s.Type == type)).OrderBy(z => z.Level).ThenBy(z => z.Id).FirstOrDefault();
            if (floor == null)
            {
                GD.Print($"visualtour: no room of type {type}");
                continue;
            }

            RoomSection section = floor.Sections.First(s => s.Type == type);
            world.DebugClearZombies(floor.BuildingId);
            Vector2 at = new((section.X0 + section.X1) / 2f, Math.Min(floor.Floor.End.Y - 14f, (section.Y0 + section.Y1) / 2f + 30f));
            await TourShot(world, floor.Id, OpenSpot(floor, at), $"room_{type}");
        }

        foreach (RoomType type in new[] { RoomType.Living, RoomType.Shop, RoomType.Medical, RoomType.Classroom, RoomType.Sanctuary })
        {
            ZoneInfo? floor = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Sections.Any(s => s.Type == type)).OrderByDescending(z => z.Id).FirstOrDefault();
            if (floor == null)
            {
                continue;
            }

            RoomSection section = floor.Sections.Last(s => s.Type == type);
            world.DebugClearZombies(floor.BuildingId);
            await TourShot(world, floor.Id, OpenSpot(floor, new Vector2((section.X0 + section.X1) / 2f, Math.Min(floor.Floor.End.Y - 14f, section.Y1 - 20f))), $"room2_{type}");
        }
    }

    private async Task TourPartitions(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(12f);
        foreach (int rows in new[] { 1, 2, 3 })
        {
            ZoneInfo? floor = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Sections.Max(s => s.Row) == rows - 1 && z.Doorways.Count >= (rows == 1 ? 1 : 2)).OrderBy(z => z.Id).FirstOrDefault();
            if (floor == null)
            {
                continue;
            }

            world.DebugClearZombies(floor.BuildingId);
            Doorway? side = floor.Doorways.FirstOrDefault(d => !d.Horizontal);
            Doorway? cross = floor.Doorways.FirstOrDefault(d => d.Horizontal);
            foreach ((Doorway? doorway, string label) in new[] { (side, "side"), (cross, "cross") })
            {
                if (doorway == null)
                {
                    continue;
                }

                DoorState door = world.Door(doorway.DoorId);
                Vector2 near = doorway.Horizontal ? new Vector2(doorway.X + 40f, doorway.Y + 40f) : new Vector2(doorway.X - 50f, doorway.Y + 10f);
                world.DebugTeleport(floor.Id, OpenSpot(floor, near));
                foreach (string state in new[] { "open", "shut", "board1", "board3", "broken" })
                {
                    switch (state)
                    {
                        case "open":
                            door.Repair();
                            door.Barricade = 0;
                            door.Open = true;
                            break;
                        case "shut":
                            door.Open = false;
                            break;
                        case "board1":
                            door.AddBarricade();
                            break;
                        case "board3":
                            door.AddBarricade();
                            door.AddBarricade();
                            break;
                        default:
                            door.Hit(9999f);
                            break;
                    }

                    await Wait(0.6);
                    Shot($"part_{rows}row_{label}_{state}");
                }

                door.Repair();
                door.Barricade = 0;
                door.Open = false;
            }

            await TourShot(world, floor.Id, OpenSpot(floor, new Vector2(floor.Width / 2f, floor.Floor.End.Y - 20f)), $"part_{rows}row_front");
        }
    }

    private async Task TourStairs(GameWorld world)
    {
        CityMap city = world.City;
        BuildingInfo building = city.Buildings.Where(b => !b.IsManor && b.Floors >= 3).OrderByDescending(b => b.Width).FirstOrDefault() ?? city.Buildings.First(b => !b.IsManor && b.Floors >= 2);
        world.DebugClearZombies(building.Id);
        foreach (int id in building.Rooms.OrderBy(i => city.Zones[i].Level))
        {
            ZoneInfo room = city.Zones[id];
            foreach (GateInfo stairs in room.Gates.Where(g => g.IsStairs))
            {
                DoorState door = world.Door(stairs.DoorId);
                foreach (string state in new[] { "open", "shut", "barricaded" })
                {
                    door.Barricade = 0;
                    door.Open = state == "open";
                    if (state == "barricaded")
                    {
                        door.AddBarricade();
                        door.AddBarricade();
                    }

                    world.DebugTeleport(room.Id, OpenSpot(room, room.Arrival(stairs) + new Vector2(0f, 30f)));
                    await Wait(0.6);
                    Shot($"stairs_L{room.Level}_{stairs.Kind}_{state}");
                }

                door.Barricade = 0;
                door.Open = false;
            }
        }

        BuildingInfo? roofed = city.Buildings.FirstOrDefault(b => b.HasRoof && b.RoofAccess == RoofAccess.Stairs);
        if (roofed != null)
        {
            ZoneInfo roof = city.Zones[roofed.Roof];
            world.DebugClearZombies(roofed.Id);
            await TourShot(world, roof.Id, roof.Floor.GetCenter() + new Vector2(0f, 20f), "roof_hut");
            await TourShot(world, roof.Id, new Vector2(roof.Floor.Position.X + 40f, roof.Floor.End.Y - 20f), "roof_left");
            await TourShot(world, roof.Id, new Vector2(roof.Floor.End.X - 40f, roof.Floor.Position.Y + 20f), "roof_right");
        }

        BuildingInfo? ladder = city.Buildings.FirstOrDefault(b => b.HasRoof && b.RoofAccess == RoofAccess.Ladder);
        if (ladder != null)
        {
            ZoneInfo roof = city.Zones[ladder.Roof];
            await TourShot(world, roof.Id, roof.Floor.GetCenter() + new Vector2(0f, 20f), "roof_ladder");
        }
    }

    private async Task TourActors(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.Cycle.Set(11f);
        ZoneInfo street = city.Zones[city.StartZone];
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY));
        await Wait(0.4);
        world.DebugSpawnRow(40f, 30f, false);
        await Wait(0.5);
        Shot("actors_street_zombies");
        world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.FloorTop + 16f));
        await Wait(0.5);
        Shot("actors_sidewalk_zombies");
        world.DebugSpawnHostileRow(40f, 30f);
        world.DebugRecruitParty(2);
        world.DebugDogAdoptAll();
        await Wait(1.0);
        Shot("actors_hostiles");
        ZoneInfo floor = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor && z.Sections.Count >= 3).OrderBy(z => z.Id).First();
        world.DebugClearZombies(floor.BuildingId);
        world.DebugTeleport(floor.Id, OpenSpot(floor, new Vector2(floor.Floor.Position.X + 24f, floor.Floor.Position.Y + 20f)));
        await Wait(0.4);
        world.DebugSpawnRow(30f, 26f, false);
        await Wait(0.6);
        Shot("actors_room_zombies");
        world.DebugTeleport(floor.Id, OpenSpot(floor, new Vector2(floor.Floor.End.X - 24f, floor.Floor.End.Y - 10f)));
        await Wait(0.6);
        Shot("actors_room_right");
    }

    private async Task TourLight(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = city.Zones[city.StartZone];
        world.DebugClearZone(street.Id);
        foreach ((float hour, string name) in new[] { (6.5f, "dawn"), (20f, "dusk"), (23.5f, "night") })
        {
            world.Lighting.Cycle.Set(hour);
            await TourShot(world, street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY), $"light_street_{name}", 1.3);
        }

        world.Lighting.DebugBrightInteriors = false;
        world.DebugStorm();
        await TourShot(world, street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY), "light_street_rain", 1.5);
        ZoneInfo floor = city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).OrderBy(z => z.Id).First();
        world.DebugClearZombies(floor.BuildingId);
        await TourShot(world, floor.Id, OpenSpot(floor, floor.Floor.GetCenter()), "light_room_night", 1.3);
        world.Lighting.Cycle.Set(12f);
        await TourShot(world, floor.Id, OpenSpot(floor, floor.Floor.GetCenter()), "light_room_day", 1.3);
    }
}
