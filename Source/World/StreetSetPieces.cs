namespace Markwardt.ZombieSurvival;

/// <summary>
/// Small themed tableaux (a bus stop with sheeted bodies, a burned out food truck with tables, a checkpoint with tents, a chapel yard with gravestones, a factory gate with barrels, a garage sale, a fenced playground and so on) that give each district its own identity,
/// placed after every other prop from their own seeded random so nothing placed earlier moves. A piece is placed whole or not at all: every part must fit the same rules as the variety pass (a free spot off the doors, gates and the walking lane, no overlap with a blocker),
/// and in Downtown the parts of a piece that stand in the wreck jam replace the wrecks under them and rely on the jam's own blocker.
/// </summary>
public static partial class StreetSetPieces
{
    /// <summary>The row a part of a set piece stands in.</summary>
    public enum Row
    {
        /// <summary>The back sidewalk row.</summary>
        Back,

        /// <summary>The front sidewalk row.</summary>
        Front,

        /// <summary>The road row above the walking lane.</summary>
        Upper,

        /// <summary>The road row below the walking lane.</summary>
        Lower,
    }

    /// <summary>One prop of a set piece, at an x offset from the middle of the piece.</summary>
    public sealed record Part(string Id, float Dx, Row Row);

    /// <summary>A named tableau of props.</summary>
    public sealed record Piece(string Name, Part[] Parts)
    {
        /// <summary>Gets the width of the piece from the left edge of its first part to the right edge of its last.</summary>
        public float Width => Parts.Max(p => p.Dx + (StreetPropCatalog.Get(p.Id).Width / 2f)) - Parts.Min(p => p.Dx - (StreetPropCatalog.Get(p.Id).Width / 2f));

        /// <summary>Gets the offset of the middle of the piece from the anchor, so a piece is centred on its span.</summary>
        public float Shift => (Parts.Max(p => p.Dx + (StreetPropCatalog.Get(p.Id).Width / 2f)) + Parts.Min(p => p.Dx - (StreetPropCatalog.Get(p.Id).Width / 2f))) / 2f;
    }

    private static readonly float laneTop = CityMap.LaneY - 8f - Colliders.FrontMargin;

    private static readonly float laneBottom = CityMap.LaneY + 10f;

    private static readonly HashSet<string> clutter = ["debris", "trash_bags", "trash_heap", "boxes_st", "cone", "tire_pile", "crate_pile", "barrels_st", "pallets_st", "fire_barrel", "cart_street", "bike_wreck", "mattress_st", "suitcase_st", "stroller", "bicycle", "trash_can", "car_wreck", "burned_car", "boat_hull", "truck", "car_van", "bench_wood", "bench", "planter", "flower_pots"];

    /// <summary>Props that carry painted text, which would read backwards if flipped.</summary>
    private static readonly HashSet<string> lettered = ["garage_sale_table", "lemonade_stand", "factory_gate", "sandwich_board", "delivery_van", "city_bus", "billboard_ads", "drive_in_sign", "subway_entrance", "stock_ticker", "parking_gate", "coffee_cart", "field_kitchen", "ambulance_boxy", "police_cruiser_suv", "police_van", "armored_carrier", "glass_bus_shelter", "garage_gate", "transit_map_board", "triage_sign", "barracks_sign", "yard_signs", "quarantine_board", "info_kiosk", "water_station", "kiosk_shuttered", "shuttered_stall", "family_minivan"];

    private static readonly string[] jamWrecks = ["car_wreck", "car_sedan", "car_van", "truck", "burned_car"];

    private static Part P(string id, float dx, Row row)
        => new(id, dx, row);

