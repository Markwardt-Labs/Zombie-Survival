namespace Markwardt.ZombieSurvival;

public static partial class StreetSetPieces
{
    /// <summary>How many props the coverage pass adds to a street beyond its loop carriers.</summary>
    public static readonly int CoverageBudget = 24;

    /// <summary>How many props of <see cref="WideProp"/> pixels or more the coverage pass adds to a street.</summary>
    public static readonly int CoverageWideBudget = 24;

    /// <summary>The width from which a prop counts as wide for the coverage pass.</summary>
    public static readonly int WideProp = 56;

    /// <summary>How many set pieces missing from the city the coverage pass adds to a street.</summary>
    public static readonly int CoveragePieces = 2;

    /// <summary>How far an encounter keeps coverage props away along the street at first, on top of the width of its own pieces.</summary>
    // Carriers of loops stand past the first screen of the street, where the loops are seen and the tour looks for them.
    private static readonly float carrierMinX = 330f;

    public static readonly float CoverageReserve = 40f;

    /// <summary>How far it keeps them away when the first try changed the encounters of the street.</summary>
    public static readonly float CoverageWideReserve = 160f;

    /// <summary>The props that carry an ambient loop and that the coverage pass puts in the first street of a district, so every city shows the flames, vents, dust, steam, lanterns, screens and smoke they source. Chance gated loops get a few of them.</summary>
    private static readonly Dictionary<District, (string Id, int Count)[]> coverageCarriers = new()
    {
        [District.Suburbs] = [("flag_halfmast", 1), ("water_station", 1), ("tent", 2)],
        [District.Midtown] = [("billboard_ads", 1), ("signal_pole", 1), ("patio_heater", 1), ("charging_post", 1), ("info_kiosk", 1), ("water_station", 1)],
        [District.Downtown] = [("billboard_ads", 1), ("signal_pole", 1), ("patio_heater", 1), ("charging_post", 1), ("info_kiosk", 1)],
        [District.Medical] = [("decon_tunnel", 1), ("water_station", 1), ("medical_tent", 1), ("tent", 1)],
        [District.Military] = [("barrel_camp", 2), ("tent", 2), ("army_tent_big", 1), ("airdrop_chute", 1)],
        [District.Industrial] = [("tank_row", 3), ("hopper_bin", 2), ("torch_cart", 2), ("barrel_camp", 1)],
        [District.Waterfront] = [("boil_pot", 1), ("fish_drying_line", 1), ("tent", 1)],
        [District.OldTown] = [("lantern_stand", 1), ("stone_fountain", 1), ("flag_halfmast", 1)],
    };

    private static readonly Lazy<HashSet<string>> common = new(CommonIds);

