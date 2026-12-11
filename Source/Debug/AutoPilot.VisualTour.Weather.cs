namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Forces each weather and street event in turn on the start street and shoots it by day, and the dark ones at night too, as weather_EVENT_day and weather_EVENT_night.</summary>
    private async Task TourWeather(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = city.Zones[city.StartZone];
        world.Lighting.DebugBrightInteriors = true;
        world.DebugClearZone(street.Id);
        world.DebugTeleport(street.Id, new Vector2(street.Width * 0.5f, CityMap.LaneY));
        await Wait(0.6);
        WorldEventKind[] kinds = [WorldEventKind.Fog, WorldEventKind.Heatwave, WorldEventKind.Thunderstorm, WorldEventKind.Storm, WorldEventKind.Blackout, WorldEventKind.PowerOutage, WorldEventKind.ColdSnap, WorldEventKind.Airdrop, WorldEventKind.Refugees, WorldEventKind.DogPack, WorldEventKind.TradersCaravan];
        foreach (WorldEventKind kind in kinds)
        {
            foreach ((float hour, string time) in new[] { (13f, "day"), (22f, "night") })
            {
                if (time == "night" && kind is WorldEventKind.Heatwave or WorldEventKind.Airdrop or WorldEventKind.Refugees or WorldEventKind.DogPack or WorldEventKind.TradersCaravan)
                {
                    continue;
                }

                world.Lighting.Cycle.Set(hour);
                // The effects group can leave the player dead, and no event starts without a living player.
                if (world.Local.Dead)
                {
                    world.Local.Revive(world.Local.Position, world.Local.Zone, 100f);
                }

                bool began = world.ForceEvent(kind);
                GD.Print($"TOUR weather {kind} {time} began={began}");
                await Wait(kind is WorldEventKind.Airdrop ? 2.5 : 4.5);
                world.DebugHeal();
                Shot($"weather_{kind}_{time}");
            }
        }

        world.DebugClearZone(street.Id);
    }
}
