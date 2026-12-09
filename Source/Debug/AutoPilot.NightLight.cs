namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly float[] nightHours = [21f, 23f, 3f, 6f];

    /// <summary>Checks the district night lights: `--part=hours` shoots the street of every district (`--only=District`) at 21, 23, 3 and 6 as contact sheets `nl_hours_DISTRICT.png`, centred on a working lamp, and prints the lamps that work and the lights alive (never over the cap), `--part=weather` shoots the wet street, puddles, snow roofs and fog of each district, `--part=hits` shoots footprints, glass shards and door splinters. Prints `NIGHTLIGHT FAIL` lines.</summary>
    private async Task NightLight(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "hours");
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        switch (part)
        {
            case "hours":
                await NightHours(world);
                break;
            case "weather":
                await NightWeather(world);
                break;
            case "hits":
                await NightHits(world);
                break;
        }
    }

    private async Task NightHours(GameWorld world)
    {
        string only = arguments.GetValueOrDefault("only", string.Empty);
        int fails = 0;
        foreach (District district in Enum.GetValues<District>().Where(d => only.Length == 0 || only.Split(',').Contains(d.ToString())))
        {
            ZoneInfo? street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == district).OrderByDescending(z => LampPlan.Burning(z).Count).FirstOrDefault();
            if (street == null)
            {
                GD.Print($"NIGHTLIGHT no street in {district}");
                continue;
            }

            IReadOnlyList<LampGlow> all = LampPlan.All(street);
            IReadOnlyList<LampGlow> burning = LampPlan.Burning(street);
            GD.Print($"NIGHTLIGHT {district} street {street.Id}: {burning.Count} of {all.Count} lamps burn: {string.Join(", ", burning.GroupBy(l => l.Kind).Select(g => $"{g.Key} {g.Count()}"))}");
            if (all.Count > 0 && burning.Count == 0)
            {
                fails++;
                GD.Print($"NIGHTLIGHT FAIL {district}: no lamp burns on street {street.Id}");
            }

            float x = burning.Count > 0 ? burning[burning.Count / 2].Position.X + 40f : street.Width * 0.5f;
            world.DebugClearZone(street.Id);
            Image sheet = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
            for (int i = 0; i < nightHours.Length; i++)
            {
                world.Lighting.Cycle.Set(nightHours[i]);
                world.DebugTeleport(street.Id, new Vector2(x, CityMap.LaneY + 6f));
                await Wait(1.4);
                Image frame = GetViewport().GetTexture().GetImage();
                frame.Resize(640, 360, Image.Interpolation.Bilinear);
                sheet.BlitRect(frame, new Rect2I(0, 0, 640, 360), new Vector2I((i % 2) * 640, (i / 2) * 360));
                if (nightHours[i] == 23f)
                {
                    int lights = CountLights(GetTree().Root);
                    GD.Print($"NIGHTLIGHT {district} lights alive at 23: {lights}");
                    if (lights > NightLights.MaxLights)
                    {
                        fails++;
                        GD.Print($"NIGHTLIGHT FAIL {district}: {lights} lights alive, cap {NightLights.MaxLights}");
                    }
                }
            }

            sheet.SavePng($"{output}/nl_hours_{district}.png");
        }

        GD.Print(fails == 0 ? "nightlight hours: ok" : $"nightlight hours: {fails} FAIL");
    }

    private static int CountLights(Node node)
    {
        int count = node is AmbientLife life && life.IsVisibleInTree() ? life.LightCount : 0;
        foreach (Node child in node.GetChildren())
        {
            count += CountLights(child);
        }

        return count;
    }

    private async Task<Image> NightFrame(double wait)
    {
        await Wait(wait);
        Image frame = GetViewport().GetTexture().GetImage();
        frame.Resize(640, 360, Image.Interpolation.Bilinear);
        return frame;
    }

    // The area around the feet of the player, 200 by 112 world pixels at full resolution, grown to the size of a sheet cell.
    private Image PlayerCrop(GameWorld world, Vector2 behind)
    {
        Image full = GetViewport().GetTexture().GetImage();
        float scale = full.GetWidth() / 640f;
        Vector2 center = world.DebugCameraCenter;
        Vector2 point = (world.Local.Position + behind - center) * scale + new Vector2(full.GetWidth() / 2f, full.GetHeight() / 2f);
        Vector2I size = new((int)(200 * scale), (int)(112 * scale));
        Vector2I origin = new(Math.Clamp((int)point.X - (size.X / 2), 0, full.GetWidth() - size.X), Math.Clamp((int)point.Y - (size.Y / 2) - 6, 0, full.GetHeight() - size.Y));
        Image crop = full.GetRegion(new Rect2I(origin, size));
        crop.Resize(640, 360, Image.Interpolation.Nearest);
        return crop;
    }

    private static void Blit(Image sheet, Image frame, int slot, int columns)
        => sheet.BlitRect(frame, new Rect2I(0, 0, 640, 360), new Vector2I((slot % columns) * 640, (slot / columns) * 360));

    private async Task NightWeather(GameWorld world)
    {
        int fails = 0;
        world.Lighting.DebugBrightInteriors = true;
        District[] fogged = [District.Waterfront, District.OldTown, District.Downtown, District.Suburbs];
        Image fog = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
        for (int i = 0; i < fogged.Length; i++)
        {
            ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == fogged[i]);
            world.DebugClearZone(street.Id);
            world.Lighting.Cycle.Set(13f);
            world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY + 6f));
            world.ForceEvent(WorldEventKind.Fog);
            Blit(fog, await NightFrame(5.0), i, 2);
            GD.Print($"NIGHTLIGHT fog {fogged[i]} density {WeatherRules.FogDensity(fogged[i]):0.00}");
        }

        fog.SavePng($"{output}/nl_fog.png");

        ZoneInfo wet = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Industrial);
        world.DebugClearZone(wet.Id);
        world.Lighting.Cycle.Set(16f);
        world.DebugTeleport(wet.Id, new Vector2(wet.Width * 0.5f, CityMap.LaneY + 6f));
        Image rain = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
        world.ForceEvent(WorldEventKind.Storm);
        Blit(rain, await NightFrame(5.0), 0, 2);
        Blit(rain, await NightFrame(14.0), 1, 2);
        world.ForceEvent(WorldEventKind.Heatwave);
        Blit(rain, await NightFrame(8.0), 2, 2);
        Blit(rain, await NightFrame(25.0), 3, 2);
        rain.SavePng($"{output}/nl_rain.png");
        float wetness = FindLife(GetTree().Root)?.Wetness ?? -1f;
        GD.Print($"NIGHTLIGHT wetness after the rain ended {wetness:0.00}");

        ZoneInfo? roof = world.City.Zones.FirstOrDefault(z => z.Kind == ZoneKind.Roof);
        if (roof != null)
        {
            world.Lighting.Cycle.Set(13f);
            world.DebugClearZone(roof.Id);
            world.DebugTeleport(roof.Id, new Vector2(roof.Width * 0.5f, roof.Floor.Position.Y + (roof.Floor.Size.Y / 2f)));
            Image snow = Image.CreateEmpty(1280, 360, false, Image.Format.Rgba8);
            world.ForceEvent(WorldEventKind.Heatwave);
            Blit(snow, await NightFrame(1.5), 0, 2);
            world.ForceEvent(WorldEventKind.ColdSnap);
            Blit(snow, await NightFrame(14.0), 1, 2);
            snow.SavePng($"{output}/nl_snowroof.png");
        }

        ZoneInfo flags = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0).OrderByDescending(z => z.StreetProps.Count).First();
        world.DebugClearZone(flags.Id);
        world.Lighting.Cycle.Set(13f);
        world.DebugTeleport(flags.Id, new Vector2(flags.Width * 0.5f, CityMap.LaneY + 6f));
        world.ForceEvent(WorldEventKind.Windstorm);
        await Wait(8.0);
        float wind = FindLife(GetTree().Root)?.Wind ?? -1f;
        GD.Print($"NIGHTLIGHT wind in a windstorm {wind:0.00}");
        if (wind < 0.5f)
        {
            fails++;
            GD.Print("NIGHTLIGHT FAIL the wind did not rise in a windstorm");
        }

        Shot("nl_windstorm");
        world.ForceEvent(WorldEventKind.Heatwave);
        GD.Print(fails == 0 ? "nightlight weather: ok" : $"nightlight weather: {fails} FAIL");
    }

    private async Task NightHits(GameWorld world)
    {
        int fails = 0;
        ZoneInfo street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Suburbs).OrderBy(z => z.StreetProps.Count).First();
        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(13f);
        // A stretch of the lane with no prop within 140 pixels, so no parked vehicle hides the feet.
        float start = Enumerable.Range(2, (int)(street.Width / 40f) - 4).Select(i => i * 40f).FirstOrDefault(x => street.StreetProps.All(p => Math.Abs(p.Position.X - x) > 140f && Math.Abs(p.Position.X - x - 260f) > 140f), street.Width * 0.3f);
        world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY + 14f));
        world.ForceEvent(WorldEventKind.ColdSnap);
        await Wait(4.0);
        Image sheet = Image.CreateEmpty(1280, 1080, false, Image.Format.Rgba8);
        Input.ActionPress(GameInput.Right);
        await Wait(1.4);
        Input.ActionRelease(GameInput.Right);
        await Wait(0.2);
        await Wait(0.1);
        Blit(sheet, PlayerCrop(world, new Vector2(-50f, 0f)), 0, 2);
        GD.Print($"NIGHTLIGHT snow prints {world.Trail?.Count ?? 0} newest {world.Trail?.Newest}");
        if ((world.Trail?.Count ?? 0) < 3 || world.Trail?.Newest != PrintSurface.Snow)
        {
            fails++;
            GD.Print("NIGHTLIGHT FAIL a walk in the snow left no snow prints");
        }

        world.ForceEvent(WorldEventKind.Storm);
        await Wait(3.0);
        Input.ActionPress(GameInput.Left);
        await Wait(1.0);
        Input.ActionRelease(GameInput.Left);
        await Wait(0.1);
        Blit(sheet, PlayerCrop(world, new Vector2(50f, 0f)), 1, 2);
        GD.Print($"NIGHTLIGHT rain prints {world.Trail?.Count ?? 0} newest {world.Trail?.Newest}");

        world.ForceEvent(WorldEventKind.Heatwave);
        await Wait(1.0);
        Vector2 spot = world.Local.Position + new Vector2(30f, 0f);
        for (int i = 0; i < 6; i++)
        {
            world.DebugFx(FxKind.Blood, spot + new Vector2(i * 12f, -22f));
        }

        await Wait(2.2);
        Input.ActionPress(GameInput.Right);
        await Wait(1.6);
        Input.ActionRelease(GameInput.Right);
        GD.Print($"NIGHTLIGHT blood prints {world.Trail?.Count ?? 0} newest {world.Trail?.Newest}");
        if (world.Trail?.Newest != PrintSurface.Blood)
        {
            fails++;
            GD.Print("NIGHTLIGHT FAIL stepping through a stain left no blood prints");
        }

        await Wait(0.1);
        Blit(sheet, PlayerCrop(world, new Vector2(-50f, 0f)), 2, 2);

        Vector2 at = world.Local.Position + new Vector2(60f, 0f);
        world.DebugFx(FxKind.Shards, at + new Vector2(0f, -20f));
        world.DebugFx(FxKind.Wood, at + new Vector2(40f, -20f));
        world.DebugFx(FxKind.Wood, at + new Vector2(50f, -20f));
        world.DebugFx(FxKind.Spark, at + new Vector2(80f, -20f));
        await Wait(0.35);
        Blit(sheet, PlayerCrop(world, new Vector2(100f, 0f)), 3, 2);
        sheet.SavePng($"{output}/nl_hits.png");
        GD.Print(fails == 0 ? "nightlight hits: ok" : $"nightlight hits: {fails} FAIL");
    }

    private static AmbientLife? FindLife(Node node)
    {
        if (node is AmbientLife life && life.IsVisibleInTree())
        {
            return life;
        }

        foreach (Node child in node.GetChildren())
        {
            if (FindLife(child) is { } found)
            {
                return found;
            }
        }

        return null;
    }
}
