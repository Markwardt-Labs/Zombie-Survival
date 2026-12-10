namespace Markwardt.ZombieSurvival;

/// <summary>Sets out the carts and salvage piles of a new city from a random stream of its own, so nothing the city generates moves. Each street gets a cart and two piles, on the pavement where there is room, the starting street close to where the players begin.</summary>
public static class HaulPlanner
{
    private static readonly float cartHalf = 30f;

    private static readonly float pileHalf = 22f;

    private static readonly float gateClearance = 30f;

    private static readonly float gateDepth = 54f;

    /// <summary>Plans the spots. The caller rejects points that something else of the world holds, such as an encounter.</summary>
    public static (List<(int Zone, Vector2 Position)> Carts, List<(int Zone, Vector2 Position, SalvageKind Kind)> Piles) Plan(CityMap city, Func<ZoneInfo, Vector2, float, bool> free)
    {
        List<(int Zone, Vector2 Position)> carts = [];
        List<(int Zone, Vector2 Position, SalvageKind Kind)> piles = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            SeededRandom random = SeededRandom.From(city.Seed, 9900, zone.Id);
            List<float> taken = [];
            bool start = zone.Id == city.StartZone;
            if (Spot(zone, random, taken, cartHalf, free, start ? city.Start.X + 120f : 200f, start ? city.Start.X + 420f : zone.Width - 200f) is { } cart)
            {
                carts.Add((zone.Id, cart));
            }

            for (int i = 0; i < 2; i++)
            {
                bool near = start && i == 0;
                if (Spot(zone, random, taken, pileHalf, free, near ? city.Start.X + 260f : 240f, near ? city.Start.X + 760f : zone.Width - 240f) is { } pile)
                {
                    piles.Add((zone.Id, pile, HaulRules.Roll(zone.District, random)));
                }
            }
        }

        return (carts, piles);
    }

    /// <summary>Returns whether a cart or pile at a point keeps off what stands for good: where a container is searched from, a dog den, a lair, and the given marks (strays, job spots).</summary>
    public static bool ClearOfFixed(CityMap city, ZoneInfo zone, Vector2 point, float half, IReadOnlyList<Vector2> marks)
        => zone.Containers.All(c => Math.Abs(c.UsePoint.X - point.X) >= half + 10f || Math.Abs(c.UsePoint.Y - point.Y) >= 30f)
            && city.Packs.All(p => p.Zone != zone.Id || Math.Abs(p.Den.X - point.X) >= half + 28f)
            && LairPlan.Sites(zone, city.Rubble, city.Seed).All(l => Math.Abs(l.Spot.X - point.X) >= half + 28f || Math.Abs(l.Spot.Y - point.Y) >= 28f)
            && marks.All(m => Math.Abs(m.X - point.X) >= half + 20f || Math.Abs(m.Y - point.Y) >= 24f);

    private static Vector2? Spot(ZoneInfo zone, SeededRandom random, List<float> taken, float half, Func<ZoneInfo, Vector2, float, bool> free, float from, float to)
    {
        for (int attempt = 0; attempt < 900; attempt++)
        {
            // The wanted stretch is tried whole before it is given up for the whole street: the pavement first, then the road, and at last with flat clutter underfoot overlooked.
            bool wide = attempt >= 450;
            int tier = (attempt % 450) / 150;
            float low = wide ? 160f : from;
            float high = wide ? zone.Width - 160f : Math.Max(from, to);
            float depth = tier == 0 ? random.Range(26f, 62f) : random.Range(26f, zone.Floor.Size.Y - 12f);
            Vector2 point = new(MathF.Round(random.Range(low, high)), MathF.Round(zone.Floor.Position.Y + depth));
            if (taken.All(x => Math.Abs(x - point.X) > 110f) && Fits(zone, point, half, tier < 2) && free(zone, point, half))
            {
                taken.Add(point.X);
                return point;
            }
        }

        return null;
    }

    // A door or an alley is kept clear to walk through, which a thing standing well out from it is.
    private static bool Crowds(Vector2 gate, Vector2 point, float half)
        => Math.Abs(gate.X - point.X) < gateClearance + half && Math.Abs(gate.Y - point.Y) < gateDepth;

    private static bool Fits(ZoneInfo zone, Vector2 point, float half, bool tidy)
    {
        if (!zone.CanStandBody(point) || !zone.CanStandBody(point + new Vector2(-half, 0f)) || !zone.CanStandBody(point + new Vector2(half, 0f)) || zone.Gates.Any(g => Crowds(zone.Standing(g), point, half)))
        {
            return false;
        }

        foreach (StreetProp prop in zone.StreetProps)
        {
            // Flat clutter may lie under a pallet; a thing with a foot of its own may not stand in it.
            StreetPropDef def = StreetPropCatalog.Get(prop.Id);
            float dx = Math.Abs(prop.Position.X - point.X);
            float dy = Math.Abs(prop.Position.Y - point.Y);
            float room = def.Blocks || def.FootDepth > 0 ? 14f : tidy ? 6f : 0f;
            if (dx < (def.Width / 2f) + half && dy < room)
            {
                return false;
            }
        }

        return true;
    }
}
