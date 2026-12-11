namespace Markwardt.ZombieSurvival;

/// <summary>Plans the foraging places of the streets: ponds, bushes, herb patches and mushroom logs, wrecked cars and rain barrels. Seeded, so every machine agrees and nothing about the places is sent.</summary>
public static class ForagePlan
{
    /// <summary>The most wrecks a street offers for stripping.</summary>
    public static readonly int MaxWrecks = 5;

    // The farthest to the side a prop can stand from a site and still cover it.
    private static readonly float coverReach = 120f;

    private static readonly string[] wreckProps = ["car_sedan", "car_van", "car_wreck", "truck"];

    /// <summary>Returns every site of the city, numbered from one.</summary>
    public static List<ForageSite> Plan(CityMap city, int seed)
    {
        List<ForageSite> sites = [];
        List<DogSpot> strays = DogPlanner.Plan(city, seed);
        ILookup<int, EncounterPlan> encounters = city.PlannedEncounters.ToLookup(p => p.Zone);

        // Each street is asked many times over, so what stands in it is sorted and drawn once.
        Dictionary<int, StreetGround> streets = city.Zones.Where(z => z.Kind == ZoneKind.Street).ToDictionary(z => z.Id, z => new StreetGround(new SpotField(z), Fronts(z, encounters[z.Id])));
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SpotField field = streets[zone.Id].Field;
            SeededRandom random = SeededRandom.From(seed, 8300, zone.Id);
            List<Vector2> taken = strays.Where(d => d.Zone == zone.Id).Select(d => d.Position).ToList();
            int ponds = Ponds(zone.District);
            for (int i = 0; i < ponds; i++)
            {
                Add(sites, zone, field, taken, random, ForageKind.Pond, 36f, CityMap.FloorTop + 12, CityMap.FloorTop + 60, 70f);
            }

            int plants = Plants(zone.District);
            for (int i = 0; i < plants; i++)
            {
                Add(sites, zone, field, taken, random, ForageKind.Plant, 18f, CityMap.FloorTop + 14, StreetPlacements.RoadTop - 4f, 80f);
            }

            int barrels = zone.District is District.Suburbs or District.Midtown ? 2 : 1;
            for (int i = 0; i < barrels; i++)
            {
                Add(sites, zone, field, taken, random, ForageKind.Barrel, 9f, CityMap.FloorTop + 14, CityMap.FloorTop + 44, 120f);
            }

            Uncover(sites, zone, strays, streets[zone.Id]);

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

        Dictionary<int, NavGrid> grids = city.Zones.Where(z => z.Kind == ZoneKind.Street).ToDictionary(z => z.Id, z => new NavGrid(z));
        AddWildPlants(sites, city, seed, strays, encounters, grids, streets);
        AddGardens(sites, city, seed, strays, encounters, grids, streets);
        Uncrowd(sites, city, strays, encounters, grids, streets);
        AddRoofGardens(sites, city, seed);
        AddFloods(sites, city, seed, strays, encounters, streets);
        return sites;
    }

    /// <summary>Returns how many wild plant sites (onions, apple trees and nettles) a street has on top of the others.</summary>
    public static int WildPlants(District district)
        => district switch
        {
            District.Suburbs or District.OldTown => 3,
            District.Downtown or District.Military => 1,
            _ => 2,
        };

    /// <summary>Returns which wild plant grows at a site: apple trees in the gardens, nettles in the damp and the neglected, onions in old beds.</summary>
    public static PlantKind WildPlantFor(District district, SeededRandom random)
    {
        float[] weights = district switch
        {
            District.Suburbs => [3f, 5f, 2f],
            District.OldTown => [3f, 4f, 3f],
            District.Midtown or District.Medical => [4f, 3f, 3f],
            District.Waterfront => [3f, 1f, 5f],
            _ => [3f, 1f, 5f],
        };
        return PlantKind.Onions + random.Weighted(weights);
    }

    /// <summary>Returns how many old garden beds (pumpkins, tomatoes, sweetcorn and vines) a street has on top of the other sites.</summary>
    public static int GardenBeds(District district)
        => district is District.Suburbs or District.OldTown or District.Midtown ? 3 : 2;

