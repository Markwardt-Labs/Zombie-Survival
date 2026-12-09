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

    /// <summary>Plans every encounter of a city. The same seed always gives the same list.</summary>
    public static List<EncounterPlan> Plan(CityMap city)
    {
        List<EncounterPlan> plans = [];
        foreach (ZoneInfo zone in city.Zones.Where(z => z.Kind == ZoneKind.Street))
        {
            PlanZone(city, zone, plans);
        }

        return plans;
    }

    private static void PlanZone(CityMap city, ZoneInfo zone, List<EncounterPlan> plans)
    {
        float start = EdgeMargin;
        float end = Math.Min(zone.Width - EdgeMargin, zone.Id == 0 ? city.Manor.SpanX0 - 220f : zone.Width);
        if (end - start < 700f)
        {
            return;
        }

        List<(float X, float Radius)> keepClear = zone.Gates.Where(g => g.Side.IsHorizontalEdge).Select(g => (g.Position, EncounterSite.GateClearance)).ToList();
        keepClear.AddRange(city.Buildings.Where(b => b.Street == zone.Id).Select(b => (b.DoorX, EncounterSite.DoorClearance)));
        keepClear.AddRange(city.Rubble.Where(r => r.Zone == zone.Id).Select(r => (r.X, EncounterSite.RubbleClearance)));
        Lazy<NavGrid> baseGrid = new(() => new NavGrid(zone));
        Lazy<(float X, float Y, float Half)[]> solid = EncounterSite.Solid(zone);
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
        PlanFinds(city, zone, plans, keepClear, baseGrid, solid, start, end, index + plans.Count, EncounterKind.QuarantineFamily, (EncounterKind)255, 9620, 2f, 1);
    }

    // Lays the finds of a round (the ninth, then the tenth, then the twelfth vignettes, at most one to a street) on top of the plan, one for every five usual slots, from a stream of their own and clear of what is already planned, so every older encounter keeps its place and its key.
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
            foreach (float offset in offsets)
            {
                EncounterSite site = new(city, zone, index, start + (slot * step) + offset, clear, baseGrid, solid);
                List<IEncounter> options = EncounterRegistry.All.Where(e => e.Kind >= first && e.Kind < past && e.Weight(zone.District) > 0f).ToList();
                while (options.Count > 0 && !placed)
                {
                    int at = random.Weighted(options.Select(o => o.Weight(zone.District) * (used.Contains(o.Kind) ? 0.3f : 1f)).ToList());
                    EncounterPlan? plan = options[at].Plan(site, random);
                    if (plan != null && site.Accepts(plan))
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
