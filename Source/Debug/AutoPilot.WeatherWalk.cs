namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Shoots each moving weather (cold snap, windstorm, dust storm, smoke pall, heatwave, fog, thunderstorm, hail, storm) on a street with the weather frozen, walks the player 120 pixels and shoots again, as walk_WEATHER_a and walk_WEATHER_b: the sprites must have shifted left by the distance walked and be otherwise the same. Prints the camera top left before and after. --only=a,b picks weather by name, --indoors also steps into a building.</summary>
    private async Task WeatherWalk(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = city.Zones[city.StartZone];
        HashSet<string> only = [.. arguments.GetValueOrDefault("only", string.Empty).Split(',', StringSplitOptions.RemoveEmptyEntries)];
        WorldEventKind[] kinds = [WorldEventKind.ColdSnap, WorldEventKind.Windstorm, WorldEventKind.DustStorm, WorldEventKind.SmokePall, WorldEventKind.Heatwave, WorldEventKind.Fog, WorldEventKind.Thunderstorm, WorldEventKind.Hail, WorldEventKind.Storm];
        world.Lighting.DebugFreezeClock = true;
        world.Lighting.DebugBrightInteriors = true;
        world.DebugClearZone(street.Id);
        float start = street.Width * 0.4f;
        world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY));
        await Wait(1.0);
        foreach (WorldEventKind kind in kinds.Where(k => only.Count == 0 || only.Contains(k.ToString())))
        {
            world.Lighting.Cycle.Set(kind == WorldEventKind.SmokePall ? 17f : 13f);
            world.ForceEvent(kind);
            await Wait(6.0);
            world.DebugHeal();
            world.DebugFreezeWeather(true);
            await Wait(0.3);
            Shot($"walk_{kind}_a");
            Vector2 before = world.DebugCameraCenter;
            world.DebugTeleport(street.Id, new Vector2(start + 120f, CityMap.LaneY));
            await Wait(0.5);
            Shot($"walk_{kind}_b");
            GD.Print($"WEATHERWALK {kind} camera {before} -> {world.DebugCameraCenter}");
            world.DebugFreezeWeather(false);
            world.DebugTeleport(street.Id, new Vector2(start, CityMap.LaneY));
            await Wait(0.3);
        }

        world.DebugClearZone(street.Id);
    }
}
