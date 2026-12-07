namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, which buildings are safehouses, and furnishes them with a safe bed and a supply cache after the city has been generated.</summary>
public static class SafehousePlanner
{
    private static readonly Vector2 bedSize = new(56f, 18f);

    private static readonly Vector2 cacheSize = new(34f, 12f);

    /// <summary>Returns the safehouses of a city: one building in eight in each of the six later districts and one in twelve in the suburbs and midtown, never the manor and never a building in <paramref name="excluded"/> (sources, survivors, specialists).</summary>
    public static List<SafehousePlan> Plan(IReadOnlyList<BuildingInfo> buildings, IReadOnlyList<ZoneInfo> zones, int seed, Func<int, District> districtOfStreet, IReadOnlySet<int> excluded)
    {
        List<SafehousePlan> plans = [];
        foreach (IGrouping<District, BuildingInfo> group in buildings.Where(b => !b.IsManor && b.Rooms.Count > 0).GroupBy(b => districtOfStreet(b.Street)).OrderBy(g => g.Key))
        {
            int wanted = SafehouseRules.CountFor(group.Key, group.Count());
            List<BuildingInfo> candidates = group.Where(b => !excluded.Contains(b.Id)).OrderBy(b => b.Id).ToList();
            SeededRandom pick = SeededRandom.From(seed, 711, (int)group.Key);
            pick.Shuffle(candidates);
            int made = 0;
            foreach (BuildingInfo building in candidates)
            {
                if (made >= wanted)
                {
                    break;
                }

                SafehousePlan? plan = Place(building, zones, SeededRandom.From(seed, 712, building.Id));
                if (plan != null)
                {
                    plans.Add(plan);
                    made++;
                }
            }
        }

        return plans.OrderBy(p => p.Building).ToList();
    }

    /// <summary>Puts the bed and the cache of each plan into its room. The bed is a flat bedroll, the cache a crate that blocks and can be searched.</summary>
    public static void Apply(IReadOnlyList<ZoneInfo> zones, IEnumerable<SafehousePlan> plans)
    {
        foreach (SafehousePlan plan in plans)
        {
            ZoneInfo room = zones[plan.Zone];
            SeededRandom random = SeededRandom.From(plan.Building, 713);
            room.Props.Add(new PlacedProp { Def = PropCatalog.Get(SafehouseRules.BedProp), Index = room.Props.Count, X = plan.Bed.X, FootY = plan.Bed.Y, Seed = random.Int(1, 1000000), UsePoint = plan.Bed });
            int index = room.Props.Count;
            Vector2 use = new(plan.Cache.X, Math.Min(plan.Cache.Y + 12f, room.Floor.End.Y - 2f));
            room.Props.Add(new PlacedProp { Def = PropCatalog.Get(SafehouseRules.CacheProp), Index = index, X = plan.Cache.X, FootY = plan.Cache.Y, Seed = random.Int(1, 1000000), ContainerId = plan.Container, UsePoint = use });
            room.Blockers.Add(CacheRect(plan.Cache));
            room.Containers.Add(new ContainerInfo { Id = plan.Container, PropIndex = index, Kind = ContainerKind.Crate, Name = "Supply Cache", UsePoint = use });
        }
    }

    private static Rect2 BedRect(Vector2 bed)
        => new(bed.X - (bedSize.X / 2f), bed.Y - (bedSize.Y / 2f), bedSize.X, bedSize.Y);

    private static Rect2 CacheRect(Vector2 cache)
        => new(cache.X - (cacheSize.X / 2f), cache.Y - cacheSize.Y, cacheSize.X, cacheSize.Y);

    private static SafehousePlan? Place(BuildingInfo building, IReadOnlyList<ZoneInfo> zones, SeededRandom random)
    {
        ZoneInfo room = zones[building.Rooms[0]];
        List<RoomSection> sections = room.Sections.Where(s => s.Type != RoomType.Vault && s.Width >= 150f).ToList();
        random.Shuffle(sections);
        foreach (RoomSection section in sections)
        {
            for (int attempt = 0; attempt < 40; attempt++)
            {
                Vector2 bed = new(MathF.Round(random.Range(section.X0 + 50f, section.X1 - 50f)), MathF.Round(random.Range(Math.Max(section.Y0, room.Floor.Position.Y) + 24f, section.Y1 - 12f)));
                if (!Free(room, BedRect(bed), 12f) || !room.CanStand(bed + new Vector2(0f, 14f)))
                {
                    continue;
                }

                for (int tries = 0; tries < 30; tries++)
                {
                    Vector2 cache = new(MathF.Round(random.Range(section.X0 + 30f, section.X1 - 30f)), MathF.Round(random.Range(Math.Max(section.Y0, room.Floor.Position.Y) + 30f, section.Y1 - 6f)));
                    if (Math.Abs(cache.X - bed.X) > 70f && Free(room, CacheRect(cache), 10f) && !BedRect(bed).Grow(10f).Intersects(CacheRect(cache)))
                    {
                        return new SafehousePlan { Building = building.Id, Zone = room.Id, Bed = bed, Cache = cache, Container = room.Containers.Count };
                    }
                }
            }
        }

        return null;
    }

    private static bool Free(ZoneInfo room, Rect2 rect, float margin)
    {
        Rect2 grown = rect.Grow(margin);
        if (!room.Floor.Encloses(rect) || room.Blockers.Any(b => b.Intersects(grown)))
        {
            return false;
        }

        if (room.Props.Any(p => p.Def.Placement is PropPlacement.Back or PropPlacement.Floor && new Rect2(p.X - (p.Def.Width / 2f), p.FootY - p.Def.FootDepth - 6f, p.Def.Width, p.Def.FootDepth + 12f).Intersects(grown)))
        {
            return false;
        }

        Vector2 center = rect.GetCenter();
        return room.Gates.All(g => room.Arrival(g).DistanceTo(center) > 100f) && room.Doorways.All(d => new Vector2(d.X, d.Y).DistanceTo(center) > 70f);
    }
}