    private static readonly Dictionary<District, Piece[]> pieces = new()
    {
        [District.Suburbs] =
        [
            new("garage sale", [P("garage_sale_table", 0, Row.Front), P("sandwich_board", -52, Row.Front), P("shopping_carts", 60, Row.Front), P("for_sale_sign", 100, Row.Front)]),
            new("lemonade stand", [P("lemonade_stand", 0, Row.Back), P("kid_toys", 46, Row.Front), P("bicycle", -42, Row.Front)]),
            new("fenced playground", [P("swing_set", -44, Row.Back), P("slide_set", 30, Row.Back), P("picket_fence", -62, Row.Front), P("picket_fence", 2, Row.Front), P("picket_fence", 66, Row.Front)]),
            new("block party", [P("bunting_posts", 0, Row.Back), P("party_table", -44, Row.Front), P("party_table", 44, Row.Front), P("trash_bags", 96, Row.Front)]),
            new("roadside memorial", [P("roadside_cross", 0, Row.Front), P("flower_box", 36, Row.Front), P("roadside_cross", -30, Row.Back)]),
            new("school bus crash", [P("city_bus", 0, Row.Lower), P("sheet_bodies", -40, Row.Front), P("debris", 74, Row.Upper)]),
        ],
        [District.Midtown] =
        [
            new("bus stop vigil", [P("bus_shelter", 0, Row.Back), P("sheet_bodies", -62, Row.Front), P("sheet_bodies", 54, Row.Front), P("roadside_cross", 100, Row.Front)]),
            new("burned food truck", [P("burned_food_truck", 0, Row.Lower), P("cafe_set", -60, Row.Front), P("cafe_set", 36, Row.Front), P("trash_bags", 88, Row.Front)]),
            new("stalled bus", [P("city_bus", 0, Row.Lower), P("police_barrier", 90, Row.Upper), P("luggage_heap", -50, Row.Front)]),
            new("garage sale", [P("garage_sale_table", 0, Row.Front), P("sandwich_board", -52, Row.Front), P("shopping_carts", 60, Row.Front)]),
        ],
        [District.Downtown] =
        [
            new("collapsed overpass", [P("collapsed_slab", 0, Row.Lower), P("police_barrier", -80, Row.Lower), P("sheet_bodies", 74, Row.Lower)]),
            new("overturned garbage truck", [P("garbage_truck_over", 0, Row.Lower), P("trash_bags", 82, Row.Lower), P("debris", -78, Row.Lower)]),
            new("stalled bus", [P("city_bus", 0, Row.Lower), P("luggage_heap", 90, Row.Lower)]),
            new("news van", [P("delivery_van", 0, Row.Lower), P("sandwich_board", 74, Row.Upper)]),
        ],
        [District.Medical] =
        [
            new("ambulance bay", [P("ambulance", 0, Row.Lower), P("gurney_row", -84, Row.Front), P("gurney_row", 66, Row.Front), P("medical_tent", 0, Row.Back)]),
            new("morgue line", [P("sheet_bodies", -54, Row.Front), P("sheet_bodies", 0, Row.Front), P("sheet_bodies", 54, Row.Front), P("medical_tent", 0, Row.Back)]),
            new("quarantine checkpoint", [P("checkpoint_arm", 0, Row.Upper), P("checkpoint_booth", -64, Row.Front), P("hazard_drums", 60, Row.Front), P("police_barrier", 100, Row.Upper)]),
            new("evacuation bus", [P("city_bus", 0, Row.Lower), P("luggage_heap", -84, Row.Front), P("wheelchair_st", 80, Row.Front)]),
        ],
        [District.Military] =
        [
            new("crashed helicopter", [P("heli_wreck", 0, Row.Lower), P("fire_barrel", -80, Row.Front), P("debris", 76, Row.Upper)]),
            new("checkpoint with tents", [P("checkpoint_arm", 0, Row.Upper), P("checkpoint_booth", -64, Row.Front), P("army_tent_big", 66, Row.Back), P("sandbag_nest", -44, Row.Upper)]),
            new("field camp", [P("army_tent_big", -60, Row.Back), P("army_tent_big", 56, Row.Back), P("generator_st", 0, Row.Front), P("jerry_cans", 100, Row.Front)]),
        ],
        [District.Industrial] =
        [
            new("factory gate", [P("factory_gate", 0, Row.Back), P("barrels_st", -66, Row.Front), P("barrels_st", 66, Row.Front), P("hazard_drums", 0, Row.Front)]),
            new("scrap yard", [P("scrap_heap", -40, Row.Back), P("scrap_heap", 40, Row.Back), P("forklift", 0, Row.Lower)]),
            new("overturned garbage truck", [P("garbage_truck_over", 0, Row.Lower), P("trash_heap", 84, Row.Front)]),
            new("burned delivery", [P("delivery_van", 0, Row.Lower), P("pallets_st", -72, Row.Front)]),
        ],
        [District.Waterfront] =
        [
            new("docked barge", [P("barge_moored", 0, Row.Lower), P("bollard", -70, Row.Front), P("crate_pile", 62, Row.Front), P("net_pile", -24, Row.Front)]),
            new("boat ramp", [P("motorboat", 0, Row.Lower), P("rowboat_hull", -20, Row.Back), P("lobster_traps", 70, Row.Front)]),
            new("fish market", [P("market_stall", -44, Row.Back), P("market_stall", 44, Row.Back), P("fish_crates", 0, Row.Front), P("sandwich_board", 90, Row.Front)]),
        ],
        [District.OldTown] =
        [
            new("chapel yard", [P("gravestones", -90, Row.Back), P("gravestones", -34, Row.Back), P("grave_cross", 12, Row.Back), P("crypt_small", 62, Row.Back), P("iron_fence_gate", -62, Row.Front), P("iron_fence_gate", 0, Row.Front), P("iron_fence_gate", 62, Row.Front)]),
            new("market day", [P("market_stall", -40, Row.Back), P("market_stall", 44, Row.Back), P("flower_cart", 0, Row.Front), P("sandwich_board", 92, Row.Front)]),
            new("village well", [P("stone_well", 0, Row.Back), P("flower_box", -50, Row.Front), P("water_fountain", 46, Row.Front), P("bench_wood", 90, Row.Back)]),
        ],
    };

