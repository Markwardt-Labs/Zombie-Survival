namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    /// <summary>Stages an encounter of a kind in a street where it fits at or after an x, for automated runs; returns its plan, or null when nothing fits on that stretch.</summary>
    public EncounterPlan? DebugStageEncounter(EncounterKind kind, int zoneId, float x, int index)
    {
        ZoneInfo zone = City.Zones[zoneId];
        Lazy<NavGrid> grid = new(() => new NavGrid(zone));
        for (float at = x; at < zone.Width - 500f; at += 37f)
        {
            EncounterSite site = new(City, zone, 900 + index, at, [], grid);
            EncounterPlan? plan = EncounterRegistry.Of(kind).Plan(site, SeededRandom.From(Seed, 977, index + (int)at));
            if (plan != null)
            {
                StreetEncounters.AddDebug(plan, searchedSet);
                return plan;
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
