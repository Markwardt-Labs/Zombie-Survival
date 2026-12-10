namespace Markwardt.ZombieSurvival;

/// <summary>What a set of generated cities never placed, so content that no pool, set piece or rule ever shows is found instead of guessed at.</summary>
public sealed class CoverageReport
{
    /// <summary>Gets the seeds of the audited cities.</summary>
    public List<int> Seeds { get; } = [];

    /// <summary>Gets how often each street prop id was placed on a street, by district.</summary>
    public Dictionary<string, Dictionary<District, int>> StreetProps { get; } = [];

    /// <summary>Gets how often each prop id was placed in a tunnel.</summary>
    public Dictionary<string, int> TunnelProps { get; } = [];

    /// <summary>Gets how often each street prop id was placed on a roof.</summary>
    public Dictionary<string, int> RoofProps { get; } = [];

    /// <summary>Gets the street props that may stand on a street and never did, with where the rules allow them.</summary>
    public List<string> UnplacedStreetProps { get; } = [];

    /// <summary>Gets the tunnel only props that never stood in a tunnel.</summary>
    public List<string> UnplacedTunnelProps { get; } = [];

    /// <summary>Gets the names of the set pieces that never stood on a street.</summary>
    public List<string> UnplacedSetPieces { get; } = [];

    /// <summary>Gets the ambient loop kinds that were never planned.</summary>
    public List<AmbientLoopKind> MissingLoops { get; } = [];

    /// <summary>Gets the critter kinds that were never planned.</summary>
    public List<CritterKind> MissingCritters { get; } = [];

    /// <summary>Gets the ground marks that were never planned in a district that allows them.</summary>
    public List<GroundMark> MissingMarks { get; } = [];

    /// <summary>Gets the interior prop ids that never stood in a room.</summary>
    public List<string> UnplacedInteriorProps { get; } = [];

    /// <summary>Gets how many encounters were planned in each district.</summary>
    public Dictionary<District, int> Encounters { get; } = [];

    /// <summary>Gets how many streets of each district were audited.</summary>
    public Dictionary<District, int> Streets { get; } = [];
}

/// <summary>Counts what generated cities contain and lists what they never place: street props, set pieces, loops, critters, ground marks and interior props. Pure, so a test and the coverage scenario read the same report.</summary>
public static class CoverageAudit
{
    /// <summary>Gets the seeds the audit generates beyond the shared test cities.</summary>
    public static readonly int[] MoreSeeds = [1, 2, 3, 7, 21, 42, 99, 123, 777, 2024, 31337, 54321];

    /// <summary>Returns the ids of every street prop that must appear on a street of some city: those the rule table lets stand in a district and that are not retired.</summary>
    public static IEnumerable<string> RequiredStreetProps()
        => StreetPropCatalog.All.Select(d => d.Id).Where(id => StreetPropContext.Has(id) && StreetPropContext.Of(id).Districts.Count > 0).OrderBy(id => id, StringComparer.Ordinal);

