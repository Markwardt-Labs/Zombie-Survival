namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, which buildings hold a survivor waiting to be recruited and who they are.</summary>
public static class SurvivorPlanner
{
    /// <summary>The share of buildings that hold a survivor: one in six.</summary>
    public static readonly int OneIn = 6;

    private static readonly string[] payments = ["beans", "water", "bandage", "bar"];

    /// <summary>Returns the survivors of a city, one building in six (never the manor), each with a different name.</summary>
    public static List<SurvivorEncounter> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed)
    {
        List<BuildingInfo> candidates = buildings.Where(b => !b.IsManor && b.Rooms.Count > 0).OrderBy(b => b.Id).ToList();
        SeededRandom pick = SeededRandom.From(seed, 97, 0);
        pick.Shuffle(candidates);
        int count = (int)MathF.Round(candidates.Count / (float)OneIn);
        List<SurvivorEncounter> encounters = [];
        int[] used = [0, 0];
        foreach (BuildingInfo building in candidates.Take(count).OrderBy(b => b.Id))
        {
            SeededRandom random = SeededRandom.From(seed, 98, building.Id);
            SurvivorLook look = PeopleOutfits.Vary(SurvivorLook.Random(random), building.Id);
            int gender = look.Female ? 0 : 1;
            string name = Name(seed, look.Female, used[gender]++);
            (ZoneInfo zone, Vector2 spot) = Place(building, zones, random);
            encounters.Add(new SurvivorEncounter
            {
                Id = building.Id,
                Zone = zone.Id,
                Position = spot,
                Name = name,
                Trade = random.Pick(Enum.GetValues<SurvivorTrade>()),
                Personality = random.Pick(SurvivorNames.Personalities),
                Look = look,
                Cost = Cost(random),
            });
        }

        return encounters;
    }

    /// <summary>Returns the nth name of a gender in a seeded order, so the names of one city never repeat until the list runs out.</summary>
    public static string Name(int seed, bool female, int index)
    {
        List<string> list = [.. female ? SurvivorNames.Female : SurvivorNames.Male];
        SeededRandom.From(seed, 99, female ? 1 : 0).Shuffle(list);
        int round = index / list.Count;
        return round == 0 ? list[index] : $"{list[index % list.Count]} {round + 1}";
    }

    internal static (ZoneInfo Zone, Vector2 Spot) Place(BuildingInfo building, IReadOnlyList<ZoneInfo> zones, SeededRandom random)
    {
        List<ZoneInfo> rooms = building.Rooms.Select(id => zones[id]).ToList();
        List<ZoneInfo> ground = rooms.Where(r => r.Level == 0).ToList();
        ZoneInfo zone = ground.Count > 0 && random.Chance(0.6f) ? random.Pick(ground) : random.Pick(rooms);
        Vector2? fallback = null;
        for (int attempt = 0; attempt < 80; attempt++)
        {
            Vector2? point = zone.FreePoint(random, 30f, zone.Width - 30f);
            if (point == null)
            {
                continue;
            }

            Vector2 spot = new(MathF.Round(point.Value.X), MathF.Round(point.Value.Y));
            spot = zone.CanStandBody(spot) ? spot : point.Value;
            fallback ??= spot;
            if (zone.Gates.All(g => zone.Arrival(g).DistanceTo(spot) > 90f) && zone.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(spot) > 40f))
            {
                return (zone, spot);
            }
        }

        return (zone, fallback ?? zone.Floor.GetCenter());
    }

    private static List<SurvivorCost> Cost(SeededRandom random)
    {
        float roll = random.Float();
        if (roll < 0.4f)
        {
            return [];
        }

        if (roll < 0.75f)
        {
            return [new SurvivorCost(random.Pick(payments), random.Int(1, 3))];
        }

        List<string> two = [.. payments];
        random.Shuffle(two);
        return [new SurvivorCost(two[0], 1), new SurvivorCost(two[1], 1)];
    }
}
