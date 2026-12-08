namespace Markwardt.ZombieSurvival;

public sealed partial class InteriorGenerator
{
    /// <summary>The extra pieces a room gets from the variety pass: free standing furniture (placed against the back wall or in the room), wall decor, small clutter and floor decals.</summary>
    private sealed record VarietyPool(string[] Heavy, string[] Wall, string[] Small, string[] Flat);

    private static VarietyPool Pool(string heavy, string wall, string small, string flat)
        => new(heavy.Split(' ', StringSplitOptions.RemoveEmptyEntries), wall.Split(' ', StringSplitOptions.RemoveEmptyEntries), small.Split(' ', StringSplitOptions.RemoveEmptyEntries), flat.Split(' ', StringSplitOptions.RemoveEmptyEntries));

    /// <summary>
    /// The variety pools, keyed by BuildingType:RoomType (used first, so a clinic waiting room differs from an office lobby) or by RoomType alone. They hold only props added by the variety pass,
    /// so every earlier piece of a layout stays where it was.
    /// </summary>
    private static readonly Dictionary<string, VarietyPool> varietyPools = new()
    {
        ["Living"] = Pool("recliner crt_television stereo_rack houseplant_big bean_bag standing_mirror toy_shelf", "curtains hanging_plant kids_drawings pin_board barricaded_window", "toppled_chair camp_stove water_jugs", "scattered_toys bloody_footprints"),
        ["Kitchen"] = Pool("high_chair produce_crates water_jugs camp_stove", "hanging_plant kids_drawings bottle_wall barricaded_window", "toppled_chair water_jugs", "bloody_footprints"),
        ["Bedroom"] = Pool("standing_mirror toy_shelf crt_television houseplant_big bean_bag press_board", "curtains kids_drawings hanging_plant barricaded_window", "toppled_chair camp_stove", "scattered_toys bloody_footprints"),
        ["Bathroom"] = Pool("standing_mirror houseplant_big", "hanging_plant barricaded_window", "water_jugs", "bloody_footprints"),
        ["Office"] = Pool("cubicle_wall brew_station houseplant_big globe_stand step_ladder", "wall_board pin_board map_wall curtains", "toppled_chair water_jugs", "bloody_footprints"),
        ["Shop"] = Pool("shop_mannequin hat_stand produce_crates standing_mirror step_ladder tipped_shelf", "pin_board hanging_plant bottle_wall", "toppled_chair paint_stack", "bloody_footprints"),
        ["Dining"] = Pool("high_chair houseplant_big standing_mirror crt_television", "curtains hanging_plant barricaded_window kids_drawings", "toppled_chair water_jugs camp_stove", "bloody_footprints"),
        ["Storage"] = Pool("paint_stack step_ladder water_jugs tipped_shelf indoor_generator folding_cot", "pegboard map_wall", "paint_stack water_jugs", "bloody_footprints"),
        ["Medical"] = Pool("clinic_table chair_mobile seat_row brew_station houseplant_big folding_cot", "anatomy_poster pin_board wall_board", "chair_mobile water_jugs", "bloody_footprints"),
        ["Classroom"] = Pool("globe_stand teacher_desk bean_bag toy_shelf cubicle_wall", "wall_board map_wall pin_board kids_drawings anatomy_poster", "toppled_chair", "scattered_toys bloody_footprints"),
        ["Sanctuary"] = Pool("votive_stand confessional kneeling_bench houseplant_big", "pin_board", "kneeling_bench water_jugs", "bloody_footprints"),
        ["Cell"] = Pool("folding_cot water_jugs camp_stove", "pin_board map_wall", "toppled_chair water_jugs", "bloody_footprints"),
        ["Lobby"] = Pool("front_desk seat_row houseplant_big brew_station standing_mirror", "pin_board map_wall wall_board curtains", "toppled_chair chair_mobile", "bloody_footprints"),
        ["Workshop"] = Pool("paint_stack step_ladder indoor_generator tipped_shelf", "pegboard map_wall", "paint_stack water_jugs", "bloody_footprints"),
        ["Laundry"] = Pool("linen_cart press_board water_jugs", "hanging_plant pin_board", "linen_cart", "bloody_footprints"),
        ["Library"] = Pool("globe_stand bean_bag houseplant_big tipped_shelf", "map_wall curtains pin_board hanging_plant", "toppled_chair", "bloody_footprints"),
        ["Bar"] = Pool("billiard_table beer_taps crt_television hat_stand", "dart_cabinet bottle_wall pin_board", "toppled_chair", "bloody_footprints"),
        ["Garage"] = Pool("paint_stack step_ladder indoor_generator", "pegboard", "paint_stack water_jugs", "bloody_footprints"),
        ["Hall"] = Pool("standing_mirror houseplant_big hat_stand seat_row chair_mobile", "pin_board dart_cabinet map_wall hanging_plant", "toppled_chair water_jugs", "bloody_footprints"),

        ["House:Living"] = Pool("recliner crt_television toy_shelf houseplant_big standing_mirror", "curtains kids_drawings hanging_plant", "toppled_chair", "scattered_toys bloody_footprints"),
        ["House:Bedroom"] = Pool("standing_mirror toy_shelf bean_bag crt_television", "curtains kids_drawings", "toppled_chair", "scattered_toys"),
        ["House:Kitchen"] = Pool("high_chair water_jugs produce_crates", "hanging_plant kids_drawings", "water_jugs", "bloody_footprints"),
        ["Cottage:Living"] = Pool("recliner houseplant_big camp_stove crt_television", "curtains hanging_plant barricaded_window", "water_jugs", "bloody_footprints"),
        ["Apartments:Living"] = Pool("recliner bean_bag crt_television stereo_rack", "curtains pin_board barricaded_window", "camp_stove water_jugs", "bloody_footprints"),
        ["Apartments:Bedroom"] = Pool("standing_mirror crt_television press_board", "curtains barricaded_window", "toppled_chair", "bloody_footprints"),
        ["Tenement:Kitchen"] = Pool("camp_stove water_jugs high_chair", "hanging_plant barricaded_window", "toppled_chair", "bloody_footprints"),
        ["Tenement:Bedroom"] = Pool("folding_cot standing_mirror toy_shelf", "curtains barricaded_window kids_drawings", "water_jugs", "scattered_toys"),
        ["Brownstone:Living"] = Pool("standing_mirror houseplant_big recliner stereo_rack", "curtains map_wall hanging_plant", "toppled_chair", "bloody_footprints"),
        ["Brownstone:Dining"] = Pool("standing_mirror houseplant_big", "curtains hanging_plant", "toppled_chair", "bloody_footprints"),
        ["Highrise:Office"] = Pool("cubicle_wall brew_station houseplant_big globe_stand", "wall_board map_wall pin_board", "toppled_chair", "bloody_footprints"),
        ["Office:Office"] = Pool("cubicle_wall cubicle_wall brew_station step_ladder", "wall_board pin_board map_wall", "toppled_chair water_jugs", "bloody_footprints"),
        ["Office:Lobby"] = Pool("front_desk seat_row houseplant_big", "map_wall pin_board", "toppled_chair", "bloody_footprints"),
        ["Clinic:Medical"] = Pool("clinic_table clinic_table chair_mobile folding_cot", "anatomy_poster pin_board", "chair_mobile", "bloody_footprints"),
        ["Clinic:Lobby"] = Pool("seat_row front_desk brew_station houseplant_big", "pin_board anatomy_poster", "chair_mobile", "bloody_footprints"),
        ["Hospital:Medical"] = Pool("clinic_table chair_mobile folding_cot seat_row", "anatomy_poster wall_board", "chair_mobile water_jugs", "bloody_footprints"),
        ["School:Classroom"] = Pool("teacher_desk globe_stand bean_bag toy_shelf", "wall_board map_wall kids_drawings pin_board", "toppled_chair", "scattered_toys"),
        ["School:Hall"] = Pool("hat_stand seat_row standing_mirror", "pin_board kids_drawings map_wall", "toppled_chair", "bloody_footprints"),
        ["Church:Sanctuary"] = Pool("votive_stand votive_stand confessional kneeling_bench", "pin_board", "kneeling_bench", "bloody_footprints"),
        ["Diner:Dining"] = Pool("high_chair crt_television hat_stand", "pin_board bottle_wall", "toppled_chair", "bloody_footprints"),
        ["CornerShop:Shop"] = Pool("produce_crates shop_mannequin hat_stand tipped_shelf", "pin_board bottle_wall", "toppled_chair", "bloody_footprints"),
        ["Bakery:Shop"] = Pool("bakery_display produce_crates", "pin_board hanging_plant", "toppled_chair", "bloody_footprints"),
        ["Bakery:Kitchen"] = Pool("bakery_display produce_crates water_jugs", "pin_board", "water_jugs", "bloody_footprints"),
        ["Hardware:Shop"] = Pool("paint_stack step_ladder indoor_generator tipped_shelf", "pegboard", "paint_stack", "bloody_footprints"),
        ["Supermarket:Shop"] = Pool("produce_crates tipped_shelf bakery_display", "pin_board", "toppled_chair", "bloody_footprints"),
        ["Pharmacy:Shop"] = Pool("chair_mobile seat_row tipped_shelf", "anatomy_poster pin_board", "chair_mobile", "bloody_footprints"),
        ["Warehouse:Storage"] = Pool("indoor_generator paint_stack step_ladder tipped_shelf folding_cot", "pegboard map_wall", "paint_stack water_jugs", "bloody_footprints"),
        ["Garage:Garage"] = Pool("indoor_generator paint_stack step_ladder", "pegboard", "paint_stack", "bloody_footprints"),
        ["Laundromat:Laundry"] = Pool("linen_cart press_board seat_row", "pin_board", "linen_cart", "bloody_footprints"),
        ["PoliceStation:Cell"] = Pool("folding_cot water_jugs", "pin_board", "toppled_chair", "bloody_footprints"),
        ["Hotel:Bedroom"] = Pool("standing_mirror crt_television press_board", "curtains", "toppled_chair", "bloody_footprints"),
        ["Hotel:Lobby"] = Pool("front_desk seat_row houseplant_big standing_mirror", "map_wall curtains", "toppled_chair", "bloody_footprints"),
        ["Theater:Hall"] = Pool("theater_seats theater_seats seat_row", "stage_curtain curtains", "toppled_chair", "bloody_footprints"),
        ["Theater:Bar"] = Pool("beer_taps bar_stools hat_stand", "stage_curtain bottle_wall", "toppled_chair", "bloody_footprints"),
        ["Bank:Vault"] = Pool("vault_trolley vault_trolley", "vault_boxes", "toppled_chair", "bloody_footprints"),
        ["Bank:Office"] = Pool("cubicle_wall brew_station", "vault_boxes wall_board", "toppled_chair", "bloody_footprints"),
        ["Warehouse:Workshop"] = Pool("pallet_rack_tall indoor_generator step_ladder", "pegboard", "paint_stack", "bloody_footprints"),
        ["Diner:Kitchen"] = Pool("kitchen_line produce_crates water_jugs", "bottle_wall pin_board", "water_jugs", "bloody_footprints"),
        ["PoliceStation:Office"] = Pool("interrogation_table brew_station cubicle_wall", "evidence_shelf map_wall wall_board", "toppled_chair", "bloody_footprints"),
        ["PoliceStation:Storage"] = Pool("pallet_rack_tall indoor_generator", "evidence_shelf pegboard", "water_jugs", "bloody_footprints"),
        ["Bar:Bar"] = Pool("billiard_table beer_taps bar_stools hat_stand", "dart_cabinet bottle_wall", "toppled_chair toppled_chair", "bloody_footprints"),
        ["Library:Library"] = Pool("study_table study_table globe_stand bean_bag houseplant_big", "map_wall curtains", "toppled_chair", "bloody_footprints"),
        ["Theater:Lobby"] = Pool("front_desk seat_row houseplant_big", "pin_board curtains", "toppled_chair", "bloody_footprints"),
        ["Bank:Lobby"] = Pool("front_desk seat_row houseplant_big", "map_wall pin_board", "toppled_chair", "bloody_footprints"),
    };

