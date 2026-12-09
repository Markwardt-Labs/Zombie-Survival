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

        return sites;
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
    private static void Uncover(List<ForageSite> sites, ZoneInfo zone, List<DogSpot> strays, List<(Vector2 Foot, float Width, float Height)> fronts)
    {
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
