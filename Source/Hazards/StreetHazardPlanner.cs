namespace Markwardt.ZombieSurvival;

/// <summary>Picks the hazards of a city from a random stream of its own, so nothing the city generates moves: which parked cars still have a live alarm, where fuel has leaked and where glass lies.</summary>
public static class StreetHazardPlanner
{
    /// <summary>Gets the parked vehicles that may have a live alarm: none of the wrecks and burned out shells.</summary>
    public static IReadOnlyCollection<string> CarIds { get; } =
    [
        "car_sedan", "car_van", "truck", "taxi", "police_car", "police_cruiser_suv", "paramedic_suv", "scout_car", "delivery_van", "police_van", "ambulance", "ambulance_boxy", "mail_truck", "ice_cream_truck",
        "box_truck", "pickup", "stake_pickup", "family_minivan", "station_wagon", "hearse", "shuttle_minibus", "reefer_truck", "camper_pickup",
    ];

    private static readonly float carSpacing = 650f;

    private static readonly float gateClearance = 34f;

    private static readonly float gateDepth = 54f;

    public static StreetHazardPlan Plan(CityMap city)
    {
        List<LiveCar> cars = [];
        List<FuelSpill> spills = [];
        List<GlassPatch> glass = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(city.Seed, 9910, zone.Id);
            bool start = zone.Id == city.StartZone;

            // Nothing waits where the players first stand.
            float from = start ? city.Start.X + 420f : 220f;
            float to = zone.Width - 220f;
            List<EncounterPlan> finds = city.PlannedEncounters.Where(e => e.Zone == zone.Id).ToList();
            List<LiveCar> here = Cars(zone, random, from, to, start);
            cars.AddRange(here);
            List<float> taken = [];
            Spills(zone, random, finds, here, taken, from, to, start, spills);
            Glass(zone, random, finds, taken, from, to, start, glass);
        }

