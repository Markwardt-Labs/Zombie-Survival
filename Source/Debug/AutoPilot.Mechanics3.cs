namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>The round thirteen audit of the last readouts. `--part=base` takes the manor base and shoots the slate with its tally at the start and after days, kills and notes, the pin board with 0, 5 and 12 notes, and the workbench at its three looks as the forge and foundry are built (`m3_*.png`, with `MECHANICS3 FAIL` lines for a readout that did not find a wall). `--part=hint` shows the survivor jotting a new hint. `--part=tabs` opens every tab and journal page of the game menu with progress, notes and a base filled in, at 100, 125 and 150 percent and once with larger text (`m3_tab_*.png`, with `m3 ...` panel checks).</summary>
    private async Task Mechanics3(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "all");
        if (part is "all" or "base")
        {
            await Mechanics3Base(world);
        }

        if (part is "all" or "hint")
        {
            await Mechanics3Hint(world);
        }

        if (part is "all" or "tabs")
        {
            await Mechanics3Tabs(world);
        }

        GD.Print("mechanics3 done");
    }

    private async Task Mechanics3Base(GameWorld world)
    {
        CityMap city = world.City;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugCampaign(c => c.SetBase(city.Manor.BuildingId));
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.Workbench);
            c.AddProject(BaseProjects.Kitchen);
        });
        await Wait(1.2);
        BaseSpot? slate = world.BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.TallyWall);
        BaseSpot? board = world.BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.PinBoard);
        BaseSpot? bench = world.BaseSpots.FirstOrDefault(s => s.Prop == BaseProp.Workbench);
        if (slate == null || board == null || bench == null)
        {
            GD.Print($"MECHANICS3 FAIL: readouts missing slate={slate != null} board={board != null} bench={bench != null}");
            return;
        }

        GD.Print($"MECHANICS3 slate in zone {slate.Zone} at {slate.Foot}, board in zone {board.Zone} at {board.Foot}, bench in zone {bench.Zone} at {bench.Foot}");
        Cursor(world, slate);
        await Wait(0.8);
        Shot("m3_tally_0");
        world.Progress.Nights = 17;
        world.Campaign.Kills = 230;
        await Wait(2.6);
        Cursor(world, slate);
        await Wait(0.6);
        Shot("m3_tally_17_230");
        world.Progress.Nights = 70;
        world.Campaign.Kills = 900;
        await Wait(2.6);
        Shot("m3_tally_full");
        Cursor(world, board);
        await Wait(0.6);
        Shot("m3_pins_0");
        for (int note = 0; note < 12; note++)
        {
            world.Journal.Add(note);
            if (note == 4)
            {
                await Wait(2.6);
                Shot("m3_pins_5");
            }
        }

        await Wait(2.6);
        Shot("m3_pins_12");
        Cursor(world, bench);
        await Wait(0.6);
        GD.Print($"MECHANICS3 bench look {world.BaseStageOf(bench)}");
        Shot("m3_bench_0");
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.FuelStore);
            c.AddProject(BaseProjects.Forge);
        });
        await Wait(1.2);
        bench = world.BaseSpots.First(s => s.Prop == BaseProp.Workbench);
        Cursor(world, bench);
        await Wait(0.6);
        GD.Print($"MECHANICS3 bench look {world.BaseStageOf(bench)} at {bench.Foot} zone {bench.Zone}");
        Shot("m3_bench_1");
        world.DebugCampaign(c => c.AddProject(BaseProjects.Foundry));
        await Wait(1.2);
        bench = world.BaseSpots.First(s => s.Prop == BaseProp.Workbench);
        Cursor(world, bench);
        await Wait(0.6);
        GD.Print($"MECHANICS3 bench look {world.BaseStageOf(bench)} at {bench.Foot} zone {bench.Zone}");
        Shot("m3_bench_2");
    }

    private async Task Mechanics3Hint(GameWorld world)
    {
        world.Lighting.Cycle.Set(12f);
        world.DebugTeleport(world.City.StartZone, new Vector2(world.City.Zones[world.City.StartZone].Width / 2f, CityMap.LaneY));
        await Wait(0.6);
        world.Local.StartWork(CrewTool.Paper, FieldUseLook.HeldSeconds, false);
        await Wait(0.35);
        Shot("m3_hint_jot");
    }

    private void Cursor(GameWorld world, BaseSpot spot)
    {
        world.DebugTeleport(spot.Zone, new Vector2(spot.Foot.X, Math.Min(spot.Foot.Y + 50f, world.City.Zones[spot.Zone].Floor.End.Y - 14f)));
        world.EndTalk(null);
    }

    private async Task Mechanics3Tabs(GameWorld world)
    {
        GameSettings settings = GameSettings.Current;
        int saved = settings.UiScalePercent;
        bool large = settings.LargeText;
        try
        {
            world.Lighting.DebugFreezeClock = true;
            world.Lighting.Cycle.Set(12f);
            world.DebugMuteStory();
            world.DebugFillProgress();
            world.DebugFillJournal();
            world.DebugCampaign(c =>
            {
                c.SetBase(world.City.Manor.BuildingId);
                foreach (string project in new[] { BaseProjects.Workbench, BaseProjects.Kitchen, BaseProjects.Garden, BaseProjects.Infirmary, BaseProjects.RadioRoom })
                {
                    c.AddProject(project);
                }
            });
            await Wait(1.0);
            string size = $"{GetViewport().GetVisibleRect().Size.X:0}";
            foreach (bool bigText in new[] { false, true })
            {
                settings.LargeText = bigText;
                UiKit.ApplyTextSize();
                foreach (int percent in bigText ? new[] { 100 } : new[] { 100, 125, 150 })
                {
                    settings.UiScalePercent = percent;
                    foreach (MenuTab tab in MenuTabs.Order)
                    {
                        world.Hud.OpenMenu(tab);
                        if (tab == MenuTab.Journal)
                        {
                            for (int section = 0; section <= 7; section++)
                            {
                                world.Hud.OpenJournalTab(section);
                                await Wait(0.35);
                                Shot($"m3_tab_{size}_{(bigText ? "large" : percent.ToString(System.Globalization.CultureInfo.InvariantCulture))}_journal{section}");
                                GameMenuCheck(world, $"m3 {percent} large={bigText} journal {section}");
                            }

                            continue;
                        }

                        await Wait(0.45);
                        Shot($"m3_tab_{size}_{(bigText ? "large" : percent.ToString(System.Globalization.CultureInfo.InvariantCulture))}_{tab.ToString().ToLowerInvariant()}");
                        GameMenuCheck(world, $"m3 {percent} large={bigText} {tab}");
                    }
                }
            }
        }
        finally
        {
            settings.UiScalePercent = saved;
            settings.LargeText = large;
            UiKit.ApplyTextSize();
        }
    }
}
