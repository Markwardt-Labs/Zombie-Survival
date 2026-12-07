namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the new game dialog with the difficulty buttons before the game starts.</summary>
    private async Task ProgressMenu()
    {
        boot.ShowMenu(null);
        await Wait(0.6);
        MainMenu menu = boot.GetChildren().OfType<MainMenu>().First();
        menu.DebugOpenStart(DifficultyLevel.Hard);
        await Wait(0.6);
        Shot("progress_newgame");
        GD.Print($"difficulty rules: {string.Join(" | ", DifficultyRules.All.Select(d => $"{d.Name} health {d.ZombieHealth} loot {d.LootAmount}"))}");
    }

    /// <summary>Fills the counters, then shows the achievement toast, the survey with its view all button and the goals, stats, awards and hints tabs of the journal.</summary>
    private async Task ProgressTour(GameWorld world)
    {
        world.DebugFillProgress();
        await Wait(2.6);
        Shot("progress_toast");
        GD.Print($"difficulty={world.Difficulty.Name} achievements={world.Achievements.Count} objectives done={world.Campaign.Done.Count} of {Objectives.All.Count} openTier={Objectives.OpenTier(world.Campaign.Done)}");
        await Wait(5.5);
        await Tap(GameInput.Survey);
        Shot("progress_survey");
        await Tap(GameInput.Survey);
        GD.Print($"hint offered={world.DebugHints(2)}");
        await Wait(0.4);
        Shot("progress_hint_notice");
        world.Hud.OpenJournalTab(2);
        await Wait(0.5);
        Shot("progress_goals");
        world.Hud.OpenJournalTab(3);
        await Wait(0.5);
        Shot("progress_stats");
        world.Hud.OpenJournalTab(4);
        await Wait(0.5);
        Shot("progress_awards");
        world.Hud.OpenJournalTab(5);
        await Wait(0.5);
        Shot("progress_hints");
        world.Hud.ToggleJournal();
        GD.Print($"stats panel tabs ok, hints shown={world.Progress.HintsShown.Count}");
    }

    /// <summary>Shows a base growing from a banner to a fortified frontage with a beacon, outposts manned, unmanned and lost, and a station with its lantern.</summary>
    private async Task BaseVisuals(GameWorld world)
    {
        CityMap city = world.City;
        List<BuildingInfo> row = city.Buildings.Where(b => b.Street == city.StartZone && !b.IsManor && b.FrontGate >= 0).OrderBy(b => b.CenterX).ToList();
        GD.Print($"buildings on the street: {row.Count}");
        BuildingInfo home = row[2];
        BuildingInfo second = row[3];
        BuildingInfo third = row[4];
        BuildingInfo fourth = row[5];
        world.Lighting.Cycle.Set(12f);
        world.DebugCampaign(c => c.SetBase(home.Id));
        world.DebugTeleport(city.StartZone, new Vector2(home.DoorX, CityMap.LaneY));
        await Wait(1.0);
        Shot("basevisuals_plain");
        world.DebugCampaign(c =>
        {
            foreach (string project in new[] { BaseProjects.Windows, BaseProjects.Palisade, BaseProjects.Garden })
            {
                c.AddProject(project);
            }
        });
        await Wait(0.8);
        Shot("basevisuals_defenses");
        world.DebugCampaign(c =>
        {
            foreach (string project in new[] { BaseProjects.Generator, BaseProjects.Turret, BaseProjects.RadioRoom, BaseProjects.WatchPost, BaseProjects.ElectricFence, BaseProjects.Infirmary })
            {
                c.AddProject(project);
            }
        });
        await Wait(0.8);
        Shot("basevisuals_built");
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.BeaconTower);
            c.AddProject(BaseProjects.SirenArray);
        });
        world.Lighting.Cycle.Set(21.5f);
        await Wait(1.5);
        Shot("basevisuals_night");
        world.Lighting.Cycle.Set(12f);
        await Wait(6.0);
        world.DebugCampaign(c =>
        {
            c.AddOutpost(second.Id);
            c.AddOutpost(third.Id);
            c.AddOutpost(fourth.Id);
            c.LoseOutpost(fourth.Id);
            c.IsManned = id => id != third.Id;
        });
        world.DebugTeleport(city.StartZone, new Vector2((second.DoorX + third.DoorX) / 2f, CityMap.LaneY));
        await Wait(1.0);
        Shot("basevisuals_outposts_a");
        world.DebugTeleport(city.StartZone, new Vector2((third.DoorX + fourth.DoorX) / 2f, CityMap.LaneY));
        await Wait(0.8);
        Shot("basevisuals_outposts_b");
        RouteNode station = city.Nodes[0];
        world.DebugCampaign(c =>
        {
            c.AddOutpost(station.Id);
            c.AddOutpost(city.Nodes[1].Id);
            c.LoseOutpost(city.Nodes[1].Id);
        });
        world.DebugTeleport(station.Zone, new Vector2(station.X, city.Zones[station.Zone].Floor.GetCenter().Y));
        await Wait(1.2);
        Shot("basevisuals_station");
        world.DebugTeleport(city.Nodes[1].Zone, new Vector2(city.Nodes[1].X, city.Zones[city.Nodes[1].Zone].Floor.GetCenter().Y));
        await Wait(1.0);
        Shot("basevisuals_station_lost");
        world.DebugCampaign(c => c.RemoveOutpost(station.Id));
        GD.Print("base visuals done");
    }
}
