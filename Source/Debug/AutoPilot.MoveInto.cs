namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits one place of every kind of zone with the blockers drawn (a street, a street end, the manor gate, the jam, the rubble edge, every tunnel, the yard with every upgrade, a room, a roof) and takes a screenshot of each, so blocker outlines can be compared with the sprites' bases by eye. The sweep itself is `MoveIntoAuditTests`.</summary>
    private async Task MoveIntoTour(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = false;
        world.Lighting.Cycle.Set(12f);
        world.Lighting.DebugBrightInteriors = true;
        world.DebugShowBlockers();
        foreach (ManorUpgrade upgrade in Enum.GetValues<ManorUpgrade>())
        {
            world.Manor.Upgrades.Add(upgrade);
        }

        world.RefreshManorVisuals();
        ZoneInfo start = city.Zones[city.StartZone];
        await MoveIntoShot(world, start.Id, new Vector2(1400f, CityMap.LaneY), "street_start");
        await MoveIntoShot(world, start.Id, new Vector2(StreetEnds.SealX + 70f, CityMap.LaneY), "street_end_left");
        await MoveIntoShot(world, 0, new Vector2(city.Manor.StreetGateX, CityMap.FloorTop + 24f), "manor_gate");
        await MoveIntoShot(world, CityMap.StreetZoneOf(District.Downtown), new Vector2(1500f, CityMap.FloorTop + 14f), "downtown_jam");
        ZoneInfo medical = city.Zones[CityMap.StreetZoneOf(District.Medical)];
        GateInfo edge = medical.Gates.First(g => g.Kind == GateKind.RubbleEdge);
        await MoveIntoShot(world, medical.Id, new Vector2(edge.Position, CityMap.FloorBottom - 20f), "rubble_edge");
        foreach (ZoneInfo tunnel in city.Zones.Where(z => z.Kind == ZoneKind.Tunnel))
        {
            await MoveIntoShot(world, tunnel.Id, new Vector2(800f, tunnel.Floor.GetCenter().Y), $"tunnel_{tunnel.Access}");
        }

        ManorGrounds manor = city.Manor;
        await MoveIntoShot(world, manor.YardZone, new Vector2(manor.HouseX, manor.HouseBaseY + 90f), "yard_house");
        await MoveIntoShot(world, manor.YardZone, new Vector2(manor.HouseX, manor.HouseBaseY + 240f), "yard_fountain");
        await MoveIntoShot(world, manor.YardZone, new Vector2(manor.HouseX, manor.FenceY - 60f), "yard_gate");
        await MoveIntoShot(world, manor.YardZone, new Vector2(120f, manor.HouseBaseY + 120f), "yard_workshop");
        BuildingInfo house = city.Buildings.First(b => b.Type == BuildingType.House && b.Street > 0 && b.Rooms.Count > 1);
        world.DebugClearZombies(house.Id);
        ZoneInfo room = city.Zones[house.Rooms[0]];
        await MoveIntoShot(world, room.Id, room.Floor.GetCenter(), "room_middle");
        GateInfo stairs = room.Gates.First(g => g.IsStairs);
        await MoveIntoShot(world, room.Id, room.Arrival(stairs) + new Vector2(0f, 20f), "room_stairs");
        await MoveIntoShot(world, room.Id, new Vector2(room.Floor.Position.X + 30f, room.Floor.End.Y - 20f), "room_front_left");
        BuildingInfo roofed = city.Buildings.Where(b => b.RoofAccess == RoofAccess.Stairs).OrderByDescending(b => b.Width).First();
        ZoneInfo roof = city.Zones[roofed.Roof];
        GateInfo hut = roof.Gates.First(g => g.IsStairs);
        await MoveIntoShot(world, roof.Id, roof.Arrival(hut) + new Vector2(0f, 20f), "roof_hut");
        await MoveIntoShot(world, roof.Id, new Vector2(roof.Floor.Position.X + 30f, roof.Floor.End.Y - 14f), "roof_front_left");
    }

    private async Task MoveIntoShot(GameWorld world, int zone, Vector2 position, string name)
    {
        world.DebugTeleport(zone, position);
        await Wait(1.0);
        Shot($"moveinto_{name}");
    }
}
