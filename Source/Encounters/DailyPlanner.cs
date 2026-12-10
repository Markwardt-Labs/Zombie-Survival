namespace Markwardt.ZombieSurvival;

/// <summary>Sets out the happenings of each day: at most one to a street, of a kind its district knows, at one of the places of the street that stay clear for them. Everything comes from the generated city, the seed and the day, so every machine sets out the same ones whatever has happened since.</summary>
public static class DailyPlanner
{
    /// <summary>Gets the index of the happening of day 0; the day is added to it, so each day's happening has a key of its own and what was done on one day does not carry over.</summary>
    public static readonly int IndexBase = 10000;

    /// <summary>Gets the share of days on which a street has a happening.</summary>
    public static readonly float Share = 0.8f;

    private static readonly float step = 16f;

    // Where on the sidewalk a happening may stand, tried in turn: all of them leave the spot in front of it above the lane.
    private static readonly float[] depths = [30f, 22f, 38f, 44f];

    private static readonly int kindStream = 9980;

    private static readonly int dayStream = 9981;

    private static readonly int siteStream = 9982;

    private static readonly float apart = 200f;

    private static readonly float crowded = 0.5f;

    // How far past the side of the view a piece or what moves over it can still be seen.
    private static readonly float sightMargin = 64f;

    // How near along the street and across it something set down counts as standing on a happening.
    private static readonly float coverWidth = 40f;

    private static readonly float coverDepth = 22f;

    // How far below a happening its spot lies.
    private static readonly float spotDrop = 8f;

    /// <summary>Returns whether an encounter is a happening of a day.</summary>
    public static bool IsDaily(EncounterPlan plan)
        => plan.Index >= IndexBase;

    /// <summary>Returns whether a happening belongs to a day that is over.</summary>
    public static bool IsPast(EncounterPlan plan, int day)
        => IsDaily(plan) && plan.Index != IndexBase + day;

    /// <summary>Returns whether something set down during play stands where a happening would: the sites are kept from what was generated only, so a box or a cart can be on one.</summary>
    public static bool Covered(EncounterPlan plan, IEnumerable<(int Zone, Vector2 Position)> things)
        => IsDaily(plan) && things.Any(t => t.Zone == plan.Zone && Math.Abs(t.Position.X - plan.Anchor.X) < coverWidth && Math.Abs(t.Position.Y - plan.Anchor.Y) < coverDepth);

    /// <summary>Returns whether a happening can be on the screen of a player at an x of a street: the camera follows them but stops at the ends of the street for the standard view, so there it looks farther ahead of them, and a wider window shows more to both sides of it.</summary>
    public static bool InSight(float anchorX, float playerX, float streetWidth, float viewWidth)
        => Math.Abs(anchorX - CameraRules.Axis(streetWidth, playerX, CameraRules.ViewSize.X)) < (viewWidth / 2f) + sightMargin;

    /// <summary>Gets the most places a street keeps for its happenings.</summary>
    public static readonly int MaxSites = 5;

    /// <summary>Returns a few places of every street where a happening may stand: on the sidewalk, clear of doors, gates, rubble, containers, hazards, lasting encounters, foraging and anything standing, where a body can stand to use them. It reads only what was generated.</summary>
    /// <param name="city">The city.</param>
    /// <param name="taken">Places of other generated things to keep clear of, such as forage sites.</param>
    /// <param name="ignored">Blockers that came to be during play, which must not count: every machine has to keep the same places.</param>
    public static Dictionary<int, List<Vector2>> Sites(CityMap city, IReadOnlyList<(int Zone, Vector2 Position)> taken, IReadOnlySet<Rect2>? ignored = null)
    {
        Dictionary<int, List<Vector2>> all = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            float end = Math.Min(zone.Width - EncounterPlanner.EdgeMargin, zone.Id == 0 ? city.Manor.SpanX0 - 220f : zone.Width);

            // A street too crowded to keep the usual distances takes places closer to things rather than never having anything happen.
            List<Vector2> sites = Places(city, zone, end, 1f, taken, ignored);
            if (sites.Count == 0)
            {
                sites = Places(city, zone, end, crowded, taken, ignored);
            }

            SeededRandom.From(city.Seed, siteStream, zone.Id).Shuffle(sites);
            List<Vector2> kept = [];
            foreach (Vector2 site in sites)
            {
                if (kept.Count < MaxSites && kept.All(k => Math.Abs(k.X - site.X) >= apart))
                {
                    kept.Add(site);
                }
            }

            all[zone.Id] = kept;
        }

