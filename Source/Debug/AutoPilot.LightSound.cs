namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    private static readonly float[] lightHours = [6f, 12f, 18f, 21f, 23f, 3f];

    /// <summary>Checks the light, sky, weather and sound polish: `--part=hours` shoots a street of every district at 6, 12, 18, 21, 23 and 3 as contact sheets `ls_hours_DISTRICT.png`, `--part=weather` shoots each weather by day and night as `ls_weather_N.png` and the moon phases as `ls_moon.png`, `--part=sounds` prints the sound table and the mechanics that play none, `--part=hits` shoots a zombie hit, a kill, a broken window and a door break. `--only=District` picks one district.</summary>
    private async Task LightSound(GameWorld world)
    {
        string part = arguments.GetValueOrDefault("part", "hours");
        world.Hud.Visible = false;
        world.Lighting.DebugFreezeClock = true;
        switch (part)
        {
            case "hours":
                await LightHours(world);
                break;
            case "hits":
                await HitStains(world);
                break;
            case "moon":
                await MoonSheet(world);
                break;
            case "sounds":
                SoundTablePrint();
                break;
        }
    }

    private async Task LightHours(GameWorld world)
    {
        string only = arguments.GetValueOrDefault("only", string.Empty);
        foreach (District district in Enum.GetValues<District>().Where(d => only.Length == 0 || d.ToString() == only))
        {
            ZoneInfo? street = world.City.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == district).OrderByDescending(z => z.StreetProps.Count).FirstOrDefault();
            if (street == null)
            {
                GD.Print($"LIGHTSOUND no street in {district}");
                continue;
            }

            world.DebugClearZone(street.Id);
            Image sheet = Image.CreateEmpty(1920, 720, false, Image.Format.Rgba8);
            for (int i = 0; i < lightHours.Length; i++)
            {
                world.Lighting.Cycle.Set(lightHours[i]);
                world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY + 6f));
                await Wait(1.2);
                Image frame = GetViewport().GetTexture().GetImage();
                frame.Resize(640, 360, Image.Interpolation.Bilinear);
                sheet.BlitRect(frame, new Rect2I(0, 0, 640, 360), new Vector2I((i % 3) * 640, (i / 3) * 360));
            }

            sheet.SavePng($"{output}/ls_hours_{district}.png");
            GD.Print($"LIGHTSOUND hours {district} street {street.Id}");
        }
    }

    private async Task HitStains(GameWorld world)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Midtown);
        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(12f);
        Vector2 spot = new(street.Width * 0.5f, CityMap.LaneY + 6f);
        world.DebugTeleport(street.Id, spot);
        await Wait(0.8);
        for (int i = 0; i < 4; i++)
        {
            world.DebugFx(FxKind.Blood, spot + new Vector2(-50f + (i * 28f), -22f));
            await Wait(0.15);
        }

        await Wait(0.12);
        Shot("ls_hits_flight");
        await Wait(1.5);
        Shot("ls_hits_stains");
        GD.Print($"LIGHTSOUND stained {BurstEffect.StainedCount}");
    }

    private async Task MoonSheet(GameWorld world)
    {
        ZoneInfo street = world.City.Zones.First(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0 && z.District == District.Industrial);
        world.DebugClearZone(street.Id);
        world.Lighting.Cycle.Set(23f);
        world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY + 6f));
        Image sheet = Image.CreateEmpty(1280, 720, false, Image.Format.Rgba8);
        for (int i = 0; i < 8; i++)
        {
            world.DebugMoonDay = (int)Math.Ceiling(i * 30 / 8.0) - 10;
            await Wait(0.7);
            Image frame = GetViewport().GetTexture().GetImage();
            float scale = frame.GetWidth() / 640f;
            Image crop = frame.GetRegion(new Rect2I((int)(435 * scale), 0, (int)(160 * scale), (int)(80 * scale)));
            crop.Resize(320, 160, Image.Interpolation.Nearest);
            sheet.BlitRect(crop, new Rect2I(0, 0, 320, 160), new Vector2I((i % 4) * 320, (i / 4) * 160));
            GD.Print($"LIGHTSOUND moon day {world.DebugMoonDay} phase {GroundSky.MoonPhaseOfDay(world.DebugMoonDay.Value)}");
        }

        world.DebugMoonDay = null;
        sheet.SavePng($"{output}/ls_moon.png");
    }

    private static void SoundTablePrint()
    {
        foreach (SoundRow row in SoundTable.Rows)
        {
            GD.Print($"SOUND {row.Mechanic} | {row.Trigger} | {row.Sound ?? "none"}");
        }
    }
}
