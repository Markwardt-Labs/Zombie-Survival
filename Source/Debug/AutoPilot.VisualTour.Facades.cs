namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Checks that no facade of the city is taller than the building line allows (a taller one loses its roof at the top of the zone, `TOUR FAIL` otherwise) and shoots the three tallest.</summary>
    private async Task TourFacades(GameWorld world)
    {
        CityMap city = world.City;
        List<(BuildingInfo Building, int Height)> heights = [.. city.Buildings.Where(b => !b.IsManor && b.Street >= 0).Select(b => (b, ArtLibrary.Facade(b).Texture.GetHeight()))];
        foreach ((BuildingInfo building, int height) in heights.Where(h => h.Height > CityMap.BaseY))
        {
            GD.Print($"TOUR FAIL facade {building.Type} {building.Name} is {height} px tall, the zone shows {CityMap.BaseY}");
        }

        int shot = 0;
        foreach ((BuildingInfo building, int height) in heights.OrderByDescending(h => h.Height).Take(3))
        {
            world.DebugClearZone(building.Street);
            await TourShot(world, building.Street, new Vector2(building.CenterX, CityMap.LaneY + 6f), $"facade_tallest_{shot++}_{building.Type}_{height}");
        }

        foreach (FacadeStyle style in FacadeStyles.All)
        {
            List<BuildingInfo> styled = [.. city.Buildings.Where(b => !b.IsManor && b.Street >= 0 && FacadeStyles.Of(b.Type, b.Seed, b.District) == style)];
            GD.Print($"facade style {style}: {styled.Count} buildings");
            foreach (BuildingInfo building in styled.Take(2))
            {
                world.DebugClearZone(building.Street);
                await TourShot(world, building.Street, new Vector2(building.CenterX, CityMap.LaneY + 6f), $"facade_style_{style}_{building.Id}");
            }
        }
    }
}
