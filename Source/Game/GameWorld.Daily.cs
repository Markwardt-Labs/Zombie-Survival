namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private Dictionary<int, List<Vector2>> dailySites = [];

    // The happenings of a new day that someone stood close to as it began: they have not appeared there yet, so the host runs nothing of them until the place is out of everyone's sight.
    private readonly HashSet<string> heldHappenings = [];

    /// <summary>Sets out the happenings of the day it now is, on every machine from the same seed, so nothing is sent but what players do with them.</summary>
    private void SyncDay()
    {
        if (StreetEncounters.Day != DayNumber)
        {
            bool turned = StreetEncounters.Day != 0;
            StreetEncounters.SetDay(DayNumber, DailyPlanner.Plan(City, dailySites, DayNumber));
            heldHappenings.Clear();
            if (turned)
            {
                heldHappenings.UnionWith(StreetEncounters.Daily.Where(SeenByAnyone).Select(p => p.Key));
            }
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
        => dailySites = DailyPlanner.Sites(City, [.. ForageSites.Select(s => (s.Zone, s.Position)), .. contractSites.Values.SelectMany(v => v).Select(s => (s.Zone, new Vector2(s.X, s.Y))), .. City.Packs.Select(p => (p.Zone, p.Den))], worldBlocks.Values.SelectMany(b => b.Rects).ToHashSet());

    // What this machine's window shows, which is more than the standard view on a wide screen.
    private float LocalViewWidth => CameraRules.WidthShown(GetViewportRect().Size.X);

    // Whether the local player's screen can show an encounter.
    private bool InSight(EncounterPlan plan)
        => DailyPlanner.InSight(plan.Anchor.X, Local.Position.X, City.Zones[plan.Zone].Width, LocalViewWidth);

    private bool SeenByAnyone(EncounterPlan plan)
        => Players.Values.Any(p => !p.Dead && p.Zone == plan.Zone && DailyPlanner.InSight(plan.Anchor.X, p.Position.X, City.Zones[plan.Zone].Width, p.IsLocal ? LocalViewWidth : p.ViewWidth));

    private void ReleaseHappenings()
        => heldHappenings.RemoveWhere(key => !StreetEncounters.Daily.Any(p => p.Key == key && SeenByAnyone(p)));

    // A happening does not appear on a planter box, a parked handcart or an outpost's work. All are the same on every machine.
    private bool CoveredByThings(EncounterPlan plan)
        => DailyPlanner.Covered(plan, Garden.Planters.Select(p => (p.Zone, p.Position)).Concat(Haul.Carts.Where(c => c.Pusher == 0).Select(c => (c.Zone, c.Position))).Concat(OutpostWorkGround()));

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
