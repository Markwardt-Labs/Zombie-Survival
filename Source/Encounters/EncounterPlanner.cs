namespace Markwardt.ZombieSurvival;

/// <summary>Lays the encounters of a city out from its seed: about one for every 1200 pixels of street, spread along it, away from doors, gates, rubble and the manor, never in the lane.</summary>
public static class EncounterPlanner
{
    /// <summary>Gets the length of street each encounter takes.</summary>
    public static readonly float PerPixels = 1200f;

    /// <summary>Gets how many usual slots of street each extra find of the ninth round takes.</summary>
    public static readonly float ExtraEvery = 3f;

    /// <summary>Gets how far an extra find keeps from an encounter that is already planned.</summary>
    public static readonly float ExtraClearance = 170f;

    /// <summary>Gets how far from the street ends the first and last encounter stand.</summary>
    public static readonly float EdgeMargin = 460f;

    /// <summary>Gets the most encounters per 1000 pixels of street the seventeenth vignettes fill a city up to.</summary>
    public static readonly float VignetteCeiling = 1.19f;

    /// <summary>Gets what is added to the index of an encounter that took the place of another, so the flags a save holds for the old one do not carry over.</summary>
    public static readonly int SwappedIndex = 500;

    // The kinds that stand with a vehicle on the road, whose place a vignette of the sidewalk does not take.
    private static readonly EncounterKind[] roadKinds = [EncounterKind.Traveler, EncounterKind.Roadblock, EncounterKind.Radio, EncounterKind.Looters, EncounterKind.Soldier];

    // How far apart the places along a street are that a swapped vignette tries.
    private static readonly float swapStep = 80f;

    private sealed record ZoneRoom(ZoneInfo Zone, List<(float X, float Radius)> KeepClear, Lazy<NavGrid> Grid, Lazy<(float X, float Y, float Half)[]> Solid, float Start, float End);

    /// <summary>Plans every encounter of a city. The same seed always gives the same list. The encounters a vignette took the place of are added to <paramref name="replaced"/>, so their ground can be kept free too and a second planning of the same city draws the same.</summary>
    public static List<EncounterPlan> Plan(CityMap city, List<EncounterPlan>? replaced = null)
    {
        List<EncounterPlan> plans = [];
        List<Action> vignettes = [];
        List<ZoneRoom> rooms = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            PlanZone(city, zone, plans, vignettes, rooms);
        }

        // The newest vignettes fill only what room the city has left under the ceiling, on streets taken in a seeded order, so they do not always land in the same districts.
        float length = city.Zones.Where(z => z.Kind == ZoneKind.Street).Sum(z => z.Width) / 1000f;
        int room = (int)MathF.Floor(length * VignetteCeiling) - plans.Count;
        SeededRandom.From(city.Seed, 9631, 0).Shuffle(vignettes);
        foreach (Action vignette in vignettes)
        {
            if (room <= 0)
            {
                break;
            }

            int before = plans.Count;
            vignette();
            room -= plans.Count - before;
        }