    /// <summary>Returns what grows in a garden bed: pumpkins and tomatoes in the back gardens, sweetcorn in the open plots, vines on the old walls and the water front.</summary>
    public static PlantKind GardenFor(District district, SeededRandom random)
    {
        float[] weights = district switch
        {
            District.Suburbs => [4f, 4f, 3f, 1f],
            District.Midtown or District.Medical => [3f, 4f, 2f, 2f],
            District.OldTown => [2f, 2f, 1f, 5f],
            District.Waterfront => [1f, 3f, 2f, 4f],
            _ => [3f, 2f, 4f, 1f],
        };
        return PlantKind.Pumpkins + random.Weighted(weights);
    }

    /// <summary>Returns the size of the picture of a plant on its site: an apple tree stands taller than a bed or a bush, and the garden crops are broader or taller than the wild ones.</summary>
    public static (float Width, float Height) PlantSize(PlantKind plant)
        => plant switch
        {
            PlantKind.Apples => (52f, 70f),
            PlantKind.Pumpkins => (44f, 24f),
            PlantKind.Tomatoes => (36f, 40f),
            PlantKind.Sweetcorn => (40f, 50f),
            PlantKind.Grapes => (46f, 48f),
            _ => (30f, 26f),
        };

    // The wild plants are placed after every older site of the city, from a stream of their own, so no older id or position moves and saves keep their picked plants.
    private static void AddWildPlants(List<ForageSite> sites, CityMap city, int seed, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters, Dictionary<int, NavGrid> grids, Dictionary<int, StreetGround> streets)
        => Grow(sites, city, seed, strays, encounters, grids, streets, 8310, [PlantKind.Onions, PlantKind.Apples, PlantKind.Nettles], WildPlants, WildPlantFor, false);

    // The garden crops come after them, from their own stream, for the same reason.
    private static void AddGardens(List<ForageSite> sites, CityMap city, int seed, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters, Dictionary<int, NavGrid> grids, Dictionary<int, StreetGround> streets)
        => Grow(sites, city, seed, strays, encounters, grids, streets, 8320, [PlantKind.Pumpkins, PlantKind.Tomatoes, PlantKind.Sweetcorn, PlantKind.Grapes], GardenBeds, GardenFor, true);

