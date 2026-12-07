namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Visits a safehouse: the room, the bed prompt, resting to heal and set the respawn, the supply cache and its refill, then dying to wake in the safehouse; then lights a campfire at night, sits by it and watches it heal and keep the dead away.</summary>
    private async Task Safehouse(GameWorld world)
    {
        CityMap city = world.City;
        GD.Print($"safehouses={world.Safehouses.Count}: {string.Join(", ", world.Safehouses.GroupBy(p => city.DistrictOf(city.Buildings[p.Building].Street)).Select(g => $"{g.Key} {g.Count()}"))}");
        SafehousePlan plan = world.Safehouses.First(p => city.DistrictOf(city.Buildings[p.Building].Street) == District.Suburbs);
        ZoneInfo room = city.Zones[plan.Zone];
        GD.Print($"safehouse building {plan.Building} {city.Buildings[plan.Building].Type} zone={plan.Zone} bed={plan.Bed} cache={plan.Cache}");
        world.DebugClearZombies(plan.Building);
        world.DebugTeleport(plan.Zone, plan.Bed + new Vector2(-90f, 10f));
        await Wait(0.9);
        Shot("safehouse_room");
        world.DebugTeleport(plan.Zone, plan.Bed + new Vector2(8f, 6f));
        await Wait(0.7);
        GD.Print($"bed prompt: '{world.PromptText}'");
        Shot("safehouse_bed_prompt");
        world.Local.Health = 35f;
        await Tap(GameInput.Interact);
        await Wait(0.4);
        GD.Print($"rested: health={world.Local.Health} respawn building={world.RespawnBuilding}");
        Shot("safehouse_rested");

        Vector2 use = room.Containers[plan.Container].UsePoint;
        world.DebugTeleport(plan.Zone, use + new Vector2(0f, 2f));
        await Wait(0.7);
        GD.Print($"cache prompt: '{world.PromptText}'");
        Shot("safehouse_cache");
        await Tap(GameInput.Interact);
        await Wait(2.5);
        GD.Print($"cache searched: bandages={world.Local.Bag.CountOf("bandage")} prompt now='{world.PromptText}'");
        world.DebugCacheClock(1.5f);
        await Wait(3.5);
        GD.Print($"cache refilled: prompt='{world.PromptText}'");

        world.DebugTeleport(city.StartZone, new Vector2(1500f, CityMap.LaneY));
        await Wait(0.5);
        world.HurtPlayer(world.Local, 999f, 1f);
        await Wait(2.0);
        await Tap(GameInput.Interact);
        await Wait(0.6);
        GD.Print($"died far away and woke: zone={world.Local.Zone} (safehouse zone {plan.Zone}) pos={world.Local.Position} health={world.Local.Health}");
        Shot("safehouse_respawned");

        int street = city.StartZone;
        world.Lighting.Cycle.Set(22f);
        world.DebugGive("campfire_kit", 2);
        world.DebugTeleport(street, new Vector2(2000f, CityMap.LaneY));
        await Wait(1.2);
        world.Local.Health = 40f;
        int slot = Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "campfire_kit");
        world.UseSlot(slot);
        await Wait(1.0);
        GD.Print($"campfires={world.Campfires.Count} kits left={world.Local.Bag.CountOf("campfire_kit")}");
        Shot("campfire_lit");
        world.UseSlot(Array.FindIndex(world.Local.Bag.Slots, s => s != null && s.Id == "campfire_kit"));
        await Wait(0.4);
        GD.Print($"second kit too close: campfires={world.Campfires.Count} kits left={world.Local.Bag.CountOf("campfire_kit")}");
        Campfire fire = world.Campfires[0];
        world.DebugTeleport(street, fire.Position + new Vector2(-45f, 4f));
        await Wait(0.6);
        GD.Print($"sit prompt: '{world.PromptText}'");
        await Tap(GameInput.Interact);
        await Wait(0.4);
        GD.Print($"sitting={world.IsSitting} prompt='{world.PromptText}'");
        float health = world.Local.Health;
        await Wait(6f);
        Shot("campfire_sitting");
        GD.Print($"healed by the fire in 6.4 s: {health} -> {world.Local.Health}");
        await Tap(GameInput.Interact);
        GD.Print($"sitting after pressing E again={world.IsSitting}");

        List<ZombieActor> crowd = [];
        for (int i = 0; i < 6; i++)
        {
            ZombieActor zombie = world.DebugWanderer(street, fire.Position + new Vector2(60f + (i * 30f), (i % 3 * 10f) - 10f));
            crowd.Add(zombie);
        }

        await Wait(6f);
        GD.Print($"wanderers within {CampfireRules.KeepOutRadius} px of the fire after 6 s: {crowd.Count(z => z.Position.DistanceTo(fire.Position) < CampfireRules.KeepOutRadius)} of {crowd.Count}; mean distance {crowd.Average(z => z.Position.DistanceTo(fire.Position)):0}");
        Shot("campfire_zombies");
    }
}