        Swap(city, plans, rooms, replaced);
        return plans;
    }

    // Draws vignettes the city does not have yet into places of encounters that stand more than once in it, at most one vignette to a street: a street without one gives up a repeated older encounter, and a street whose vignette is a repeat trades that one. Every older kind still turns up, the count of encounters stays and a city sees more of the newest pool.
    // Each street and each try has a stream of its own, so a prop that spoils one try does not change what the others draw.
    private static void Swap(CityMap city, List<EncounterPlan> plans, List<ZoneRoom> rooms, List<EncounterPlan>? replaced)
    {
        List<ZoneRoom> order = [.. rooms];
        SeededRandom.From(city.Seed, 9632, 0).Shuffle(order);
        foreach (ZoneRoom room in order)
        {
            EncounterPlan? own = plans.FirstOrDefault(p => p.Zone == room.Zone.Id && IsVignette(p));
            if (own != null && plans.Count(p => p.Kind == own.Kind) == 1)
            {
                continue;
            }

            List<EncounterPlan> spare = own != null ? [own] : [.. plans.Where(p => p.Zone == room.Zone.Id && !roadKinds.Contains(p.Kind) && plans.Count(o => o.Kind == p.Kind) > 1)];
            SeededRandom.From(city.Seed, 9633, room.Zone.Id).Shuffle(spare);
            if (spare.FirstOrDefault(old => TrySwap(city, room, plans, old)) is { } taken)
            {
                replaced?.Add(taken);
            }
        }
    }

    private static bool IsVignette(EncounterPlan plan)
        => plan.Kind >= EncounterKind.TriageTent;

    // Tries the vignettes the city lacks, in a seeded order of the street, anywhere along it from the old place outward.
    private static bool TrySwap(CityMap city, ZoneRoom room, List<EncounterPlan> plans, EncounterPlan old)
    {
        List<EncounterPlan> others = [.. plans.Where(p => p.Zone == room.Zone.Id && p != old)];
        List<(float X, float Radius)> clear = [.. room.KeepClear, .. others.Select(p => (p.Anchor.X, ExtraClearance))];
        List<IEncounter> options = [.. EncounterRegistry.All.Where(e => e is not DailyEncounter && e.Kind >= EncounterKind.TriageTent && e.Weight(room.Zone.District) > 0f && plans.All(p => p.Kind != e.Kind))];
        SeededRandom.From(city.Seed, 9634, (room.Zone.Id * 1000) + old.Index).Shuffle(options);
        List<float> spots = [old.Anchor.X];
        for (float away = swapStep; away < room.End - room.Start; away += swapStep)
        {
            spots.Add(old.Anchor.X + away);
            spots.Add(old.Anchor.X - away);
        }

        spots.RemoveAll(x => x < room.Start || x > room.End);
        foreach (IEncounter option in options)
        {
            // The first spot that nothing hides, or the first that fits at all where the street has no such spot.
            EncounterPlan? tight = null;
            foreach (float x in spots)
            {
                EncounterSite site = new(city, room.Zone, SwappedIndex + old.Index, x, clear, room.Grid, room.Solid);
                EncounterPlan? plan = option.Plan(site, SeededRandom.From(city.Seed, 9635, (room.Zone.Id * 10000) + (old.Index * 100) + (int)option.Kind));
                if (plan == null || !site.Accepts(plan) || !site.LeavesContainersReachable(plan, others))
                {
                    continue;
                }

                if (site.Roomy(plan))
                {
                    plans[plans.IndexOf(old)] = plan;
                    return true;
                }

                tight ??= plan;
            }

            if (tight != null)
            {
                plans[plans.IndexOf(old)] = tight;
                return true;
            }
        }

        return false;
    }

    private static void PlanZone(CityMap city, ZoneInfo zone, List<EncounterPlan> plans, List<Action> vignettes, List<ZoneRoom> rooms)
    {
        float start = EdgeMargin;
        float end = Math.Min(zone.Width - EdgeMargin, zone.Id == 0 ? city.Manor.SpanX0 - 220f : zone.Width);
        if (end - start < 700f)
        {
            return;
        }

        // Back ladders are hung after the plan is made, at the near edge where no piece stands, so a second planning must not see them.
        List<(float X, float Radius)> keepClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge && g.Kind != GateKind.BackLadder).Select(g => (g.Position, EncounterSite.GateClearance)).ToList();
        keepClear.AddRange(city.Buildings.Where(b => b.Street == zone.Id).Select(b => (b.DoorX, EncounterSite.DoorClearance)));
        keepClear.AddRange(city.Rubble.Where(r => r.Zone == zone.Id).Select(r => (r.X, EncounterSite.RubbleClearance)));
        Lazy<NavGrid> baseGrid = new(() => new NavGrid(zone));
        Lazy<(float X, float Y, float Half)[]> solid = EncounterSite.Solid(zone);
        rooms.Add(new ZoneRoom(zone, keepClear, baseGrid, solid, start, end));
        SeededRandom random = SeededRandom.From(city.Seed, 960, zone.Id);
        int count = Math.Max(1, (int)MathF.Round((end - start) / PerPixels));
        float step = (end - start) / count;
        List<EncounterKind> used = [];
        int index = 0;
        for (int slot = 0; slot < count; slot++)
        {
            List<float> offsets = Enumerable.Range(0, 24).Select(k => step * (0.1f + (0.8f * k / 23f))).ToList();
            random.Shuffle(offsets);
            bool placed = false;
            foreach (float offset in offsets)
            {
                EncounterSite site = new(city, zone, index, start + (slot * step) + offset, keepClear, baseGrid, solid);
                List<IEncounter> options = EncounterRegistry.All.Where(e => e.Kind < EncounterKind.EggBasket && e.Weight(zone.District) > 0f).ToList();
                while (options.Count > 0 && !placed)
                {
                    int at = random.Weighted(options.Select(o => o.Weight(zone.District) * (used.Contains(o.Kind) ? 0.3f : 1f) * (plans.Any(p => p.Kind == o.Kind) ? 1f : 6f)).ToList());
                    EncounterPlan? plan = options[at].Plan(site, random);
                    if (plan != null && site.Accepts(plan))
                    {
                        plans.Add(plan);
                        used.Add(plan.Kind);
                        index++;
                        placed = true;
                    }

                    options.RemoveAt(at);
                }

                if (placed)
                {
                    break;
                }
            }
        }

        PlanFinds(city, zone, plans, keepClear, baseGrid, solid, start, end, index, EncounterKind.EggBasket, EncounterKind.MovingBoxes, 961);
        PlanFinds(city, zone, plans, keepClear, baseGrid, solid, start, end, index + plans.Count, EncounterKind.MovingBoxes, EncounterKind.QuarantineFamily, 9610);
        PlanFinds(city, zone, plans, keepClear, baseGrid, solid, start, end, index + plans.Count, EncounterKind.QuarantineFamily, EncounterKind.TriageTent, 9620, 2f, 1);
        vignettes.Add(() => PlanFinds(city, zone, plans, keepClear, baseGrid, solid, start, end, index + plans.Count, EncounterKind.TriageTent, (EncounterKind)255, 9630, 1f, 1));
    }

    // Lays the finds of a round (the ninth, then the tenth, then the twelfth and the seventeenth vignettes, the last two at most one to a street, the seventeenth only while the city has room) on top of the plan, one for every five usual slots, from a stream of their own and clear of what is already planned, so every older encounter keeps its place and its key.
    private static void PlanFinds(CityMap city, ZoneInfo zone, List<EncounterPlan> plans, List<(float X, float Radius)> keepClear, Lazy<NavGrid> baseGrid, Lazy<(float X, float Y, float Half)[]> solid, float start, float end, int index, EncounterKind first, EncounterKind past, int stream, float spacing = 1f, int cap = int.MaxValue)
    {
        int count = Math.Min(cap, (int)MathF.Round((end - start) / (PerPixels * ExtraEvery * spacing)));
        if (count <= 0)
        {
            return;
        }

        List<(float X, float Radius)> clear = [.. keepClear];
        clear.AddRange(plans.Where(p => p.Zone == zone.Id).Select(p => (p.Anchor.X, ExtraClearance)));
        SeededRandom random = SeededRandom.From(city.Seed, stream, zone.Id);
        float step = (end - start) / count;
        List<EncounterKind> used = [];
        for (int slot = 0; slot < count; slot++)
        {
            List<float> offsets = Enumerable.Range(0, 24).Select(k => step * (0.1f + (0.8f * k / 23f))).ToList();
            random.Shuffle(offsets);
            bool placed = false;

            // The newest vignettes first look for a spot nothing hides, and only then take any spot that fits.
            foreach ((float offset, bool roomy) in (first >= EncounterKind.TriageTent ? offsets.Select(o => (o, true)) : []).Concat(offsets.Select(o => (o, false))))
            {
                EncounterSite site = new(city, zone, index, start + (slot * step) + offset, clear, baseGrid, solid);
                List<IEncounter> options = EncounterRegistry.All.Where(e => e is not DailyEncounter && e.Kind >= first && e.Kind < past && e.Weight(zone.District) > 0f).ToList();

                // Each try of the newest vignettes has a stream of its own, so a prop that spoils one try does not change what the next ones draw and the street's later pass of props does not move them.
                if (first >= EncounterKind.TriageTent)
                {
                    random = SeededRandom.From(city.Seed, stream, (zone.Id * 100000) + ((int)(offset * 4f) * 2) + (roomy ? 1 : 0));
                }

                while (options.Count > 0 && !placed)
                {
                    int at = random.Weighted(options.Select(o => o.Weight(zone.District) * (used.Contains(o.Kind) ? 0.3f : 1f) * (first >= EncounterKind.TriageTent && plans.Any(p => p.Kind == o.Kind) ? 0.05f : 1f)).ToList());
                    EncounterPlan? plan = options[at].Plan(site, random);
                    if (plan != null && site.Accepts(plan) && (!roomy || site.Roomy(plan)))
                    {
                        plans.Add(plan);
                        clear.Add((plan.Anchor.X, ExtraClearance));
                        used.Add(plan.Kind);
                        index++;
                        placed = true;
                    }

                    options.RemoveAt(at);
                }

                if (placed)
                {
                    break;
                }
            }
        }
    }
}
