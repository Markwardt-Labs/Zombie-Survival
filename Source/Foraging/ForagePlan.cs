namespace Markwardt.ZombieSurvival;

/// <summary>Plans the foraging places of the streets: ponds, bushes, herb patches and mushroom logs, wrecked cars and rain barrels. Seeded, so every machine agrees and nothing about the places is sent.</summary>
public static class ForagePlan
{
    /// <summary>The most wrecks a street offers for stripping.</summary>
    public static readonly int MaxWrecks = 5;

    private static readonly string[] wreckProps = ["car_sedan", "car_van", "car_wreck", "truck"];

    /// <summary>Returns every site of the city, numbered from one.</summary>
    public static List<ForageSite> Plan(CityMap city, int seed)
    {
        List<ForageSite> sites = [];
        List<DogSpot> strays = DogPlanner.Plan(city, seed);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(seed, 8300, zone.Id);
            List<Vector2> taken = strays.Where(d => d.Zone == zone.Id).Select(d => d.Position).ToList();
            int ponds = Ponds(zone.District, random);
            for (int i = 0; i < ponds; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Pond, 36f, CityMap.FloorTop + 12, CityMap.FloorTop + 60, 70f);
            }

            int plants = Plants(zone.District);
            for (int i = 0; i < plants; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Plant, 18f, CityMap.FloorTop + 14, CityMap.FloorBottom - 30, 80f);
            }

            int barrels = zone.District is District.Suburbs or District.Midtown ? 2 : 1;
            for (int i = 0; i < barrels; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Barrel, 9f, CityMap.FloorTop + 14, CityMap.FloorTop + 44, 120f);
            }

            List<int> wrecks = [];
            for (int i = 0; i < zone.StreetProps.Count; i++)
            {
                if (wreckProps.Contains(zone.StreetProps[i].Id))
                {
                    wrecks.Add(i);
                }
            }

            random.Shuffle(wrecks);
            foreach (int index in wrecks.Take(MaxWrecks).Order())
            {
                sites.Add(new ForageSite { Id = sites.Count + 1, Zone = zone.Id, Kind = ForageKind.Wreck, Position = zone.StreetProps[index].Position, District = zone.District, PropIndex = index });
            }
        }

        return sites;
    }

    /// <summary>Returns how many ponds a street has: a park pond in the suburbs and midtown now and then, a few at the water and one in Old Town.</summary>
    public static int Ponds(District district, SeededRandom random)
        => district switch
        {
            District.Waterfront => 3,
            District.OldTown => 1,
            District.Suburbs => random.Chance(0.75f) ? 1 : 0,
            District.Midtown => random.Chance(0.55f) ? 1 : 0,
            _ => 0,
        };

    /// <summary>Returns how many plant sites a street has.</summary>
    public static int Plants(District district)
        => district switch
        {
            District.Suburbs or District.OldTown => 4,
            District.Midtown => 3,
            District.Medical or District.Waterfront => 2,
            _ => 1,
        };

    /// <summary>Returns what grows at a plant site: berries mostly where gardens are, mushrooms in the damp, herbs in between.</summary>
    public static PlantKind PlantFor(District district, SeededRandom random)
    {
        float[] weights = district switch
        {
            District.Suburbs or District.Midtown => [5f, 3f, 2f],
            District.OldTown => [3f, 4f, 3f],
            District.Waterfront => [2f, 3f, 5f],
            _ => [2f, 3f, 4f],
        };
        return (PlantKind)random.Weighted(weights);
    }

    private static void Add(List<ForageSite> sites, ZoneInfo zone, List<Vector2> taken, SeededRandom random, ForageKind kind, float halfWidth, float yMin, float yMax, float spacing, float gateClearance = 100f)
    {
        Vector2? point = SpotFinder.Find(zone, random, halfWidth, yMin, yMax, taken, spacing, 200f, gateClearance) ?? SpotFinder.Find(zone, random, halfWidth, yMin, yMax, taken, spacing, 200f, 20f);
        if (point == null)
        {
            return;
        }

        taken.Add(point.Value);
        PlantKind plant = kind == ForageKind.Plant ? PlantFor(zone.District, random) : PlantKind.Berries;
        sites.Add(new ForageSite { Id = sites.Count + 1, Zone = zone.Id, Kind = kind, Position = point.Value, District = zone.District, Plant = plant });
    }
}
