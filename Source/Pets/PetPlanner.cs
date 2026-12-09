namespace Markwardt.ZombieSurvival;

/// <summary>Plans the strays of the city from its own seeded stream, one zone at a time and on demand, so the plan costs nothing at start and a zone always gets the same animals on every machine. Streets hold the odd stray, and now and then a home holds somebody's lost pet.</summary>
public static class PetPlanner
{
    /// <summary>The chance that a street has a stray, so one street in five does.</summary>
    public static readonly float StreetChance = 0.2f;

    /// <summary>The chance that a living room, bedroom or kitchen of a house has a lost pet.</summary>
    public static readonly float RoomChance = 0.09f;

    /// <summary>The most strays planned in one zone, which keeps every id below <see cref="IdsPerZone"/>.</summary>
    public static readonly int MostPerZone = 2;

    /// <summary>The ids reserved for each zone: the id of a stray is its zone number times this plus its place.</summary>
    public static readonly int IdsPerZone = 4;

    private static readonly BuildingType[] homes = [BuildingType.House, BuildingType.Cottage, BuildingType.Apartments, BuildingType.Brownstone, BuildingType.Tenement];

    private static readonly RoomType[] homeRooms = [RoomType.Living, RoomType.Bedroom, RoomType.Kitchen];

    /// <summary>Returns the strays of a zone, none for most. <paramref name="avoid"/> are places the animals keep clear of, such as the stray dogs.</summary>
    public static IReadOnlyList<PetSpot> ForZone(CityMap city, int seed, ZoneInfo zone, IEnumerable<Vector2> avoid)
    {
        if (zone.Kind == ZoneKind.Street)
        {
            return Street(seed, zone, avoid.ToList());
        }

        if (zone.IsRoom && homeRooms.Contains(zone.RoomType) && zone.BuildingId >= 0 && !city.Buildings[zone.BuildingId].IsManor && homes.Contains(city.Buildings[zone.BuildingId].Type))
        {
            return Room(seed, zone);
        }

        return [];
    }

    /// <summary>Returns the species a stray is, from a roll: the weights of a street or of a room.</summary>
    public static PetSpecies Pick(SeededRandom random, bool indoor)
    {
        List<float> weights = PetCatalog.All.Select(i => indoor ? i.RoomWeight : i.StreetWeight).ToList();
        int index = random.Weighted(weights);
        return (PetSpecies)(weights[index] > 0f ? index : (int)PetSpecies.Cat);
    }

    /// <summary>Returns the place a pet kept at the base wanders around: just inside the front door of the base building, spread by slot so each has its own corner. Null when the base has no front door.</summary>
    public static (int Zone, Vector2 Position)? BaseSpot(CityMap city, int baseBuilding, int slot)
    {
        if (baseBuilding < 0 || baseBuilding >= city.Buildings.Count || city.Buildings[baseBuilding].FrontGate < 0)
        {
            return null;
        }

        GateInfo inner = city.Other(city.Gates[city.Buildings[baseBuilding].FrontGate]);
        ZoneInfo zone = city.Zones[inner.ZoneId];
        Vector2 arrival = zone.Arrival(inner);
        SeededRandom random = SeededRandom.From(baseBuilding, 8305, slot);
        for (int attempt = 0; attempt < 24; attempt++)
        {
            Vector2 spot = new(arrival.X + random.Range(-110f, 110f) + (inner.Side.Inward.X * 40f), arrival.Y + random.Range(-40f, 40f));
            if (zone.CanStandBody(spot))
            {
                return (zone.Id, spot);
            }
        }

        return (zone.Id, zone.NearestStandable(arrival) ?? arrival);
    }

    private static List<PetSpot> Street(int seed, ZoneInfo zone, List<Vector2> avoid)
    {
        List<PetSpot> spots = [];
        SeededRandom random = SeededRandom.From(seed, 8300, zone.Id);
        if (!random.Chance(StreetChance))
        {
            return spots;
        }

        int count = random.Chance(0.25f) ? MostPerZone : 1;
        List<Vector2> taken = [.. avoid];
        for (int i = 0; i < count; i++)
        {
            Vector2? point = SpotFinder.Find(zone, random, 10f, CityMap.FloorTop + 10, CityMap.FloorBottom - 24, taken, 120f, 260f);
            if (point == null)
            {
                break;
            }

            taken.Add(point.Value);
            spots.Add(Make(seed, zone, i, point.Value, random, false));
        }

        return spots;
    }

    private static List<PetSpot> Room(int seed, ZoneInfo zone)
    {
        SeededRandom random = SeededRandom.From(seed, 8302, zone.Id);
        if (!random.Chance(RoomChance))
        {
            return [];
        }

        Vector2? point = zone.FreePoint(random, 70f, zone.Width - 70f);
        return point == null ? [] : [Make(seed, zone, 0, point.Value, random, true)];
    }

    /// <summary>Swaps some strays for the later species and patterns of round eleven (a hedgehog on a lawn, a mouse in a room, a ginger or tortie kitten, a black or fawn rabbit), from a stream of their own so no older draw shifts.</summary>
    public static (PetSpecies Species, int Variant) Rarer(int seed, int id, PetSpecies species, int variant, bool indoor)
    {
        SeededRandom extra = SeededRandom.From(seed, 8311, id);
        float roll = extra.Float();
        int pattern = extra.Int(0, 2);
        if (!indoor && species is PetSpecies.Rabbit or PetSpecies.Turtle && roll < 0.2f)
        {
            return (PetSpecies.Hedgehog, extra.Int(0, 3));
        }

        if (indoor && species is PetSpecies.Hamster or PetSpecies.GuineaPig && roll < 0.35f)
        {
            return (PetSpecies.Mouse, extra.Int(0, 3));
        }

        if (species is PetSpecies.Kitten or PetSpecies.Rabbit && roll is >= 0.2f and < 0.5f)
        {
            return (species, PetCatalog.BaseVariants(species) + pattern);
        }

        return (species, variant);
    }

    private static PetSpot Make(int seed, ZoneInfo zone, int index, Vector2 point, SeededRandom random, bool indoor)
    {
        PetSpecies species = Pick(random, indoor);
        int variant = random.Int(0, PetCatalog.BaseVariants(species));
        int id = (zone.Id * IdsPerZone) + index;
        (species, variant) = Rarer(seed, id, species, variant, indoor);
        return new PetSpot { Id = id, Zone = zone.Id, Position = point, Species = species, Variant = variant, Name = PetNames.For(species, SeededRandom.From(seed, 8303, id).Int(1, int.MaxValue)), Indoor = indoor };
    }
}
