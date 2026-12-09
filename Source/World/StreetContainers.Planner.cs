namespace Markwardt.ZombieSurvival;

public static partial class StreetContainers
{
    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private static readonly float cell = 8f;

    private static readonly int minCells = 300;

    private static readonly (int X, int Y)[] neighbours = [(1, 0), (-1, 0), (0, 1), (0, -1)];

    /// <summary>The lowest and highest number of searchable props planned per 1000 px of street.</summary>
    public static readonly (float Low, float High) DensityPerThousand = (3f, 5f);

    /// <summary>Marks the searchable props of every street and tunnel of a city (search spots of the existing props, plus a few dedicated props for the district) and registers them as containers of their zone. Deterministic from the seed.</summary>
    public static void Plan(CityMap city)
    {
        // Each zone is planned from its own seeded random and only changes itself, so the zones are planned side by side with the same result as one after the other.
        Parallel.ForEach(city.Zones.Where(z => z.IsStreetLike), zone => PlanZone(city, zone, SeededRandom.From(city.Seed, 930, zone.Id)));
    }

    private static (string Prop, int Count)[] Signature(ZoneInfo zone)
    {
        if (zone.Kind == ZoneKind.Tunnel)
        {
            return zone.Access switch
            {
                AccessType.Subway => [("ticket_machine", 3), ("subway_kiosk", 2), ("emergency_locker", 2), ("maint_box", 1)],
                AccessType.Sewer => [("maint_box", 3), ("emergency_locker", 1), ("toolbox_st", 2)],
                AccessType.LargeSewer => [("maint_box", 2), ("toolbox_st", 2), ("emergency_locker", 1)],
                _ => [("reliquary_chest", 2)],
            };
        }

        return zone.District switch
        {
            District.Downtown => [("duffel_st", 3)],
            District.Medical => [("crash_cart_st", 3)],
            District.Military => [("army_crate", 4)],
            District.Industrial => [("cargo_crate", 3), ("maint_box", 1)],
            District.Waterfront => [("cargo_crate", 3)],
            District.OldTown => [("reliquary_chest", 3)],
            _ => [("bus_locker", 2)],
        };
    }

    private static string[] Fillers(ZoneInfo zone)
    {
        if (zone.Kind == ZoneKind.Tunnel)
        {
            return zone.Access == AccessType.Catacomb ? ["reliquary_chest", "duffel_st"] : ["toolbox_st", "duffel_st", "maint_box"];
        }

        return zone.District switch
        {
            District.Downtown => ["duffel_st", "toolbox_st"],
            District.Medical => ["crash_cart_st", "duffel_st"],
            District.Military => ["army_crate", "duffel_st"],
            District.Industrial => ["cargo_crate", "toolbox_st", "maint_box"],
            District.Waterfront => ["cargo_crate", "toolbox_st", "duffel_st"],
            District.OldTown => ["reliquary_chest", "duffel_st"],
            _ => ["duffel_st", "bus_locker", "toolbox_st"],
        };
    }

    private static void PlanZone(CityMap city, ZoneInfo zone, SeededRandom random)
    {
        float start = 160f;
        float end = zone.Kind == ZoneKind.Tunnel ? zone.Width - 160f : Math.Min(zone.Width - CityMap.Margin - 100f, zone.Id == 0 ? city.Manor.SpanX0 - 40f : zone.Width);
        int target = (int)MathF.Round((end - start) / 1000f * random.Range(DensityPerThousand.Low, DensityPerThousand.High));
        List<float> keepClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(g => g.Position).ToList();
        List<float> roadClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge && g.Kind is GateKind.Alley or GateKind.SubwayEntrance or GateKind.StationStairs or GateKind.RubbleEdge or GateKind.Manhole or GateKind.LargeSewer or GateKind.Catacomb).Select(g => g.Position).ToList();
        keepClear.AddRange(city.Buildings.Where(b => b.Street == zone.Id && !b.IsManor).Select(b => b.DoorX));
        IEnumerable<float> rubble = city.Rubble.Where(r => r.Zone == zone.Id).SelectMany(r => new[] { r.X - 50f, r.X, r.X + 50f });
        keepClear.AddRange(rubble);
        Reach reach = new(zone);
        List<int> chosen = [];
        foreach ((string prop, int count) in Signature(zone))
        {
            for (int i = 0; i < count; i++)
            {
                if (AddDedicated(zone, prop, random, start, end, keepClear, reach) is { } index)
                {
                    chosen.Add(index);
                }
            }
        }

