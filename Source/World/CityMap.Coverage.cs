namespace Markwardt.ZombieSurvival;

public sealed partial class CityMap
{
    /// <summary>Gets the encounters planned for the city, laid out before the coverage pass and the same the planner lays out for the finished city, so the loading code can use them instead of planning twice.</summary>
    public IReadOnlyList<EncounterPlan> PlannedEncounters { get; private set; } = [];

    /// <summary>Gets how many streets had to take their coverage props back because they moved an encounter.</summary>
    public int CoverageFallbacks { get; private set; }

    /// <summary>Runs the last street pass from its own seeded stream (7000): plans the encounters, puts the props that no older pass placed in the district of each street into free room away from them, then plans again and, for a street whose encounters moved, takes its coverage props back and places them again keeping a wider distance, so nothing placed earlier moves and every encounter keeps its place.</summary>
    private void ApplyCoverage()
    {
        List<EncounterPlan> before;
        List<EncounterPlan> held = [];
        using (StartupTrace.Begin("Coverage.Plan(before)"))
        {
            before = EncounterPlanner.Plan(this, held);
        }

        PlannedEncounters = before;

        // The ground of an encounter a vignette replaced stays as free as that of the vignette.
        held.AddRange(before);
        List<ZoneInfo> streets = [.. Zones.Where(z => z.Kind == ZoneKind.Street)];
        Dictionary<int, (List<StreetProp> Props, List<Rect2> Blockers, List<string> Pieces, List<ContainerInfo> Containers)> snapshots = streets.ToDictionary(z => z.Id, z => (new List<StreetProp>(z.StreetProps), new List<Rect2>(z.Blockers), new List<string>(z.SetPieces), new List<ContainerInfo>(z.Containers)));
        using (StartupTrace.Begin("Coverage.Cover"))
        {
            foreach (ZoneInfo street in streets)
            {
                Cover(street, streets, held, StreetSetPieces.CoverageReserve);
            }
        }

        // A street whose encounters moved takes its coverage props back and gets them again at a wider distance; one that still moves gets none.
        float[] reserves = [StreetSetPieces.CoverageWideReserve, 0f];
        List<ZoneInfo> moved = streets;
        foreach (float reserve in reserves)
        {
            List<EncounterPlan> after;
            using (StartupTrace.Begin("Coverage.Plan(after)"))
            {
                after = EncounterPlanner.Plan(this);
            }

            moved = [.. moved.Where(z => Signature(before, z.Id) != Signature(after, z.Id))];
            if (moved.Count == 0)
            {
                break;
            }

            CoverageFallbacks += moved.Count;

            foreach (ZoneInfo street in moved)
            {
                Restore(street, snapshots[street.Id]);
                if (reserve > 0f)
                {
                    Cover(street, streets, held, reserve);
                }
            }
        }

        using (StartupTrace.Begin("Coverage.Rescue"))
        {
            Rescue(streets, before, held);
        }

        using (StartupTrace.Begin("Coverage.KeepReachable"))
        {
            foreach (ZoneInfo street in streets)
            {
                HashSet<StreetProp> older = new(snapshots[street.Id].Props, ReferenceEqualityComparer.Instance);
                street.CoverageProps.Clear();
                street.CoverageProps.AddRange(street.StreetProps.Where(p => !older.Contains(p)));
                KeepContainersReachable(street);
            }
        }
    }