    private static void Grow(List<ForageSite> sites, CityMap city, int seed, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters, Dictionary<int, NavGrid> grids, Dictionary<int, StreetGround> streets, int stream, PlantKind[] kinds, Func<District, int> countOf, Func<District, SeededRandom, PlantKind> pick, bool sweep)
    {
        // The first spots of the city take one of each, so no city is left without a kind and the recipes that need it.
        Queue<PlantKind> missing = new(kinds);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(seed, stream, zone.Id);
            (SpotField field, List<(Vector2 Foot, float Width, float Height)> fronts) = streets[zone.Id];
            List<Vector2> taken = [.. strays.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. sites.Where(s => s.Zone == zone.Id).Select(s => s.Position)];
            int count = countOf(zone.District);
            NavGrid open = grids[zone.Id];
            List<Rect2> pieces = encounters[zone.Id].SelectMany(p => EncounterBlockers.Of(p, new EncounterState(p, []))).ToList();

            // The walkable street with everything placed so far, worked out again only once a bed has been added.
            NavGrid? before = null;
            for (int i = 0; i < count; i++)
            {
                PlantKind plant = pick(zone.District, random);
                plant = missing.Count > 0 ? missing.Peek() : plant;
                IEnumerable<Vector2> spots = sweep ? Along(zone, field, random, PlantSize(plant).Width / 2f, taken) : Scattered(field, random, taken);
                foreach (Vector2 point in spots)
                {
                    if (!Clear(zone, point, plant, fronts, encounters[zone.Id], sites))
                    {
                        continue;
                    }

                    ForageSite site = new() { Id = sites.Count + 1, Zone = zone.Id, Kind = ForageKind.Plant, Position = point, District = zone.District, Plant = plant };
                    before ??= open.WithBlockers([.. pieces, .. sites.Where(s => s.Zone == zone.Id).Select(ForageRules.Block).OfType<Rect2>()]);
                    if (CutsOff(zone, before, sites, encounters[zone.Id], site))
                    {
                        continue;
                    }

                    taken.Add(point);
                    missing.TryDequeue(out _);
                    sites.Add(site);
                    before = null;
                    break;
                }
            }
        }
    }

    // Away from the Waterfront a burst main has left one pool to a district, numbered after every older site from a stream of its own.
    private static void AddFloods(List<ForageSite> sites, CityMap city, int seed, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters, Dictionary<int, StreetGround> streets)
    {
        ILookup<int, Vector2> markers = Markers(city);
        foreach (IGrouping<District, ZoneInfo> district in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.District != District.Waterfront).GroupBy(z => z.District))
        {
            foreach (ZoneInfo zone in district)
            {
                (SpotField field, List<(Vector2 Foot, float Width, float Height)> fronts) = streets[zone.Id];
                SeededRandom random = SeededRandom.From(seed, 8340, zone.Id);
                List<Vector2> taken = [.. strays.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. sites.Where(s => s.Zone == zone.Id).Select(s => s.Position)];
                float half = 38f;
                float from = 240f;
                float span = zone.Width - (from * 2f);
                float start = random.Range(0f, span);
                Vector2? first = null;
                for (float walked = 0f; walked < span && first == null; walked += 14f)
                {
                    float x = MathF.Round(from + ((start + walked) % span));
                    for (float y = CityMap.FloorTop + 20; y <= CityMap.FloorTop + 68 && first == null; y += 4f)
                    {
                        Vector2 point = new(x, y);
                        if (field.Free(point, half, taken, 50f, 30f)
                            && Fits(point)
                            && !fronts.Any(f => Math.Abs(f.Foot.X - x) < (f.Width / 2f) + half - 4f && f.Foot.Y > y - 26f && f.Foot.Y < y + 8f))
                        {
                            first = point;
                        }
                    }
                }

                bool Fits(Vector2 point)
                    => !Hidden(fronts, ForageKind.Pond, point)
                        && !Crowded(half, point, encounters[zone.Id], markers[zone.Id])
                        && !sites.Any(s => s.Zone == zone.Id && Math.Abs(s.Position.X - point.X) < s.HalfWidth + half + 2f && Math.Abs(s.Position.Y - point.Y) < 40f)
                        && !zone.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - point.X) < g.HalfWidth + half);

                if (first is { } found)
                {
                    // The first fitting spot decides that the district gets its pool; the pool then lies where the least stands over it. Flat things on the ground do no harm over the water.
                    List<(Vector2 Foot, float Width, float Height)> cover = [.. fronts.Where(f => f.Height > 12f && !zone.StreetProps.Any(p => p.Position == f.Foot && StreetPropCatalog.IsDecal(p.Id)))];
                    Vector2 spot = Uncovered(zone, cover, found, from, Fits);
                    sites.Add(new ForageSite { Id = sites.Count + 1, Zone = zone.Id, Kind = ForageKind.Pond, Position = spot, District = zone.District, Flooded = true });
                    break;
                }
            }
        }
    }

    // The spot of a street, nearest to a pool's first one, that the least is drawn over. A pool blocks nobody, so it may lie wherever there is room to see it.
    private static Vector2 Uncovered(ZoneInfo zone, List<(Vector2 Foot, float Width, float Height)> cover, Vector2 first, float from, Func<Vector2, bool> fits)
    {
        Vector2 best = first;
        float least = CoverOf(cover, first);
        for (float away = 0f; away <= zone.Width && least > 0f; away += 10f)
        {
            foreach (float x in new[] { first.X + away, first.X - away })
            {
                for (float y = CityMap.FloorTop + 20; y <= CityMap.FloorTop + 68 && least > 0f; y += 4f)
                {
                    Vector2 point = new(x, y);
                    if (x >= from && x <= zone.Width - from && CoverOf(cover, point) < least && zone.CanStand(point) && zone.CanStand(point + new Vector2(0f, 16f)) && !zone.Gates.Any(g => g.Side.IsHorizontalEdge && Math.Abs(g.Position - x) < g.HalfWidth + 38f) && fits(point))
                    {
                        (best, least) = (point, CoverOf(cover, point));
                    }
                }
            }
        }

        return best;
    }

    /// <summary>Returns the area, in square pixels, of what is drawn over the water of a pool at a foot and the bank where its catch lies: a pool lies flat under everything that stands beside or in front of it.</summary>
    public static float CoverOf(IReadOnlyList<(Vector2 Foot, float Width, float Height)> fronts, Vector2 pool)
    {
        float area = 0f;
        foreach ((Vector2 foot, float width, float height) in fronts)
        {
            if (foot.Y > pool.Y - 18f)
            {
                float across = Math.Min(foot.X + (width / 2f), pool.X + 38f) - Math.Max(foot.X - (width / 2f), pool.X - 38f);
                float down = Math.Min(foot.Y, pool.Y + 6f) - Math.Max(foot.Y - height, pool.Y - 18f);
                area += Math.Max(0f, across) * Math.Max(0f, down);
            }
        }

        return area;
    }

    private static ILookup<int, Vector2> Markers(CityMap city)
        => ContractSites.Plan(city, city.PlannedEncounters).Values.SelectMany(v => v).Select(s => (s.Zone, Point: new Vector2(s.X, s.Y)))
            .Concat(city.Packs.Select(p => (p.Zone, Point: p.Den)))
            .ToLookup(m => m.Zone, m => m.Point);

    /// <summary>Returns the chance that a roof has an old garden bed: more where people grew things.</summary>
    public static float RoofGardenChance(District district)
        => district is District.Suburbs or District.OldTown or District.Midtown ? 0.24f : 0.15f;

    // The streets have little room left, so more beds grow up on the roofs, out of everyone's way. They come after every street site, from their own stream.
    private static void AddRoofGardens(List<ForageSite> sites, CityMap city, int seed)
    {
        foreach (ZoneInfo roof in city.Zones.Where(z => z.IsRoof && !city.Buildings[z.BuildingId].IsManor))
        {
            SeededRandom random = SeededRandom.From(seed, 8330, roof.Id);
            if (!random.Chance(RoofGardenChance(roof.District)))
            {
                continue;
            }

            PlantKind plant = GardenFor(roof.District, random);
            (float width, float height) = PlantSize(plant);
            SpotField field = new(roof);
            IEnumerable<EncounterPlan> encounters = city.PlannedEncounters.Where(p => p.Zone == roof.Id);
            List<(Vector2 Foot, float Width, float Height)> fronts = Fronts(roof, encounters);

            // A bed stands taller than its foot, so the back rows are left to the parapet.
            float top = roof.Floor.Position.Y + height - 8f;
            NavGrid? before = null;
            for (int attempt = 0; attempt < 80; attempt++)
            {
                Vector2 point = new(MathF.Round(random.Range(roof.Floor.Position.X + width, roof.Floor.End.X - width)), MathF.Round(random.Range(top, roof.Floor.End.Y - 20f)));
                if (!field.Free(point, width / 2f, [], 0f) || roof.Gates.Any(g => roof.Arrival(g).DistanceTo(point) < 90f) || !Clear(roof, point, plant, fronts, encounters, sites))
                {
                    continue;
                }

                ForageSite site = new() { Id = sites.Count + 1, Zone = roof.Id, Kind = ForageKind.Plant, Position = point, District = roof.District, Plant = plant };
                before ??= new NavGrid(roof);
                if (CutsOff(roof, before, sites, encounters, site))
                {
                    continue;
                }

                sites.Add(site);
                break;
            }
        }
    }

    // Up to 48 spots at random, which is how the wild plants have always been placed.
    private static IEnumerable<Vector2> Scattered(SpotField field, SeededRandom random, List<Vector2> taken)
    {
        for (int attempt = 0; attempt < 48; attempt++)
        {
            if (field.Find(random, 18f, CityMap.FloorTop + 14, StreetPlacements.RoadTop - 4f, taken, 80f, 200f, 20f) is { } point)
            {
                yield return point;
            }
        }
    }

    // Every free spot of the sidewalk in turn, from a random start along the street: the streets are crowded by the time the gardens are placed, and random tries would miss most of the room that is left.
    private static IEnumerable<Vector2> Along(ZoneInfo zone, SpotField field, SeededRandom random, float halfWidth, List<Vector2> taken)
    {
        float from = 200f;
        float span = zone.Width - 400f;
        float start = random.Range(0f, span);
        for (float walked = 0f; walked < span; walked += 12f)
        {
            float x = MathF.Round(from + ((start + walked) % span));
            for (float y = CityMap.FloorTop + 14; y <= StreetPlacements.RoadTop - 4f; y += 6f)
            {
                Vector2 point = new(x, y);
                if (field.Free(point, halfWidth, taken, 56f, 20f))
                {
                    yield return point;
                }
            }
        }
    }

    // Whether the bed of a new plant would split the walkable street: every gate, container, encounter spot and site that could be walked between before must still be, and the plant itself must be reachable from a gate.
    private static bool CutsOff(ZoneInfo zone, NavGrid before, List<ForageSite> sites, IEnumerable<EncounterPlan> encounters, ForageSite added)
    {
        NavGrid after = before.WithBlockers([ForageRules.Block(added)!.Value]);
        List<Vector2> gates = zone.Gates.Select(g => zone.Standing(g) + (g.Side.Inward * 6f)).ToList();
        IEnumerable<Vector2> points = gates
            .Concat(zone.Containers.Select(c => c.UsePoint))
            .Concat(encounters.SelectMany(p => p.Spots).Select(s => s.Point))
            .Concat(sites.Where(s => s.Zone == zone.Id && ForageRules.Block(s) != null).Select(s => s.Position + new Vector2(0f, 12f)));
        foreach (IGrouping<int, Vector2> region in points.GroupBy(before.Region).Where(g => g.Key > 0))
        {
            if (region.Select(after.Region).Distinct().Count() > 1)
            {
                return true;
            }
        }

        int front = after.Region(added.Position + new Vector2(0f, 12f));
        return front <= 0 || !gates.Any(g => after.Region(g) == front);
    }

    // A wild plant must be in view, must not stand over anything behind it (a prop, a container, another site or a door) and must leave every encounter spot free.
    private static bool Clear(ZoneInfo zone, Vector2 point, PlantKind plant, List<(Vector2 Foot, float Width, float Height)> fronts, IEnumerable<EncounterPlan> encounters, List<ForageSite> sites)
    {
        (float width, float height) = PlantSize(plant);
        if (Hidden(fronts, ForageKind.Plant, point) || fronts.Any(f => Math.Abs(f.Foot.X - point.X) < (f.Width + width) / 2f && f.Foot.Y > point.Y - height && f.Foot.Y < point.Y + 20f))
        {
            return false;
        }

        if (zone.Gates.Any(g => g.Side == GateSide.North && Math.Abs(g.Position - point.X) < g.HalfWidth + (width / 2f)))
        {
            return false;
        }

        if (sites.Any(s => s.Zone == zone.Id && Math.Abs(s.Position.X - point.X) < s.HalfWidth + (width / 2f) + 4f))
        {
            return false;
        }

        Rect2 ground = Colliders.Foot(point.X, point.Y, 28f, 8f).Grow(14f);
        return !encounters.Any(p => p.Spots.Any(s => ground.HasPoint(s.Point)));
    }

    /// <summary>Returns how many ponds a street has: a few at the water of the Waterfront and none anywhere else, where a pond would not make sense on a street.</summary>
    public static int Ponds(District district)
        => district == District.Waterfront ? 3 : 0;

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

    /// <summary>Returns everything of a street that is drawn at a foot and can stand in front of a site: its props and the pieces of its encounters, such as a stopped bus.</summary>
    public static List<(Vector2 Foot, float Width, float Height)> Fronts(ZoneInfo zone, IEnumerable<EncounterPlan> encounters)
    {
        List<(Vector2 Foot, float Width, float Height)> fronts = [];
        foreach (StreetProp prop in zone.StreetProps)
        {
            if (StreetPropCatalog.TryGet(prop.Id, out StreetPropDef? def))
            {
                fronts.Add((prop.Position, def.Width, def.Height));
            }
        }

        foreach (EncounterPlan plan in encounters)
        {
            foreach (EncounterSprite sprite in EncounterRegistry.Of(plan.Kind).Draw(plan, new EncounterState(plan, [])).Sprites)
            {
                if (sprite.Canvas is { } canvas)
                {
                    fronts.Add((sprite.Foot, canvas.Width, canvas.Height));
                }
                else if (StreetPropCatalog.TryGet(sprite.Prop, out StreetPropDef? def))
                {
                    fronts.Add((sprite.Foot, def.Width, def.Height));
                }
            }
        }

        return fronts;
    }

    /// <summary>Returns whether a pond, plant site or rain barrel at a foot would be hidden behind something drawn in front of it, such as a parked bus, a stall or a sign.</summary>
    public static bool Hidden(List<(Vector2 Foot, float Width, float Height)> fronts, ForageKind kind, Vector2 foot)
    {
        (float width, float height) = kind switch
        {
            ForageKind.Pond => (72f, 22f),
            ForageKind.Barrel => (18f, 30f),
            _ => (30f, 26f),
        };
        foreach ((Vector2 front, float frontWidth, float frontHeight) in fronts)
        {
            if (Math.Abs(front.X - foot.X) < coverReach && LairPlan.Covers(front, frontWidth, frontHeight, foot, width, height))
            {
                return true;
            }
        }

        return false;
    }

    private static void Add(List<ForageSite> sites, ZoneInfo zone, SpotField field, List<Vector2> taken, SeededRandom random, ForageKind kind, float halfWidth, float yMin, float yMax, float spacing, float gateClearance = 100f)
    {
        Vector2? point = field.Find(random, halfWidth, yMin, yMax, taken, spacing, 200f, gateClearance) ?? field.Find(random, halfWidth, yMin, yMax, taken, spacing, 200f, 20f);
        if (point == null)
        {
            return;
        }

        taken.Add(point.Value);
        PlantKind plant = kind == ForageKind.Plant ? PlantFor(zone.District, random) : PlantKind.Berries;
        sites.Add(new ForageSite { Id = sites.Count + 1, Zone = zone.Id, Kind = kind, Position = point.Value, District = zone.District, Plant = plant });
    }

    // Moves the sites of a street that stand behind something to the nearest free spot in view along the street. It runs after every site has been drawn and draws nothing, so the number of sites and the places of the ones in view do not change; a site with no such spot stays.
    private static void Uncover(List<ForageSite> sites, ZoneInfo zone, List<DogSpot> strays, StreetGround street)
    {
        List<(Vector2 Foot, float Width, float Height)> fronts = street.Fronts;
        for (int i = 0; i < sites.Count; i++)
        {
            ForageSite site = sites[i];
            if (site.Zone != zone.Id || !Hidden(fronts, site.Kind, site.Position))
            {
                continue;
            }

            List<Vector2> taken = [.. strays.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. sites.Where(o => o.Zone == zone.Id && o.Id != site.Id).Select(o => o.Position)];
            float spacing = site.Kind switch { ForageKind.Pond => 70f, ForageKind.Barrel => 120f, _ => 80f };
            float yMax = site.Kind switch { ForageKind.Pond => CityMap.FloorTop + 60, ForageKind.Barrel => CityMap.FloorTop + 44, _ => StreetPlacements.RoadTop - 4f };
            float yMin = site.Kind == ForageKind.Pond ? CityMap.FloorTop + 12 : CityMap.FloorTop + 14;
            if (InView(zone, street, site, yMin, yMax, taken, spacing) is { } point)
            {
                sites[i] = site with { Position = point };
            }
        }
    }

    /// <summary>Returns whether a site at a point stands in something placed by another system: a piece or a spot of a street encounter, a job spot or a dog den.</summary>
    public static bool Crowded(float halfWidth, Vector2 point, IEnumerable<EncounterPlan> encounters, IEnumerable<Vector2> markers)
    {
        foreach (Vector2 marker in markers)
        {
            if (Math.Abs(marker.X - point.X) < halfWidth + 22f && Math.Abs(marker.Y - point.Y) < 14f)
            {
                return true;
            }
        }

        foreach (EncounterPlan plan in encounters)
        {
            if (Math.Abs(plan.Anchor.X - point.X) > 260f)
            {
                continue;
            }

            if (plan.Spots.Any(s => Math.Abs(s.Point.X - point.X) < halfWidth + 6f && Math.Abs(s.Point.Y - point.Y) < 10f)
                || StagedGround.Pieces(plan).Any(p => point.X + halfWidth > p.Left + 2f && point.X - halfWidth < p.Right - 2f && Math.Abs(p.Foot - point.Y) <= StagedGround.Depth))
            {
                return true;
            }
        }

        return false;
    }

    // Moves the sites that stand in an encounter, a job spot or a den to the nearest free spot in view. Like Uncover it runs once every site has been drawn and draws nothing, so no site is renumbered and saves keep what they picked.
    private static void Uncrowd(List<ForageSite> sites, CityMap city, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters, Dictionary<int, NavGrid> grids, Dictionary<int, StreetGround> streets)
    {
        ILookup<int, Vector2> markers = Markers(city);
        for (int i = 0; i < sites.Count; i++)
        {
            ForageSite site = sites[i];
            if (site.Kind == ForageKind.Wreck || !streets.TryGetValue(site.Zone, out StreetGround? street) || !Crowded(site.HalfWidth, site.Position, encounters[site.Zone], markers[site.Zone]))
            {
                continue;
            }

            ZoneInfo zone = city.Zones[site.Zone];
            List<Vector2> taken = [.. strays.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. sites.Where(o => o.Zone == zone.Id && o.Id != site.Id).Select(o => o.Position)];
            float yMax = site.Kind switch { ForageKind.Pond => CityMap.FloorTop + 60, ForageKind.Barrel => CityMap.FloorTop + 44, _ => StreetPlacements.RoadTop - 4f };
            float yMin = site.Kind == ForageKind.Pond ? CityMap.FloorTop + 12 : CityMap.FloorTop + 14;
            NavGrid before = grids[zone.Id].WithBlockers([.. encounters[zone.Id].SelectMany(p => EncounterBlockers.Of(p, new EncounterState(p, []))), .. sites.Where(o => o.Zone == zone.Id && o.Id != site.Id).Select(ForageRules.Block).OfType<Rect2>()]);
            float spacing = site.Kind switch { ForageKind.Pond => 70f, ForageKind.Barrel => 120f, _ => 56f };
            bool Accepts(Vector2 candidate)
                => !Crowded(site.HalfWidth, candidate, encounters[zone.Id], markers[zone.Id])
                    && (ForageRules.Block(site with { Position = candidate }) == null || !CutsOff(zone, before, sites, encounters[zone.Id], site with { Position = candidate }));

            // A crowded street gives up the usual room between sites before it leaves one in an encounter.
            if ((InView(zone, street, site, yMin, yMax, taken, spacing, Accepts) ?? InView(zone, street, site, yMin, yMax, taken, site.HalfWidth * 2f, Accepts)) is { } found)
            {
                sites[i] = site with { Position = found };
            }
        }
    }

    private static Vector2? InView(ZoneInfo zone, StreetGround street, ForageSite site, float yMin, float yMax, List<Vector2> taken, float spacing, Func<Vector2, bool>? accepts = null)
    {
        (SpotField field, List<(Vector2 Foot, float Width, float Height)> fronts) = street;
        for (float away = 8f; away <= zone.Width; away += 8f)
        {
            foreach (float x in new[] { site.Position.X + away, site.Position.X - away })
            {
                if (x < 200f || x > zone.Width - 200f)
                {
                    continue;
                }

                for (float y = MathF.Ceiling(yMin); y <= yMax; y += 4f)
                {
                    Vector2 point = new(x, y);
                    if (!Hidden(fronts, site.Kind, point) && !fronts.Any(f => Math.Abs(f.Foot.Y - point.Y) < 14f && Math.Abs(f.Foot.X - point.X) < (f.Width / 2f) + site.HalfWidth) && field.Free(point, site.HalfWidth, taken, spacing, 20f) && (accepts == null || accepts(point)))
                    {
                        return point;
                    }
                }
            }
        }

        return null;
    }

    // What a street holds that a new site must keep clear of and stay in view past.
    private sealed record StreetGround(SpotField Field, List<(Vector2 Foot, float Width, float Height)> Fronts);
}