        return all;
    }

    /// <summary>Returns the kinds a district's streets go through, in the order of a street: its own signature kind comes round twice as often as the others.</summary>
    public static List<EncounterKind> Cycle(int seed, int zone, District district)
    {
        List<IEncounter> pool = [.. EncounterRegistry.All.Where(e => e is DailyEncounter && e.Weight(district) > 0f).OrderBy(e => e.Kind)];
        SeededRandom.From(seed, kindStream, zone).Shuffle(pool);
        IEncounter? signature = pool.FirstOrDefault(e => e.Weight(district) >= 3f);
        if (signature == null || pool.Count < 3)
        {
            return [.. pool.Select(e => e.Kind)];
        }

        List<EncounterKind> cycle = [.. pool.Where(e => e != signature).Select(e => e.Kind)];
        cycle.Insert(0, signature.Kind);
        cycle.Insert(2, signature.Kind);
        return cycle;
    }

    /// <summary>Sets out the happenings of a day.</summary>
    public static List<EncounterPlan> Plan(CityMap city, IReadOnlyDictionary<int, List<Vector2>> sites, int day)
    {
        List<EncounterPlan> plans = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            if (!sites.TryGetValue(zone.Id, out List<Vector2>? here) || here.Count == 0)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(city.Seed, dayStream, (zone.Id * 100000) + day);

            // The street a new game starts in always has one on the first day, so the days are seen to differ.
            bool happens = random.Chance(Share) || (day == 1 && zone.Id == city.StartZone);
            List<EncounterKind> cycle = Cycle(city.Seed, zone.Id, zone.District);
            if (!happens || cycle.Count == 0)
            {
                continue;
            }

            IEncounter rules = EncounterRegistry.Of(cycle[day % cycle.Count]);
            EncounterSite site = new(city, zone, IndexBase + day, 0f, [], new Lazy<NavGrid>(() => new NavGrid(zone)));
            EncounterPlan plan = site.NewPlan(rules.Kind, random);
            Vector2 anchor = here[random.Int(0, here.Count)];
            plans.Add(((DailyEncounter)rules).At(plan, anchor, random));
        }

        return plans;
    }

    // A door whose prompt would answer where a player stands to use the happening would take the key from it.
    private static bool DoorPromptCovers(ZoneInfo zone, GateInfo gate, Vector2 point)
    {
        float reach = point.X - gate.Position;
        return Math.Abs(reach) <= gate.HalfWidth + 40f && (zone.NearGate(gate, new Vector2(gate.Position, point.Y + spotDrop)) || zone.NearGate(gate, new Vector2(gate.Position, point.Y)));
    }

    private static List<Vector2> Places(CityMap city, ZoneInfo zone, float end, float room, IReadOnlyList<(int Zone, Vector2 Position)> taken, IReadOnlySet<Rect2>? ignored)
    {
        List<Vector2> places = [];
        for (float x = EncounterPlanner.EdgeMargin; x < end; x += step)
        {
            foreach (float depth in depths)
            {
                Vector2 point = new(x, CityMap.FloorTop + depth);
                if (Clear(city, zone, point, room, taken) && Standable(zone, point, ignored))
                {
                    places.Add(point);
                    break;
                }
            }
        }

        return places;
    }

    // A body has to fit on the spot in front of the happening, and on those of the pieces beside it.
    private static bool Standable(ZoneInfo zone, Vector2 point, IReadOnlySet<Rect2>? ignored)
    {
        Vector2[] spots = [point + new Vector2(0f, spotDrop), point + new Vector2(14f, spotDrop)];
        return zone.Blockers.Where(b => ignored == null || !ignored.Contains(b)).Select(zone.BodyReach).All(reach => !spots.Any(s => reach.HasPoint(s)));
    }

    private static bool Clear(CityMap city, ZoneInfo zone, Vector2 point, float room, IReadOnlyList<(int Zone, Vector2 Position)> taken)
    {
        float x = point.X;
        if (!zone.Floor.HasPoint(point + new Vector2(-40f, 0f)) || !zone.Floor.HasPoint(point + new Vector2(40f, 10f)))
        {
            return false;
        }

        if (zone.Id == city.StartZone && Math.Abs(x - city.Start.X) < 300f)
        {
            return false;
        }

        if (zone.Gates.Any(g => g.Side.IsHorizontalEdge && (Math.Abs(g.Position - x) < g.HalfWidth + (24f * room) || DoorPromptCovers(zone, g, point)))
            || city.Buildings.Any(b => b.Street == zone.Id && Math.Abs(b.DoorX - x) < 28f * room)
            || city.Rubble.Any(r => r.Zone == zone.Id && Math.Abs(r.X - x) < 100f * room))
        {
            return false;
        }

        if (city.PlannedEncounters.Any(e => e.Zone == zone.Id && (Math.Abs(e.Anchor.X - x) < 80f * room || e.Points.Values.Any(p => Math.Abs(p.X - x) < 44f * room)))
            || city.StreetHazards.Spills.Any(s => s.Zone == zone.Id && Math.Abs(s.Position.X - x) < s.Radius + (24f * room))
            || city.StreetHazards.Glass.Any(g => g.Zone == zone.Id && Math.Abs(g.Position.X - x) < 52f * room)
            || zone.Containers.Any(c => Math.Abs(c.UsePoint.X - x) < 32f * room && c.UsePoint.Y < point.Y + 40f)
            || taken.Any(t => t.Zone == zone.Id && Math.Abs(t.Position.X - x) < 30f && Math.Abs(t.Position.Y - point.Y) < 40f))
        {
            return false;
        }

        // Anything that stands beside or just in front of the place would hide it or crowd it.
        return !zone.StreetProps.Any(p =>
        {
            StreetPropDef def = StreetPropCatalog.Get(p.Id);
            return (def.Blocks || def.FootDepth > 0 || def.Height >= 20 || p.Id == "fallen_cables") && Math.Abs(p.Position.X - x) < (def.Width / 2f) + (16f * room) && p.Position.Y > point.Y - 12f && p.Position.Y < point.Y + 24f;
        });
    }
}