        List<(int Index, Vector2 Use)> existing = [];
        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (Of(prop.Id) is null || DedicatedIds.Contains(prop.Id) || prop.Position.X < start || prop.Position.X > end)
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            // A vehicle in the roadway is searched from the lane, so the doors of the buildings behind the sidewalk and the rubble heaps on the sidewalk do not matter to it, only the ways down and alleys do.
            List<float> clear = zone.Kind == ZoneKind.Street && prop.Position.Y >= StreetPlacements.RoadTop ? roadClear : keepClear;
            if (clear.Any(c => Math.Abs(c - prop.Position.X) < (def.Width / 2f) + 30f) || FindUse(zone, def, prop.Position, reach) is not { } use)
            {
                continue;
            }

            existing.Add((i, use));
        }

        random.Shuffle(existing);
        foreach ((int index, Vector2 use) in existing)
        {
            if (chosen.Count >= target)
            {
                break;
            }

            if (chosen.All(c => Math.Abs(zone.StreetProps[c].Position.X - zone.StreetProps[index].Position.X) >= 80f))
            {
                chosen.Add(index);
            }
        }

        for (int attempt = 0; attempt < 60 && chosen.Count < target; attempt++)
        {
            if (AddDedicated(zone, random.Pick(Fillers(zone)), random, start, end, keepClear, reach) is { } index)
            {
                chosen.Add(index);
            }
        }

        reach = new Reach(zone);
        foreach (int index in chosen.OrderBy(i => zone.StreetProps[i].Position.X))
        {
            StreetProp prop = zone.StreetProps[index];
            StreetContainerDef def = defs[prop.Id];
            if (FindUse(zone, StreetPropCatalog.Get(prop.Id), prop.Position, reach) is not { } use)
            {
                continue;
            }

            zone.Containers.Add(new ContainerInfo { Id = zone.Containers.Count, PropIndex = index, Kind = def.Kind, Name = NameOf(def, prop), UsePoint = use });
        }
    }

    /// <summary>Places a dedicated prop on a sidewalk row or a tunnel edge where it fits and can be reached, and returns its index, or null. After random tries fail it sweeps the street for a free spot, so a crowded street still gets its container.</summary>
    private static int? AddDedicated(ZoneInfo zone, string id, SeededRandom random, float start, float end, List<float> keepClear, Reach reach)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        for (int attempt = 0; attempt < 40; attempt++)
        {
            float x = MathF.Round(random.Range(start + 40f, end - 40f));
            float y = MathF.Round(RowY(zone, random));
            if (TryAddDedicated(zone, def, id, x, y, random, keepClear, reach) is { } index)
            {
                return index;
            }
        }

        if (zone.Kind == ZoneKind.Tunnel)
        {
            return null;
        }

        float[] rows = [CityMap.FloorTop + 19f, CityMap.FloorTop + 35f, CityMap.FloorTop + 40f];
        for (float x = start + 40f; x < end - 40f; x += 12f)
        {
            foreach (float y in rows)
            {
                if (TryAddDedicated(zone, def, id, MathF.Round(x), MathF.Round(y), random, keepClear, reach) is { } index)
                {
                    return index;
                }
            }
        }

        return null;
    }

    private static int? TryAddDedicated(ZoneInfo zone, StreetPropDef def, string id, float x, float y, SeededRandom random, List<float> keepClear, Reach reach)
    {
        if (!Fits(zone, def, x, y, keepClear) || (zone.Kind == ZoneKind.Street && !StreetPropContext.Fits(zone, id, x)))
        {
            return null;
        }

        Rect2 foot = Colliders.Of(def, new Vector2(x, y));
        if (def.Blocks)
        {
            zone.Blockers.Add(foot);
        }

        if (FindUse(zone, def, new Vector2(x, y), reach) is null)
        {
            if (def.Blocks)
            {
                zone.Blockers.Remove(foot);
            }

            return null;
        }

        zone.StreetProps.Add(new StreetProp { Id = id, Position = new Vector2(x, y), Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) });
        return zone.StreetProps.Count - 1;
    }

    private static float RowY(ZoneInfo zone, SeededRandom random)
    {
        if (zone.Kind == ZoneKind.Tunnel)
        {
            return random.Chance(0.5f) ? zone.Floor.Position.Y + random.Range(20f, 28f) : zone.Floor.End.Y - random.Range(6f, 10f);
        }

        return random.Chance(0.5f) ? CityMap.FloorTop + random.Range(14f, 24f) : CityMap.FloorTop + random.Range(28f, 42f);
    }

    private static bool Fits(ZoneInfo zone, StreetPropDef def, float x, float y, List<float> keepClear)
    {
        float half = def.Width / 2f;
        if (x - half < zone.Floor.Position.X + 20f || x + half > zone.Floor.End.X - 20f || y > zone.Floor.End.Y - 2f)
        {
            return false;
        }

        float gate = def.Blocks ? (def.FootWidth / 2f) + 38f : half + 6f;
        if (keepClear.Any(c => Math.Abs(c - x) < gate))
        {
            return false;
        }

        if (def.Blocks)
        {
            if (y > laneTop && y - def.FootDepth < laneBottom && zone.Kind == ZoneKind.Street)
            {
                return false;
            }

            if (DistrictStyles.Of(zone.District)?.FreeBand is { } band && zone.Kind == ZoneKind.Street && y > band.Top && y - def.FootDepth < band.Bottom)
            {
                return false;
            }

            Rect2 foot = Colliders.Of(def, new Vector2(x, y));
            if (zone.Blockers.Any(b => b.Grow(8f).Intersects(foot)))
            {
                return false;
            }
        }

        foreach (StreetProp other in zone.StreetProps)
        {
            StreetPropDef otherDef = StreetPropCatalog.Get(other.Id);
            if (otherDef.FootDepth == 0 && !otherDef.Blocks)
            {
                continue;
            }

            if (Math.Abs(other.Position.X - x) < half + (otherDef.Width / 2f) + 4f && Math.Abs(other.Position.Y - y) < 14f)
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Returns whether a whole body can stand at a point, so it is never in a slot too narrow to walk through.</summary>
    private static bool Clear(ZoneInfo zone, Vector2 point)
        => zone.CanStandBody(point, true);

    /// <summary>Returns a standable point next to a prop that can be walked to, in front of it, behind it or at its sides, or null when none is.</summary>
    private static Vector2? FindUse(ZoneInfo zone, StreetPropDef def, Vector2 foot, Reach reach)
    {
        float side = (def.FootWidth / 2f) + 8f;
        Vector2[] candidates =
        [
            new(foot.X, foot.Y + 10f),
            new(foot.X, foot.Y - def.FootDepth - (def.Blocks ? 8f : 4f)),
            new(foot.X - side, foot.Y - 2f),
            new(foot.X + side, foot.Y - 2f),
        ];
        foreach (Vector2 candidate in candidates)
        {
            Vector2 point = new(MathF.Round(candidate.X), MathF.Round(candidate.Y));
            if (Clear(zone, point) && reach.Contains(point))
            {
                return point;
            }
        }

        return null;
    }

    /// <summary>The walkable areas of a zone with their sizes, so a use point is never in a small pocket the player cannot walk out of. A large area counts even when rubble splits the street, since the rubble can be cleared.</summary>
    private sealed class Reach
    {
        private readonly ZoneInfo zone;

        private readonly int columns;

        private readonly int rows;

        private readonly int[] label;

        private readonly HashSet<int> large = [];

        public Reach(ZoneInfo zone)
        {
            this.zone = zone;
            columns = Math.Max(1, (int)Math.Ceiling(zone.Floor.Size.X / cell));
            rows = Math.Max(1, (int)Math.Ceiling(zone.Floor.Size.Y / cell));
            label = new int[columns * rows];
            int next = 0;
            Dictionary<int, int> sizes = [];
            Stack<int> open = new();
            for (int i = 0; i < label.Length; i++)
            {
                if (label[i] != 0 || !Walkable(i))
                {
                    continue;
                }

                next++;
                int size = 0;
                label[i] = next;
                open.Push(i);
                while (open.Count > 0)
                {
                    int current = open.Pop();
                    size++;
                    int cx = current % columns;
                    int cy = current / columns;
                    foreach ((int dx, int dy) in neighbours)
                    {
                        int nx = cx + dx;
                        int ny = cy + dy;
                        int neighbour = (ny * columns) + nx;
                        if (nx >= 0 && ny >= 0 && nx < columns && ny < rows && label[neighbour] == 0 && Walkable(neighbour))
                        {
                            label[neighbour] = next;
                            open.Push(neighbour);
                        }
                    }
                }

                sizes[next] = size;
            }

            large.UnionWith(sizes.Where(s => s.Value >= minCells).Select(s => s.Key));
        }

        /// <summary>Returns whether a point is in or beside a large walkable area.</summary>
        public bool Contains(Vector2 point)
        {
            int cx = (int)((point.X - zone.Floor.Position.X) / cell);
            int cy = (int)((point.Y - zone.Floor.Position.Y) / cell);
            for (int dy = -1; dy <= 1; dy++)
            {
                for (int dx = -1; dx <= 1; dx++)
                {
                    int x = cx + dx;
                    int y = cy + dy;
                    if (x < 0 || y < 0 || x >= columns || y >= rows || !large.Contains(label[(y * columns) + x]))
                    {
                        continue;
                    }

                    // Beside a large area only counts when a body can step from the point to that cell, not across a wall of props.
                    Vector2 centre = zone.Floor.Position + new Vector2((x + 0.5f) * cell, (y + 0.5f) * cell);
                    if ((dx == 0 && dy == 0) || Clear(zone, (point + centre) / 2f))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private bool Walkable(int index)
            => Clear(zone, zone.Floor.Position + new Vector2(((index % columns) + 0.5f) * cell, ((index / columns) + 0.5f) * cell));
    }
}
