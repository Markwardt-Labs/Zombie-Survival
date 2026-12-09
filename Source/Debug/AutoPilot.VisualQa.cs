namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shows the round thirteen atmosphere (`--part=night|moon|wet|wind|breath`, default all): `night` shoots one street at nine night hours as the sheet `vqa_night.png`, `moon` the same hour under a full, half and new moon (`vqa_moon.png`), `wet` a figure and the street props dry and then after a storm (`vqa_wet_dry.png`, `vqa_wet_rain.png`) and dried out again, `wind` trees in a windstorm at two moments (`vqa_wind_a|b.png`) and in calm air, `breath` the player standing in a cold snap as zoomed crops (`vqa_breath.png`). Prints `VISUALQA FAIL` lines.</summary>
    private async Task VisualQa(GameWorld world)
    {
        string[] parts = arguments.GetValueOrDefault("part", "night,moon,wet,wind,breath").Split(',');
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        int fails = 0;
        ZoneInfo street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Suburbs).OrderByDescending(z => LampPlan.Burning(z).Count).First();
        world.DebugClearZone(street.Id);
        float x = street.Width * 0.4f;
        world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 6f));
        await Wait(2.0);
        if (parts.Contains("night"))
        {
            Image sheet = Image.CreateEmpty(1920, 1080, false, Image.Format.Rgba8);
            float[] hours = [19.5f, 20.3f, 21.2f, 22.6f, 0f, 1.5f, 3.2f, 4.6f, 5.2f];
            world.DebugMoonDay = 7;
            for (int i = 0; i < hours.Length; i++)
            {
                world.Lighting.Cycle.Set(hours[i]);
                Blit(sheet, await NightFrame(0.9), i, 3);
                Color a = DayCycle.AmbientAt(hours[i], 1f);
                GD.Print($"VISUALQA hour {hours[i]} ambient ({a.R:0.00},{a.G:0.00},{a.B:0.00}) glow {DayCycle.HorizonGlowAt(hours[i]).A:0.00}");
            }

            sheet.SavePng($"{output}/vqa_night.png");
        }

        if (parts.Contains("moon"))
        {
            Image sheet = Image.CreateEmpty(1920, 360, false, Image.Format.Rgba8);
            int[] days = [7, 28, 21];
            world.Lighting.Cycle.Set(0.5f);
            for (int i = 0; i < days.Length; i++)
            {
                world.DebugMoonDay = days[i];
                Blit(sheet, await NightFrame(1.2), i, 3);
                GD.Print($"VISUALQA moon day {days[i]} phase {GroundSky.MoonPhaseOfDay(days[i])} light {DayCycle.MoonlightOfPhase(GroundSky.MoonPhaseOfDay(days[i])):0.00}");
            }

            sheet.SavePng($"{output}/vqa_moon.png");
            world.DebugMoonDay = 7;
        }

        if (parts.Contains("wet"))
        {
            world.Lighting.Cycle.Set(13f);
            world.ForceEvent(WorldEventKind.Heatwave);
            await Wait(2.0);
            Shot("vqa_wet_dry");
            world.ForceEvent(WorldEventKind.Storm);
            await Wait(8.0);
            Shot("vqa_wet_rain");
            float wet = FindLife(GetTree().Root)?.Wetness ?? -1f;
            GD.Print($"VISUALQA wetness in the storm {wet:0.00}");
            if (wet < 0.5f)
            {
                fails++;
                GD.Print("VISUALQA FAIL the street did not get wet");
            }

            world.ForceEvent(WorldEventKind.Heatwave);
            await Wait(40.0);
            Shot("vqa_wet_dried");
            GD.Print($"VISUALQA wetness after 40 s {FindLife(GetTree().Root)?.Wetness ?? -1f:0.00}");
        }

        if (parts.Contains("wind"))
        {
            ZoneInfo trees = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0).OrderByDescending(z => z.StreetProps.Count(p => WeatherRules.SwaysInWind(p.Id))).First();
            StreetProp tree = trees.StreetProps.First(p => WeatherRules.SwaysInWind(p.Id));
            world.DebugClearZone(trees.Id);
            world.Lighting.Cycle.Set(13f);
            world.ForceEvent(WorldEventKind.Heatwave);
            world.DebugTeleport(trees.Id, new Vector2(tree.Position.X - 60f, CityMap.LaneY + 6f));
            await Wait(3.0);
            Shot("vqa_wind_calm");
            world.ForceEvent(WorldEventKind.Windstorm);
            await Wait(9.0);
            Shot("vqa_wind_a");
            await Wait(0.9);
            Shot("vqa_wind_b");
            GD.Print($"VISUALQA wind {FindLife(GetTree().Root)?.Wind ?? -1f:0.00} around {tree.Id}");
            world.ForceEvent(WorldEventKind.Heatwave);
        }

        if (parts.Contains("breath"))
        {
            world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 6f));
            world.Lighting.Cycle.Set(10f);
            world.ForceEvent(WorldEventKind.ColdSnap);
            await Wait(6.0);
            Image sheet = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
            for (int i = 0; i < 4; i++)
            {
                await Wait(i == 0 ? 0.15 : 0.45);
                Image full = GetViewport().GetTexture().GetImage();
                float scale = full.GetWidth() / 640f;
                Vector2 point = ((world.Local.Position + new Vector2(0f, -34f)) - world.DebugCameraCenter) * scale + new Vector2(full.GetWidth() / 2f, full.GetHeight() / 2f);
                Image crop = full.GetRegion(new Rect2I(new Vector2I(Math.Clamp((int)point.X - 60, 0, full.GetWidth() - 120), Math.Clamp((int)point.Y - 34, 0, full.GetHeight() - 68)), new Vector2I(120, 68)));
                crop.Resize(640, 360, Image.Interpolation.Nearest);
                Blit(sheet, crop, i, 2);
            }

            sheet.SavePng($"{output}/vqa_breath.png");
            world.ForceEvent(WorldEventKind.Heatwave);
        }

        GD.Print(fails == 0 ? "visualqa: ok" : $"visualqa: {fails} FAIL");
    }
}
