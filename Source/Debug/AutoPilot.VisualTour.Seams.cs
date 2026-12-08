namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Stands on the multiples of 512 along a street (the chunk seams) in the lane and on the sidewalk and shoots each, then walks across one slowly, for checking pop in, ground tile jumps and cut off props.</summary>
    private async Task TourSeams(GameWorld world)
    {
        CityMap city = world.City;
        ZoneInfo street = city.Zones.First(z => z.Kind == ZoneKind.Street && z.Id != 0 && z.StreetIndex >= 0 && z.District == District.Midtown);
        world.DebugClearZone(street.Id);
        int[] multiples = [2, 3, 5, 8];
        foreach (int k in multiples)
        {
            await TourShot(world, street.Id, new Vector2(512f * k, CityMap.LaneY + 6f), $"seam_{k}_lane", 0.7);
            await TourShot(world, street.Id, new Vector2(512f * k, CityMap.FloorTop + 14f), $"seam_{k}_walk", 0.7);
        }

        world.DebugTeleport(street.Id, new Vector2(512f * 4f - 330f, CityMap.LaneY + 6f));
        await Wait(0.8);
        for (int step = 0; step < 4; step++)
        {
            world.DebugTeleport(street.Id, new Vector2((512f * 4f) - 330f + (step * 220f), CityMap.LaneY + 6f));
            await Wait(0.25);
            Shot($"seam_walk_{step}");
        }
    }
}
