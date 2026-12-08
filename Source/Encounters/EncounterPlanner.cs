namespace Markwardt.ZombieSurvival;

/// <summary>Lays the encounters of a city out from its seed: about one for every 1200 pixels of street, spread along it, away from doors, gates, rubble and the manor, never in the lane.</summary>
public static class EncounterPlanner
{
    /// <summary>Gets the length of street each encounter takes.</summary>
    public static readonly float PerPixels = 1200f;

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
                EncounterSite site = new(city, zone, index, start + (slot * step) + offset, keepClear, baseGrid);
                List<IEncounter> options = EncounterRegistry.All.Where(e => e.Weight(zone.District) > 0f).ToList();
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
    }
}