    /// <summary>Returns every prop id the variety pools use, so tests can check they exist.</summary>
    public static IEnumerable<string> VarietyLayoutIds()
        => varietyPools.Values.SelectMany(p => p.Heavy.Concat(p.Wall).Concat(p.Small).Concat(p.Flat)).Distinct();

    /// <summary>Returns the keys of the variety pools (room types and BuildingType:RoomType), so tests can check them.</summary>
    public static IEnumerable<string> VarietyPoolKeys()
        => varietyPools.Keys;

    // Adds a few more pieces from the pool of the room after everything else of its layout, from its own seeded random so no earlier piece moves.
    private void VarietyDress(Plan p)
    {
        if (!varietyPools.TryGetValue($"{building.Type}:{p.Section.Type}", out VarietyPool? pool) && !varietyPools.TryGetValue(p.Section.Type.ToString(), out pool))
        {
            return;
        }

        SeededRandom main = random;
        random = SeededRandom.From(building.Seed, 15, p.Section.Seed);
        try
        {
            int heavy = random.Int(0, 3) + (p.Bonus / 2);
            for (int i = 0; i < heavy; i++)
            {
                PlaceVariety(p, random.Pick(pool.Heavy));
            }

            if (p.Section.Row == 0)
            {
                int walls = random.Int(0, 3) + (p.WidthBonus / 2);
                for (int i = 0; i < walls; i++)
                {
                    if (PropCatalog.TryGet(random.Pick(pool.Wall), out PropDef? def))
                    {
                        PlaceWallAt(p, def, AnchorX(p, "x"));
                    }
                }
            }

            int small = random.Int(0, 3) + (p.Bonus / 2);
            for (int i = 0; i < small; i++)
            {
                PlaceVariety(p, random.Pick(pool.Small));
            }

            int flats = random.Int(0, 3);
            for (int i = 0; i < flats; i++)
            {
                if (PropCatalog.TryGet(random.Pick(pool.Flat), out PropDef? flat))
                {
                    float x = Math.Clamp(AnchorX(p, "x"), p.Section.X0 + 30f + (flat.Width / 2f), Math.Max(p.Section.X0 + 31f + (flat.Width / 2f), p.Section.X1 - 30f - (flat.Width / 2f)));
                    AddProp(p.Room, flat, x, p.LowY + random.Range(6f, Math.Max(7f, p.HighY - p.LowY - 4f)), random.Chance(0.5f));
                }
            }
        }
        finally
        {
            random = main;
        }
    }

    private void PlaceVariety(Plan p, string id)
    {
        if (!PropCatalog.TryGet(id, out PropDef? def) || def.Placement == PropPlacement.Wall)
        {
            return;
        }

        if (def.Placement == PropPlacement.Back)
        {
            PlaceFloorAt(p, def, random.Chance(0.5f) ? p.Section.X0 + 40f : p.Section.X1 - 40f, random.Range(0f, 0.25f), false, 22f);
        }
        else
        {
            PlaceFloorAt(p, def, AnchorX(p, "x"), random.Range(0.1f, 0.95f), false, 22f);
        }
    }
}
