namespace Markwardt.ZombieSurvival;

/// <summary>Decides which ordinary container of a district holds each safe key, from the seed alone.</summary>
public static class KeyPlan
{
    /// <summary>Picks a container for a key out of the candidates of a district, or null when there are none. The same seed, district and key always pick the same one.</summary>
    public static (int Zone, int Container)? Place(int seed, District district, string keyId, IReadOnlyList<(int Zone, int Container)> candidates)
    {
        if (candidates.Count == 0)
        {
            return null;
        }

        SeededRandom random = SeededRandom.From(seed, 7300 + (int)district, Array.IndexOf(LockPlan.KeyIds, keyId));
        return candidates[random.Int(0, candidates.Count)];
    }

    /// <summary>Plans where every safe key of a city is hidden: for each district with safes, one ordinary unlocked container per key its safes need, never the same container twice.</summary>
    public static Dictionary<(int Zone, int Container), string> PlanAll(CityMap city, int seed)
    {
        Dictionary<(int Zone, int Container), string> placed = [];
        foreach (IGrouping<District, ZoneInfo> group in city.Zones.Where(z => z.IsRoom && !city.Buildings[z.BuildingId].IsManor).GroupBy(z => z.District))
        {
            IEnumerable<string> needed = group.SelectMany(z => z.Containers.Where(c => c.Kind == ContainerKind.Safe).Select(c => LockPlan.KeyFor(seed, z.Id, c.Id)));
            List<(int Zone, int Container)> candidates = group.SelectMany(z => z.Containers.Where(c => LockPlan.KindOf(seed, z.Id, c.Id, z.District, c.Kind) == LockKind.None).Select(c => (z.Id, c.Id))).ToList();
            foreach (string keyId in Needed(needed))
            {
                if (Place(seed, group.Key, keyId, candidates) is { } at)
                {
                    placed[at] = keyId;
                    candidates.Remove(at);
                }
            }
        }

        return placed;
    }

    /// <summary>Returns which keys the safes of a district need, so only those are hidden.</summary>
    public static IReadOnlyList<string> Needed(IEnumerable<string> safeKeys)
        => safeKeys.Distinct().Order().ToList();
}
