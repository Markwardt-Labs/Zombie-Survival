namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    /// <summary>Plays the fourth content wave through: thrown weapons at a howler and a ripper, a bleed stopped by a dressing, hot cups, the six new world events and a screenshot of the weather ones.</summary>
    private async Task Fourth(GameWorld world)
    {
        CityMap city = world.City;
        int street = city.Info(District.Downtown)?.Streets[0] ?? city.Info(District.Midtown)?.Streets[0] ?? 0;
        ZoneInfo zone = city.Zones[street];
        world.DebugTeleport(street, new Vector2(Math.Min(1500, zone.Floor.End.X - 700), CityMap.LaneY));
        foreach (string id in new[] { "throwingknife", "throwingaxe", "javelin", "bolas", "tourniquet", "pressuredressing", "hotcocoa", "chickensoup", "bow", "arrow" })
        {
            world.DebugGive(id, 6);
        }

        await Wait(0.8);
        world.DebugSpawn(1, ZombieKind.Howler, 220f, false);
        world.DebugSpawn(1, ZombieKind.Ripper, 260f, false);
        await Wait(0.8);
        GD.Print($"fourth: howlers={world.DebugCountKind(ZombieKind.Howler)} rippers={world.DebugCountKind(ZombieKind.Ripper)}");
        Shot("fourth_kinds");
        foreach (string id in new[] { "throwingknife", "throwingaxe", "javelin", "bolas" })
        {
            world.DebugFaceNearestZombie();
            int hit = world.DebugThrow(id);
            await Wait(0.5);
            GD.Print($"fourth: threw {id} hit={hit} bleeding zombies={world.BleedingZombies}");
        }

        Shot("fourth_throws");
        world.DebugBleed(1.4f, 7f);
        GD.Print($"fourth: bleeding={world.Vitals.Bleeding}");
        await Wait(1.0);
        world.DebugUseVital("pressuredressing");
        GD.Print($"fourth: after dressing bleeding={world.Vitals.Bleeding}");
        world.DebugUseVital("hotcocoa");
        world.DebugUseVital("chickensoup");
        GD.Print($"fourth: warm={world.Vitals.Has(VitalKind.Warm)} steady={world.Vitals.Has(VitalKind.Steady)} left={world.Vitals.Left(VitalKind.Warm):0}");
        foreach (WorldEventKind kind in new[] { WorldEventKind.Hail, WorldEventKind.BrightMoon, WorldEventKind.CarAlarm, WorldEventKind.GunfireAfar, WorldEventKind.RoadsideStash, WorldEventKind.HowlerCall })
        {
            GD.Print($"fourth: {kind} began={world.ForceEvent(kind)} active={world.ActiveEvent}");
            await Wait(1.5);
            Shot($"fourth_{kind}");
        }

        GD.Print($"fourth: {world.DebugSummary()}");
    }
}
