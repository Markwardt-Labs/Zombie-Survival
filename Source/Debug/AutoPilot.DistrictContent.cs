namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits the rooms of each planned district that hold the most district props and takes screenshots of them.</summary>
    private async Task DistrictRooms(GameWorld world)
    {
        CityMap city = world.City;
        world.Hud.Visible = false;
        foreach (District district in Enum.GetValues<District>().Where(d => d >= District.Downtown))
        {
            DistrictInfo? info = city.Info(district);
            if (info == null)
            {
                GD.Print($"districtrooms: {district} is missing");
                continue;
            }

            List<BuildingInfo> buildings = city.Buildings.Where(b => !b.IsManor && info.Streets.Contains(b.Street)).ToList();
            List<(BuildingInfo Building, ZoneInfo Room, int Count)> ranked = buildings
                .SelectMany(b => b.Rooms.Select(id => (Building: b, Room: city.Zones[id])))
                .Select(p => (p.Building, p.Room, Count: p.Room.Props.Count(prop => PropCatalog.IsDistrict(prop.Def.Id))))
                .OrderByDescending(p => p.Count)
                .ToList();
            int total = ranked.Sum(r => r.Count);
            GD.Print($"districtrooms: {district} has {buildings.Count} buildings and {total} district props");
            int shot = 0;
            foreach ((BuildingInfo building, ZoneInfo room, int count) in ranked.Take(3))
            {
                string ids = string.Join(",", room.Props.Where(p => PropCatalog.IsDistrict(p.Def.Id)).Select(p => p.Def.Id).Distinct());
                GD.Print($"  {building.Name} {building.Type} room {room.Id} {room.RoomType}: {count} district props [{ids}]");
                float width = room.Width;
                int views = Math.Max(1, (int)Math.Ceiling(width / 600f));
                for (int i = 0; i < views && i < 2; i++)
                {
                    float x = Math.Clamp(320 + (i * 560), 320, Math.Max(320, width - 320));
                    world.DebugTeleport(room.Id, new Vector2(x, room.Floor.End.Y - 24));
                    await Wait(0.9);
                    Shot($"districtrooms_{district}_{shot++}");
                }
            }
        }
    }

    /// <summary>Starts each world event in turn and takes screenshots of its signs.</summary>
    private async Task Events(GameWorld world)
    {
        CityMap city = world.City;
        int street = city.Info(District.Military)?.Streets[0] ?? 0;
        ZoneInfo zone = city.Zones[street];
        world.DebugTeleport(street, new Vector2(Math.Min(1500, zone.Floor.End.X - 700), CityMap.LaneY));
        await Wait(1.0);

        GD.Print($"events: supply drop began={world.ForceEvent(WorldEventKind.SupplyDrop)}");
        await Wait(1.5);
        Shot("events_supply_banner");
        EventSite? crate = world.EventSites.FirstOrDefault(s => s.Kind == EventSiteKind.Crate);
        if (crate != null)
        {
            world.DebugTeleport(crate.Zone, crate.Position + new Vector2(-18, 8));
            await Wait(1.0);
            GD.Print($"events: prompt at the crate: '{world.PromptText}'");
            Shot("events_supply_crate");
            await Tap(GameInput.Interact);
            await Wait(3.2);
            GD.Print($"events: crate opened={crate.Opened}, bag={string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
            Shot("events_supply_opened");
        }

        GD.Print($"events: distress began={world.ForceEvent(WorldEventKind.Distress)}");
        await Wait(1.0);
        Shot("events_distress_banner");
        EventSite? signal = world.EventSites.FirstOrDefault(s => s.Kind == EventSiteKind.Signal);
        if (signal != null)
        {
            world.DebugTeleport(signal.Zone, signal.Position + new Vector2(-150, 70));
            await Wait(1.0);
            Shot("events_distress_signal");
        }

        world.DebugTeleport(street, new Vector2(Math.Min(1500, zone.Floor.End.X - 700), CityMap.LaneY));
        await Wait(0.5);
        GD.Print($"events: convoy began={world.ForceEvent(WorldEventKind.Convoy)}");
        await Wait(1.0);
        EventSite? cargo = world.EventSites.FirstOrDefault(s => s.Kind == EventSiteKind.Cargo);
        if (cargo != null)
        {
            world.DebugTeleport(cargo.Zone, cargo.Position + new Vector2(-22, 6));
            await Wait(1.2);
            GD.Print($"events: prompt at the cargo: '{world.PromptText}'");
            Shot("events_convoy");
        }

        world.DebugHeal();
        world.DebugTeleport(0, new Vector2(900, CityMap.LaneY));
        await Wait(1.0);
        GD.Print($"events: storm began={world.ForceEvent(WorldEventKind.Storm)}");
        await Wait(8.0);
        Shot("events_storm");
        GD.Print($"events: storm detect={world.EventDetect:0.00}");

        GD.Print($"events: blackout began={world.ForceEvent(WorldEventKind.Blackout)}");
        await Wait(8.0);
        Shot("events_blackout");

        GD.Print($"events: cold snap began={world.ForceEvent(WorldEventKind.ColdSnap)} stamina={world.EventStamina:0.00}");
        await Wait(5.0);
        Shot("events_coldsnap");

        GD.Print($"events: migration began={world.ForceEvent(WorldEventKind.Migration)}");
        await Wait(16.0);
        GD.Print($"events: migrants near={world.ZombiesInZone(street).Count(z => z.Position.DistanceTo(world.Local.Position) < 340)}");
        Shot("events_migration");
    }
}
