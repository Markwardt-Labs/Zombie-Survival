namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Measures frame hitches around the first zombie of each kind and the first visit to zones. Run it with and without --noprewarm to see what the prewarm saves: the first phase idles while the prewarm works, the second spawns every zombie kind and walks into streets and rooms.</summary>
    private async Task Prewarm(GameWorld world)
    {
        FrameProbe probe = new();
        AddChild(probe);
        if (arguments.GetValueOrDefault("part") == "door")
        {
            await PrewarmDoors(world, probe);
            return;
        }

        probe.Reset();
        float waitSeconds = float.Parse(arguments.GetValueOrDefault("settle", "22"), System.Globalization.CultureInfo.InvariantCulture);
        await Wait(waitSeconds);
        GD.Print($"prewarm phase1 (idle {waitSeconds:0} s): max frame {probe.MaxMilliseconds:0} ms, frames over 50 ms {probe.Over(50)}, over 100 ms {probe.Over(100)} of {probe.Count}");

        GD.Print($"prewarm steps left: {world.GetChildren().OfType<ArtPrewarm>().FirstOrDefault()?.Remaining.ToString(System.Globalization.CultureInfo.InvariantCulture) ?? "done"}");
        probe.Reset();
        CityMap city = world.City;
        foreach (ZombieKind kind in Enum.GetValues<ZombieKind>().Where(k => k != ZombieKind.Warden))
        {
            world.DebugSpawn(1, kind, 420f, false);
            await Wait(0.12);
        }

        for (int i = 0; i < 5; i++)
        {
            world.DebugSpawn(1, ZombieKind.Walker, 520f + (i * 20f), false);
            await Wait(0.12);
        }

        GD.Print($"prewarm phase2a (first zombies): max frame {probe.MaxMilliseconds:0} ms, over 50 ms {probe.Over(50)}, over 100 ms {probe.Over(100)} of {probe.Count}");

        probe.Reset();
        int street = world.Local.Zone;
        BuildingInfo building = city.Buildings.First(b => !b.IsManor && b.Street == street && b.Rooms.Count > 0 && b.FrontGate >= 0);
        world.DebugGate(building.FrontGate);
        await Wait(0.8);
        world.DebugGate(city.Other(city.Gates[building.FrontGate]).Id);
        await Wait(0.8);
        int other = (street + 1) % 4;
        world.DebugTeleport(other, new Vector2(1500, CityMap.LaneY));
        await Wait(0.8);
        world.DebugTeleport(street, new Vector2(2500, CityMap.LaneY));
        await Wait(0.8);
        GD.Print($"prewarm phase2b (first zones): max frame {probe.MaxMilliseconds:0} ms, over 50 ms {probe.Over(50)}, over 100 ms {probe.Over(100)} of {probe.Count}");
        probe.QueueFree();
    }

    // Walks up to the front doors of buildings one by one the way a player does, a second apart, and goes in: with the art behind a door painted ahead the room view only has to make textures. Run it with --noprewarm too to see the difference (the zones warmed are counted as `warmed N`).
    private async Task PrewarmDoors(GameWorld world, FrameProbe probe)
    {
        await Wait(float.Parse(arguments.GetValueOrDefault("settle", "12"), System.Globalization.CultureInfo.InvariantCulture));
        CityMap city = world.City;
        int street = world.Local.Zone;
        List<BuildingInfo> targets = [.. city.Buildings.Where(b => !b.IsManor && b.Street == street && b.Rooms.Count > 0 && b.FrontGate >= 0).Take(int.Parse(arguments.GetValueOrDefault("count", "6"), System.Globalization.CultureInfo.InvariantCulture))];
        List<double> worst = [];
        foreach (BuildingInfo building in targets)
        {
            GateInfo gate = city.Gates[building.FrontGate];
            Vector2 arrival = city.Zones[street].Arrival(gate);
            world.DebugTeleport(street, new Vector2(arrival.X - 300f, CityMap.LaneY));
            await Wait(1.2);
            world.DebugTeleport(street, new Vector2(arrival.X, CityMap.LaneY));
            await Wait(0.5);
            probe.Reset();
            world.DebugGate(building.FrontGate);
            await Wait(0.6);
            worst.Add(probe.MaxMilliseconds);
            world.DebugGate(city.Other(gate).Id);
            await Wait(0.6);
        }

        GD.Print($"prewarm doors: worst frame entering each of {targets.Count} buildings (ms): {string.Join(", ", worst.Select(w => w.ToString("0", System.Globalization.CultureInfo.InvariantCulture)))}; max {worst.DefaultIfEmpty(0).Max():0}; warmed {world.WarmedZones}");
        probe.QueueFree();
    }
}