    /// <summary>The single props the pass adds to a district on top of its set pieces, filling the gaps the audit found: poles for the crows, vending machines, signs, carts and vehicles.</summary>
    private static readonly Dictionary<District, (string Id, int Count, Row Row)[]> extras = new()
    {
        [District.Suburbs] = [("utility_pole", 3, Row.Back), ("water_fountain", 1, Row.Front), ("delivery_van", 1, Row.Upper), ("sandwich_board", 1, Row.Front)],
        [District.Midtown] = [("utility_pole", 2, Row.Back), ("vending_pair", 2, Row.Back), ("sandwich_board", 2, Row.Front), ("city_bus", 1, Row.Lower), ("shopping_carts", 1, Row.Front)],
        [District.Downtown] = [("utility_pole", 1, Row.Back), ("vending_pair", 1, Row.Back), ("sandwich_board", 1, Row.Front)],
        [District.Medical] = [("utility_pole", 1, Row.Back), ("vending_pair", 1, Row.Back), ("shopping_carts", 1, Row.Front)],
        [District.Military] = [("utility_pole", 2, Row.Back), ("water_fountain", 1, Row.Back)],
        [District.Industrial] = [("utility_pole", 3, Row.Back), ("scrap_heap", 2, Row.Back), ("delivery_van", 1, Row.Lower), ("vending_pair", 1, Row.Back)],
        [District.Waterfront] = [("utility_pole", 2, Row.Back), ("motorboat", 1, Row.Lower), ("sandwich_board", 1, Row.Front), ("shopping_carts", 1, Row.Front)],
        [District.OldTown] = [("utility_pole", 2, Row.Back), ("water_fountain", 1, Row.Front), ("sandwich_board", 2, Row.Front)],
    };

    /// <summary>Returns every prop id the pass can place, so tests can check they exist and have painters.</summary>
    public static IEnumerable<string> Ids()
        => pieces.Values.Concat(morePieces.Values).Concat(sixthPieces.Values).SelectMany(p => p).SelectMany(p => p.Parts.Select(x => x.Id)).Concat(extras.Values.SelectMany(e => e.Select(x => x.Id))).Concat(moreExtras.Values.SelectMany(e => e.Select(x => x.Id))).Concat(sixthExtras.Values.SelectMany(e => e.Select(x => x.Id))).Concat(SeventhPieceProps()).Concat(EighthPieceProps()).Concat(NinthPieceProps()).Concat(EleventhPieceProps()).Concat(seventhExtras.Values.SelectMany(e => e.Select(x => x.Id))).Distinct();

    /// <summary>Returns the ids of the single props every pass adds to a district on top of its set pieces.</summary>
    public static IEnumerable<string> ExtraIdsOf(District district)
        => new[] { extras, moreExtras, sixthExtras, seventhExtras, eighthExtras, ninthExtras, eleventhExtras }.SelectMany(d => d.GetValueOrDefault(district) ?? []).Select(e => e.Id).Distinct();

