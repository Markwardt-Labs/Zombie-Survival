namespace Markwardt.ZombieSurvival;

/// <summary>The repetition numbers of one street: how many different props, facades and set pieces it shows and the longest run of the same one side by side.</summary>
public sealed record StreetAuditRow(int Street, District District, int Props, int DistinctProps, int MaxPropRun, int Buildings, int DistinctFacades, int MaxFacadeRun, int SetPieces, int DistinctSetPieces);

/// <summary>The repetition numbers of one district over every street of a set of cities.</summary>
public sealed record DistrictAuditRow(District District, int Streets, int Props, int DistinctProps, int Facades, int DistinctFacades, float TopFiveShare, IReadOnlyList<(string Id, int Count)> Histogram, IReadOnlyList<(string Key, int Count)> FacadeHistogram);

/// <summary>Measures how repetitive a generated city is, so the variety passes can be judged by numbers instead of by eye. Pure: it only reads a finished city.</summary>
public static class WorldAudit
{
    /// <summary>Returns the key that says what a building looks like from the street: its kind and the facade style the kind got.</summary>
    public static string FacadeKey(BuildingInfo building)
        => $"{building.Type}:{FacadeStyles.Of(building.Type, building.Seed, building.District)}";

    /// <summary>Returns the longest run of equal neighbours in a sequence.</summary>
    public static int MaxRun(IEnumerable<string> sequence)
    {
        int best = 0;
        int run = 0;
        string? last = null;
        foreach (string item in sequence)
        {
            run = item == last ? run + 1 : 1;
            last = item;
            best = Math.Max(best, run);
        }

        return best;
    }

    /// <summary>Measures every ordinary street of a city.</summary>
    public static IReadOnlyList<StreetAuditRow> Streets(CityMap city)
    {
        List<StreetAuditRow> rows = [];
        foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0))
        {
            List<string> props = [.. street.StreetProps.OrderBy(p => p.Position.X).Select(p => p.Id)];
            List<string> facades = [.. city.Buildings.Where(b => b.Street == street.Id && !b.IsManor).OrderBy(b => b.CenterX).Select(FacadeKey)];
            rows.Add(new StreetAuditRow(street.Id, street.District, props.Count, props.Distinct().Count(), MaxRun(props), facades.Count, facades.Distinct().Count(), MaxRun(facades), street.SetPieces.Count, street.SetPieces.Distinct().Count()));
        }

        return rows;
    }

    /// <summary>Measures every district over the streets of the given cities.</summary>
    public static IReadOnlyList<DistrictAuditRow> Districts(IEnumerable<CityMap> cities)
    {
        Dictionary<District, Dictionary<string, int>> props = [];
        Dictionary<District, Dictionary<string, int>> facadeKinds = [];
        Dictionary<District, int> streets = [];
        Dictionary<District, int> facades = [];
        foreach (CityMap city in cities)
        {
            foreach (ZoneInfo street in city.Zones.Where(z => z.Kind == ZoneKind.Street && z.StreetIndex >= 0))
            {
                streets[street.District] = streets.GetValueOrDefault(street.District) + 1;
                Dictionary<string, int> histogram = props.TryGetValue(street.District, out Dictionary<string, int>? found) ? found : props[street.District] = [];
                foreach (StreetProp prop in street.StreetProps)
                {
                    histogram[prop.Id] = histogram.GetValueOrDefault(prop.Id) + 1;
                }

                Dictionary<string, int> kinds = facadeKinds.TryGetValue(street.District, out Dictionary<string, int>? seen) ? seen : facadeKinds[street.District] = [];
                foreach (BuildingInfo building in city.Buildings.Where(b => b.Street == street.Id && !b.IsManor))
                {
                    string key = FacadeKey(building);
                    kinds[key] = kinds.GetValueOrDefault(key) + 1;
                    facades[street.District] = facades.GetValueOrDefault(street.District) + 1;
                }
            }
        }

        List<DistrictAuditRow> rows = [];
        foreach (District district in Enum.GetValues<District>())
        {
            Dictionary<string, int> histogram = props.GetValueOrDefault(district) ?? [];
            int total = histogram.Values.Sum();
            List<(string Id, int Count)> ordered = [.. histogram.OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value))];
            float top = total == 0 ? 0f : ordered.Take(5).Sum(p => p.Count) / (float)total;
            rows.Add(new DistrictAuditRow(district, streets.GetValueOrDefault(district), total, histogram.Count, facades.GetValueOrDefault(district), facadeKinds.GetValueOrDefault(district)?.Count ?? 0, top, ordered, [.. (facadeKinds.GetValueOrDefault(district) ?? []).OrderByDescending(p => p.Value).ThenBy(p => p.Key, StringComparer.Ordinal).Select(p => (p.Key, p.Value))]));
        }

        return rows;
    }
}
