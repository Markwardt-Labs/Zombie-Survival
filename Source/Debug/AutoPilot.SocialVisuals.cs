namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Sets up and shoots every sign of people and days the world shows for the mechanics of the audit: survivor request bubbles and recruit armbands, specialist work props, hiding places with someone inside, hostile camps held and freed, the stall chalkboard and dressing by standing, stock and market pressure, the faction pennants and standing stars on the base, the live fence and an outage, the beacon column and victory flags, and the marks the days leave on building fronts. `--part=crew,hide,camps,days,stall,base` picks parts (all by default); prints `SOCIAL FAIL` lines for states that did not appear.</summary>
    private async Task SocialVisuals(GameWorld world)
    {
        CityMap city = world.City;
        string[] parts = arguments.GetValueOrDefault("part", "crew,hide,camps,days,stall,base").Split(',');
        int fails = 0;
        void Check(bool ok, string text)
        {
            if (!ok)
            {
                fails++;
                GD.Print($"SOCIAL FAIL {text}");
            }
        }

        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = !arguments.ContainsKey("dim");
        world.Lighting.Cycle.Set(12f);
        world.DebugMuteStory();
        world.DebugMarkStory(StoryCatalog.All.Select(b => b.Id));
        world.DebugClearZone(0);
        world.DebugHeal();
        BuildingInfo baseBuilding = city.Buildings.Where(b => !b.IsManor && b.Street == 0 && b.Rooms.Count >= 2 && b.HasRoof && b.FrontGate >= 0 && !world.IsPlaceBuilding(b.Id)).OrderByDescending(b => b.Rooms.Count).First();
        world.DebugCampaign(c => c.SetBase(baseBuilding.Id));
        await Wait(0.5);
        if (parts.Contains("hide"))
        {
            await SocialHide(world, Check);
        }

        if (parts.Contains("camps"))
        {
            await SocialCamps(world, Check);
        }

        if (parts.Contains("days"))
        {
            await SocialDays(world, baseBuilding, Check);
        }

        if (parts.Contains("stall"))
        {
            await SocialStall(world, Check);
        }

        if (parts.Contains("base"))
        {
            await SocialBase(world, baseBuilding, Check);
        }

        if (parts.Contains("crew"))
        {
            await SocialCrew(world, baseBuilding, Check);
        }

        GD.Print($"social visuals done, {fails} failures");
    }

    private void Crop(GameWorld world, string name, Vector2 at, float halfWidth, float halfHeight, int zoom)
    {
        Image frame = GetViewport().GetTexture().GetImage();
        float scale = frame.GetWidth() / 640f;
        Vector2 center = (at - world.DebugCameraCenter + new Vector2(320f, 180f)) * scale;
        int width = (int)(halfWidth * 2f * scale);
        int height = (int)(halfHeight * 2f * scale);
        Rect2I rect = new((int)Math.Clamp(center.X - (width / 2f), 0f, frame.GetWidth() - width), (int)Math.Clamp(center.Y - (height / 2f), 0f, frame.GetHeight() - height), width, height);
        Image piece = frame.GetRegion(rect);
        piece.Resize(piece.GetWidth() * zoom, piece.GetHeight() * zoom, Image.Interpolation.Nearest);
        piece.SavePng($"{output}/{name}.png");
        GD.Print($"shot {name}");
    }

    private async Task SocialHide(GameWorld world, Action<bool, string> check)
    {
        CityMap city = world.City;
        foreach (ZoneInfo room in city.Zones.Where(z => z.IsRoom))
        {
            List<PlacedProp> shelters = [.. room.Props.Where(p => p.Def.Shelter && room.Containers.All(c => c.PropIndex != p.Index))];
            if (shelters.Count == 0)
            {
                continue;
            }

            PlacedProp prop = shelters.First();
            world.DebugHeal();
            world.DebugTeleport(room.Id, prop.UsePoint);
            await Wait(0.8);
            ZoneView view = world.DebugLocalView;
            check(view.HideTellCount == 0, $"hide: a tell shows on an empty {prop.Def.Id}");
            Shot($"social_hide_{prop.Def.Id}_empty");
            world.Local.SetHidden(true);
            await Wait(0.8);
            check(view.HideTellCount == 1, $"hide: no tell on an occupied {prop.Def.Id} (count {view.HideTellCount})");
            Shot($"social_hide_{prop.Def.Id}_occupied");
            Crop(world, $"social_hide_{prop.Def.Id}_zoom", new Vector2(prop.X, prop.FootY - 20f), 50f, 40f, 3);
            world.Local.SetHidden(false);
            await Wait(0.6);
            check(view.HideTellCount == 0, $"hide: the tell stays after leaving the {prop.Def.Id}");
            if (shelters.Count > 1 && prop.Def.Id != shelters[^1].Def.Id)
            {
                continue;
            }

            break;
        }

        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            StreetProp? prop = street.StreetProps.FirstOrDefault(p => Shelters.IsStreet(p.Id));
            if (prop == null)
            {
                continue;
            }

            world.DebugClearZone(street.Id);
            world.DebugTeleport(street.Id, new Vector2(prop.Position.X, prop.Position.Y + 8f));
            await Wait(1.0);
            world.Local.SetHidden(true);
            await Wait(0.8);
            check(world.DebugLocalView.HideTellCount == 1, $"hide: no tell on an occupied {prop.Id} (count {world.DebugLocalView.HideTellCount})");
            Shot($"social_hide_street_{prop.Id}");
            Crop(world, $"social_hide_street_{prop.Id}_zoom", prop.Position + new Vector2(0f, -22f), 60f, 45f, 3);
            world.Local.SetHidden(false);
            await Wait(0.6);
            break;
        }
    }

    private async Task SocialCamps(GameWorld world, Action<bool, string> check)
    {
        CityMap city = world.City;
        world.DebugDressAllCamps();
        IGrouping<int, HostileSpawn>? street = world.HostileCamps.Camps.GroupBy(c => c.Street).OrderByDescending(g => g.Count()).FirstOrDefault();
        if (street == null)
        {
            GD.Print("social camps: none planned");
            return;
        }

        HostileSpawn first = street.First();
        float x = street.Average(c => c.Position.X);
        world.DebugClearZone(first.Street);
        world.DebugHeal();
        world.DebugTeleport(first.Street, new Vector2(x, CityMap.LaneY));
        await Wait(1.6);
        check(world.DebugLocalView.CampNodeCount >= 3, $"camps: only {world.DebugLocalView.CampNodeCount} camp nodes while held");
        Shot("social_camp_held");
        world.Lighting.Cycle.Set(22f);
        await Wait(1.0);
        Shot("social_camp_held_night");
        world.Lighting.Cycle.Set(12f);
        world.DebugFreeCamp(first.District);
        await Wait(2.4);
        check(world.DebugLocalView.CampNodeCount is >= 1 and <= 2, $"camps: {world.DebugLocalView.CampNodeCount} camp nodes after freeing");
        Shot("social_camp_freed");
        _ = city;
    }

    private async Task SocialDays(GameWorld world, BuildingInfo baseBuilding, Action<bool, string> check)
    {
        CityMap city = world.City;
        List<BuildingInfo> fronts = [.. city.Buildings.Where(b => b.Street == 0 && !b.IsManor && b.Id != baseBuilding.Id && !world.IsPlaceBuilding(b.Id)).OrderBy(b => b.CenterX)];
        BuildingInfo tally = fronts.First(b => SocialVisualRules.TallyGroups(world.Seed, b.Id, 40) > 0);
        BuildingInfo poster = fronts.First(b => SocialVisualRules.PosterOf(world.Seed, b.Id, 40).Posted && b.Id != tally.Id);
        world.DebugClearZone(0);
        foreach ((int nights, string label) in new[] { (0, "day1"), (6, "day7"), (22, "day23"), (48, "day49") })
        {
            world.DebugNights(nights);
            world.DebugHeal();
            foreach ((BuildingInfo b, string name) in new[] { (tally, "tally"), (poster, "poster") })
            {
                world.DebugTeleport(0, new Vector2(b.DoorX, 252f));
                await Wait(1.3);
                world.RefreshSocialNow();
                await Wait(0.3);
                int marks = world.DebugLocalView.DayMarksOf(b.Id);
                GD.Print($"days {label} {name} {b.Name}: marks={marks} marked fronts={world.DebugLocalView.DayMarkedCount}");
                if (nights == 0)
                {
                    check(marks == 0, $"days: day 1 front has {marks} marks");
                }

                Shot($"social_days_{label}_{name}");
            }

            if (nights == 48)
            {
                check(world.DebugLocalView.DayMarkedCount > 0, "days: no front is marked on day 49");
            }
        }

        world.DebugNights(0);
        world.RefreshSocialNow();
    }

    private async Task SocialStall(GameWorld world, Action<bool, string> check)
    {
        world.DebugClearZone(0);
        world.DebugHeal();
        world.DebugTeleport(0, new Vector2(1800f, 262f));
        world.DebugTrader(0, 1860f);
        await Wait(1.2);
        (int Zone, Vector2 Position)? spot = world.DebugTraderSpot;
        if (spot == null || world.DebugTraderActor == null)
        {
            check(false, "stall: no trader appeared");
            return;
        }

        TraderActor stall = world.DebugTraderActor;
        Vector2 at = spot.Value.Position;
        world.DebugTeleport(0, new Vector2(at.X - 70f, at.Y + 8f));
        await Wait(0.6);
        int day = 1;
        StallTrend wanted = StallTrend.Up;
        for (int i = 0; i < 3; i++)
        {
            for (int d = 1; d < 80; d++)
            {
                if (SocialVisualRules.TrendOf(world.Seed, d, stall.Visit.Offers) == wanted)
                {
                    day = d;
                    break;
                }
            }

            world.DebugNights(day - 1);
            world.DebugSocialRanks(i == 0 ? 0 : i == 1 ? 2 : 4, 0, 0, (StandingTier)(i * 2));
            world.MarketNow.Note(stall.Visit.Offers[0].Give.Item, i == 1 ? 3 : 0, 0, day);
            world.MarketNow.Note(stall.Visit.Offers[0].Ask[0].Item, 0, i == 2 ? 3 : 0, day);
            stall.Redress();
            await Wait(0.5);
            check(stall.Trend == wanted || SocialVisualRules.TrendOf(world.Seed, day, stall.Visit.Offers) != wanted, $"stall: trend {stall.Trend} for {wanted}");
            check(stall.Tier == SocialVisualRules.StallTier((StandingTier)(i * 2)), $"stall: tier {stall.Tier} for step {i}");
            GD.Print($"stall step {i}: day {day} trend={stall.Trend} tier={stall.Tier} crates={stall.Crates} pressure={stall.Pressure} pennants={stall.Pennants} special={stall.ShowsSpecial}");
            Shot($"social_stall_{i}");
            Crop(world, $"social_stall_{i}_zoom", at + new Vector2(0f, -36f), 90f, 60f, 3);
            wanted = wanted == StallTrend.Up ? StallTrend.Down : StallTrend.Level;
        }

        world.DebugNights(0);
    }

    private async Task SocialBase(GameWorld world, BuildingInfo baseBuilding, Action<bool, string> check)
    {
        world.DebugClearZone(baseBuilding.Street);
        world.DebugHeal();
        world.DebugCampaign(c =>
        {
            c.AddProject(BaseProjects.ElectricFence);
            c.AddProject(BaseProjects.BeaconTower);
        });
        world.DebugNights(3);
        world.DebugSocialRanks(0, 0, 0, StandingTier.Stranger);
        world.DebugTeleport(baseBuilding.Street, new Vector2(baseBuilding.DoorX, 262f));
        await Wait(1.6);
        Shot("social_base_stranger");
        world.DebugSocialRanks(3, 2, 4, StandingTier.Trusted);
        await Wait(1.6);
        check(world.DebugLocalView.StandingNodeCount >= 3, $"base: {world.DebugLocalView.StandingNodeCount} standing nodes at rank 3, 2, 4");
        check(world.DebugLocalView.FenceSparkCount > 0, "base: no fence sparks with an electric fence");
        Shot("social_base_ranked");
        Crop(world, "social_base_ranked_zoom", new Vector2(baseBuilding.DoorX, CityMap.BaseY - 20f), 110f, 70f, 3);
        world.Lighting.Cycle.Set(22f);
        await Wait(1.0);
        Shot("social_base_fence_night");
        Crop(world, "social_base_fence_night_zoom", new Vector2(baseBuilding.DoorX, CityMap.BaseY + 10f), 130f, 60f, 3);
        world.DebugEvent(WorldEventKind.PowerOutage);
        await Wait(1.6);
        Shot("social_base_fence_outage");
        Crop(world, "social_base_fence_outage_zoom", new Vector2(baseBuilding.DoorX, CityMap.BaseY + 10f), 130f, 60f, 3);
        world.DebugEvent(WorldEventKind.None);
        world.DebugBeaconPhase(BeaconPhase.Raid);
        await Wait(1.6);
        Shot("social_base_beacon_raid");
        world.DebugBeaconPhase(BeaconPhase.Won);
        world.Lighting.Cycle.Set(12f);
        await Wait(1.6);
        Shot("social_base_victory_day");
        world.Lighting.Cycle.Set(22f);
        await Wait(1.2);
        Shot("social_base_victory_night");
        world.DebugBeaconPhase(BeaconPhase.Idle);
        world.Lighting.Cycle.Set(12f);
        await Wait(1.2);
        check(world.DebugLocalView.StandingNodeCount >= 3, "base: the pennants went when the beacon reset");
    }

    private async Task SocialCrew(GameWorld world, BuildingInfo baseBuilding, Action<bool, string> check)
    {
        CityMap city = world.City;
        world.DebugSocialRanks(0, 0, 0, StandingTier.Stranger);
        int joined = world.DebugRecruit(6) + world.DebugRecruitSpecialists();
        world.DebugCrewRoles(SurvivorRole.Guard, SurvivorRole.Crafter, SurvivorRole.Medic, SurvivorRole.Farmer, SurvivorRole.Engineer, SurvivorRole.Idle);
        GD.Print($"crew recruited {joined}");
        bool anyBand = false;
        bool anyBubble = false;
        RequestKind[] kinds = [RequestKind.Fetch, RequestKind.Clear, RequestKind.Scout, RequestKind.Defend];
        foreach (int roomId in baseBuilding.Rooms.OrderBy(r => r))
        {
            ZoneInfo room = city.Zones[roomId];
            world.DebugHeal();
            world.DebugTeleport(roomId, room.Floor.GetCenter());
            await Wait(1.6);
            List<CrewActor> here = [.. world.DebugCrew.Where(c => c.Zone == roomId)];
            GD.Print($"crew room {roomId}: {here.Count} figures, bubbles={here.Count(c => c.BubbleShown)}, bands={here.Count(c => c.HasBand)}, tools={here.Count(c => c.HasTool)}");
            if (here.Count == 0)
            {
                continue;
            }

            for (int i = 0; i < here.Count; i++)
            {
                world.DebugRequestFor(here[i].MemberId, kinds[i % kinds.Length], i % 2 == 0 ? "beans" : "bandage");
            }

            await Wait(1.2);
            anyBubble |= here.Any(c => c.BubbleShown);
            anyBand |= here.Any(c => c.HasBand);
            GD.Print($"crew room {roomId} after requests: bubbles={here.Count(c => c.BubbleShown)} glyphs={string.Join(',', here.Select(c => c.BubbleGlyph))}");
            foreach (CrewActor crew in here)
            {
                check(crew.HasBand || crew.HasTool, $"crew: figure {crew.MemberId} has no band or tool");
            }

            Shot($"social_crew_room{roomId}");
            foreach (CrewActor crew in here.Take(3))
            {
                world.DebugTeleport(roomId, crew.Position + new Vector2(60f, 4f));
                await Wait(0.6);
                Crop(world, $"social_crew_{crew.MemberId}", crew.Position + new Vector2(0f, -22f), 55f, 45f, 4);
            }
        }

        check(anyBand, "crew: no recruit wears a band");
        check(anyBubble, "crew: no request bubble showed");
    }
}
