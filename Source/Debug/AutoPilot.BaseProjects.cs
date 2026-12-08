namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Builds every base project in the manor base and then in a building base, and shoots the yard, every room, the roof and the street at day and at night. Prints the props that found no place and checks that no solid prop blocks a gate. `--only=manor` or `--only=building` runs one half.</summary>
    private async Task BaseProjectsTour(GameWorld world)
    {
        CityMap city = world.City;
        string only = arguments.GetValueOrDefault("only", "both");
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.Manor.Deposit("beans", 40);
        world.Manor.Deposit("planks", 30);
        world.Manor.Deposit("scrap", 20);
        if (only is "both" or "manor")
        {
            await ShootBase(world, city.Buildings[city.Manor.BuildingId], "manor");
        }

        if (only is "both" or "building")
        {
            BuildingInfo? building = city.Buildings.Where(b => !b.IsManor && b.Rooms.Count >= 2 && b.HasRoof && b.FrontGate >= 0).OrderByDescending(b => b.Rooms.Count).FirstOrDefault();
            if (building != null)
            {
                await ShootBase(world, building, "building");
            }
        }

        GD.Print("base projects tour done");
    }

    private async Task ShootBase(GameWorld world, BuildingInfo building, string label)
    {
        CityMap city = world.City;
        world.DebugCampaign(c => c.SetBase(building.Id));
        await Wait(0.5);
        string[] ids = [.. BaseProjects.All.Select(p => p.Id)];
        world.DebugCampaign(c =>
        {
            foreach (string id in ids)
            {
                c.AddProject(id);
            }
        });
        await Wait(1.0);
        GD.Print($"BASEPROJECTS {label}: {world.BaseSpots.Count} props placed, skipped {world.BaseSkipped.Count}: {string.Join(", ", world.BaseSkipped.Select(s => s.Prop))}");
        foreach (BaseSpot spot in world.BaseSpots.Where(s => s.Blocker != null))
        {
            ZoneInfo zone = city.Zones[spot.Zone];
            foreach (GateInfo gate in zone.Gates)
            {
                Vector2 at = zone.Arrival(gate);
                if (spot.Blocker!.Value.HasPoint(at))
                {
                    GD.Print($"BASEPROJECTS FAIL {label}: {spot.Prop} blocks gate {gate.Id} in zone {zone.Id}");
                }
            }
        }

        foreach ((float hour, string time) in new[] { (12f, "day"), (23f, "night") })
        {
            world.Lighting.Cycle.Set(hour);
            await Wait(0.6);
            if (building.IsManor)
            {
                ManorGrounds manor = city.Manor;
                foreach ((float x, string name) in new[] { (200f, "yardw"), (500f, "yardc"), (800f, "yarde") })
                {
                    world.DebugTeleport(manor.YardZone, new Vector2(x, manor.HouseBaseY + 130f));
                    await Wait(0.8);
                    world.EndTalk(null);
                    Shot($"bp_{label}_{time}_{name}");
                }

                world.DebugTeleport(manor.YardZone, new Vector2(manor.HouseX, manor.HouseBaseY + 60f));
                await Wait(0.8);
                world.EndTalk(null);
                Shot($"bp_{label}_{time}_house");
            }
            else
            {
                world.DebugTeleport(building.Street, new Vector2(building.DoorX, CityMap.LaneY));
                await Wait(0.8);
                world.EndTalk(null);
                Shot($"bp_{label}_{time}_street");
                if (building.HasRoof)
                {
                    ZoneInfo roof = city.Zones[building.Roof];
                    world.DebugTeleport(roof.Id, roof.Floor.GetCenter());
                    await Wait(0.8);
                    world.EndTalk(null);
                    Shot($"bp_{label}_{time}_roof");
                }
            }

            int index = 0;
            foreach (int roomId in building.Rooms.OrderBy(r => r))
            {
                ZoneInfo room = city.Zones[roomId];
                int pieces = Math.Max(1, (int)Math.Ceiling(room.Width / 620f));
                for (int i = 0; i < pieces; i++)
                {
                    float x = pieces == 1 ? room.Width / 2f : 300f + (i * (room.Width - 600f) / (pieces - 1));
                    world.DebugTeleport(roomId, new Vector2(x, room.Floor.GetCenter().Y));
                    await Wait(0.6);
                    world.EndTalk(null);
                    Shot($"bp_{label}_{time}_room{index}_{i}");
                }

                index++;
            }
        }

        if (!building.IsManor)
        {
            return;
        }

        // Raid damage on the gate, and the dressing of a feast, a funeral and a wedding.
        ManorGrounds yard = city.Manor;
        world.Lighting.Cycle.Set(12f);
        world.Manor.GateHealth = world.Manor.MaxGateHealth * 0.3f;
        world.RefreshManorVisuals();
        world.DebugTeleport(yard.YardZone, new Vector2(yard.YardGateX, yard.FenceY - 40f));
        await Wait(0.8);
        world.EndTalk(null);
        Shot($"bp_{label}_gate_damaged");
        world.Manor.GateHealth = world.Manor.MaxGateHealth;
        world.RefreshManorVisuals();
        int firstRoom = building.Rooms.OrderBy(r => r).First();
        foreach ((BaseDayLook look, string name) in new[] { (BaseDayLook.Feast, "feast"), (BaseDayLook.Funeral, "funeral"), (BaseDayLook.Wedding, "wedding") })
        {
            world.SetBaseDayLook(look);
            if (look == BaseDayLook.Funeral)
            {
                world.DebugTeleport(yard.YardZone, new Vector2(500f, yard.HouseBaseY + 130f));
            }
            else
            {
                world.DebugTeleport(firstRoom, new Vector2(city.Zones[firstRoom].Width / 2f, city.Zones[firstRoom].Floor.GetCenter().Y));
            }

            await Wait(0.8);
            world.EndTalk(null);
            Shot($"bp_{label}_day_{name}");
        }

        world.SetBaseDayLook(BaseDayLook.None);
    }
}
