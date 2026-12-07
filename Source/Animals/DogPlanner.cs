namespace Markwardt.ZombieSurvival;

/// <summary>Plans the strays of the city: one hungry dog in each district after the suburbs.</summary>
public static class DogPlanner
{
    /// <summary>Returns the strays, one per district from Midtown on, each standing in a street of its district. Seeded, so every machine gets the same dogs.</summary>
    public static List<DogSpot> Plan(CityMap city, int seed)
    {
        List<DogSpot> spots = [];
        foreach (District district in Enum.GetValues<District>().Where(d => d != District.Suburbs))
        {
            List<ZoneInfo> streets = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.District == district).ToList();
            if (streets.Count == 0)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(seed, 8010, (int)district);
            ZoneInfo zone = streets[random.Int(0, streets.Count)];
            Vector2? point = SpotFinder.Find(zone, random, 18f, CityMap.FloorTop + 10, CityMap.FloorBottom - 24, [], 0f, 400f) ?? SpotFinder.Find(zone, random, 18f, CityMap.FloorTop + 10, CityMap.FloorBottom - 24, [], 0f, 400f, 30f);
            if (point == null)
            {
                continue;
            }

            int id = spots.Count + 1;
            int dogSeed = SeededRandom.From(seed, 8011, id).Int(1, int.MaxValue);
            spots.Add(new DogSpot { Id = id, District = district, Zone = zone.Id, Position = point.Value, Breed = DogRules.BreedFor(dogSeed), Name = DogRules.NameFor(dogSeed) });
        }

        return spots;
    }
}