    /// <summary>Returns the pieces of a district.</summary>
    public static IReadOnlyList<Piece> PiecesOf(District district)
        => [.. pieces.GetValueOrDefault(district) ?? [], .. morePieces.GetValueOrDefault(district) ?? [], .. sixthPieces.GetValueOrDefault(district) ?? []];

    /// <summary>Returns the names of every set piece of every district.</summary>
    public static IEnumerable<string> Names()
        => pieces.Values.Concat(morePieces.Values).Concat(sixthPieces.Values).Concat(seventhPieces.Values).Concat(eighthPieces.Values).Concat(ninthPieces.Values).Concat(eleventhPieces.Values).SelectMany(p => p.Select(x => x.Name)).Distinct();

    /// <summary>Returns every piece of a district, the sixth round ones included (the plain list of a district stays as the guarantee pass saw it).</summary>
    public static IReadOnlyList<Piece> AllPiecesOf(District district)
        => [.. PiecesOf(district), .. seventhPieces.GetValueOrDefault(district) ?? [], .. eighthPieces.GetValueOrDefault(district) ?? [], .. ninthPieces.GetValueOrDefault(district) ?? [], .. eleventhPieces.GetValueOrDefault(district) ?? []];

    /// <summary>Places one or two set pieces of the district of a street and its single extra props.</summary>
    public static void Apply(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        if (pieces.TryGetValue(street.District, out Piece[]? list))
        {
            List<Piece> bag = [.. list];
            int wanted = Math.Min(bag.Count, random.Int(1, 2) + (street.Width > 3000f ? 1 : 0));
            int made = 0;
            while (made < wanted && bag.Count > 0)
            {
                Piece piece = random.Pick(bag);
                bag.Remove(piece);
                for (int attempt = 0; attempt < 60; attempt++)
                {
                    if (TryPlace(street, piece, random, keepClear, band, end))
                    {
                        made++;
                        street.SetPieces.Add(piece.Name);
                        break;
                    }
                }
            }
        }

        // Poles in a short line carry wires, where the crows sit.
        Piece line = new("pole line", [P("utility_pole", -190, Row.Back), P("utility_pole", 0, Row.Back), P("utility_pole", 190, Row.Back)]);
        for (int attempt = 0; attempt < 24; attempt++)
        {
            if (TryPlace(street, line, random, keepClear, band, end))
            {
                break;
            }
        }

        if (!extras.TryGetValue(street.District, out (string Id, int Count, Row Row)[]? singles))
        {
            return;
        }

        foreach ((string id, int count, Row row) in singles)
        {
            for (int i = 0; i < count; i++)
            {
                Piece single = new(id, [new Part(id, 0f, row)]);
                for (int attempt = 0; attempt < 16; attempt++)
                {
                    if (TryPlace(street, single, random, keepClear, band, end))
                    {
                        break;
                    }
                }
            }
        }
    }

    private static float YOf(StreetPropDef def, Row row, SeededRandom random)
    {
        float depth = def.Blocks ? def.FootDepth : 0f;
        return row switch
        {
            Row.Back => CityMap.FloorTop + 20f,
            Row.Front => CityMap.FloorTop + 38f,
            Row.Upper => laneTop - 3f + random.Range(-2f, 0f),
            _ => Math.Min(CityMap.FloorBottom - 6f, laneBottom + depth + 4f) + random.Range(0f, 2f),
        };
    }

    /// <summary>Places a set piece in a street the random passes left without one, by trying every piece of the district at positions swept along the whole street instead of drawn at random, so a crowded street still gets its tableau. It does nothing for a street that has a piece, so no other street changes.</summary>
    public static void Guarantee(ZoneInfo street, SeededRandom random, IReadOnlyCollection<float> keepClear, float limit)
    {
        if (street.SetPieces.Count > 0)
        {
            return;
        }

        (float Top, float Bottom)? band = DistrictStyles.Of(street.District)?.FreeBand;
        float end = Math.Min(street.Width - 180f, limit);
        List<Piece> bag = [.. PiecesOf(street.District)];
        while (bag.Count > 0)
        {
            Piece piece = random.Pick(bag);
            bag.Remove(piece);
            float from = 170f + (piece.Width / 2f) - piece.Shift;
            float to = end - (piece.Width / 2f) - piece.Shift;
            for (float x = from; x <= to; x += 16f)
            {
                if (TryPlace(street, piece, random, keepClear, band, end, x))
                {
                    street.SetPieces.Add(piece.Name);
                    return;
                }
            }
        }
    }

