namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Measures frame hitches around the first zombie of each kind and the first visit to zones. Run it with and without --noprewarm to see what the prewarm saves: the first phase idles while the prewarm works, the second spawns every zombie kind and walks into streets and rooms.</summary>
    private async Task Prewarm(GameWorld world)
    {
        FrameProbe probe = new();
        AddChild(probe);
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
}