        return new StreetHazardPlan { Cars = cars, Spills = spills, Glass = glass };
    }

    private static List<LiveCar> Cars(ZoneInfo zone, SeededRandom random, float from, float to, bool start)
    {
        HashSet<int> overpainted = StreetPropCatalog.Overpainted(zone.StreetProps);
        List<(float Order, int Index)> candidates = [];
        for (int i = 0; i < zone.StreetProps.Count; i++)
        {
            StreetProp prop = zone.StreetProps[i];
            if (CarIds.Contains(prop.Id) && prop.Position.X >= from && prop.Position.X <= to && !overpainted.Contains(i))
            {
                candidates.Add((random.Float(), i));
            }
        }

        candidates.Sort((a, b) => a.Order.CompareTo(b.Order));

        // The starting street shows one early, where a new player meets it with room to think.
        if (start)
        {
            int early = candidates.FindIndex(c => zone.StreetProps[c.Index].Position.X < from + 1200f);
            if (early > 0)
            {
                (float, int) first = candidates[early];
                candidates.RemoveAt(early);
                candidates.Insert(0, first);
            }
        }

        int most = Math.Max(2, (int)(zone.Width / 900f));
        List<LiveCar> cars = [];
        foreach ((float _, int index) in candidates)
        {
            StreetProp prop = zone.StreetProps[index];
            if (cars.Count >= most || cars.Any(c => Math.Abs(c.Prop.Position.X - prop.Position.X) < carSpacing))
            {
                continue;
            }

            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            cars.Add(new LiveCar
            {
                Id = LiveCar.IdOf(zone.Id, index),
                Zone = zone.Id,
                PropIndex = index,
                Prop = prop,
                Box = StreetHazardRules.CarBox(prop.Position, def.FootWidth, def.FootDepth),
                Call = new Vector2(prop.Position.X, CityMap.LaneY),
            });
        }

        return cars;
    }

    private static void Spills(ZoneInfo zone, SeededRandom random, List<EncounterPlan> finds, List<LiveCar> cars, List<float> taken, float from, float to, bool start, List<FuelSpill> spills)
    {
        int most = Math.Max(1, (int)MathF.Round(zone.Width / 2400f));
        int made = 0;
        for (int attempt = 0; attempt < 600 && made < most; attempt++)
        {
            float radius = random.Int(40, 55);

            // Half the leaks lie by a live car, which is what makes a trap of the two.
            LiveCar? car = cars.Count > 0 && random.Chance(0.5f) ? random.Pick(cars.ToArray()) : null;
            float x = car != null
                ? car.Prop.Position.X + ((random.Chance(0.5f) ? 1f : -1f) * ((car.Box.Size.X / 2f) + radius + random.Range(4f, 60f)))
                : random.Range(from, start && made == 0 && attempt < 300 ? from + 900f : to);
            Vector2 at = new(MathF.Round(x), MathF.Round(CityMap.LaneY + random.Range(-26f, 30f)));
            float side = random.Chance(0.5f) ? 1f : -1f;
            if (x < from + radius || x > to - radius || taken.Any(t => Math.Abs(t - at.X) < 420f) || !Clear(zone, finds, at, radius))
            {
                continue;
            }

            Vector2 can = new(at.X + (side * (radius + 3f)), at.Y - 3f);
            if (!zone.CanStandBody(can))
            {
                can = new Vector2(at.X - (side * (radius + 3f)), at.Y - 3f);
                if (!zone.CanStandBody(can))
                {
                    continue;
                }
            }

            spills.Add(new FuelSpill { Id = (zone.Id * 10000) + made, Zone = zone.Id, Position = at, Radius = radius, Can = can, Seed = random.Int(1, 1000000) });
            taken.Add(at.X);
            made++;
        }
    }

    private static void Glass(ZoneInfo zone, SeededRandom random, List<EncounterPlan> finds, List<float> taken, float from, float to, bool start, List<GlassPatch> glass)
    {
        int most = Math.Max(2, (int)(zone.Width / 1100f));
        int made = 0;
        for (int attempt = 0; attempt < 600 && made < most; attempt++)
        {
            float half = random.Int(22, 36);
            bool pavement = random.Chance(0.55f);
            float x = random.Range(from, start && made == 0 && attempt < 300 ? from + 700f : to);
            float y = pavement ? random.Range(CityMap.FloorTop + 18f, CityMap.FloorTop + 38f) : random.Range(CityMap.LaneY - 24f, CityMap.LaneY + 30f);
            Vector2 at = new(MathF.Round(x), MathF.Round(y));
            if (taken.Any(t => Math.Abs(t - at.X) < 220f) || !Clear(zone, finds, at, half))
            {
                continue;
            }

            glass.Add(new GlassPatch { Id = (zone.Id * 10000) + made, Zone = zone.Id, Position = at, HalfWidth = half, Seed = random.Int(1, 1000000) });
            taken.Add(at.X);
            made++;
        }
    }

    // Walkable, not in a doorway or an alley mouth, not under a prop and not in the middle of an encounter.
    private static bool Clear(ZoneInfo zone, List<EncounterPlan> finds, Vector2 at, float half)
    {
        if (!zone.CanStandBody(at) || !zone.CanStandBody(at + new Vector2(-half * 0.7f, 0f)) || !zone.CanStandBody(at + new Vector2(half * 0.7f, 0f)))
        {
            return false;
        }

        if (zone.Gates.Any(g => Math.Abs(zone.Standing(g).X - at.X) < gateClearance + half && Math.Abs(zone.Standing(g).Y - at.Y) < gateDepth))
        {
            return false;
        }

        if (finds.Any(e => Math.Abs(e.Anchor.X - at.X) < half + 70f || e.Points.Values.Any(p => Math.Abs(p.X - at.X) < half + 30f && Math.Abs(p.Y - at.Y) < 40f)))
        {
            return false;
        }

        return !zone.StreetProps.Any(p => Covers(p, at, half));
    }

    /// <summary>Returns whether a standing prop is in the way of a spot of ground: standing in it, or in front of it and tall enough to hide it, since a hazard has to be seen coming.</summary>
    public static bool Covers(StreetProp prop, Vector2 at, float half)
    {
        StreetPropDef def = StreetPropCatalog.Get(prop.Id);
        return def.Blocks && Math.Abs(prop.Position.X - at.X) < (def.Width / 2f) + (half * 0.6f) && prop.Position.Y > at.Y - 8f && prop.Position.Y - Math.Max(def.FootDepth, def.Height * 0.7f) < at.Y + 4f;
    }
}