    private static bool TryPlace(ZoneInfo street, Piece piece, SeededRandom random, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, float? at = null, bool arrivalsOnly = false, bool onlyFree = false, float? footY = null, float doorReach = 30f, bool sweepClutter = false)
    {
        float width = piece.Width;
        float x = at ?? (random.Range(170f + (width / 2f), Math.Max(171f + (width / 2f), end - (width / 2f))) - piece.Shift);
        List<(Part Part, Vector2 Foot, Rect2? Blocker)> placed = [];
        List<Rect2> taken = [];
        List<StreetProp> sweep = [];
        foreach (Part part in piece.Parts)
        {
            StreetPropDef def = StreetPropCatalog.Get(part.Id);
            Vector2 foot = new(MathF.Round(x + part.Dx), MathF.Round(footY ?? YOf(def, part.Row, random)));
            if (!Fits(street, def, foot, keepClear, band, end, taken, sweep, out Rect2? blocker, arrivalsOnly, onlyFree, doorReach, sweepClutter))
            {
                // The first part is the heart of the piece; the others are dropped when a door, a gate or another prop is in their way, as long as half of them stand.
                if (placed.Count == 0)
                {
                    return false;
                }

                continue;
            }

            placed.Add((part, foot, blocker));
            if (def.Blocks)
            {
                taken.Add(Colliders.Of(def, foot));
            }
        }

        if (placed.Count < (piece.Parts.Length + 1) / 2 || placed.Any(p => LairPlan.Hides(street, StreetPropCatalog.Get(p.Part.Id), p.Foot)))
        {
            return false;
        }

        if (street.District == District.Downtown)
        {
            float left = x + placed.Min(p => p.Part.Dx - (StreetPropCatalog.Get(p.Part.Id).Width / 2f)) - 10f;
            float right = x + placed.Max(p => p.Part.Dx + (StreetPropCatalog.Get(p.Part.Id).Width / 2f)) + 10f;
            RemoveProps(street, [.. street.StreetProps.Where(p => jamWrecks.Contains(p.Id) && !IsContainer(street, p) && p.Position.X > left && p.Position.X < right && p.Position.Y >= StreetPlacements.RoadTop)], false);
        }

        RemoveProps(street, sweep.Distinct());

        foreach ((Part part, Vector2 foot, Rect2? blocker) in placed)
        {
            if (blocker is { } rect)
            {
                street.Blockers.Add(rect);
            }

            street.StreetProps.Add(new StreetProp { Id = part.Id, Position = foot, Seed = random.Int(1, 1000000), Flip = random.Chance(0.5f) && !lettered.Contains(part.Id) });
        }

        return true;
    }

    /// <summary>Takes props and their blockers off a street and keeps the containers pointing at their own props, which move up in the list.</summary>
    internal static void RemoveProps(ZoneInfo street, IEnumerable<StreetProp> junk, bool withBlockers = true)
    {
        List<StreetProp?> held = [.. street.Containers.Select(c => c.PropIndex >= 0 && c.PropIndex < street.StreetProps.Count ? street.StreetProps[c.PropIndex] : null)];
        foreach (StreetProp swept in junk)
        {
            if (withBlockers)
            {
                street.Blockers.Remove(Colliders.Of(StreetPropCatalog.Get(swept.Id), swept.Position));
            }

            street.StreetProps.Remove(swept);
        }

        for (int i = 0; i < street.Containers.Count; i++)
        {
            if (held[i] is { } prop)
            {
                street.Containers[i] = street.Containers[i] with { PropIndex = street.StreetProps.IndexOf(prop) };
            }
        }
    }

    // Containers point at their prop by its place in the list, so the prop that holds one is never swept away.
    private static bool IsContainer(ZoneInfo street, StreetProp prop)
        => street.Containers.Any(c => c.PropIndex >= 0 && c.PropIndex < street.StreetProps.Count && ReferenceEquals(street.StreetProps[c.PropIndex], prop));

