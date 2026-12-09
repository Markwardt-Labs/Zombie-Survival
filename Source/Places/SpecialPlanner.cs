namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, which building holds each special location and where its person stands. It has its own random stream and runs after every other planner, so nothing that was generated before changes; buildings that hold a source, a safehouse, a survivor, a specialist or a hidden stash are never taken.</summary>
public static class SpecialPlanner
{
    private static readonly string[] counters = ["counter", "bar_counter", "diner_counter", "teller_counter", "booking_counter", "bakery_case", "workbench", "workbench_empty", "desk", "stove", "sink_counter"];

    /// <summary>Returns one plan for each location whose district has a free building, in catalog order. Each takes a different building, buildings on the same street keep <see cref="PlaceRules.MinGap"/> apart where the street allows it, and the planner never touches the manor.</summary>
    public static List<SpecialPlan> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed, Func<int, District> districtOfStreet, IReadOnlySet<int> excluded)
    {
        List<SpecialPlan> plans = [];
        List<BuildingInfo> taken = [];
        foreach (SpecialLocation location in SpecialCatalog.All)
        {
            SeededRandom random = SeededRandom.From(seed, 731, location.Id);
            List<BuildingInfo> pool = buildings.Where(b => !b.IsManor && b.Rooms.Count > 0 && b.FrontGate >= 0 && districtOfStreet(b.Street) == location.District && !excluded.Contains(b.Id) && taken.All(t => t.Id != b.Id)).OrderBy(b => b.Id).ToList();
            BuildingInfo? building = Choose(location, pool, taken, zones, random);
            if (building == null)
            {
                continue;
            }

            taken.Add(building);
            (ZoneInfo zone, Vector2 spot) = Place(building, zones, location, random);
            plans.Add(new SpecialPlan(location, building.Id, zone.Id, spot));
        }

        return plans;
    }

    /// <summary>Returns the buildings of the plans, which hold no zombies and count as cleared.</summary>
    public static HashSet<int> Buildings(IEnumerable<SpecialPlan> plans)
        => plans.Select(p => p.Building).ToHashSet();

    /// <summary>Returns whether a building is far enough from the buildings already taken: another one on the same street must be at least <see cref="PlaceRules.MinGap"/> away along it.</summary>
    public static bool Spaced(BuildingInfo building, IEnumerable<BuildingInfo> taken)
        => taken.All(t => t.Street != building.Street || Math.Abs(t.CenterX - building.CenterX) >= PlaceRules.MinGap);

    /// <summary>Returns the counter or workbench a keeper stands beside, or null when they stand in the open.</summary>
    public static PlacedProp? CounterOf(ZoneInfo room, Vector2 keeper)
        => room.Props
            .Where(p => p.Def.Placement == PropPlacement.Back && counters.Contains(p.Def.Id) && Math.Abs(p.X - keeper.X) <= (p.Def.Width / 2f) + 40f && Math.Abs(p.FootY + 18f - keeper.Y) <= 14f)
            .OrderBy(p => Math.Abs(Math.Abs(p.X - keeper.X) - (p.Def.Width / 2f) - 26f) + Math.Abs(p.FootY + 18f - keeper.Y))
            .FirstOrDefault();

    /// <summary>Returns the row of the work surface of a counter image: the first row from the top that is solid across the middle of the piece.</summary>
    public static int SurfaceOf(Image image)
    {
        int width = image.GetWidth();
        int from = width / 5;
        int to = width - from;
        for (int y = 0; y < image.GetHeight(); y++)
        {
            int solid = 0;
            for (int x = from; x < to; x++)
            {
                if (image.GetPixel(x, y).A > 0.5f)
                {
                    solid++;
                }
            }

            if (solid * 10 >= (to - from) * 9)
            {
                return y;
            }
        }

        return 0;
    }

    private static BuildingInfo? Choose(SpecialLocation location, List<BuildingInfo> pool, List<BuildingInfo> taken, IReadOnlyList<ZoneInfo> zones, SeededRandom random)
    {
        List<BuildingInfo> spaced = pool.Where(b => Spaced(b, taken)).ToList();
        foreach (List<BuildingInfo> options in new[] { spaced, pool })
        {
            foreach (BuildingType kind in location.Kinds)
            {
                List<BuildingInfo> matches = options.Where(b => b.Type == kind).ToList();
                if (matches.Count > 0)
                {
                    return Pick(location, matches, zones, random);
                }
            }

            if (options.Count > 0)
            {
                return Pick(location, options, zones, random);
            }
        }

        return null;
    }

    private static BuildingInfo Pick(SpecialLocation location, List<BuildingInfo> matches, IReadOnlyList<ZoneInfo> zones, SeededRandom random)
    {
        if (!location.Edge)
        {
            return matches[random.Int(0, matches.Count)];
        }

        return matches.OrderBy(b => Math.Min(b.CenterX, zones[b.Street].Width - b.CenterX)).ThenBy(b => b.Id).First();
    }

    // The person stands beside a counter or workbench of the entry floor, in the kind of room that suits them, or anywhere free on that floor.
    private static (ZoneInfo Zone, Vector2 Spot) Place(BuildingInfo building, IReadOnlyList<ZoneInfo> zones, SpecialLocation location, SeededRandom random)
    {
        ZoneInfo room = zones[building.Rooms[0]];
        List<(PlacedProp Prop, int Rank)> found = room.Props.Where(p => p.Def.Placement == PropPlacement.Back && counters.Contains(p.Def.Id)).Select(p => (p, RankOf(room, p, location))).OrderBy(c => c.Item2).ThenBy(c => c.p.Index).ToList();
        foreach ((PlacedProp prop, int _) in found)
        {
            float side = random.Chance(0.5f) ? 1f : -1f;
            for (int turn = 0; turn < 2; turn++)
            {
                Vector2 spot = new(MathF.Round(prop.X + (side * ((prop.Def.Width / 2f) + 26f))), MathF.Round(prop.FootY + 18f));
                if (Standable(room, spot))
                {
                    return (room, spot);
                }

                side = -side;
            }
        }

        Vector2? fallback = null;
        for (int attempt = 0; attempt < 120; attempt++)
        {
            Vector2? point = room.FreePoint(random, 40f, room.Width - 40f);
            if (point == null)
            {
                continue;
            }

            Vector2 spot = new(MathF.Round(point.Value.X), MathF.Round(point.Value.Y));
            fallback ??= spot;
            if (Standable(room, spot))
            {
                return (room, spot);
            }
        }

        return (room, fallback ?? room.Floor.GetCenter());
    }

    private static bool Standable(ZoneInfo room, Vector2 spot)
        => spot.X > 40f && spot.X < room.Width - 40f && room.CanStandBody(spot) && room.Gates.All(g => room.Arrival(g).DistanceTo(spot) > 90f) && room.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(spot) > 40f);

    private static int RankOf(ZoneInfo room, PlacedProp prop, SpecialLocation location)
    {
        RoomSection? section = room.Sections.FirstOrDefault(s => prop.X >= s.X0 && prop.X <= s.X1 && prop.FootY >= s.Y0 - 4f && prop.FootY <= s.Y1 + 4f);
        int rank = section == null ? -1 : Array.IndexOf(location.Rooms, section.Type);
        return rank < 0 ? 99 : rank;
    }
}
