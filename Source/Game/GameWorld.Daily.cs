namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private Dictionary<int, List<Vector2>> dailySites = [];

    /// <summary>Sets out the happenings of the day it now is, on every machine from the same seed, so nothing is sent but what players do with them.</summary>
    private void SyncDay()
    {
        if (StreetEncounters.Day != DayNumber)
        {
            StreetEncounters.SetDay(DayNumber, DailyPlanner.Plan(City, dailySites, DayNumber));
        }

        if (Local.Dead || City.Zones[Local.Zone].Kind != ZoneKind.Street || Discoveries.Has(DiscoveryFlag.Daily))
        {
            return;
        }

        if (StreetEncounters.Daily.Any(p => p.Zone == Local.Zone && Math.Abs(p.Anchor.X - Local.Position.X) < 190f && encounterViews.ContainsKey(p.Key) && !StreetEncounters.State(p).Done))
        {
            Remark(DiscoveryFlag.Daily, "That is new. It may not be here tomorrow.");
        }
    }

    // The places the streets keep for the happenings of the days, worked out once while loading. What the world added to the streets since they were generated is left out, so every machine keeps the same ones.
    private void InitDailySites()
        => dailySites = DailyPlanner.Sites(City, [.. ForageSites.Select(s => (s.Zone, s.Position))], worldBlocks.Values.SelectMany(b => b.Rects).ToHashSet());

    // Whether the local player's screen can show an encounter.
    private bool InSight(EncounterPlan plan)
        => Math.Abs(plan.Anchor.X - Local.Position.X) < 400f;

    // What a day that is over left standing goes once nobody is looking at it.
    private void DropPastHappenings()
    {
        int today = DailyPlanner.IndexBase + StreetEncounters.Day;
        foreach (string key in encounterViews.Where(v => DailyPlanner.IsDaily(v.Value.Plan) && v.Value.Plan.Index != today && !InSight(v.Value.Plan)).Select(v => v.Key).ToList())
        {
            encounterViews[key].Free();
            encounterViews.Remove(key);
        }
    }
}