    /// <summary>The props and blockers of a street that can matter to a candidate at one foot y, in their original order: the coverage pass tries hundreds of x positions at each y, so it narrows the lists once.</summary>
    private sealed record Near(List<StreetProp> Props, List<Rect2> Blockers);

    private static bool Fits(ZoneInfo street, StreetPropDef def, Vector2 foot, IReadOnlyCollection<float> keepClear, (float Top, float Bottom)? band, float end, List<Rect2> taken, List<StreetProp> sweep, out Rect2? blocker, bool arrivalsOnly = false, bool onlyFree = false, float doorReach = 30f, bool sweepClutter = false, Near? near = null)
    {
        blocker = null;
        float half = def.Width / 2f;
        if (foot.X - half < 150f || foot.X + half > end || !StreetPlacements.Allows(def.Placement, foot.Y) || !StreetPropContext.Fits(street, def.Id, foot.X))
        {
            return false;
        }

        // A free placement never overdraws what stands, except loose junk that does not block and that the street has plenty of: that is swept off like for any piece. The wreck jam of Downtown stays whole.
        if (onlyFree && street.District == District.Downtown && foot.Y >= StreetPlacements.RoadTop)
        {
            return false;
        }

        if (onlyFree)
        {
            foreach (StreetProp o in (near?.Props ?? street.StreetProps).Where(o => Math.Abs(o.Position.Y - foot.Y) < 10f && Math.Abs(o.Position.X - foot.X) < half + (StreetPropCatalog.Get(o.Id).Width / 2f) + 2f && StreetPropCatalog.Get(o.Id) is { FootDepth: > 0 } or { Blocks: true }))
            {
                if (!clutter.Contains(o.Id) || IsContainer(street, o) || (!sweepClutter && (StreetPropCatalog.Get(o.Id).Blocks || street.StreetProps.Count(p => p.Id == o.Id) < 3)))
                {
                    return false;
                }

                sweep.Add(o);
            }
        }

        if (!def.Blocks)
        {
            return true;
        }

        bool crossesLane = foot.Y > laneTop && foot.Y - def.FootDepth < laneBottom;
        bool inBand = band is { } free && foot.Y > free.Top && foot.Y - def.FootDepth < free.Bottom;
        if (crossesLane || inBand)
        {
            return false;
        }

        // Doors open onto the sidewalk and the lane, so only props above the lane keep clear of them; every row keeps clear of the gates, where people arrive.
        float reach = (def.FootWidth / 2f) + doorReach;
        Rect2 rect = Colliders.Of(def, foot);
        bool gateNear = arrivalsOnly
            ? street.Gates.Any(g => Math.Abs(g.Position - foot.X) < reach + 14f && rect.Grow(44f).HasPoint(street.Arrival(g)))
            : street.Gates.Any(g => Math.Abs(g.Position - foot.X) < reach + 14f);
        if ((foot.Y < laneTop + 4f && keepClear.Any(c => Math.Abs(c - foot.X) < reach)) || gateNear)
        {
            return false;
        }

        if (taken.Any(t => t.Grow(3f).Intersects(rect)))
        {
            return false;
        }

        // The wreck jam of Downtown is one blocker over the whole road: a part standing wholly inside it needs no blocker of its own.
        if (street.District == District.Downtown && foot.Y >= StreetPlacements.RoadTop)
        {
            if (street.Blockers.Any(b => b.Encloses(rect)))
            {
                return true;
            }

            return false;
        }

        // Loose junk in the way is swept off the street for the piece; anything built or placed on purpose is not.
        foreach (Rect2 hit in (near?.Blockers ?? (IEnumerable<Rect2>)street.Blockers).Where(b => b.Grow(5f).Intersects(rect)))
        {
            if (onlyFree && !sweepClutter)
            {
                return false;
            }

            StreetProp? owner = street.StreetProps.FirstOrDefault(p => clutter.Contains(p.Id) && Colliders.Of(StreetPropCatalog.Get(p.Id), p.Position) == hit);
            if (owner is null || IsContainer(street, owner))
            {
                return false;
            }

            sweep.Add(owner);
        }

        blocker = rect;
        return true;
    }
}
