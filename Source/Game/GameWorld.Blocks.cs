namespace Markwardt.ZombieSurvival;

public partial class GameWorld
{
    private readonly Dictionary<string, (int Zone, List<Rect2> Rects)> worldBlocks = [];

    private readonly Dictionary<string, int> encounterBlockVersions = [];

    private readonly Dictionary<int, List<Rect2>> markerBlocks = [];

    private readonly Dictionary<int, int> markerZones = [];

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

    /// <summary>Makes the ground pieces of the markers of the base and the outposts (sandbags, palisade, fence, planters, lamp, signs, flags, lanterns) solid like props, from the same feet the zone view draws them at, the same on every peer.</summary>
    private void RefreshMarkerBlocks()
    {
        if (Campaign == null || !IsReady)
        {
            return;
        }

        Dictionary<int, List<Rect2>> wanted = [];
        IReadOnlySet<int> network = Campaign.Network();
        HashSet<int> ids = [.. Campaign.Outposts];
        if (Campaign.Base >= 0)
        {
            ids.Add(Campaign.Base);
        }

        ids.ExceptWith(Campaign.Lost);
        foreach (int id in ids)
        {
            if (MarkerGround.Of(City, id) is { } ground)
            {
                List<MarkerPiece> pieces = id == Campaign.Base ? BaseMarkerPlan.ForBase(Campaign.Projects) : BaseMarkerPlan.ForOutpostOf(Campaign, id, network, FortifiedLevel);
                wanted[id] = [.. ground.Blockers(pieces)];
                markerZones[id] = ground.Zone;
            }
        }

        foreach (int id in markerBlocks.Keys.Where(k => !wanted.ContainsKey(k)).ToList())
        {
            SetWorldBlocks($"marker:{id}", markerZones[id], []);
            markerBlocks.Remove(id);
        }

        foreach ((int id, List<Rect2> rects) in wanted)
        {
            if (!markerBlocks.TryGetValue(id, out List<Rect2>? old) || !old.SequenceEqual(rects))
            {
                markerBlocks[id] = rects;
                SetWorldBlocks($"marker:{id}", markerZones[id], rects);
            }
        }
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
