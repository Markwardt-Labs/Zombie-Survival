namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly int[] campaignDays = [1, 10, 25, 50];

    /// <summary>Shows how the campaign changes the city: `--part=days` shoots a street of every district (`--only=District`) on days 1, 10, 25 and 50 as a contact sheet `cp19_DISTRICT.png`, `--part=tended` the same spot as buildings are cleared, held and become the neighbourhood of the base (`cp19_DISTRICT_tended.png`), `--part=memorial` the memorials of a player and the crew by day and night, `--part=perf` the time to build a street with and without the changes. Prints `CAMPAIGN19 FAIL` lines then `campaign19: ok`.</summary>
    private async Task Campaign19(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "days,tended,memorial,perf").Split(',');
        string only = arguments.GetValueOrDefault("only", string.Empty);
        int fails = 0;
        void Check(bool ok, string text)
        {
            if (!ok)
            {
                fails++;
                GD.Print($"CAMPAIGN19 FAIL {text}");
            }
        }

        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.Cycle.Set(12f);
        world.DebugFreezeWeather(true);
        world.DebugMuteStory();
        world.DebugMarkStory(StoryCatalog.All.Select(b => b.Id));
        CityMap city = world.City;
        District[] districts = [.. Enum.GetValues<District>().Where(d => only.Length == 0 || only.Split(',').Contains(d.ToString()))];
        foreach (District district in districts)
        {
            (ZoneInfo Street, float X)? spot = CampaignSpot(world, district);
            if (spot == null)
            {
                GD.Print($"CAMPAIGN19 no street in {district}");
                continue;
            }

            if (parts.Contains("days"))
            {
                await CampaignDays(world, district, spot.Value.Street, spot.Value.X, Check);
            }

            if (parts.Contains("tended"))
            {
                await CampaignTended(world, district, spot.Value.Street, spot.Value.X, Check);
            }
        }

        if (parts.Contains("memorial"))
        {
            await CampaignMemorials(world, Check);
        }

        if (parts.Contains("perf"))
        {
            await CampaignPerf(world);
        }

        GD.Print(fails == 0 ? "campaign19: ok" : $"campaign19: {fails} FAIL");
    }

    // The street of a district and the x on it with the most fronts that have something to show, infested ones first.
    private static (ZoneInfo Street, float X)? CampaignSpot(GameWorld world, District district)
    {
        CityMap city = world.City;
        (ZoneInfo Street, float X)? best = null;
        int score = -1;
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == district))
        {
            List<BuildingInfo> fronts = [.. city.Buildings.Where(b => b.Street == street.Id && !b.IsManor && !world.IsPlaceBuilding(b.Id))];
            foreach (BuildingInfo building in fronts)
            {
                float x = Math.Clamp(building.CenterX + 80f, 330f, Math.Max(330f, street.Width - 330f));
                List<BuildingInfo> seen = [.. fronts.Where(b => Math.Abs(b.CenterX - x) < 280f)];
                int points = (seen.Count * 2) + (seen.Any(b => b.Infestation == Infestation.Horde) ? 3 : 0) + (seen.Any(b => b.Infestation == Infestation.Few) ? 3 : 0) + (seen.Any(b => b.Infestation is Infestation.Empty or Infestation.Hidden) ? 2 : 0);
                if (points > score)
                {
                    score = points;
                    best = (street, x);
                }
            }
        }

        return best;
    }

    private async Task<Image> CampaignFrame(GameWorld world, ZoneInfo street, float x, int day, float hour)
    {
        world.DebugNights(day - 1);
        world.Lighting.Cycle.Set(hour);
        world.DebugClearZone(street.Id);
        world.DebugHeal();
        world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 14f));
        await Wait(0.4);
        world.DebugClearZone(street.Id);
        world.RefreshSocialNow();
        await Wait(1.2);
        Image frame = GetViewport().GetTexture().GetImage();
        frame.Resize(640, 360, Image.Interpolation.Nearest);
        return frame;
    }

    private static void CampaignPaste(Image sheet, Image frame, int index)
        => sheet.BlitRect(frame, new Rect2I(0, 0, 640, 360), new Vector2I((index % 2) * 640, (index / 2) * 360));

    private async Task CampaignDays(GameWorld world, District district, ZoneInfo street, float x, Action<bool, string> check)
    {
        Image sheet = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
        List<BuildingInfo> seen = [.. world.City.Buildings.Where(b => b.Street == street.Id && !b.IsManor && Math.Abs(b.CenterX - x) < 320f)];
        GD.Print($"CAMPAIGN19 {district} street {street.Id} x {x:0}: {string.Join(", ", seen.Select(b => $"{b.Type} {b.Infestation} {world.CareOf(b)}"))}");
        for (int i = 0; i < campaignDays.Length; i++)
        {
            CampaignPaste(sheet, await CampaignFrame(world, street, x, campaignDays[i], 12f), i);
            ZoneView view = world.DebugLocalView;
            int pieces = seen.Sum(b => view.CarePiecesOf(b.Id));
            GD.Print($"CAMPAIGN19 {district} day {campaignDays[i]}: care pieces {pieces}");
            check(campaignDays[i] > 1 || pieces == 0, $"{district}: {pieces} pieces on day 1");
            check(campaignDays[i] < 25 || pieces > 0, $"{district}: nothing on the fronts on day {campaignDays[i]}");
        }

        sheet.SavePng($"{output}/cp19_{district}.png");
        GD.Print($"shot cp19_{district}");
    }

    private async Task CampaignTended(GameWorld world, District district, ZoneInfo street, float x, Action<bool, string> check)
    {
        List<BuildingInfo> seen = [.. world.City.Buildings.Where(b => b.Street == street.Id && !b.IsManor && !world.IsPlaceBuilding(b.Id) && Math.Abs(b.CenterX - x) < 320f).OrderBy(b => Math.Abs(b.CenterX - x))];
        if (seen.Count == 0)
        {
            return;
        }

        Image sheet = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
        BuildingInfo first = seen[0];
        BuildingInfo second = seen.Count > 1 ? seen[1] : seen[0];
        foreach (BuildingInfo building in seen.Where(b => b.Infestation != Infestation.Empty))
        {
            world.DebugMarkCleared(building.Id);
        }

        CampaignPaste(sheet, await CampaignFrame(world, street, x, 10, 12f), 0);
        GD.Print($"CAMPAIGN19 {district} cleared: {string.Join(", ", seen.Select(b => world.CareOf(b)))}");
        world.DebugCampaign(c => c.AddOutpost(second.Id));
        CampaignPaste(sheet, await CampaignFrame(world, street, x, 25, 12f), 1);
        check(world.CareOf(second) == FrontCare.Held, $"{district}: the outpost is not held");
        world.DebugCampaign(c =>
        {
            c.SetBase(first.Id);
            foreach (BaseProject project in BaseProjects.All.Take(9))
            {
                c.AddProject(project.Id);
            }
        });
        CampaignPaste(sheet, await CampaignFrame(world, street, x, 50, 12f), 2);
        CampaignPaste(sheet, await CampaignFrame(world, street, x, 50, 22.5f), 3);
        GD.Print($"CAMPAIGN19 {district} grown: {string.Join(", ", seen.Select(b => world.CareOf(b)))}");
        sheet.SavePng($"{output}/cp19_{district}_tended.png");
        GD.Print($"shot cp19_{district}_tended");
        world.DebugCampaign(c =>
        {
            c.RemoveOutpost(second.Id);
            c.SetBase(-1);
        });
    }

    private async Task CampaignMemorials(GameWorld world, Action<bool, string> check)
    {
        (ZoneInfo Street, float X) spot = CampaignSpot(world, District.Suburbs)!.Value;
        ZoneInfo street = spot.Street;
        await CampaignFrame(world, street, spot.X, 12, 12f);
        int before = world.Campaign.Memorials.Count;
        world.DebugTeleport(street.Id, new Vector2(spot.X - 90f, CityMap.FloorTop + 12f));
        await Wait(0.4);
        world.Local.Damage(100000f);
        check(world.Campaign.Memorials.Count == before + 1, "a player's death leaves no memorial");
        world.DebugCampaign(c =>
        {
            c.AddMemorial(new MemorialData { Zone = street.Id, X = spot.X - 80f, Y = CityMap.BaseY, Name = "Imogen Vale", Day = 9 });
            c.AddMemorial(new MemorialData { Zone = street.Id, X = spot.X + 40f, Y = CityMap.BaseY, Name = "Bo", Day = 11 });
        });
        await Wait(2.6);
        world.RespawnLocal();
        await Wait(0.6);
        foreach ((float hour, string label) in new[] { (12f, "day"), (22.5f, "night") })
        {
            Image frame = await CampaignFrame(world, street, spot.X - 40f, 12, hour);
            frame.SavePng($"{output}/cp19_memorial_{label}.png");
            GD.Print($"shot cp19_memorial_{label}");
        }

        check(world.DebugLocalView.MemorialCount >= 3, $"{world.DebugLocalView.MemorialCount} memorials stand");
        // One in the manor yard, where those who die in the house are remembered.
        int yard = world.City.Manor.YardZone;
        Vector2 spotInYard = new(world.City.Manor.YardGateX + 90f, world.City.Manor.FenceY - 70f);
        world.DebugCampaign(c => c.AddMemorial(new MemorialData { Zone = yard, X = spotInYard.X, Y = spotInYard.Y, Name = "Rook", Day = 14 }));
        foreach ((float hour, string label) in new[] { (12f, "day"), (22.5f, "night") })
        {
            world.Lighting.Cycle.Set(hour);
            world.DebugClearZone(yard);
            world.DebugHeal();
            world.DebugTeleport(yard, spotInYard + new Vector2(-45f, 6f));
            await Wait(0.4);
            world.DebugClearZone(yard);
            world.RefreshSocialNow();
            await Wait(1.2);
            Shot($"cp19_memorial_yard_{label}");
        }

        check(world.DebugLocalView.MemorialCount == 1, $"{world.DebugLocalView.MemorialCount} memorials stand in the yard");
        world.Lighting.Cycle.Set(12f);
    }

    // Times building every chunk around a spot of a street with the changes of the campaign left off and on.
    private async Task CampaignPerf(GameWorld world)
    {
        world.DebugNights(49);
        foreach (District district in new[] { District.Suburbs, District.Downtown, District.Industrial })
        {
            if (CampaignSpot(world, district) is not { } spot)
            {
                continue;
            }

            world.DebugClearZone(spot.Street.Id);
            world.DebugTeleport(spot.Street.Id, new Vector2(spot.X, CityMap.LaneY));
            await Wait(1.5);
            ZoneView view = world.DebugLocalView;
            double[] best = [double.MaxValue, double.MaxValue];
            for (int round = 0; round < 12; round++)
            {
                int on = round % 2;
                ZoneView.CampaignLookOff = on == 0;
                // Built in the same frame, before the game's own update would build them.
                view.UnloadChunks();
                System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
                int loaded = -1;
                while (loaded != view.LoadedChunks)
                {
                    loaded = view.LoadedChunks;
                    view.UpdateChunks(spot.X);
                }

                view.RefreshSocial();
                watch.Stop();
                best[on] = Math.Min(best[on], watch.Elapsed.TotalMilliseconds);
                await Wait(0.1);
            }

            ZoneView.CampaignLookOff = false;
            GD.Print($"CAMPAIGN19 PERF {district}: build {view.LoadedChunks} chunks without {best[0]:0.0} ms, with {best[1]:0.0} ms; textures {CampaignArt.CachedTextures}");
        }
    }
}
