namespace Markwardt.ZombieSurvival;

/// <summary>Chooses, from the seed, which building holds each special source.</summary>
public static class SourcePlanner
{
    /// <summary>Returns the building id of every source whose district exists, each in a different building.</summary>
    public static Dictionary<SourceKind, int> Plan(IReadOnlyList<BuildingInfo> buildings, int seed)
    {
        Dictionary<SourceKind, int> sites = [];
        HashSet<int> taken = [];
        foreach (SourceDef def in SourceCatalog.All)
        {
            List<int> streets = SourceCatalog.StreetsOf(def.District).ToList();
            if (streets.Count == 0)
            {
                continue;
            }

            SeededRandom random = SeededRandom.From(seed, 91, (int)def.Kind);
            List<BuildingInfo> inDistrict = buildings.Where(b => !b.IsManor && streets.Contains(b.Street) && !taken.Contains(b.Id)).ToList();
            BuildingInfo? chosen = null;
            foreach (BuildingType type in def.Buildings)
            {
                List<BuildingInfo> matches = inDistrict.Where(b => b.Type == type).ToList();
                if (matches.Count > 0)
                {
                    chosen = matches[random.Int(0, matches.Count)];
                    break;
                }
            }

            if (chosen == null && inDistrict.Count > 0)
            {
                chosen = inDistrict[random.Int(0, inDistrict.Count)];
            }

            if (chosen != null)
            {
                sites[def.Kind] = chosen.Id;
                taken.Add(chosen.Id);
            }
        }

        return sites;
    }
}
