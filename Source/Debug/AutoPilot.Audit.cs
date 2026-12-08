namespace Markwardt.ZombieSurvival;

public partial class AutoPilot
{
    /// <summary>Prints the repetition numbers of the cities of --seeds (default 4,15,12345,777): per district the distinct props and facades and the share of the five commonest props, and per street the worst runs.</summary>
    private void Audit()
    {
        int[] seeds = [.. arguments.GetValueOrDefault("seeds", "4,15,12345,777").Split(',', StringSplitOptions.RemoveEmptyEntries).Select(s => int.Parse(s, System.Globalization.CultureInfo.InvariantCulture))];
        List<CityMap> cities = [.. seeds.Select(s => CityMap.Generate(s))];
        List<StreetAuditRow> all = [];
        foreach (CityMap city in cities)
        {
            all.AddRange(WorldAudit.Streets(city));
        }

        GD.Print($"audit: {cities.Count} cities, {all.Count} streets");
        GD.Print($"audit: streets mean distinct props {all.Average(r => r.DistinctProps):0.0}, max prop run {all.Max(r => r.MaxPropRun)} (mean {all.Average(r => r.MaxPropRun):0.00}), mean distinct facades {all.Average(r => r.DistinctFacades):0.0}, max facade run {all.Max(r => r.MaxFacadeRun)} (mean {all.Average(r => r.MaxFacadeRun):0.00}), mean set pieces {all.Average(r => r.SetPieces):0.00}, distinct {all.Average(r => r.DistinctSetPieces):0.00}, streets without a piece {all.Count(r => r.SetPieces == 0)}");
        foreach (DistrictAuditRow row in WorldAudit.Districts(cities))
        {
            List<StreetAuditRow> own = [.. all.Where(r => r.District == row.District)];
            GD.Print($"audit: {row.District,-10} streets {row.Streets,3} props {row.Props,5} distinct {row.DistinctProps,3} facades {row.Facades,4} distinct {row.DistinctFacades,3} top5 share {row.TopFiveShare:0.00} | per street props {own.DefaultIfEmpty().Average(r => r?.DistinctProps ?? 0):0.0} run {own.DefaultIfEmpty().Average(r => r?.MaxPropRun ?? 0):0.00} facades {own.DefaultIfEmpty().Average(r => r?.DistinctFacades ?? 0):0.0} frun {own.DefaultIfEmpty().Average(r => r?.MaxFacadeRun ?? 0):0.00} pieces {own.DefaultIfEmpty().Average(r => r?.SetPieces ?? 0):0.0}");
            GD.Print($"audit:   top {string.Join(", ", row.Histogram.Take(8).Select(h => $"{h.Id} {h.Count}"))}");
            GD.Print($"audit:   facades {string.Join(", ", row.FacadeHistogram.Take(10).Select(h => $"{h.Key} {h.Count}"))}");
        }
    }
}
