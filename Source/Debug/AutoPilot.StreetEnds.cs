namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Takes screenshots of both street ends of the start street, the manor street and a few district streets.</summary>
    private async Task StreetEndsTour(GameWorld world)
    {
        (int Zone, string Name)[] streets =
        [
            (world.City.StartZone, "start"),
            (0, "manor"),
            (CityMap.StreetZoneOf(District.Medical), "medical"),
            (CityMap.StreetZoneOf(District.Military), "military"),
            (CityMap.StreetZoneOf(District.Industrial), "industrial"),
            (CityMap.StreetZoneOf(District.OldTown), "oldtown"),
        ];
        foreach ((int zoneId, string name) in streets)
        {
            ZoneInfo zone = world.City.Zones[zoneId];
            world.DebugTeleport(zoneId, new Vector2(CityMap.Margin + 40f, CityMap.LaneY + 6f));
            await Wait(1.5);
            Shot($"end_left_{name}");
            world.DebugTeleport(zoneId, new Vector2(zone.Width - CityMap.Margin - 40f, CityMap.LaneY + 6f));
            await Wait(1.5);
            Shot($"end_right_{name}");
        }
    }
}
