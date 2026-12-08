namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots the small pops of the economy and base (goods rising from the stash, a plate at a meal, a station that works, a glint of experience, a spark of a saved material, a beam on the horizon), the day looks of the base, the wardens on the street, the horizon smoke, the alert stages of the dead, the trader's arrow and heart and the enemy worn thin by freed camps. Prints `CUES FAIL` lines for what does not show.</summary>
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

        // Goods rising from the stash, a plate at the meal, a station at work.
        (int Zone, Vector2 Foot)? stash = world.BaseSpots.Where(s => s.Prop == BaseProp.Stash).Select(s => ((int Zone, Vector2 Foot)?)(s.Zone, s.Foot)).FirstOrDefault();
        if (stash is { } at)
        {
            world.DebugTeleport(at.Zone, at.Foot + new Vector2(0f, 46f));
            await Wait(0.8);
            world.EndTalk(null);
            world.DebugDeposit("beans");
            world.DebugDeposit("honey");
            world.DebugMeal("beans", "cannedsoup");
            await Wait(0.45);
            failures += CueCheck("deposit pops", world.DebugPops() >= 2);
            Shot("cues_deposit");
        }
        else
        {
            GD.Print("CUES FAIL no stash placed");
            failures++;
        }

        (int Zone, Vector2 Foot)? bench = world.DebugProjectSpot(BaseProjects.Workbench);
        if (bench is { } where)
        {
            world.DebugTeleport(where.Zone, where.Foot + new Vector2(0f, 46f));
            await Wait(0.8);
            world.EndTalk(null);
            world.ShowStation(BaseProjects.Workbench);
            await Wait(0.25);
            Shot("cues_station");
            world.ShowPop(CueKind.Glint);
            await Wait(0.5);
            world.ShowPop(CueKind.Saved);
            await Wait(0.2);
            Shot("cues_glint");
        }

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
        world.ShowPop(CueKind.Beam);
        await Wait(0.8);
        Shot("cues_beam");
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
