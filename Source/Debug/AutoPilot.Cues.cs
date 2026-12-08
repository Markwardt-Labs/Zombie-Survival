namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots the day looks of the base, the wardens on the street, the horizon smoke, the alert stages of the dead, the trader stall and the enemy worn thin by freed camps. Prints `CUES FAIL` lines for what does not show.</summary>
    private async Task Cues(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        BuildingInfo building = city.Buildings[city.Manor.BuildingId];
        world.DebugCampaign(c => c.SetBase(building.Id));
        await Wait(0.4);
        world.DebugCampaign(c =>
        {
            foreach (string id in new[] { BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.Workbench, BaseProjects.ToolWall, BaseProjects.WatchPost, BaseProjects.ArmorRack, BaseProjects.Forge, BaseProjects.Armory })
            {
                c.AddProject(id);
            }
        });
        await Wait(1.0);
        int failures = 0;

        // Day looks: laundry on a quiet day, wardens on an inspection day.
        world.DebugStatus(s => s with { Day = BaseDayKind.Quiet });
        await Wait(1.0);
        failures += CueCheck("quiet look", world.BaseDay == BaseDayLook.Quiet);
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX + 40f, CityMap.LaneY));
        world.DebugStatus(s => s with { Day = BaseDayKind.Ordinary, Wardens = 4 });
        await Wait(1.5);
        failures += CueCheck("wardens walk", world.WardenFigures == 2);
        GD.Print($"CUES wardens {world.DebugWardens()} player={world.Local.Position} door={building.DoorX} wall={building.WallWidth} center={building.CenterX}");
        Shot("cues_wardens");
        world.DebugStatus(s => s with { Day = BaseDayKind.Inspection, Wardens = 0 });
        await Wait(1.5);
        failures += CueCheck("wardens at gate", world.WardenFigures == 2);
        Shot("cues_inspection");
        world.DebugStatus(s => s with { Day = BaseDayKind.Ordinary, Wardens = 0, Smoke = true });
        await Wait(4.5);
        failures += CueCheck("smoke on", world.DebugSmoke() is { Strength: > 0.5f });
        Shot("cues_smoke");
        world.DebugStatus(s => s with { Smoke = false });

        // The alert of the dead: calm, wary, searching and giving up in a row.
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX - 700f, CityMap.LaneY));
        await Wait(0.6);
        List<ZombieActor> row = [];
        for (int i = 0; i < 4; i++)
        {
            world.DebugSpawnAt(world.Local.Zone, world.Local.Position + new Vector2(70f + (i * 36f), -18f + (i % 2 * 14f)), 1, false);
        }

        await Wait(0.3);
        row.AddRange(world.DebugZombiesNear(world.Local.Position, 320f).OrderBy(z => z.Position.X).Take(4));
        for (int i = 0; i < row.Count; i++)
        {
            row[i].DebugAlert(i);
        }

        await Wait(1.0);
        Shot("cues_alert");
        failures += CueCheck("alert stages", row.Count == 4 && row.Select(z => z.AlertStage).Distinct().Count() == 4);
        foreach (ZombieActor z in row)
        {
            world.DebugRemoveZombie(z);
        }

        // The enemy thin after freed camps, and the trader.
        world.DebugStatus(s => s with { FreedCamps = 0 });
        List<HostileActor> fresh = world.DebugSpawnHostileRow(110f, 30f);
        await Wait(0.8);
        Shot("cues_hostiles_fresh");
        world.DebugClearHostiles();
        world.DebugStatus(s => s with { FreedCamps = 3 });
        world.DebugSpawnHostileRow(110f, 30f);
        await Wait(0.8);
        Shot("cues_hostiles_worn");
        world.DebugClearHostiles();
        GD.Print($"CUES hostiles {fresh.Count}");
        world.DebugStatus(s => s with { Traders = 3 });
        world.DebugTrader(world.Local.Zone, world.Local.Position.X + 120f);
        await Wait(1.6);
        Shot("cues_trader");
        GD.Print(failures == 0 ? "cues: ok" : $"cues: {failures} FAIL");
    }

    private static int CueCheck(string what, bool ok)
    {
        if (!ok)
        {
            GD.Print($"CUES FAIL {what}");
        }

        return ok ? 0 : 1;
    }
}
