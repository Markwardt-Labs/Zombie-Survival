namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, the four buildings that hold a specialist and who they are. They are only shown once the Communications source is connected.</summary>
public static class SpecialistPlanner
{
    private static readonly District[] districts = [District.Suburbs, District.Midtown, District.Downtown];

    private static readonly string[] payments = ["beans", "water", "bandage", "bar"];

    /// <summary>Returns one encounter of each specialist kind, each in a different building of the suburbs, midtown or downtown. Buildings in <paramref name="avoid"/> are left alone, such as those that hold a regular survivor.</summary>
    public static List<SurvivorEncounter> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed, Func<int, District> districtOfZone, IReadOnlySet<int>? avoid = null)
    {
        SeededRandom pick = SeededRandom.From(seed, 101, 0);
        List<List<BuildingInfo>> byDistrict = [];
        foreach (District district in districts)
        {
            List<BuildingInfo> inDistrict = buildings.Where(b => !b.IsManor && b.Rooms.Count > 0 && districtOfZone(b.Street) == district && (avoid == null || !avoid.Contains(b.Id))).OrderBy(b => b.Id).ToList();
            if (inDistrict.Count > 0)
            {
                pick.Shuffle(inDistrict);
                byDistrict.Add(inDistrict);
            }
        }

        List<BuildingInfo> order = [];
        for (int round = 0; byDistrict.Any(d => round < d.Count); round++)
        {
            order.AddRange(byDistrict.Where(d => round < d.Count).Select(d => d[round]));
        }

        List<SurvivorEncounter> encounters = [];
        foreach (Specialist specialist in Enum.GetValues<Specialist>().Take(order.Count))
        {
            BuildingInfo building = order[encounters.Count];
            SeededRandom random = SeededRandom.From(seed, 102, (int)specialist);
            SurvivorLook look = SpecialistCatalog.Look(specialist, random);
            (ZoneInfo zone, Vector2 spot) = SurvivorPlanner.Place(building, zones, random);
            encounters.Add(new SurvivorEncounter
            {
                Id = SpecialistCatalog.IdOf(specialist),
                Building = building.Id,
                Specialist = specialist,
                Zone = zone.Id,
                Position = spot,
                Name = random.Pick(SpecialistCatalog.Names(specialist)),
                Trade = SpecialistCatalog.Trade(specialist),
                Personality = random.Pick(SpecialistCatalog.Personalities(specialist)),
                Look = look,
                Cost = Cost(random),
            });
        }

        return encounters;
    }

    private static List<SurvivorCost> Cost(SeededRandom random)
    {
        List<string> two = [.. payments];
        random.Shuffle(two);
        List<SurvivorCost> cost = [new SurvivorCost(two[0], random.Chance(0.6f) ? 2 : 1)];
        cost.Add(random.Chance(0.4f) ? new SurvivorCost(random.Chance(0.5f) ? "medkit" : "adrenaline", 1) : new SurvivorCost(two[1], 1));
        return cost;
    }
}
