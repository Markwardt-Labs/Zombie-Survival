namespace Markwardt.ZombieSurvival;

public sealed partial class AutoPilot
{
    // `--auto=newsystems --part=raids|...`: the mechanics added late, set up with their state and shot at full size. Prints NEWSYSTEMS FAIL lines.
    private async Task NewSystems(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(19.2f);
        world.DebugMuteStory();
        BuildingInfo manor = city.Buildings[city.Manor.BuildingId];
        world.DebugCampaign(c => c.SetBase(manor.Id));
        world.Manor.Deposit("beans", 40);
        world.Manor.Deposit("planks", 30);
        world.DebugCampaign(c =>
        {
            foreach (string id in new[] { BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.WatchPost, BaseProjects.Workbench })
            {
                c.AddProject(id);
            }
        });
        await Wait(1.2);
        int failures = 0;
        if (part is "all" or "raids")
        {
            failures += await NewSystemsRaids(world, city, manor);
        }

        if (part is "all" or "leader")
        {
            failures += await NewSystemsLeader(world, city, manor);
        }

        GD.Print(failures == 0 ? "newsystems: ok" : $"newsystems: {failures} FAIL");
    }

    private static int NewSystemCheck(string what, bool ok)
    {
        if (!ok)
        {
            GD.Print($"NEWSYSTEMS FAIL {what}");
        }

        return ok ? 0 : 1;
    }

    // The warning of every raid type far down the street, the wear of the escalation tiers on the base front and the two ends of a raid.
    private async Task<int> NewSystemsRaids(GameWorld world, CityMap city, BuildingInfo manor)
    {
        int failures = 0;
        string only = arguments.GetValueOrDefault("only", string.Empty);
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY - 10f));
        await Wait(0.8);
        foreach (RaidType type in Enum.GetValues<RaidType>())
        {
            if (only.Length > 0 && !only.Split(',').Contains(type.ToString()))
            {
                continue;
            }

            world.DebugStatus(s => s with { Raid = type, RaidOn = true, Stage = RaidStage.Warning, Tier = 0 });
            await Wait(type == RaidType.RunnerSwarm ? 5.5 : 9.0);
            ZoneView view = world.DebugLocalView;
            failures += NewSystemCheck($"{type}: raiders on the horizon", view.RaidFigures is { Strength: > 0.5f, Wanted: true });
            failures += NewSystemCheck($"{type}: torchbearers in the lane", view.VanguardCount >= 3);
            Shot($"raid_warn_{type}");
            if (type == RaidType.Standard)
            {
                await Wait(14.0);
                Shot("raid_warn_Standard_late");
            }
        }

        world.DebugStatus(s => s with { Raid = RaidType.Standard, RaidOn = false, Stage = RaidStage.Quiet });
        await Wait(3.5);
        failures += NewSystemCheck("quiet: no torchbearers", world.DebugLocalView.VanguardCount == 0);
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX, CityMap.LaneY - 10f));
        world.Lighting.Cycle.Set(11f);
        foreach (int tier in new[] { 0, 1, 2, 3, 4, 5 })
        {
            world.DebugStatus(s => s with { Tier = tier });
            await Wait(1.4);
            failures += NewSystemCheck($"tier {tier}: front pieces {world.DebugLocalView.RaidFrontCount}", world.DebugLocalView.RaidFrontCount == (tier == 0 ? 0 : (tier >= 4 ? 2 : 1) + RaidLook.SootSmears(tier)));
            Shot($"raid_tier_{tier}");
        }

        world.DebugStatus(s => s with { Tier = 2, Stage = RaidStage.Held });
        await Wait(1.6);
        failures += NewSystemCheck("held: a flag flies", world.DebugLocalView.RaidFrontCount >= 2);
        Shot("raid_held");
        world.DebugStatus(s => s with { Tier = 2, Stage = RaidStage.Overrun });
        await Wait(2.0);
        failures += NewSystemCheck("overrun: smoke and scorch", world.DebugLocalView.RaidFrontCount >= 4);
        Shot("raid_overrun");
        ZoneInfo room = city.Zones.FirstOrDefault(z => z.IsRoom && z.BuildingId == manor.Id && world.BaseSpotsIn(z.Id).Any(s => s.Prop == BaseProp.Stash)) ?? city.Zones[manor.Street];
        BaseSpot? stash = world.BaseSpots.Where(s => s.Prop == BaseProp.Stash).Cast<BaseSpot?>().FirstOrDefault();
        if (stash is { } spot)
        {
            world.DebugTeleport(spot.Zone, spot.Foot + new Vector2(-44f, 34f));
            await Wait(1.6);
            Shot("raid_overrun_stash");
            world.DebugStatus(s => s with { Stage = RaidStage.Quiet });
            await Wait(1.6);
            Shot("raid_stash_quiet");
        }
        else
        {
            failures += NewSystemCheck($"no stash in {room.Id}", false);
        }

        world.DebugStatus(s => s with { Tier = 0, Stage = RaidStage.Quiet });
        return failures;
    }

    // The leader of a horde wears a red rag at the neck among ordinary zombies.
    private async Task<int> NewSystemsLeader(GameWorld world, CityMap city, BuildingInfo manor)
    {
        int failures = 0;
        world.Lighting.Cycle.Set(11f);
        world.DebugTeleport(city.Manor.StreetZone, new Vector2(city.Manor.StreetGateX - 300f, CityMap.LaneY));
        await Wait(0.8);
        world.DebugRemoveZombies(city.Manor.StreetZone);
        for (int i = 0; i < 4; i++)
        {
            world.DebugSpawnAt(world.Local.Zone, world.Local.Position + new Vector2(80f + (i * 34f), -22f + (i % 2 * 16f)), 1, false);
        }

        await Wait(0.4);
        List<ZombieActor> row = [.. world.DebugZombiesNear(world.Local.Position, 320f).OrderBy(z => z.Position.X)];
        failures += NewSystemCheck("leader: zombies spawned", row.Count >= 3);
        if (row.Count >= 3)
        {
            row[1].HordeLeader = true;
            await Wait(0.6);
            failures += NewSystemCheck("leader: tell shown", row[1].ShownTells.HasFlag(FigureTell.Leader) && !row[0].ShownTells.HasFlag(FigureTell.Leader));
            Shot("horde_leader");
        }

        world.DebugRemoveZombies(city.Manor.StreetZone);
        return failures;
    }
}