    // A prop with a frontage rule that still stands in no street of its district (a playground at the school) is tried once more with the loose junk of a street swept off its spot, all at once and kept only for the streets whose encounters stay as planned.
    private void Rescue(List<ZoneInfo> streets, List<EncounterPlan> before, List<EncounterPlan> held)
    {
        Dictionary<int, (List<StreetProp> Props, List<Rect2> Blockers, List<string> Pieces, List<ContainerInfo> Containers)> snapshots = [];
        bool rescued = false;
        foreach (IGrouping<District, ZoneInfo> district in streets.GroupBy(z => z.District))
        {
            HashSet<string> seen = [.. district.SelectMany(z => z.StreetProps.Select(p => p.Id))];
            foreach (string id in StreetPropCatalog.All.Select(d => d.Id).OrderBy(id => id, StringComparer.Ordinal).Where(id => !seen.Contains(id) && StreetPropContext.Allows(id, district.Key) && StreetPropContext.Of(id).Fronts.Count > 0))
            {
                foreach (ZoneInfo street in district.Where(z => z.Frontage.Any(f => StreetPropContext.Of(id).Fronts.Contains(f.Type))))
                {
                    snapshots.TryAdd(street.Id, (new(street.StreetProps), new(street.Blockers), new(street.SetPieces), new(street.Containers)));
                    float limit = street.Id == 0 ? Manor.SpanX0 - 40 : street.Width;
                    IReadOnlyList<(float X0, float X1)> reserved = StreetSetPieces.CoverageReserved(held.Where(p => p.Zone == street.Id), StreetSetPieces.CoverageReserve);
                    if (StreetSetPieces.RescueCoverage(street, id, SeededRandom.From(Seed, 7001, street.Id), KeepClear(street), limit, reserved))
                    {
                        rescued = true;
                        break;
                    }
                }
            }
        }

        // Nothing was put back on any street, so the encounters are the ones already planned.
        if (snapshots.Count == 0 || !rescued)
        {
            return;
        }

        List<EncounterPlan> after = EncounterPlanner.Plan(this);
        foreach (ZoneInfo street in streets.Where(z => snapshots.ContainsKey(z.Id) && Signature(before, z.Id) != Signature(after, z.Id)))
        {
            Restore(street, snapshots[street.Id]);
        }
    }

    private void Cover(ZoneInfo street, List<ZoneInfo> streets, List<EncounterPlan> plans, float reserve)
    {
        float limit = street.Id == 0 ? Manor.SpanX0 - 40 : street.Width;
        List<ZoneInfo> kin = [.. streets.Where(z => z.District == street.District)];
        HashSet<string> seen = [.. kin.SelectMany(z => z.StreetProps.Select(p => p.Id))];
        HashSet<string> pieces = [.. kin.SelectMany(z => z.SetPieces)];
        StreetSetPieces.ApplyCoverage(street, SeededRandom.From(Seed, 7000, street.Id), KeepClear(street), limit, StreetSetPieces.CoverageReserved(plans.Where(p => p.Zone == street.Id), reserve), seen, pieces, kin[0] == street);
    }

    // A prop the pass added must not take the place of a container's user or wall it off from the gates: while a use point cannot be stood on or reached, the added props nearest to it that block are taken back.
    private void KeepContainersReachable(ZoneInfo street)
    {
        if (street.Containers.Count == 0 || street.CoverageProps.Count == 0)
        {
            return;
        }

        for (int round = 0; round < 10; round++)
        {
            NavGrid grid = new(street);
            Vector2[] anchors = [.. street.Gates.Where(g => g.Side.IsHorizontalEdge).Select(street.Arrival)];
            ContainerInfo? stuck = street.Containers.FirstOrDefault(c => !street.CanStand(c.UsePoint) || !StreetContainers.Reaches(street, c, c.UsePoint) || (anchors.Length > 0 && !anchors.Any(a => grid.Region(a) == grid.Region(c.UsePoint))));
            if (stuck is null)
            {
                return;
            }

            StreetProp? culprit = street.CoverageProps.Where(p => StreetPropCatalog.Get(p.Id).Blocks && Math.Abs(p.Position.X - stuck.UsePoint.X) < 200f).OrderBy(p => Math.Abs(p.Position.X - stuck.UsePoint.X)).FirstOrDefault();
            if (culprit is null)
            {
                return;
            }

            StreetSetPieces.RemoveProps(street, [culprit]);
            street.CoverageProps.Remove(culprit);
        }
    }

    private static void Restore(ZoneInfo street, (List<StreetProp> Props, List<Rect2> Blockers, List<string> Pieces, List<ContainerInfo> Containers) snapshot)
    {
        street.StreetProps.Clear();
        street.StreetProps.AddRange(snapshot.Props);
        street.Blockers.Clear();
        street.Blockers.AddRange(snapshot.Blockers);
        street.SetPieces.Clear();
        street.SetPieces.AddRange(snapshot.Pieces);
        street.Containers.Clear();
        street.Containers.AddRange(snapshot.Containers);
    }

    private static string Signature(List<EncounterPlan> plans, int zone)
        => string.Join(";", plans.Where(p => p.Zone == zone).Select(p => $"{p.Key}:{p.Kind}:{p.Anchor}:{p.Seed}:{string.Join(",", p.Points.OrderBy(q => q.Key, StringComparer.Ordinal).Select(q => $"{q.Key}={q.Value}"))}"));
}
