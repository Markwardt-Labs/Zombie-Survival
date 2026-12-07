namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the enemy survivors: their look in a street, a fight, their bodies, scouts taking an outpost and an ambush.</summary>
    private async Task Hostiles(GameWorld world)
    {
        world.DebugTeleport(3, new Vector2(1200, CityMap.LaneY));
        if (arguments.ContainsKey("join"))
        {
            await Wait(9);
            Shot("hostiles_client");
            GD.Print($"client sees hostiles={world.Hostiles.Count} alive={world.Hostiles.Values.Count(h => h.Alive)} kinds={string.Join(",", world.Hostiles.Values.Select(h => $"{h.Kind}:{h.State}"))}");
            return;
        }

        await Wait(arguments.ContainsKey("host") ? 8.0 : 0.5);
        List<HostileActor> row = world.DebugSpawnHostileRow(130f, 26f);
        await Wait(0.4);
        Shot("hostiles_row");
        GD.Print($"row={string.Join(",", row.Select(h => $"{h.Kind}:{h.Weapon}:{h.MaxHealth:0}hp"))}");
        world.DebugGive("bat", 1);
        world.UseSlot(0);
        await Wait(1.2);
        Shot("hostiles_hunt");
        Input.ActionPress(GameInput.Attack);
        for (int i = 0; i < 6; i++)
        {
            await Wait(0.8);
            Shot($"hostiles_fight{i}");
            GD.Print($"{world.DebugHostileSummary()} {string.Join(",", row.Select(h => $"{h.Kind}:{h.State}:{h.Health:0}"))}");
        }

        Input.ActionRelease(GameInput.Attack);
        foreach (HostileActor hostile in row.Where(h => h.Alive))
        {
            world.DebugKillHostile(hostile);
        }

        await Wait(1.2);
        Shot("hostiles_bodies");
        GD.Print($"bag after loot: {string.Join(",", world.Local.Bag.Slots.Where(s => s != null).Select(s => $"{s!.Id}x{s.Count}"))}");
        foreach (HostileActor body in row.ToList())
        {
            world.Hostiles.Remove(body.Id);
            body.QueueFree();
        }

        await HostileOutpost(world);
        await HostileCamps(world);
    }

    private async Task HostileOutpost(GameWorld world)
    {
        int outpost = world.DebugClaimOutpost(3);
        BuildingInfo building = world.City.Buildings[outpost];
        world.DebugTeleport(3, new Vector2(building.DoorX - 320f, CityMap.LaneY));
        await Wait(0.5);
        world.DebugScouts(outpost);
        await Wait(1.0);
        Shot("hostiles_scouts_banner");
        await Wait(7);
        Shot("hostiles_scouts_walk");
        GD.Print(world.DebugHostileSummary());
        await Wait(8);
        Shot("hostiles_scouts_bash");
        GD.Print(world.DebugHostileSummary());
        world.DebugBreakDoor(outpost);
        await Wait(2.5);
        Shot("hostiles_outpost_lost");
        GD.Print($"after break {world.DebugHostileSummary()}");
        await Wait(1.0);
        world.DebugCaravan();
        await Wait(1.5);
        Shot("hostiles_ambush");
        await Wait(5);
        Shot("hostiles_ambush_fight");
        GD.Print(world.DebugHostileSummary());
    }

    private async Task HostileCamps(GameWorld world)
    {
        int planned = world.HostileCamps.Camps.Count;
        GD.Print($"planned camp members={planned}");
        if (planned == 0)
        {
            return;
        }

        HostileSpawn first = world.HostileCamps.Camps[0];
        world.DebugSpawnCamps();
        world.DebugTeleport(first.Street, new Vector2(first.Position.X - 330f, CityMap.LaneY));
        await Wait(1.0);
        Shot("hostiles_camp");
        world.DebugGive("axe", 1);
        await Wait(4);
        Shot("hostiles_camp_attack");
        GD.Print($"held before={world.HostileCamps.Control(first.District)} {world.DebugHostileSummary()}");
        foreach (HostileActor member in world.Hostiles.Values.Where(h => h.CampId >= 0 && h.Alive).ToList())
        {
            world.DebugKillHostile(member);
        }

        await Wait(1.0);
        Shot("hostiles_camp_freed");
        GD.Print($"held after={world.HostileCamps.Control(first.District)}");
    }
}