    // The ids the older passes place whenever there is room: the pools, clusters and plans of the streets and the plain single props of every round but the eleventh, which skips half of them.
    private static HashSet<string> CommonIds()
    {
        HashSet<string> ids = [.. StreetPropPlacer.Ids(), .. DistrictStreetProps.Ids(), .. DistrictStyles.Ids()];
        foreach (Dictionary<District, (string Id, int Count, Row Row)[]> table in new[] { extras, moreExtras, sixthExtras, seventhExtras, eighthExtras, ninthExtras })
        {
            foreach ((string id, _, _) in table.Values.SelectMany(v => v))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    /// <summary>Returns the ids of the props the coverage pass puts in the first street of a district to carry the loops.</summary>
    public static IEnumerable<string> CoverageCarrierIds()
        => coverageCarriers.Values.SelectMany(c => c.Select(x => x.Id)).Distinct();

    /// <summary>Returns the x ranges of a street the coverage pass must leave alone because an encounter planned before it stands there: from the left of its leftmost piece, spot or blocker to the right of its rightmost, widened by a reserve.</summary>
    public static IReadOnlyList<(float X0, float X1)> CoverageReserved(IEnumerable<EncounterPlan> plans, float reserve)
    {
        List<(float X0, float X1)> ranges = [];
        foreach (EncounterPlan plan in plans)
        {
            List<float> xs = [plan.Anchor.X, .. plan.Points.Values.Select(p => p.X), .. plan.Spots.Select(s => s.Point.X)];
            foreach (Rect2 rect in EncounterBlockers.Of(plan, new EncounterState(plan, [])).Concat(EncounterBlockers.Of(plan, new EncounterState(plan, [$"{plan.Key}:open", $"{plan.Key}:switch", plan.Key]))))
            {
                xs.Add(rect.Position.X);
                xs.Add(rect.End.X);
            }

            ranges.Add((xs.Min() - reserve, xs.Max() + reserve));
        }

        return ranges;
    }

    /// <summary>
    /// Places the props the older passes never put in the district of this city, the last pass of a street and from a random of its own. It only takes free room: nothing is swept away, it keeps off the doors, gates and walking lane like every other pass and, on the sidewalk and the upper road row, off the ranges the planned encounters need. The first street of a district gets its loop carriers first;
    /// then props with a frontage rule whose frontage stands here, then every other prop of the district that is still missing in random order, until <see cref="CoverageBudget"/> are placed. <paramref name="seen"/> holds the ids already placed in the district of the city and is added to.
    /// </summary>
    public static int ApplyCoverage(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit, IReadOnlyList<(float X0, float X1)> reserved, ISet<string> seen, ISet<string> seenPieces, bool first)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        int placed = 0;
        if (first && coverageCarriers.TryGetValue(street.District, out (string Id, int Count)[]? carriers))
        {
            foreach ((string id, int count) in carriers)
            {
                for (int i = 0; i < count; i++)
                {
                    if (TryCoverage(street, id, random, keepClear, band, end, reserved, false, carrierMinX) || TryCoverage(street, id, random, keepClear, band, end, reserved))
                    {
                        seen.Add(id);
                    }
                }
            }
        }

        // Then the tableaux of the district that no street of the city has yet, as long as every part stands in free room, before the single props take the room they need.
        List<Piece> missing = [.. AllPiecesOf(street.District).Where(piece => !seenPieces.Contains(piece.Name))];
        random.Shuffle(missing);
        int pieces = 0;
        foreach (Piece piece in missing)
        {
            if (pieces >= CoveragePieces)
            {
                break;
            }

            if (TryCoveragePiece(street, piece, random, keepClear, band, end, reserved))
            {
                street.SetPieces.Add(piece.Name);
                seenPieces.Add(piece.Name);
                pieces++;
            }
        }

        List<string> framed = [];
        List<string> wide = [];
        List<string> narrow = [];
        foreach (string id in StreetPropCatalog.All.Select(d => d.Id).OrderBy(id => id, StringComparer.Ordinal))
        {
            if (seen.Contains(id) || !StreetPropContext.Allows(id, street.District))
            {
                continue;
            }

            StreetPropRule rule = StreetPropContext.Of(id);
            if (rule.Fronts.Count > 0)
            {
                if (street.Frontage.Any(f => rule.Fronts.Contains(f.Type)))
                {
                    framed.Add(id);
                }
            }
            else if (StreetPropCatalog.Get(id).Width >= WideProp)
            {
                wide.Add(id);
            }
            else
            {
                narrow.Add(id);
            }
        }

        random.Shuffle(framed);
        random.Shuffle(wide);
        random.Shuffle(narrow);
        int whimsical = 0;

        // Wide props get a budget of their own: they are the hardest to fit, and narrow ones would use up every free run first.
        foreach ((IEnumerable<string> ids, int cap) in new[] { (framed.AsEnumerable(), 10), (wide.AsEnumerable(), CoverageWideBudget), (narrow.AsEnumerable(), CoverageBudget) })
        {
            int made = 0;
            foreach (string id in ids)
            {
                if (made >= cap)
                {
                    break;
                }

                if (StreetPropContext.Whimsical.Contains(id) && whimsical > 0)
                {
                    continue;
                }

                if (TryCoverage(street, id, random, keepClear, band, end, reserved))
                {
                    seen.Add(id);
                    placed++;
                    made++;
                    whimsical += StreetPropContext.Whimsical.Contains(id) ? 1 : 0;
                }
            }
        }

        return placed;
    }

    /// <summary>Places one prop that no street of the district got, sweeping loose junk off its spot when that is the only way. Returns whether it stands.</summary>
    public static bool RescueCoverage(ZoneInfo street, string id, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit, IReadOnlyList<(float X0, float X1)> reserved)
        => TryCoverage(street, id, random, keepClear, DistrictStyles.Of(street.District)?.FreeBand, Math.Min(street.Width - 180f, limit), reserved, true);

    private static bool TryCoveragePiece(ZoneInfo street, Piece piece, SeededRandom random, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, IReadOnlyList<(float X0, float X1)> reserved)
    {
        float width = piece.Width;
        float from = 170f + (width / 2f) - piece.Shift;
        float to = end - (width / 2f) - piece.Shift;
        if (to <= from)
        {
            return false;
        }

        bool roadOnly = piece.Parts.All(p => StreetPropCatalog.Get(p.Id).Placement == StreetPlacement.Road || p.Row == Row.Lower);
        float left = piece.Parts.Min(p => p.Dx - (StreetPropCatalog.Get(p.Id).Width / 2f));
        float right = piece.Parts.Max(p => p.Dx + (StreetPropCatalog.Get(p.Id).Width / 2f));
        float start = random.Range(from, to);
        for (float step = 0f; step <= to - from; step += 24f)
        {
            float x = from + ((start - from + step) % Math.Max(1f, to - from + 1f));
            if (!roadOnly && reserved.Any(r => x + right > r.X0 && x + left < r.X1))
            {
                continue;
            }

            if (TryPlace(street, piece, random, keepClear, band, end, x, true, true, null, 15f))
            {
                return true;
            }
        }

        return false;
    }

    private static float[] CoverageYs(StreetPropDef def, Row row)
    {
        float depth = def.Blocks ? def.FootDepth : 0f;
        switch (row)
        {
            case Row.Back:
                return [CityMap.FloorTop + 20f, CityMap.FloorTop + 16f, CityMap.FloorTop + 24f, CityMap.FloorTop + 13f, CityMap.FloorTop + 27f, CityMap.FloorTop + 9f, CityMap.FloorTop + 31f];
            case Row.Front:
                return [CityMap.FloorTop + 38f, CityMap.FloorTop + 33f, CityMap.FloorTop + 43f, CityMap.FloorTop + 29f, CityMap.FloorTop + 44f];
            case Row.Upper:
                return [laneTop - 3f, laneTop - 9f, laneTop - 14f];
            default:
                float low = Math.Min(CityMap.FloorBottom - 6f, laneBottom + depth + 4f);
                return [low, Math.Min(CityMap.FloorBottom - 6f, low + 6f), CityMap.FloorBottom - 6f];
        }
    }

    private static bool TryCoverage(ZoneInfo street, string id, SeededRandom random, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, IReadOnlyList<(float X0, float X1)> reserved, bool sweepClutter = false, float minX = 170f)
    {
        StreetPropDef def = StreetPropCatalog.Get(id);
        Row[] rows = def.Placement switch
        {
            StreetPlacement.Road => [Row.Lower, Row.Upper],
            StreetPlacement.Sidewalk => def.Height >= 44 ? [Row.Back, Row.Front] : [Row.Front, Row.Back],
            _ => [Row.Front, Row.Back, Row.Lower, Row.Upper],
        };
        float half = def.Width / 2f;
        float from = minX + half;
        float to = end - half;
        if (to <= from)
        {
            return false;
        }

        float start = random.Range(from, to);

        // The cheap tests that only depend on x (the district rule and its frontage, the doors, the planned encounters) are made once, so the sweep over the rows and heights only runs the full check at spots that can work.
        // The props the containers are made of keep a wider berth from the gates, as the container planner does.
        bool dedicated = StreetContainers.DedicatedIds.Contains(id);
        float doorReach = (def.FootWidth / 2f) + (dedicated ? 38f : 15f);
        List<float> byDoor = [];
        List<float> onRoad = [];
        float stride = def.Width >= WideProp || StreetPropContext.Of(id).Fronts.Count > 0 ? 8f : 16f;
        for (float step = 0f; step <= to - from; step += stride)
        {
            float x = from + ((start - from + step) % Math.Max(1f, to - from + 1f));
            if (!StreetPropContext.Fits(street, id, x))
            {
                continue;
            }

            onRoad.Add(x);
            if (!reserved.Any(r => x + half > r.X0 && x - half < r.X1) && (!def.Blocks || keepClear.All(c => Math.Abs(c - x) >= doorReach)))
            {
                byDoor.Add(x);
            }
        }

        float reachDoor = dedicated ? 24f : 15f;
        List<Rect2> none = [];
        List<StreetProp> sweep = [];
        foreach (Row row in rows)
        {
            foreach (float y in CoverageYs(def, row))
            {
                Piece piece = new(id, [new Part(id, 0f, row)]);
                IEnumerable<float> xs = row == Row.Lower ? onRoad : byDoor;
                // Every candidate at this y fails the same row tests, so the row is skipped as a whole; the others only look at the props and blockers near this y. A candidate that fits is placed by the very call the old loop made.
                float footY = MathF.Round(y);
                if (!StreetPlacements.Allows(def.Placement, footY) || (street.District == District.Downtown && footY >= StreetPlacements.RoadTop))
                {
                    continue;
                }

                if (def.Blocks && ((footY > laneTop && footY - def.FootDepth < laneBottom) || (band is { } free && footY > free.Top && footY - def.FootDepth < free.Bottom)))
                {
                    continue;
                }

                Near near = new([.. street.StreetProps.Where(o => Math.Abs(o.Position.Y - footY) < 10f)], def.Blocks ? NearBlockers(street, def, footY) : []);
                List<(float Lo, float Hi)> forbidden = Forbidden(street, def, footY, near, sweepClutter, !dedicated, reachDoor);
                foreach (float x in xs)
                {
                    if (IsForbidden(forbidden, x))
                    {
                        continue;
                    }

                    sweep.Clear();
                    Vector2 foot = new(MathF.Round(x), footY);
                    if (Fits(street, def, foot, keepClear, band, end, none, sweep, out Rect2? _, !dedicated, true, reachDoor, sweepClutter, near) && TryPlace(street, piece, random, keepClear, band, end, x, !dedicated, true, y, reachDoor, sweepClutter))
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }

    private static List<Rect2> NearBlockers(ZoneInfo street, StreetPropDef def, float footY)
    {
        Rect2 level = Colliders.Of(def, new Vector2(0f, footY));
        return [.. street.Blockers.Where(b => b.Position.Y - 5f <= level.End.Y && b.End.Y + 5f >= level.Position.Y)];
    }

    // The x ranges at one foot y where a candidate certainly fails: beside a prop or blocker that is never swept away and, for props that the gates keep clear of, beside a gate. Every range is shrunk by a pixel so a candidate near its edge still gets the exact test.
    private static List<(float Lo, float Hi)> Forbidden(ZoneInfo street, StreetPropDef def, float footY, Near near, bool sweepClutter, bool arrivalsOnly, float doorReach)
    {
        List<(float Lo, float Hi)> ranges = [];
        float half = def.Width / 2f;
        foreach (StreetProp o in near.Props)
        {
            StreetPropDef other = StreetPropCatalog.Get(o.Id);
            if ((other.FootDepth > 0 || other.Blocks) && (!clutter.Contains(o.Id) || IsContainer(street, o) || (!sweepClutter && (other.Blocks || street.StreetProps.Count(p => p.Id == o.Id) < 3))))
            {
                float reach = half + (other.Width / 2f) + 2f - 1f;
                ranges.Add((o.Position.X - reach, o.Position.X + reach));
            }
        }

        if (def.Blocks)
        {
            Rect2 level = Colliders.Of(def, new Vector2(0f, footY));
            float footHalf = def.FootWidth / 2f;
            foreach (Rect2 blocker in near.Blockers)
            {
                Rect2 grown = blocker.Grow(5f);
                bool hard = !sweepClutter || street.StreetProps.FirstOrDefault(p => clutter.Contains(p.Id) && Colliders.Of(StreetPropCatalog.Get(p.Id), p.Position) == blocker) is not { } owner || IsContainer(street, owner);
                if (hard && grown.Position.Y < level.End.Y - 0.01f && grown.End.Y > level.Position.Y + 0.01f)
                {
                    ranges.Add((grown.Position.X - footHalf + 1f, grown.End.X + footHalf - 1f));
                }
            }

            if (!arrivalsOnly)
            {
                float reach = footHalf + doorReach + 14f - 1f;
                foreach (GateInfo gate in street.Gates)
                {
                    ranges.Add((gate.Position - reach, gate.Position + reach));
                }
            }
        }

        ranges.Sort();
        List<(float Lo, float Hi)> merged = [];
        foreach ((float lo, float hi) in ranges.Where(r => r.Hi > r.Lo))
        {
            if (merged.Count > 0 && lo <= merged[^1].Hi)
            {
                merged[^1] = (merged[^1].Lo, Math.Max(merged[^1].Hi, hi));
            }
            else
            {
                merged.Add((lo, hi));
            }
        }

        return merged;
    }

    private static bool IsForbidden(List<(float Lo, float Hi)> ranges, float x)
    {
        int low = 0;
        int high = ranges.Count - 1;
        while (low <= high)
        {
            int middle = (low + high) / 2;
            if (x <= ranges[middle].Lo)
            {
                high = middle - 1;
            }
            else if (x >= ranges[middle].Hi)
            {
                low = middle + 1;
            }
            else
            {
                return true;
            }
        }

        return false;
    }
}
