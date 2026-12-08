namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<string, (int Zone, List<Rect2> Rects)> worldBlocks = [];

    private readonly Dictionary<string, int> encounterBlockVersions = [];

    /// <summary>Sets the blockers a piece of scenery that exists only at run time (an encounter, an event site, a contract wreck) adds to its zone, replacing the ones it set before, so people and zombies are stopped by it like by any prop and the navigation grid follows.</summary>
    private void SetWorldBlocks(string owner, int zone, IReadOnlyList<Rect2> rects)
    {
        if (worldBlocks.Remove(owner, out (int Zone, List<Rect2> Rects) old))
        {
            foreach (Rect2 rect in old.Rects)
            {
                City.Zones[old.Zone].Blockers.Remove(rect);
            }

            City.ResetNavigation(old.Zone);
        }

        if (rects.Count == 0)
        {
            return;
        }

        List<Rect2> added = [.. rects];
        City.Zones[zone].Blockers.AddRange(added);
        worldBlocks[owner] = (zone, added);
        City.ResetNavigation(zone);
    }

    /// <summary>Puts the blockers of every encounter in line with its state, drawing again only for those whose state changed.</summary>
    private void RefreshEncounterBlocks()
    {
        foreach (EncounterPlan plan in StreetEncounters.Plans)
        {
            EncounterState state = StreetEncounters.State(plan);
            if (encounterBlockVersions.TryGetValue(plan.Key, out int version) && version == state.Version)
            {
                continue;
            }

            encounterBlockVersions[plan.Key] = state.Version;
            SetWorldBlocks($"enc:{plan.Key}", plan.Zone, EncounterBlockers.Of(plan, state));
        }
    }
}
