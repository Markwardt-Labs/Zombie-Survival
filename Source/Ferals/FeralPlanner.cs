namespace Markwardt.ZombieSurvival;

/// <summary>Picks the wild dog packs of a city from a random stream of its own, so nothing the city generates moves and old saves get the same packs.</summary>
public static class FeralPlanner
{
    /// <summary>The fewest packs a city gets.</summary>
    public static readonly int FewestPacks = 2;

    private static readonly float edge = 280f;

    private static readonly float gateClearance = 50f;

    /// <summary>Returns the share of streets of a district that a pack holds.</summary>
    public static float Chance(District district)
        => district switch
        {
            District.Suburbs => 0.22f,
            District.Downtown => 0.25f,
            District.Midtown or District.Medical or District.Military => 0.35f,
            District.Waterfront or District.OldTown => 0.5f,
            District.Industrial => 0.6f,
            _ => 0.3f,
        };

    /// <summary>Returns how many dogs a pack of a district has by day and how many more join at night.</summary>
    public static (int Day, int Night) Size(District district)
        => district switch
        {
            District.Industrial => (3, 2),
            District.Waterfront or District.OldTown or District.Military => (3, 1),
            _ => (2, 1),
        };

    /// <summary>Returns the packs of a city. The starting street and the street of the manor have none.</summary>
    public static IReadOnlyList<FeralPack> Plan(CityMap city)
    {
        List<ZoneInfo> streets = city.Zones.Where(z => z.Kind == ZoneKind.Street && z.Id != city.StartZone && z.Id != city.Manor.StreetZone).ToList();
        List<FeralPack> packs = [];
        List<(float Order, ZoneInfo Street)> spare = [];
        foreach (ZoneInfo street in streets)
        {
            SeededRandom random = SeededRandom.From(city.Seed, 9920, street.Id);
            float roll = random.Float();
            if (roll < Chance(street.District) && Make(city, street) is { } pack)
            {
                packs.Add(pack);
            }
            else
            {
                spare.Add((roll / Math.Max(0.01f, Chance(street.District)), street));
            }
        }

        foreach ((float _, ZoneInfo street) in spare.OrderBy(s => s.Order).ThenBy(s => s.Street.Id))
        {
            if (packs.Count >= FewestPacks)
            {
                break;
            }

            if (Make(city, street) is { } pack)
            {
                packs.Add(pack);
            }
        }

        return packs.OrderBy(p => p.Zone).ToList();
    }

    private static FeralPack? Make(CityMap city, ZoneInfo street)
    {
        SeededRandom random = SeededRandom.From(city.Seed, 9921, street.Id);
        if (Den(city, street, random) is not { } den)
        {
            return null;
        }

        (int day, int night) = Size(street.District);
        List<FeralDog> dogs = [];
        DogBreed[] breeds = Enum.GetValues<DogBreed>();
        for (int i = 0; i < day + night; i++)
        {
            // The leader is a heavy build; the rest are drawn from every build, so a pack never looks like copies.
            int trait = i == 0 ? (random.Chance(0.5f) ? 7 : 10) : random.Int(0, DogArt.Traits);
            dogs.Add(new FeralDog((street.Id * 10) + i, random.Pick(breeds), random.Int(0, DogArt.Coats), trait, i == 0, i >= day));
        }

        return new FeralPack { Zone = street.Id, Den = den, Dogs = dogs, Seed = random.Int(1, 1000000) };
    }

    private static Vector2? Den(CityMap city, ZoneInfo street, SeededRandom random)
    {
        List<EncounterPlan> finds = city.PlannedEncounters.Where(e => e.Zone == street.Id).ToList();
        for (int attempt = 0; attempt < 400; attempt++)
        {
            // The back of the pavement first; only a crowded street puts its den farther out.
            float depth = random.Range(14f, attempt < 250 ? 42f : 78f);
            Vector2 spot = new(MathF.Round(random.Range(edge, street.Width - edge)), MathF.Round(CityMap.FloorTop + depth));
            if (!street.CanStandBody(spot) || !street.CanStandBody(spot + new Vector2(-16f, 0f)) || !street.CanStandBody(spot + new Vector2(16f, 0f)))
            {
                continue;
            }

            if (street.Gates.Any(g => Math.Abs(street.Standing(g).X - spot.X) < gateClearance && Math.Abs(street.Standing(g).Y - spot.Y) < 60f)
                || finds.Any(e => Math.Abs(e.Anchor.X - spot.X) < 140f)
                || street.StreetProps.Any(p => StreetHazardPlanner.Covers(p, spot, 22f) || (attempt < 320 && Smothers(p, spot))))
            {
                continue;
            }

            return spot;
        }

        return null;
    }

    // Whether a prop would lie over the den or stand in front of it, so it would hardly be seen.
    private static bool Smothers(StreetProp prop, Vector2 spot)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        float aside = Math.Abs(prop.Position.X - spot.X);
        bool under = aside < (def.Width / 2f) + 20f && Math.Abs(prop.Position.Y - spot.Y) < 12f;
        bool before = aside < (def.Width / 2f) + 18f && def.Height > 18 && prop.Position.Y > spot.Y && prop.Position.Y - def.Height < spot.Y - 6f;
        return under || before;
    }
}