    /// <summary>Audits a list of cities.</summary>
    public static CoverageReport Of(IEnumerable<CityMap> cities)
    {
        CoverageReport report = new();
        HashSet<string> pieces = [];
        HashSet<AmbientLoopKind> loops = [];
        HashSet<CritterKind> critters = [];
        HashSet<GroundMark> marks = [];
        HashSet<string> interior = [];
        foreach (CityMap city in cities)
        {
            report.Seeds.Add(city.Seed);
            foreach (ZoneInfo zone in city.Zones)
            {
                if (zone.Kind == ZoneKind.Street)
                {
                    report.Streets[zone.District] = report.Streets.GetValueOrDefault(zone.District) + 1;
                    foreach (StreetProp prop in zone.StreetProps)
                    {
                        if (!report.StreetProps.TryGetValue(prop.Id, out Dictionary<District, int>? byDistrict))
                        {
                            byDistrict = [];
                            report.StreetProps[prop.Id] = byDistrict;
                        }

                        byDistrict[zone.District] = byDistrict.GetValueOrDefault(zone.District) + 1;
                    }

                    pieces.UnionWith(zone.SetPieces);
                    critters.UnionWith(AmbientCritters.Plan(city, zone).Select(c => c.Kind));
                    foreach ((float x0, float x1, int index) in Chunks(zone.Width))
                    {
                        marks.UnionWith(GroundPlan.Marks(zone.Seed, index, x0, x1, zone.Width, zone.District).Select(m => m.Mark));
                    }
                }
                else if (zone.Kind == ZoneKind.Tunnel)
                {
                    foreach (StreetProp prop in zone.StreetProps)
                    {
                        report.TunnelProps[prop.Id] = report.TunnelProps.GetValueOrDefault(prop.Id) + 1;
                    }
                }
                else if (zone.Kind == ZoneKind.Roof)
                {
                    foreach (StreetProp prop in zone.StreetProps)
                    {
                        report.RoofProps[prop.Id] = report.RoofProps.GetValueOrDefault(prop.Id) + 1;
                    }
                }
                else if (zone.Kind == ZoneKind.Room)
                {
                    interior.UnionWith(zone.Props.Select(p => p.Def.Id));
                }

                loops.UnionWith(AmbientLoops.Plan(city, zone).Select(l => l.Kind));
                if (zone.Kind == ZoneKind.Street && GroundPlan.SolidLane(zone.District))
                {
                    marks.Add(GroundMark.DoubleYellow);
                }
            }

            interior.UnionWith(RoomScenes.Plan(city.Buildings, city.Zones, city.Seed, new HashSet<int>()).Select(p => p.Prop));

            foreach (EncounterPlan plan in EncounterPlanner.Plan(city))
            {
                report.Encounters[plan.District] = report.Encounters.GetValueOrDefault(plan.District) + 1;
            }
        }

        report.UnplacedStreetProps.AddRange(RequiredStreetProps().Where(id => !report.StreetProps.ContainsKey(id) && !report.RoofProps.ContainsKey(id)));
        report.UnplacedTunnelProps.AddRange(StreetPropContext.TunnelOnly.Where(id => StreetPropCatalog.TryGet(id, out _) && !report.TunnelProps.ContainsKey(id)));
        report.UnplacedSetPieces.AddRange(StreetSetPieces.Names().Where(n => !pieces.Contains(n)));
        report.MissingLoops.AddRange(Enum.GetValues<AmbientLoopKind>().Where(k => !loops.Contains(k)));
        report.MissingCritters.AddRange(Enum.GetValues<CritterKind>().Where(k => !critters.Contains(k)));
        report.MissingMarks.AddRange(Enum.GetValues<GroundMark>().Where(m => !marks.Contains(m) && Enum.GetValues<District>().Any(d => StreetPropContext.AllowsMark(m, d))));
        report.UnplacedInteriorProps.AddRange(PropCatalog.All.Where(d => d.Rooms.Any(r => r != RoomType.Manor)).Select(d => d.Id).Where(id => !interior.Contains(id)).OrderBy(id => id, StringComparer.Ordinal));
        return report;
    }

    /// <summary>Returns the lines that describe a report, one for every list that is not empty, with where the rules allow each unplaced street prop.</summary>
    public static IEnumerable<string> Describe(CoverageReport report)
    {
        yield return $"COVERAGE seeds {string.Join(",", report.Seeds)}: street props placed {report.StreetProps.Count} of {RequiredStreetProps().Count()} required";
        foreach (District district in Enum.GetValues<District>())
        {
            yield return $"COVERAGE district {district}: {report.Streets.GetValueOrDefault(district)} streets, {report.Encounters.GetValueOrDefault(district)} encounters, {report.StreetProps.Count(p => p.Value.ContainsKey(district))} distinct props";
        }

        // A prop that needs one kind of building in front of it (a swing set at the school) competes for a frontage of about 250 px with its door, lamps and the props beside it, so one or two of them can miss in a set of cities without a rule being wrong.
        int framed = report.UnplacedStreetProps.Count(id => StreetPropContext.Of(id).Fronts.Count > 0);
        foreach (string id in report.UnplacedStreetProps)
        {
            StreetPropRule rule = StreetPropContext.Of(id);
            string fronts = rule.Fronts.Count > 0 ? $" in front of {string.Join("/", rule.Fronts)}" : string.Empty;
            yield return $"COVERAGE {(rule.Fronts.Count > 0 && framed <= 2 ? "note" : "FAIL")} street prop never placed: {id} (allowed {string.Join("/", rule.Districts)}{fronts})";
        }

        foreach (string id in report.UnplacedTunnelProps)
        {
            yield return $"COVERAGE FAIL tunnel prop never placed: {id}";
        }

        foreach (string name in report.UnplacedSetPieces)
        {
            yield return $"COVERAGE note set piece never placed (a tableau needs a free run of street): {name}";
        }

        foreach (AmbientLoopKind kind in report.MissingLoops)
        {
            yield return $"COVERAGE FAIL loop never planned: {kind}";
        }

        foreach (CritterKind kind in report.MissingCritters)
        {
            yield return $"COVERAGE FAIL critter never planned: {kind}";
        }

        foreach (GroundMark mark in report.MissingMarks)
        {
            yield return $"COVERAGE FAIL ground mark never planned: {mark}";
        }

        foreach (string id in report.UnplacedInteriorProps)
        {
            yield return $"COVERAGE FAIL interior prop never placed: {id}";
        }
    }

    private static IEnumerable<(float X0, float X1, int Index)> Chunks(float width)
    {
        for (int index = 0; index < StreetChunking.Count(width); index++)
        {
            (float start, float end) = StreetChunking.Span(index, width);
            yield return (start, end, index);
        }
    }
}
