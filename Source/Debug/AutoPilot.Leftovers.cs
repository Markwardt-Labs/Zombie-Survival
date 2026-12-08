namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots the street of a district (--district=Name, default the start street) at dawn, day, dusk and night, in each weather (storm, thunderstorm, hail, fog, windstorm, dust storm, cold snap, smoke pall, heatwave) and by night with lamps and windows lit, as leftovers_NAME.png. Use --resolution WxH on the command line for other window shapes and --only=a,b to pick shots.</summary>
    private async Task Leftovers(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = arguments.TryGetValue("district", out string? name) && Enum.TryParse(name, out District district)
            ? city.Zones.First(z => z.Kind == ZoneKind.Street && z.District == district && z.StreetIndex >= 0)
            : city.Zones[city.StartZone];
        HashSet<string> only = [.. arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        (string Name, float Hour, WorldEventKind Weather)[] shots =
        [
            ("dawn", 6.6f, WorldEventKind.None), ("day", 13f, WorldEventKind.None), ("dusk", 18.9f, WorldEventKind.None), ("night", 22.5f, WorldEventKind.None),
            ("storm", 13f, WorldEventKind.Storm), ("downpour", 22f, WorldEventKind.Thunderstorm), ("hail", 13f, WorldEventKind.Hail), ("fog", 13f, WorldEventKind.Fog),
            ("wind", 13f, WorldEventKind.Windstorm), ("dust", 13f, WorldEventKind.DustStorm), ("snow", 13f, WorldEventKind.ColdSnap), ("smoke", 17f, WorldEventKind.SmokePall), ("heat", 13f, WorldEventKind.Heatwave),
            ("blackout", 22.5f, WorldEventKind.Blackout),
        ];
        world.Lighting.DebugFreezeClock = true;
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width * float.Parse(arguments.GetValueOrDefault("at", "0.5"), System.Globalization.CultureInfo.InvariantCulture), CityMap.LaneY));
        await Wait(1.0);
        foreach ((string label, float hour, WorldEventKind weather) in shots.Where(s => only.Count == 0 || only.Contains(s.Name)))
        {
            world.Lighting.Cycle.Set(hour);
            if (weather != WorldEventKind.None)
            {
                world.ForceEvent(weather);
            }

            await Wait(weather == WorldEventKind.None ? 2.5 : 6.0);
            world.DebugHeal();
            Shot($"leftovers_{street.District}_{label}");
        }
    }
}
