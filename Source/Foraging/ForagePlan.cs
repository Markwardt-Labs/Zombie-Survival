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
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(seed, 8300, zone.Id);
            List<Vector2> taken = strays.Where(d => d.Zone == zone.Id).Select(d => d.Position).ToList();
            int ponds = Ponds(zone.District);
            for (int i = 0; i < ponds; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Pond, 36f, CityMap.FloorTop + 12, CityMap.FloorTop + 60, 70f);
            }

            int plants = Plants(zone.District);
            for (int i = 0; i < plants; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Plant, 18f, CityMap.FloorTop + 14, StreetPlacements.RoadTop - 4f, 80f);
            }

            int barrels = zone.District is District.Suburbs or District.Midtown ? 2 : 1;
            for (int i = 0; i < barrels; i++)
            {
                Add(sites, zone, taken, random, ForageKind.Barrel, 9f, CityMap.FloorTop + 14, CityMap.FloorTop + 44, 120f);
            }

            Uncover(sites, zone, strays, Fronts(zone, encounters[zone.Id]));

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

        AddWildPlants(sites, city, seed, strays, encounters);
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

    /// <summary>Returns the size of the picture of a plant on its site: an apple tree stands taller than a bed or a bush.</summary>
    public static (float Width, float Height) PlantSize(PlantKind plant)
        => plant == PlantKind.Apples ? (52f, 70f) : (30f, 26f);

    // The wild plants are placed after every older site of the city, from a stream of their own, so no older id or position moves and saves keep their picked plants.
    private static void AddWildPlants(List<ForageSite> sites, CityMap city, int seed, List<DogSpot> strays, ILookup<int, EncounterPlan> encounters)
    {
        // The first spots of the city take one of each, so no city is left without a kind and the recipes that need it.
        Queue<PlantKind> missing = new([PlantKind.Onions, PlantKind.Apples, PlantKind.Nettles]);
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(seed, 8310, zone.Id);
            List<(Vector2 Foot, float Width, float Height)> fronts = Fronts(zone, encounters[zone.Id]);
            List<Vector2> taken = [.. strays.Where(d => d.Zone == zone.Id).Select(d => d.Position), .. sites.Where(s => s.Zone == zone.Id).Select(s => s.Position)];
            int count = WildPlants(zone.District);
            NavGrid open = new(zone);
            List<Rect2> pieces = encounters[zone.Id].SelectMany(p => EncounterBlockers.Of(p, new EncounterState(p, []))).ToList();
            for (int i = 0; i < count; i++)
            {
                PlantKind plant = WildPlantFor(zone.District, random);
                plant = missing.Count > 0 ? missing.Peek() : plant;
                for (int attempt = 0; attempt < 48; attempt++)
                {
                    if (SpotFinder.Find(zone, random, 18f, CityMap.FloorTop + 14, StreetPlacements.RoadTop - 4f, taken, 80f, 200f, 20f) is not { } point || !Clear(zone, point, plant, fronts, encounters[zone.Id], sites))
                    {
                        continue;
                    }

                    ForageSite site = new() { Id = sites.Count + 1, Zone = zone.Id, Kind = ForageKind.Plant, Position = point, District = zone.District, Plant = plant };
                    if (CutsOff(zone, open, pieces, sites, encounters[zone.Id], site))
                    {
                        continue;
                    }

                    taken.Add(point);
                    missing.TryDequeue(out _);
                    sites.Add(site);
                    break;
                }
            }
        }
    }

    // Whether the bed of a new plant would split the walkable street: every gate, container, encounter spot and site that could be walked between before must still be, and the plant itself must be reachable from a gate.
    private static bool CutsOff(ZoneInfo zone, NavGrid open, List<Rect2> pieces, List<ForageSite> sites, IEnumerable<EncounterPlan> encounters, ForageSite added)
    {
        NavGrid before = open.WithBlockers([.. pieces, .. sites.Where(s => s.Zone == zone.Id).Select(ForageRules.Block).OfType<Rect2>()]);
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

    // Moves the sites of a street that stand behind something to the nearest free spot in view along the street. It runs after every site has been drawn and draws nothing, so the number of sites and the places of the ones in view do not change; a site with no such spot stays.
    private static void Uncover(List<ForageSite> sites, ZoneInfo zone, List<DogSpot> strays, List<(Vector2 Foot, float Width, float Height)> fronts, int first = 0)
    {
        for (int i = first; i < sites.Count; i++)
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
            if (InView(zone, site, yMin, yMax, taken, spacing, fronts) is { } point)
            {
                sites[i] = site with { Position = point };
            }
        }
    }

    private static Vector2? InView(ZoneInfo zone, ForageSite site, float yMin, float yMax, List<Vector2> taken, float spacing, List<(Vector2 Foot, float Width, float Height)> fronts)
    {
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
                    if (!Hidden(fronts, site.Kind, point) && !fronts.Any(f => Math.Abs(f.Foot.Y - point.Y) < 14f && Math.Abs(f.Foot.X - point.X) < (f.Width / 2f) + site.HalfWidth) && SpotFinder.Free(zone, point, site.HalfWidth, taken, spacing, 20f))
                    {
                        return point;
                    }
                }
            }
        }

        return null;
    }
}
