namespace Markwardt.ZombieSurvival;

/// <summary>The result of one search of an information object: the location it named, or null, and the pity afterwards.</summary>
/// <param name="Found">The location named, or null.</param>
/// <param name="Pity">The pity after the search.</param>
public sealed record InformationResult(LocationInfo? Found, float Pity);

/// <summary>The pure rules of learning where things are from papers. Searching a place where information plausibly lives (a desk, a bookcase, a filing cabinet, a mailbox, a kiosk, a lab, a police or office locker) gives a chance to learn one more location, drawn from everything that is unknown and not past the tier. Each search that finds nothing raises the next chance (pity), up to a cap, and a find resets it, so bad luck cannot hide a location for ever.</summary>
public static class InformationRules
{
    /// <summary>The chance of a search of an object of weight one with no pity.</summary>
    public static readonly float BaseChance = 0.28f;

    /// <summary>What each point of pity adds to the base chance before the object's weight is applied.</summary>
    public static readonly float PityStep = 0.07f;

    /// <summary>The highest chance a search can have.</summary>
    public static readonly float MaxChance = 0.9f;

    /// <summary>Gets what the player says in passing when a paper names a place. It names nothing: the place is on the Locations page.</summary>
    public static IReadOnlyList<string> Murmurs { get; } = ["That paper names a place.", "Somebody wrote a place down here.", "This one mentions somewhere worth a look.", "A scribbled address. Noted.", "Hm. That is a place I did not know."];

    /// <summary>The weight of a note that is read.</summary>
    public static readonly float NoteWeight = 0.5f;

    /// <summary>Returns how much information a kind of container is likely to hold, from zero for none to one for a bookcase or a desk.</summary>
    public static float KindWeight(ContainerKind kind)
        => kind switch
        {
            ContainerKind.Bookcase or ContainerKind.Desk => 1f,
            ContainerKind.Drawers => 0.8f,
            ContainerKind.Lab or ContainerKind.Kiosk => 0.6f,
            ContainerKind.Cabinet or ContainerKind.Safe or ContainerKind.Mailbox or ContainerKind.MilitaryCrate => 0.5f,
            ContainerKind.Locker or ContainerKind.Vehicle or ContainerKind.Counter or ContainerKind.Cargo or ContainerKind.Reliquary or ContainerKind.Maintenance => 0.3f,
            ContainerKind.Luggage or ContainerKind.StreetLocker or ContainerKind.Armory => 0.2f,
            ContainerKind.Shelf or ContainerKind.Register or ContainerKind.Medical or ContainerKind.Dumpster or ContainerKind.Crate or ContainerKind.Trunk => 0.1f,
            _ => 0f,
        };

    /// <summary>Returns how much a kind of building raises the weight of what is searched in it: records and radios are kept in libraries, offices, police stations, radio studios, town halls and schools.</summary>
    public static float BuildingBoost(BuildingType type)
        => type switch
        {
            BuildingType.Library => 2f,
            BuildingType.RadioTower or BuildingType.CivilDefense or BuildingType.Cathedral => 1.8f,
            BuildingType.Office or BuildingType.PoliceStation or BuildingType.Highrise => 1.6f,
            BuildingType.School or BuildingType.Bank or BuildingType.Armory or BuildingType.Barracks or BuildingType.GridHub or BuildingType.PowerPlant => 1.3f,
            _ => 1f,
        };

    /// <summary>Returns the weight of a search: the kind of container times the kind of building, or zero for a container that holds no papers.</summary>
    public static float Weight(ContainerKind kind, BuildingType building)
        => KindWeight(kind) * BuildingBoost(building);

    /// <summary>Returns the chance that a search of a weight finds a location, given the pity.</summary>
    public static float Chance(float weight, float pity)
        => weight <= 0f ? 0f : Math.Min(MaxChance, (BaseChance + (PityStep * Math.Max(0f, pity))) * weight);

    /// <summary>Returns the pity after a search of a weight that found nothing.</summary>
    public static float Fruitless(float weight, float pity)
        => pity + Math.Min(1f, weight);

    /// <summary>Rolls one search. It does nothing, and does not touch the pity, when the object holds no information or there is nothing left to find. Otherwise a find draws one location from the pool and resets the pity, and a miss raises it.</summary>
    /// <param name="random">The seeded stream of the search, so a test gets the same answer.</param>
    /// <param name="weight">The weight of the searched object, <see cref="Weight"/>.</param>
    /// <param name="pity">The pity of the searching player.</param>
    /// <param name="pool">What can be found, from <see cref="LocationDiscoveryRules.Pool"/>.</param>
    /// <param name="here">The district of the searched object.</param>
    public static InformationResult Roll(SeededRandom random, float weight, float pity, IReadOnlyList<LocationInfo> pool, District here)
    {
        if (weight <= 0f || pool.Count == 0)
        {
            return new InformationResult(null, pity);
        }

        return random.Float() < Chance(weight, pity) ? new InformationResult(Pick(random, pool, here), 0f) : new InformationResult(null, Fruitless(weight, pity));
    }

    /// <summary>Returns the weight of a location in a draw: a source counts twelve, a specialist six and a special place one; one in the district of the search counts twice and one in the next district half as much again; and the sources of the lowest group still unknown count half as much again, since the base needs them first. No weight is zero, so no object decides what is found.</summary>
    public static float PickWeight(LocationInfo location, District here, int lowestSourceGroup)
    {
        float weight = location.Id.Kind switch { LocationKind.Source => 12f, LocationKind.Specialist => 6f, _ => 1f };
        int apart = Math.Abs((int)location.District - (int)here);
        weight *= apart == 0 ? 2f : apart == 1 ? 1.5f : 1f;
        return location.Id.Kind == LocationKind.Source && location.Group == lowestSourceGroup ? weight * 1.5f : weight;
    }

    /// <summary>Draws one location of the pool by <see cref="PickWeight"/>.</summary>
    public static LocationInfo Pick(SeededRandom random, IReadOnlyList<LocationInfo> pool, District here)
    {
        int lowest = pool.Where(l => l.Id.Kind == LocationKind.Source).Select(l => l.Group).DefaultIfEmpty(0).Min();
        return pool[random.Weighted(pool.Select(l => PickWeight(l, here, lowest)).ToList())];
    }
}
