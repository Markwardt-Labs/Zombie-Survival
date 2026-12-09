namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Stages an encounter of a kind in a street where it fits at or after an x, for automated runs; returns its plan, or null when nothing fits on that stretch. A city given to plan against (an untouched copy) keeps the spot the same on two machines whose streets have since gained blockers.</summary>
    public EncounterPlan? DebugStageEncounter(EncounterKind kind, int zoneId, float x, int index, CityMap? against = null)
    {
        CityMap city = against ?? City;
        ZoneInfo zone = city.Zones[zoneId];
        Lazy<NavGrid> grid = new(() => new NavGrid(zone));
        // The newest kinds are staged clear of what is already on the street, as the planner places them, so their pictures show nothing a player would not see.
        (float X, float Radius)[] others = kind < EncounterKind.TriageTent ? [] : [.. StreetEncounters.InZone(zoneId).Select(p => (p.Anchor.X, EncounterPlanner.ExtraClearance))];
        foreach (bool roomy in new[] { kind >= EncounterKind.TriageTent, false })
        {
            for (float at = x; at < zone.Width - 500f; at += 37f)
            {
                EncounterSite site = new(city, zone, 900 + index, at, others, grid);
                EncounterPlan? plan = EncounterRegistry.Of(kind).Plan(site, SeededRandom.From(Seed, 977, index + (int)at));
                if (plan != null && (!roomy || site.Roomy(plan)))
                {
                    StreetEncounters.AddDebug(plan, searchedSet);
                    return plan;
                }
            }
        }

        return null;
    }

    /// <summary>Sets flags of an encounter at once on this machine, for automated runs.</summary>
    public void DebugEncounterFlags(EncounterPlan plan, params string[] flags)
    {
        foreach (string flag in flags)
        {
            MarkEncounterFlag(EncounterKeys.Flag(plan.Key, flag));
        }
    }
}
